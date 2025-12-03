<template>
    <form @submit.prevent = "submitForm">
        <div>
            <label for="firstName">FirstName</label>
            <input type="text" v-model="form.firstName"></input>
            <span v-if="errors.firstName">{{ errors.firstName }}</span>
        </div>
        <div>
            <label for="lastName">lastName</label>
            <input type="text" v-model="form.lastName"></input>
            <span v-if="errors.lastName">{{ errors.lastName }}</span>
        </div>
        <div>
            <label for="email">Email</label>
            <input type="email" v-model="form.email"></input>
            <span v-if="errors.email">{{ errors.email }}</span>
        </div>
        <div>
            <label for="password">Password</label>
            <input type="password" v-model="form.password"></input>
            <span v-if="errors.password">{{ errors.password }}</span>
        </div>
         <button type="submit">Submit</button>
          <p>
        Already have an account?
        <router-link to="/login" class="login-link">Login</router-link>
      </p>
          <p v-if="responseMessage" :style="{ color: responseColor }">{{ responseMessage }}</p>
    </form>
</template>

<script setup>
 import {ref} from 'vue'
 import axios from 'axios'

import { useRouter } from 'vue-router'

const router = useRouter()

 const form=ref({
    firstName:'',
    lastName:'',
    email:'',
    password:''
 })

 const errors=ref({
    firstName:'',
    lastName:'',
    email:'',
    password:''
 })

  const responseMessage = ref('');
  const responseColor = ref('');

  function validateFirstName(){
    const pattern=/^[A-Za-z]{2,}$/
    if(form.value.firstName.trim()==='')
    {
        errors.value.firstName="FirstName is required"
        return false
    }else if(!pattern.test(form.value.firstName)){
        errors.value.firstName="First name must be at least 2 letters with no numbers/symbols"
        return false
    }
    else{
        errors.value.firstName=''
        return true
    }
  }

  function validateLastName(){
    const pattern=/^[A-Z a-z]*$/
    if(!pattern.test(form.value.lastName.trim()))
    {
     errors.value.lastName="last name should not contain numbers or symbols"
     return false
    }
    else {
    errors.value.lastName = '';
    return true;
  }
  }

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
    const passwordRegex = /^(?=.*[A-Z])(?=.*\d)(?=.*[!@#$%^&*])[A-Za-z\d!@#$%^&*]{6,}$/
    if(form.value.password.trim()=='')
     {
        errors.value.password='password should not be empty'
        return false
     }
     else if(!passwordRegex.test(form.value.password.trim())){
        errors.value.password='Password must be at least 6 characters, contain 1 uppercase, 1 symbol, and 1 number'
        return false
     }
    else {
      errors.value.password = ''
      return true
       }
     
  }
 async function submitForm() {
    const isFirstNameValid = validateFirstName();
    const isLastNameValid = validateLastName();
    const isEmailValid = validateEmail();
    const isPasswordValid = validatePassword();

    // Only proceed to submit the form if ALL validations pass
    if (isFirstNameValid && isLastNameValid && isEmailValid && isPasswordValid) {
        try {
            const response = await axios.post('https://localhost:7043/api/Auth/signup', {
                firstName: form.value.firstName,
                lastName: form.value.lastName,
                email: form.value.email,
                password: form.value.password
            });

            responseColor.value = 'green';
            alert("Signup successful! Please login using the registered email and password.");
            router.push('/login');
        } catch (error) {
            responseColor.value = 'red';
            if (error.response?.data?.message) {
                responseMessage.value = error.response.data.message;
            } else {
                responseMessage.value = 'Server error. Please try again.';
            }
        }
    } else {
        // This alert is now only triggered if validation fails
        alert("Please enter valid credentials");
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

.login-link {
  color: blue;
  cursor: pointer;
  text-decoration: underline;
}

</style>