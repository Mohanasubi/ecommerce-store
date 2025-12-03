<template>
  
  <div class="card">
    <div class="image-container">
    <img :src="getImageURl(product.imageUrl)" alt="product image" />
    </div>
    <h3>{{ product.name }}</h3>
    <p>₹{{ product.price }}</p>
    <div class="button-container">
        <button v-if="!isInCart" class="btn addToCartBtn" @click="AddToCart">Add to Cart</button>
         <button v-else class="btn addToCartBtn" @click="GoToCart">Go to Cart</button>
        <button class="btn buyNowBtn" @click="buyNow">Buy Now</button>
    </div>
  </div>
</template>

<script setup>
import {ref,watch} from 'vue';
import { useRouter } from 'vue-router';
import { useCartStore } from '@/stores/CartStore';
import { useAuthStore } from '@/stores/AuthStore';
import { useToast } from 'vue-toastification'

const router = useRouter(); 
const cartStore = useCartStore();
const authStore = useAuthStore();
const toast = useToast()

const props = defineProps({
  product: Object
})
const emits = defineEmits(['cart-error']);


const url = "https://localhost:7043/";
function getImageURl(path)
{
  return url+path
}

const isInCart = ref(false);

// Watch cartStore to update isInCart dynamically
watch(
  () => cartStore.cartItems,
  (newItems) => {
    isInCart.value = newItems.some(
      (item) =>  item.id === props.product.id
    );
  },
  { immediate: true }
);

const buyNow = async () => {
  if (!authStore.isLoggedIn) {
     toast.error("Please login to continue")
     emits('cart-error', errMsg);
    return;
  }
  try{
    cartStore.addItem(props.product,1);
    router.push({ name: 'OrderSummary', params: { id: props.product.id } });
  } catch {
   emits('cart-error', err.message);
  }
};

const AddToCart = async() => {
  if (!authStore.isLoggedIn) {
    const errMsg = 'Please login first to add items to cart.';
     toast.error(errMsg)
     emits('cart-error', errMsg);
     return;
  }
     try {
    await cartStore.addItem(props.product, 1);
    await cartStore.fetchCartItems();
     toast.success(
      `Successfully added ${props.product.name} to your cart`
    )
  } catch (err) {
    emits('cart-error', err.message || 'Failed to add item to cart.');
  }
};

const GoToCart = () => {
  router.push({ name: "CartPage" });
};

</script>

<style scoped>
.card {
  border: 1px solid #ddd;
  padding: 1rem;
  width: 300px;
  text-align: center;
}
.image-container {
  width: 100%;
  height: 300px; 
  overflow: hidden;
  display: flex;
  align-items: center;
  justify-content: center;
}

.image-container img {
  width: 100%;
  height: 100%;
  object-fit: contain; 
}
.card h3 {
  margin: 0.5rem 0;
}
.card p {
  color: #444;
}

.btn{
    padding: 18px 8px;
    border-radius: 2px;
    box-shadow: 0 1px 2px 0 rgba(0, 0, 0, .2);
    width: 100%;
    border: none;
    color: white;
    cursor: pointer;
    text-transform: uppercase;
    width: 100%;
    font-size: 16px;
    font-weight: 500;
}
.btn.addToCartBtn{
   background: #ff9f00;
}  
.btn.buyNowBtn{
   background: #fb641b;

}

.button-container {
  display: flex;
  gap: 10px; 
  align-items: center;
}

</style>
