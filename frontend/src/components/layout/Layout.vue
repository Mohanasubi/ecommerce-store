<script setup>
import DropDown from '../DropDown.vue';
import { ref } from 'vue'
import UserProfile from '../UserProfile.vue'

const filteredProducts = ref([])

const updateProducts = (products) => {
  filteredProducts.value = products
}
</script>

<template>
  <header>
    <nav class="navbar navbar-expand-lg navbar-dark bg-dark">
      <div class="container-fluid">
        <a class="navbar-brand" href="#">ShopEase</a>
        
        <button class="navbar-toggler" type="button" data-bs-toggle="collapse" data-bs-target="#navbarNav" aria-controls="navbarNav" aria-expanded="false" aria-label="Toggle navigation">
          <span class="navbar-toggler-icon"></span>
        </button>

        <div class="collapse navbar-collapse" id="navbarNav">
          <ul class="navbar-nav me-auto mb-2 mb-lg-0">
            <li class="nav-item">
              <a class="nav-link" href="/">Home</a>
            </li>
            <li class="nav-item">
              <a class="nav-link" href="#">Orders</a>
            </li>
          </ul>

          <ul class="navbar-nav me-3">
            <li class="nav-item">
            <RouterLink to="/cart" class="nav-link">Cart 🛒</RouterLink> 
            </li>
          </ul>
          
          <DropDown @productsFiltered="updateProducts" />

          <UserProfile/>
        </div>
      </div>
    </nav>
  </header>

  <main class="container my-3">
    <router-view />
    <slot :products="filteredProducts" />
  </main>

  <footer class="text-center py-4 bg-light">
    <div class="container">
      <small class="text-muted">Created by</small>
      <a href="https://github.com/Mohanasubi" target="_blank" class="d-flex align-items-center justify-content-center text-decoration-none text-dark mt-2">
        <img alt="pfp" src="https://avatars.githubusercontent.com/u/133529708?v=4" class="rounded-circle me-2" style="width: 30px; height: 30px;" />
        <p class="mb-0 me-2">Subi</p>
        <i class="fa-brands fa-github"></i>
      </a>
    </div>
  </footer>
</template>

