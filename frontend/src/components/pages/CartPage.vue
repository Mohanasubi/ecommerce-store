<template>
  <div class="container my-5">
    <div class="card shadow-lg border-0 rounded-4">
      <div class="card-body p-4">
        <div class="row">
          <h2 class="fw-bold text-dark mb-4">🛒 Your Shopping Cart</h2>

          <!-- Empty Cart -->
          <div v-if="cartStore.cartItems.length === 0" class="text-center py-5">
            <p class="fs-5 text-muted">Your cart is empty.</p>
          </div>

          <!-- Cart Items -->
          <div v-else class="row">
            <!-- Left: Cart Items -->
            <div class="col-md-8 mb-4">
              <CartCard
                v-for="item in cartStore.cartItems"
                :key="item.id"
                :product="item"
              />
            </div>

            <!-- Right: Price Details -->
            <div class="col-md-4">
              <div class="p-3 border rounded bg-light shadow-sm">
                <h5 class="fw-bold mb-3">PRICE DETAILS</h5>

                <div v-if="cartStore.priceDetails">
                  <p class="d-flex justify-content-between">
                    <span>Price ({{ cartStore.cartItems.length }} items)</span>
                    <span>₹{{cartStore.priceDetails.subtotal }}</span>
                  </p>
                   <p class="d-flex justify-content-between">
                  <span>Shipping</span>
                  <span>₹{{ cartStore.priceDetails.shippingFee }}</span>
                   </p>
                  <p class="d-flex justify-content-between">
                    <span>Platform Fee</span>
                    <span>₹{{cartStore.priceDetails.platformFee }}</span>
                  </p>

                  <p class="d-flex justify-content-between fw-bold border-top pt-2">
                    <span>Total Amount</span>
                    <span>₹{{cartStore.priceDetails.total }}</span>
                  </p>
                </div>

                <p v-if="checkoutError" class="text-danger fw-bold mt-3">
                  {{ checkoutError }}
                </p>

                <button
                  class="btn btn-success w-100 mt-3 rounded-pill shadow-sm"
                    @click="placeOrder">
                  <span>Place Order</span>
                </button>
              </div>
            </div>
          </div>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup>
import { onMounted, ref, watch } from "vue";
import { useRouter } from "vue-router";
import { useCartStore } from "@/stores/CartStore";
import { useOrderSummaryStore } from "@/stores/OrderSummaryStore";
import CartCard from "../CartCard.vue";


const cartStore = useCartStore();
const orderSummaryStore = useOrderSummaryStore();
const router = useRouter();

const checkoutError = ref(null);


onMounted(async () => {
  await cartStore.fetchCartItems();
 
});

// auto-refresh price details whenever cart changes
watch(
  () => cartStore.cartItems,
  async () => {
    await cartStore.fetchPriceDetails();
  },
  { deep: true,flush: 'sync' }
);
const placeOrder = async () => { 
  try {
    await orderSummaryStore.fetchCartOrderSummary(cartStore.cartItems);
    router.push({ name: "CartOrderSummary" });
  } catch (error) {
    console.error("Failed to place order:", error);
    alert("Could not place order. Please try again.");
  }
};

</script>

<style scoped>
.card {
  background-color: #ffffff;
}
</style>
