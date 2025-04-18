<template>
      <AuthLayout>
    <div class="register-box">
      <h2>Регистрация</h2>
      <form @submit.prevent="handleRegister">
        <input type="text" placeholder="Имя пользователя" class="input-field" v-model="username" required />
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
  export default {
    name: 'Register',
    components: {AuthLayout},
    data() {
      return {
        username: '',
        email: '',
        password: '',
        registerMsg: '',
        messageColor: '',
      }
    },
    methods: {
      handleRegister() {
        this.registerMsg = `Пользователь ${this.username} успешно зарегистрирован!`
        this.messageColor = 'lightgreen'
  
        this.username = ''
        this.email = ''
        this.password = ''
      },
    },
  }
  </script>
  
  <style scoped src="@/assets/styles/sign-up.css">  </style>
  