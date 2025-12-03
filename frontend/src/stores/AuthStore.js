import { defineStore } from "pinia";
import { ref, computed } from "vue";

export const useAuthStore = defineStore("auth", () => {
  const username = ref(localStorage.getItem("username") || "");
  const userId = ref(localStorage.getItem("userId") || "");
  const token = ref(localStorage.getItem("token") || "");

  const isLoggedIn = computed(() => !!token.value);

   const login=({ token: newToken, username: newUsername, userId: newUserId }) =>{
     token.value = newToken;
    username.value = newUsername;
    userId.value = newUserId;

    localStorage.setItem("token", newToken);
    localStorage.setItem("username", newUsername);
    localStorage.setItem("userId", newUserId);
  }

  const logout=()=> {
     token.value = null;
    username.value = null;
    userId.value = null;

    localStorage.removeItem("token");
    localStorage.removeItem("username");
    localStorage.removeItem("userId");
  }

  return { username, userId, token, isLoggedIn, login, logout };
});
