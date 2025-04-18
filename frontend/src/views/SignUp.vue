<template>
      <AuthLayout>
    <div class="register-box">
      <h2>Регистрация</h2>
      <form @submit.prevent="handleRegister">
        <input type="email" placeholder="Email" class="input-field" v-model="email" required />
        <input type="password" placeholder="Пароль" class="input-field" v-model="password" required />
        <button type="submit" class="main-btn">Зарегистрироваться</button>
      </form>
      <p :style="{ color: messageColor }">{{ registerMsg }}</p>
      <div class="back-link">
        Уже есть аккаунт? <router-link to="/signin">Войти</router-link>
      </div>
    </div>
  </AuthLayout>
  </template>
  
  <script>
  import AuthLayout from '@/layouts/AuthLayout.vue'
  import axios from 'axios';

  export default {
  name: 'Register',
  components: {AuthLayout},
  data() {
    return {
      email: '',
      password: '',
      registerMsg: '',
      messageColor: '',
    }
  },
  methods: {
    async handleRegister() {
      try {
        const response = await axios.post('http://localhost:5144/api/auth/register', {
          email: this.email,
          passwordHash: this.password
        });
        
        this.registerMsg = response.data; // Сообщение от бэкенда
        this.messageColor = 'lightgreen';
        
        this.email = '';
        this.password = '';
      } catch (error) {
        this.registerMsg = error.response.data || 'Произошла ошибка';
        this.messageColor = 'red';
      }
    },
  },
}
  </script>
  
  <style scoped src="@/assets/styles/sign-up.css">  </style>
  