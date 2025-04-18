<template>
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
  </template>
  
  <script>
  export default {
    name: 'Register',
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
  
  <style scoped>
  body {
    background-color: black;
    color: white;
    font-family: 'Arial', sans-serif;
    margin: 0;
    padding: 0;
    display: flex;
    justify-content: center;
    align-items: center;
    height: 100vh;
    background-image: url('@/assets/img/banner-mikugame.jpg');
    background-size: cover;
    background-position: center;
    backdrop-filter: blur(4px);
  }
  
  .register-box {
    background-color: rgba(0, 0, 0, 0.8);
    padding: 30px;
    border-radius: 15px;
    box-shadow: 0 0 30px rgba(0, 255, 255, 0.3);
    max-width: 400px;
    width: 100%;
    text-align: center;
  }
  
  .register-box h2 {
    margin-bottom: 20px;
    color: cyan;
  }
  
  .input-field {
    width: 100%;
    padding: 12px;
    margin: 10px 0;
    border: none;
    border-radius: 8px;
    background-color: #222;
    color: white;
    font-size: 16px;
  }
  
  .main-btn {
    background-color: cyan;
    color: black;
    border: none;
    padding: 12px 24px;
    font-size: 16px;
    border-radius: 8px;
    cursor: pointer;
    margin-top: 10px;
  }
  
  .main-btn:hover {
    background-color: #00bcd4;
  }
  
  .back-link {
    margin-top: 20px;
    font-size: 14px;
  }
  
  .back-link a {
    color: cyan;
    text-decoration: none;
  }
  
  .back-link a:hover {
    text-decoration: underline;
  }
  </style>
  