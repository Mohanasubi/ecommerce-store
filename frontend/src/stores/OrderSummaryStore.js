// src/stores/OrderSummaryStore.js
import { defineStore } from 'pinia';
import { ref, computed } from 'vue';
import api from "../api/auth"; 

const API_URL = "https://localhost:7043/";

export const useOrderSummaryStore = defineStore('orderSummary', () => {
  const orderSummary = ref(null);
  const loading = ref(false);
  const errorMessage = ref('');

  // ✅ Fetch single order summary (Buy Now)
  async function fetchSingleOrderSummary(productId, quantity = 1) {
    loading.value = true;
    try {
      const payload = { productId, quantity };
      const response = await api.post(`/Order/single-order-summary`, payload);
      orderSummary.value = response.data;
    } catch (error) {
      console.error('Failed to fetch single order summary:', error);
      errorMessage.value = 'Unable to fetch order details. Please try again.';
    } finally {
      loading.value = false;
    }
  }

  //  Fetch cart order summary (Proceed to Checkout)
  async function fetchCartOrderSummary(cartItems) {
    loading.value = true;
    try {
          if (!cartItems || !Array.isArray(cartItems) || cartItems.length === 0) {
          console.warn("Cart items are empty or undefined");
          errorMessage.value = "Cart is empty";
          return;
         }
        const payload = 
            cartItems.map(item => ({
            productId:item.id ,
            quantity: item.quantity
          }))
       
       console.log("Payload sent:", payload);

      const response = await api.post(`/Order/createOrderSummary`, payload,{
        headers: { "Content-Type": "application/json" }
      });
      console.log("Order created response:", response.data);
      orderSummary.value = response.data;
    } catch (error) {
      console.error('Failed to fetch cart order summary:', error);
      errorMessage.value = 'Unable to fetch order details. Please try again.';
    } finally {
      loading.value = false;
    }
  }

  // ✅ Update quantity
  async function updateQuantity(productId, newQuantity) {
    try {
      const payload = { productId, quantity: newQuantity };
      const response = await api.post(`/Order/updateQuantity`, payload);
      orderSummary.value = response.data;
    } catch (error) {
      if (error.response?.status === 409) {
        errorMessage.value = error.response.data.message || 'Quantity unavailable.';
      } else {
        console.error('Failed to update quantity:', error);
        errorMessage.value = 'Error while updating quantity. Try again.';
      }
      throw error;
    }
  }

  //  Computed values
  const totalItems = computed(() =>
    orderSummary.value
      ? orderSummary.value.productOrders.reduce((total, item) => total + item.quantity, 0)
      : 0
  );

  const priceDetails = computed(() =>
    orderSummary.value?.priceDetails || { subtotal: 0, shippingFee: 0, platformFee: 0, total: 0 }
  );

  return {
    orderSummary,
    loading,
    errorMessage,
    fetchSingleOrderSummary,
    fetchCartOrderSummary,
    updateQuantity,
    totalItems,
    priceDetails,
  };
});
