import { defineStore } from 'pinia';
import { ref } from 'vue';
import { useAuthStore } from "@/stores/AuthStore.js";
import api from "../api/auth.js"; 


export const useCartStore = defineStore('cart', () => {
  const cartItems = ref([]);
  const error = ref({}); 
  const priceDetails = ref(null);

  const authStore = useAuthStore();

 
 const addItem = async (product, quantity) => {
    
    try {
      const response = await api.post(`/Cart/addToCart`, {
        productId: product.id,
        userId: authStore.userId,
        quantity: quantity
      });

      const newCartItem = response.data;

      const existingItem = cartItems.value.find(item => item.id === newCartItem.id);
      if (existingItem) {
        existingItem.quantity = newCartItem.quantity;
      } else {
        cartItems.value.push(newCartItem);
      }

    } catch (err) {
       if (err.response) {
      if (err.response.status === 401) {
        error.value = { global: "You must be logged in to add items to the cart." };
      } else if (err.response.status === 400) {
        // Backend should return error message like "Only X left in stock"
        error.value[product.id] = err.response.data.message || "Quantity exceeds stock.";
      } else {
        error.value = { global: err.response.data.message || "Something went wrong." };
      }
    } else {
      error.value = { global: err.message };
    }
    console.error("Error adding to cart:", err);
  
    }
  };

  const fetchCartItems = async () => {
    if (!authStore.isLoggedIn) {
      error.value = { global: 'User not authenticated.' };
      return;
    }
    error.value = {};

    try {
      const cartResponse = await api.get(`/Cart/getCart/${authStore.userId}`);
      const fetchedCartItems = cartResponse.data;

      const itemsWithProductDetails = await Promise.all(
        fetchedCartItems.map(async (item) => {
      const productResponse = await api.get(`/Product/getProductById/${item.productId}`);
          return {
            id: item.id,
            quantity: item.quantity,
            ...productResponse.data
          };
        })
      );

      cartItems.value = itemsWithProductDetails;
       await fetchPriceDetails();
    } catch (err) {
      error.value = { global: err.message };
      console.error('Error fetching cart items:', err);
    }
  };

  const removeItem = async (product) => {
    try {
      const response = await api.delete(`/Cart/${authStore.userId}/${product.id}`);
      cartItems.value = cartItems.value.filter(item => item.id !== product.id);
      console.log(response.data);
    } catch (err) {
      error.value = { global: err.message };
      console.error('Error deleting the cart:', err);
    }
  };

 const updateItem = async (product, newQuantity) => {
  const cartItem = cartItems.value.find(item => item.id === product.id);

  if (!cartItem) {
    error.value[product.id] = "Item not found in cart.";
    return;
  }

  try {
    const response = await api.put("/Cart/editCart", {
      productId: product.id,
      userId:  authStore.userId,
      quantity: newQuantity
    });

    const updatedItem = response.data;

    // Update cartItems
    cartItem.quantity = updatedItem.quantity;
    
    updateLocalPriceDetails();
    await fetchPriceDetails();
    delete error.value[product.id];
    return updatedItem;
  } catch (err) {
    if (err.response?.status === 400) {
      error.value[product.id] = err.response.data.message || "The requested quantity is not available in stock.";
    } else if (err.response?.status === 401) {
      error.value.global = "You must log in to update the cart.";
    } else {
      error.value[product.id] = "Error updating cart item.";
    }
    throw err;
  }
};


  const clearCart = () => {
    cartItems.value = [];
    error.value = {};
  };

  // ✅ New: fetch price details
  const fetchPriceDetails = async () => {
   
    error.value.global = null;

    try {
      const payload = cartItems.value.map((item) => ({
        productId: item.id,
        quantity: item.quantity,
      }));

      const response = await api.post("/order/createOrderSummary", payload);
      priceDetails.value = response.data.priceDetails;
    } catch (err) {
      if (err.response?.status === 409) {
        error.value.global = err.response.data.message;
      } else {
        error.value.global = "Failed to fetch price details.";
      }
    } 
  };

  // Optimistic update (before backend call)
  const updateLocalPriceDetails = () => {
    const subtotal = cartItems.value.reduce(
      (sum, item) => sum + (item.product?.price || 0) * (item.quantity || 1),
      0
    );
    const platformFee = 20;
    priceDetails.value = {
      subtotal,
      platformFee,
      total: subtotal + platformFee,
    };
  };

  return {
    cartItems,
    error,
    priceDetails,
    addItem,
    fetchCartItems,
    removeItem,
    updateItem,
    fetchPriceDetails,
    updateLocalPriceDetails,
    clearCart
  };
});
