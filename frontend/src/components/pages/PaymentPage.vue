<template>
  <div class="container mt-5">
    <div class="card shadow p-4">
      <h4 class="mb-3 fw-bold">Payment Method</h4>

      <!-- Payment Method -->
      <div class="mb-4">
        <div class="form-check form-check-inline">
          <input class="form-check-input" type="radio" id="creditCard" value="card" v-model="form.method" />
          <label class="form-check-label" for="creditCard">
            <i class="bi bi-credit-card-2-front"></i> Credit/Debit Card
          </label>
        </div>
        <div class="form-check form-check-inline">
          <input class="form-check-input" type="radio" id="paypal" value="paypal" v-model="form.method" />
          <label class="form-check-label" for="paypal">
            <i class="bi bi-paypal"></i> PayPal
          </label>
        </div>
      </div>

      <!-- Payment Details -->
      <h5 class="fw-semibold">Payment Details</h5>
      <form @submit.prevent="submitPayment">
        <!-- Card Holder Name -->
        <div class="mb-3">
          <label for="nameOnCard" class="form-label">Enter Name on Card</label>
          <input
            type="text"
            id="nameOnCard"
            class="form-control"
            v-model="form.nameOnCard"
            placeholder="John Doe"
             @input="clearError"
          />
        </div>

        <!-- Card Number -->
        <div class="mb-3">
          <label for="cardNumber" class="form-label">Card Number</label>
          <input
            type="text"
            id="cardNumber"
            class="form-control"
            v-model="form.cardNumber"
            maxlength="16"
            placeholder="1234 5678 9012 3456"
             @input="clearError"
          />
        </div>

        <!-- Expiry + CVV -->
        <div class="row mb-3">
          <div class="col-md-6">
            <label for="expiry" class="form-label">Expiration</label>
            <input
              type="text"
              id="expiry"
              class="form-control"
              v-model="form.expiry"
              placeholder="MM/YY"
               @input="clearError"
            />
          </div>
          <div class="col-md-6">
            <label for="cvv" class="form-label">CVV Code</label>
            <input
              type="password"
              id="cvv"
              class="form-control"
              v-model="form.cvv"
              maxlength="3"
              placeholder="***"
               @input="clearError"
            />
          </div>
        </div>

        <!-- Terms -->
        <div class="form-check mb-3">
          <input class="form-check-input" type="checkbox" id="terms" v-model="form.agree" />
          <label class="form-check-label" for="terms">
            By clicking "Confirm Payment" I agree to the company's terms of services
          </label>
        </div>

        <!-- Buttons -->
        <div class="d-flex justify-content-between">
          <button type="button" class="btn btn-outline-dark" @click="goBack">Back</button>
          <button type="submit" class="btn btn-success">
            Confirm Payment: ${{ form.amount }}
          </button>
        </div>
      </form>

      <!-- Response -->
      <div v-if="responseMessage" class="mt-3">
        <div :class="`alert alert-${responseColor}`">{{ responseMessage }}</div>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref,onMounted } from "vue";
import api from "@/api/auth";
import { useRoute, useRouter } from "vue-router";
import { useToast } from "vue-toastification";
import { useAuthStore } from "@/stores/AuthStore";
import { useCartStore } from "@/stores/CartStore";
import { useOrderSummaryStore } from "@/stores/OrderSummaryStore";

 const orderStore = useOrderSummaryStore();
 const toast = useToast();
 const authStore=useAuthStore();
 const cartStore = useCartStore();
 const route = useRoute();
const router = useRouter();

const form = ref({
  method: "card",
  nameOnCard: "",
  cardNumber: "",
  expiry: "",
  cvv: "",
  amount: cartStore.priceDetails?.total,
  agree: false,
});

const responseMessage = ref("");
const responseColor = ref("");

const submitPayment = async () => {
  if (!form.value.agree) {
    responseMessage.value = "Please agree to the terms before proceeding.";
    responseColor.value = "danger";
    return;
  }

  try {
    const response = await api.post("/Payment/process", {
      userId: authStore.userId,
      method: form.value.method,
      nameOnCard: form.value.nameOnCard,
      cardNumber: form.value.cardNumber,
      expiry: form.value.expiry,
      cvv: form.value.cvv,
      amount: form.value.amount
    });
    toast.success("Payment Successful");
     responseMessage.value = "";
     responseColor.value = "";
     router.push({ name: 'HomePage' });
  } catch (err) {
    responseMessage.value = err.response?.data?.message || "Payment failed. Try again.";
    responseColor.value = "danger";
  }
};

const goBack = () => {
  window.history.back();
};

onMounted(async () => {
  if (orderStore.orderSummary) {
    // ✅ Already available from OrderSummary page
    form.value.amount = orderStore.priceDetails.total;
  } else {
    // 🔄 If someone directly navigates to /payment/:id (no order summary yet)
    const singleProductId = route.params.id;
    if (singleProductId) {
      await orderStore.fetchSingleOrderSummary(singleProductId, 1);
      form.value.amount = orderStore.priceDetails.total;
    } else {
      router.back(); // no data → navigate back
    }
  }
});

const clearError = () => {
  responseMessage.value = "";
  responseColor.value = "";
};
</script>

<style scoped>
.card {
  max-width: 600px;
  margin: auto;
  border-radius: 15px;
}
</style>
