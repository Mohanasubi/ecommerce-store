<template>
    <form @submit.prevent = "submitForm">
        
       <div>
         <label for="email">Email:</label>
         <input type="email" id="email" v-model="form.email" autocomplete="email"/>
          <span v-if="errors.email">{{ errors.email }}</span>
       </div>
       <div>
         <label for="password">Password:</label>
         <input v-model="form.password" type="password" id="password"/>
          <span v-if="errors.password">{{ errors.password }}</span>
       </div>
       <button type="submit">Submit</button>

       <p>
        Don't have an account?
        <router-link to="/signup" class="signup-link">Signup</router-link>
      </p>
       <p v-if="responseMessage" :style="{ color: responseColor }">{{ responseMessage }}</p>

    </form>

</template>

<script setup>

import {ref} from 'vue'
import { loginUser } from "../../api/auth";
import { useRouter } from 'vue-router'
import { jwtDecode } from 'jwt-decode';
import { useAuthStore } from '@/stores/AuthStore';


const router = useRouter()
const authStore = useAuthStore();

  const form=ref({
     email:'',
    password:''
  })

  const errors=ref({
     email:'',
    password:''
  })

  const responseMessage = ref('');
  const responseColor = ref('');
  
 

  function validateEmail(){
   const pattern = /\S+@\S+\.\S+/
  if (form.value.email.trim() === '') {
    errors.value.email = 'Email is required'
    return false
  } else if (!pattern.test(form.value.email)) {
    errors.value.email = 'Email is invalid'
    return false
  } else {
    errors.value.email = ''
    return true
  }
  }

  function validatePassword(){
    if (form.value.password.length < 6) {
    errors.value.password = 'Password must be at least 6 characters'
    return false
  } else {
    errors.value.password = ''
    return true
  }
  }

 
 async function submitForm() {
  const isEmailValid = validateEmail()
  const isPasswordValid = validatePassword()

   if (!isEmailValid || !isPasswordValid) {
     responseColor.value = 'red';
        responseMessage.value = 'Please enter valid credentials.';
        return;
    
   }
  try{
    const response= await loginUser({
      email:form.value.email,
      password:form.value.password
    })
    const token = response.data.token; 
    const userName=response.data.name;
     
    // Decode JWT to get userId
    const decodedPayload = jwtDecode(token);
    const userId=decodedPayload['http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier'];

    if (userId) {
           const authStore = useAuthStore();
           authStore.login({
                        token,
                        username: userName,
                         userId
                 });
            responseColor.value = 'green';
            responseMessage.value = 'Login successful!';
           router.push({ name: 'HomePage' });
        } else {
            throw new Error('Failed to retrieve user ID from token.');
        }
  }
   catch (error) {
      responseColor.value = 'red';
      if (error.response?.data?.message) {
        responseMessage.value = error.response.data.message;
      } else {
        responseMessage.value = 'Server error. Please try again.';
      }
   }
   
   }
</script>

<style scoped>
form {
  max-width: 400px;
  margin: 40px auto;
  padding: 20px;
  border: 1px solid #ccc;
  border-radius: 10px;
  box-shadow: 0 2px 8px rgba(0, 0, 0, 0.1);
  background-color: #fff;
}

form div {
  margin-bottom: 15px;
}

label {
  display: block;
  font-weight: bold;
  margin-bottom: 5px;
}

input[type="text"],
input[type="email"],
input[type="password"] {
  width: 100%;
  padding: 8px 10px;
  border: 1px solid #ccc;
  border-radius: 5px;
  margin-bottom: 5px;
  font-size: 1rem;
  box-sizing: border-box;
}

button {
  width: 100%;
  padding: 10px;
  font-size: 1rem;
  color: #fff;
  background-color: #510fcc;
  border: none;
  border-radius: 5px;
  cursor: pointer;
}

button:hover {
  background-color: #36966e;
}

span {
  color: red;
  font-size: 0.9rem;
}

.signup-link {
  color: blue;
  cursor: pointer;
  text-decoration: underline;
}
</style>