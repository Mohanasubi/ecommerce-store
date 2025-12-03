<template>
  <div class="container my-4">
    <div class="row justify-content-center">
      <div class="col-md-8">
        <div class="card p-4 shadow-sm">
          <h2 class="card-title text-center mb-4">Order Summary</h2>  
          <div v-if="orderStore.orderSummary">
            <div v-for="item in orderStore.orderSummary.productOrders" :key="item.product.id" class="row border-bottom pb-3 mb-3">
              <div class="col-md-4 mb-3 mb-md-0 d-flex justify-content-center align-items-center">
                <img :src="getImageUrl(item.product.imageUrl)" alt="product image" class="img-fluid rounded" />
              </div>
              <div class="col-md-8">
                <h3 class="fw-bold">{{ item.product.name }}</h3>
                <p>{{ item.product.description }}</p>
                <p class="text-muted">₹{{ item.product.price }}</p>
                <div class="quantity-controls mb-3 d-flex align-items-center">
                  <button @click="updateQuantity(item.product.id, item.quantity - 1)" 
                          class="btn btn-sm btn-outline-secondary" 
                          :disabled="item.quantity <= 1">-</button>
                  <input type="number" 
                         v-model.lazy="item.quantity" 
                         @change="updateQuantity(item.product.id, item.quantity)"
                         class="form-control quantity-input mx-2"/>
                  <button @click="updateQuantity(item.product.id, item.quantity + 1)" 
                          class="btn btn-sm btn-outline-secondary"
                          >+</button>
                </div>
              </div>
            </div>
            <hr class="my-3">
            <div class="price-details">
              <h4 class="fw-bold">Price Details</h4>
              <div class="d-flex justify-content-between my-2">
                <span>Subtotal ({{ orderStore.totalItems }} items)</span>
                <span>₹{{ orderStore.priceDetails.subtotal }}</span>
              </div>
              <div class="d-flex justify-content-between my-2">
                <span>Shipping</span>
                <span>₹{{ orderStore.priceDetails.shippingFee }}</span>
              </div>
              <div class="d-flex justify-content-between my-2">
                <span>Platform Fee</span>
                <span>₹{{ orderStore.priceDetails.platformFee }}</span>
              </div>
              <hr class="my-3">
              <div class="d-flex justify-content-between total-price fw-bold">
                <span>Total</span>
                <span>₹{{ orderStore.priceDetails.total }}</span>
              </div>
            </div>
          </div>
          <div v-else class="text-center text-muted">
            <p>Loading order details...</p>
          </div>
          <div class="text-center mt-4">
            <button class="btn btn-primary btn-lg" :disabled="!orderStore.orderSummary" @click="PaymentBtn">Continue to Checkout</button>
          </div>
        </div>
      </div>
    </div>
  </div>

  <div class="modal fade" id="stockModal" tabindex="-1" aria-labelledby="stockModalLabel" aria-hidden="true">
    <div class="modal-dialog">
      <div class="modal-content">
        <div class="modal-header">
          <h5 class="modal-title" id="stockModalLabel">Quantity Not Available</h5>
          <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
        </div>
        <div class="modal-body">
          {{ errorMessage }}
        </div>
        <div class="modal-footer">
          <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">Close</button>
        </div>
      </div>
    </div>
  </div>
</template>


<script setup>
import { ref, onMounted } from 'vue';
import { useRouter, useRoute } from 'vue-router';
import { useCartStore } from '@/stores/CartStore';
import { useOrderSummaryStore } from '@/stores/OrderSummaryStore';
import { Modal } from 'bootstrap';


const router = useRouter();
const route = useRoute();
const cartStore = useCartStore();
const orderStore = useOrderSummaryStore();

const errorMessage = ref('');
const url = "https://localhost:7043/";

const fetchOrderSummary = async () => {
  
  const singleProductId = route.params.id;
  
  if (singleProductId) {
    await orderStore.fetchSingleOrderSummary(singleProductId, 1);
    cartStore.clearCart();
  } else if (cartStore.cartItems.length > 0) {
    await orderStore.fetchCartOrderSummary(cartStore.items);
  } else {
    router.back();
    return;
  }
};

async function updateQuantity(productId, newQuantity) {
  try {
    const qty = parseInt(newQuantity);
    if (isNaN(qty) || qty < 1) {
      errorMessage.value = 'Quantity must be at least 1.';
      new Modal(document.getElementById('stockModal')).show();
      return;
    }
    const currentItem = orderStore.orderSummary.productOrders.find(i => i.product.id === productId);
    if (currentItem && qty > currentItem.product.stockQuantity) {
      errorMessage.value = `Requested qty for ${currentItem.product.name} exceeds stock.`;
      new Modal(document.getElementById('stockModal')).show();
      return;
    }
    await orderStore.updateQuantity(productId, qty);
  } catch {
    new Modal(document.getElementById('stockModal')).show();
  }
}

onMounted(() => {
  fetchOrderSummary();
});

const PaymentBtn=()=>{
  router.push({name:"PaymentPage"})
}
function getImageUrl(path) {
  return url + path;
}
</script>

<style scoped>
.card {
  border-radius: 10px;
}

.img-fluid {
  max-width: 100%;
  height: auto;
}
.total-price {
  font-size: 1.25rem;
}

.quantity-controls button {
  width: 35px;
  height: 35px;
  border-radius: 50%;
  padding: 0;
  display: flex;
  align-items: center;
  justify-content: center;
  flex-shrink: 0;
}

.quantity-controls .quantity-input {
  width: 60px;
  height: 35px;
  text-align: center;
}

input[type="number"]::-webkit-inner-spin-button,
input[type="number"]::-webkit-outer-spin-button {
  -webkit-appearance: none;
  margin: 0;
}
</style>