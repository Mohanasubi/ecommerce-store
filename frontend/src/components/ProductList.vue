<template>
  <div>
    <p v-if="cartStore.error?.global" class="text-danger mb-3">
  {{ cartStore.error.global }}
</p>
 <p v-if="cartError" class="text-danger mb-3">
      {{ cartError }}
    </p>
  
  <section class="product-list">
    <h2>Featured Products</h2>
    <div class="products" v-if="products.length">
      
      <ProductCard
        v-for="product in products"
        :key="product.id"
        :product="product"
         @cart-error="handleCartError" 
      />
    </div>
    <p v-else>No products found. Try adjusting your filters.</p>
  </section>
  </div>
</template>

<script setup>
import { storeToRefs } from 'pinia'
import { onMounted,ref } from 'vue';
import ProductCard from './ProductCard.vue'
import { useProductStore } from '@/stores/ProductStore';
import { useCartStore } from '@/stores/CartStore' 



const productStore= useProductStore();
const {products} = storeToRefs(productStore);

const cartStore = useCartStore() // <-- inject cart store here
const cartError = ref(null)


const handleCartError=(message)=> {
  cartError.value = message;
  setTimeout(() => {
    cartError.value = null;
  }, 3000);
}

//on first load get featured products
onMounted(() => {
  productStore.fetchFeaturedProducts();
});

</script>

<style scoped>
.product-list {
  padding: 2rem;
}
.products {
  display: flex;
  gap: 1.5rem;
  flex-wrap: wrap;
}
</style>
