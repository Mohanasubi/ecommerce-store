<script setup>
import { ref,onMounted, onBeforeUnmount } from 'vue'
import { useRouter } from 'vue-router'
import { useAuthStore } from '@/stores/AuthStore'

const router = useRouter()
const authStore = useAuthStore()

const isOpen = ref(false)

const toggleDropdown = () => {
  isOpen.value = !isOpen.value
}

const closeDropdown = (e) => {
  // close only if clicked outside
  if (!e.target.closest('.dropdown')) {
    isOpen.value = false
  }
}

// attach/remove event listener
onMounted(() => {
  document.addEventListener('click', closeDropdown)
})
onBeforeUnmount(() => {
  document.removeEventListener('click', closeDropdown)
})

// Logout function
const logout = () => {
   authStore.logout()
  isOpen.value = false
  router.push('/')
}
</script>

<template>
  <!-- Logged-in dropdown -->
  <div v-if="authStore.isLoggedIn" class="nav-item dropdown ms-3">
    <a
      href="#"
      class="nav-link dropdown-toggle text-light"
      role="button"
      @click.prevent="toggleDropdown"
    >
      {{ authStore.username }}
    </a>

    <!-- 👇 Vue controls the open state -->
    <ul class="dropdown-menu dropdown-menu-end dropdown-menu-dark" :class="{ show: isOpen }">
      <li><router-link to="/profile" class="dropdown-item">Profile</router-link></li>
      <li><hr class="dropdown-divider" /></li>
      <li><a href="#" class="dropdown-item" @click.prevent="logout">Logout</a></li>
    </ul>
  </div>


  <ul v-else class="navbar-nav ms-3">
    <li class="nav-item">
      <router-link to="/signup" class="nav-link me-2">Register</router-link>
    </li>
    <li class="nav-item">
      <router-link to="/login" class="nav-link ">Login</router-link>
    </li>
  </ul>
</template>

<style scoped>
  .dropdown-menu-end {
  right: 0 !important;
  left: auto !important;
}

</style>
