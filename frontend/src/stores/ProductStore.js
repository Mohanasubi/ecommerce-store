import { defineStore } from 'pinia'
import { ref} from 'vue'
import axios from 'axios';

export const useProductStore = defineStore('productStore',()=>{
    const products = ref([]);
    const selectedProduct=ref(null);

    const fetchFeaturedProducts = async()=>{
        try{
            const {data} = await axios.get("https://localhost:7043/api/Product/getFeaturedProducts")
            products.value=data
        } catch (err) {
          console.error("Error fetching featured products:", err)
        }
    }

    const setProducts=(items)=>{
        products.value=items
    }

    const clearProducts=()=>{
        products.value=[]
    }

 const getProductById = async (id) => {
        try {
            const { data } = await axios.get(`https://localhost:7043/api/Product/getProductById/${id}`);
            selectedProduct.value = data;
        } catch (err) {
            console.error(`Error fetching product with ID ${id}:`, err);
            selectedProduct.value = null;
        }
    };

    return { products,selectedProduct,fetchFeaturedProducts, setProducts, clearProducts ,getProductById}
})

