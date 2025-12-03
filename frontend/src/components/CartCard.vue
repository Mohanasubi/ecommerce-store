<template>
  <div v-if="product" class="card shadow-sm border-0 mb-3 rounded-4 p-3">
    <div class="d-flex align-items-center justify-content-between flex-wrap">

      <!-- Product Image -->
      <div class="product-image me-3">
        <img :src="getImageUrl(product.imageUrl)" alt="product image" />
      </div>

      <!-- Product Details -->
      <div class="flex-grow-1 text-center text-md-start px-2">
        <h6 class="fw-semibold mb-1 text-dark">{{ product.name }}</h6>
        <p class="text-muted mb-0">₹{{ product.price }}</p>
      </div>

      <!-- Quantity & Actions -->
      <div class="d-flex align-items-center mt-3 mt-md-0">
        <div class="quantity-controls d-flex align-items-center me-3">
          <button @click="updateQuantity(quantity - 1)" 
                  class="btn btn-outline-secondary btn-circle"
                  :disabled="quantity <= 1">-</button>

          <input type="number" 
                 v-model.number="quantity" 
                 @change="updateQuantity(quantity)"
                 class="quantity-input mx-2"/>

          <button @click="updateQuantity(quantity + 1)" 
                  class="btn btn-outline-secondary btn-circle">+</button>
        </div>

        <button class="btn btn-danger btn-sm rounded-pill px-3 py-1" @click="removeBtn">
          Remove
        </button>
      </div>

      <!-- Error Message -->
      <p v-if="cartStore.error?.[product.id]" class="text-danger mt-2 w-100 text-center text-md-start">
        {{ cartStore.error[product.id] }}
      </p>
      <p v-if="cartStore.error?.global" class="text-danger mt-2 w-100 text-center text-md-start">
         {{ cartStore.error.global }}
        </p>
    </div>
  </div>
</template>

<script setup>
import { useCartStore } from '@/stores/CartStore';
import { ref, watch } from 'vue';
import { useToast } from 'vue-toastification'

const props = defineProps({ product: Object });
const quantity = ref(props.product.quantity);

const cartStore = useCartStore();
const toast = useToast()
const url = 'https://localhost:7043/';

watch(() => props.product.quantity, (newVal) => {
  quantity.value = newVal;
});

function getImageUrl(path) {
  return url + path;
}

const removeBtn = async () => {
  if (props.product && props.product.id) {
    await cartStore.removeItem(props.product);
    await cartStore.fetchCartItems();
  }
   toast.success(
      `Successfully removed ${props.product.name} from your cart`
    )
};
const updateQuantity = async (newQuantity) => {
  if (newQuantity < 1) return;

 
  quantity.value = newQuantity;

  try {
    const updatedItem = await cartStore.updateItem(props.product, newQuantity);
    if (updatedItem) {
      quantity.value = updatedItem.quantity;
    }
  } catch {
    const currentItem = cartStore.cartItems.find(item => item.id === props.product.id);
    quantity.value = currentItem ? currentItem.quantity : 1;
  }
};


</script>

<style scoped>
.card {
  transition: all 0.2s ease-in-out;
  background-color: #fff;
}
.card:hover {
  transform: translateY(-3px);
  box-shadow: 0 6px 15px rgba(0, 0, 0, 0.08);
}

.product-image img {
  width: 70px;
  height: 70px;
  object-fit: contain;
  border-radius: 6px;
  border: 1px solid #dee2e6;
}

.quantity-input {
  width: 45px;
  height: 35px;
  text-align: center;
  font-size: 1rem;
  border-radius: 6px;
  border: 1px solid #ced4da;
}

.btn-circle {
  width: 35px;
  height: 35px;
  padding: 0;
  border-radius: 50%;
  display: flex;
  justify-content: center;
  align-items: center;
}

.quantity-controls button {
  font-weight: bold;
}

.btn-danger {
  font-size: 0.85rem;
}



</style>
