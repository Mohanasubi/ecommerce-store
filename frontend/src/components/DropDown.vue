<!-- src/components/FilterDropdown.vue -->
<template>
  <div class="filter-container" @click.stop>
    <button class="filter-button" @click="toggleDropdown">
      Filter ▼
    </button>

    <div v-if="dropdownOpen" class="dropdown">
        <div class="filter-header">
         <h2>Filters</h2>
         <button class="save-view">Save as View</button>
        </div>
      <!-- Categories Section -->
      <div class="dropdown-section">
        <div @click="toggleSection('categories')" class="dropdownsection-open">
         <h4 >Categories</h4>
         <span>{{ openSections.categories ? '▲' : '▼' }}</span>
         </div>
        <div v-if="openSections.categories" class="dropdown-options">
          <label v-for="cat in categories" :key="cat">
            <input type="checkbox" v-model="selectedCategories" :value="cat" />
            {{ cat }}
          </label>
        </div>
      </div>

      <!-- Price Section -->
      <div class="dropdown-section">
        <div @click="toggleSection('price')" class="dropdownsection-open">
        <h4 >Price</h4>
         <span>{{ openSections.price ? '▲' : '▼' }}</span>
        </div>
        <div v-if="openSections.price" class="dropdown-options">
          <label><input type="radio" name="price" value="low" v-model="selectedPrice" /> Low to High</label>
          <label><input type="radio" name="price" value="high" v-model="selectedPrice" /> High to Low</label>
        </div>
      </div>

      <div class="actions">
        <button @click="applyFilters">Apply</button>
        <button @click="resetFilters">Clear</button>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref, onMounted } from 'vue'
import axios from 'axios'
import { useProductStore } from '@/stores/ProductStore'


const dropdownOpen = ref(false)
const selectedCategories = ref([])
const selectedPrice = ref('')
const openSections = ref({
  categories: true,
  price: true,
})
const categories = ref([])
const productStore = useProductStore()


const toggleDropdown = () => {
  dropdownOpen.value = !dropdownOpen.value
}

const toggleSection = (section) => {
  openSections.value[section] = !openSections.value[section]
}

const applyFilters = async() => {
     try {

    const response = await axios.post('https://localhost:7043/api/Product/getAllProductsbyCategories' , 
         selectedCategories.value
    )
    console.log(response.data);
    productStore.setProducts(response.data)
    
    console.log('Filtered products:', response.value)
  } catch (error) {
    console.error('Error fetching filtered products:', error)
  }
}

const resetFilters = () => {
  selectedCategories.value = []
  selectedPrice.value = ''
  productStore.clearProducts() 
  productStore.fetchFeaturedProducts()
}

const fetchCategories = async () => {
  try {
    const response = await axios.get( 'https://localhost:7043/api/Product/getCategoryNames')
    categories.value = response.data
  } catch (error) {
    console.error('Error fetching categories:', error)
  }
}

onMounted(() => {
  fetchCategories()
})
</script>

<style scoped>
.filter-container {
  position: relative;
  display: inline-block;
}

.filter-button {
  background-color: #007bff;
  color: rgba(255, 255, 255, 0.897);
  padding: 6px 12px;
  border: none;
  border-radius: 4px;
  cursor: pointer;
}

.dropdown {
  position: absolute;
  top: 40px;
  right: 0;
  background: rgb(255, 255, 255);
  color:black;
  border: 1px solid #ccc;
  padding: 12px;
  width: 200px;
  box-shadow: 0 2px 8px rgba(0,0,0,0.1);
  z-index: 999;
}

.dropdown-section {
  margin-bottom: 12px;
}
.filter-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 14px;
}

.save-view {
  background: none;
  border: none;
  color: #007bff;
  font-size: 13px;
  cursor: pointer;
  text-decoration: underline;
}
.dropdownsection-open{
    display: flex;
    justify-content: space-between;
    cursor: pointer;
}
.dropdown-section h4 {
  font-size: 14px;
  margin: 0 0 6px;
  cursor: pointer;
}

.dropdown-options label {
  display: block;
  margin-bottom: 6px;
  font-size: 13px;
}

.actions {
  display: flex;
  justify-content: space-between;
}

.actions button {
  padding: 4px 8px;
  font-size: 13px;
  border: none;
  border-radius: 4px;
  cursor: pointer;
}

.actions button:first-child {
  background-color: #28a745;
  color: white;
}

.actions button:last-child {
  background-color: #dc3545;
  color: white;
}
</style>
