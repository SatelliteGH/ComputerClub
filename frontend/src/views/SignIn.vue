<template>
    <div class="login-box">
      <h2>Вход в личный кабинет</h2>
      <form @submit.prevent="handleLogin">
        <input type="text" placeholder="Email" class="input-field" v-model="email" required />
        <input type="password" placeholder="Пароль" class="input-field" v-model="password" required />
        <button type="submit" class="main-btn">Войти</button>
      </form>
      <p :style="{ color: messageColor }">{{ loginMsg }}</p>
      <div class="register-link">
        Нет аккаунта? <router-link to="/register">Зарегистрироваться</router-link>
      </div>
    </div>
  </template>
  
  <script>
  export default {
    name: 'Login',
    data() {
      return {
        email: '',
        password: '',
        loginMsg: '',
        messageColor: '',
      }
    },
    methods: {
      handleLogin() {
        if (this.email === 'admin' && this.password === '1234') {
          this.loginMsg = 'Успешный вход!'
          this.messageColor = 'lightgreen'
          setTimeout(() => {
            this.$router.push('/dashboard') // обязательно должен быть настроен маршрут
          }, 1000)
        } else {
          this.loginMsg = 'Неверные данные'
          this.messageColor = 'red'
        }
  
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
  
  .login-box {
    background-color: rgba(0, 0, 0, 0.8);
    padding: 30px;
    border-radius: 15px;
    box-shadow: 0 0 30px rgba(0, 255, 255, 0.3);
    max-width: 400px;
    width: 100%;
    text-align: center;
  }
  
  .login-box h2 {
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
  
  .register-link {
    margin-top: 20px;
    font-size: 14px;
  }
  
  .register-link a {
    color: cyan;
    text-decoration: none;
  }
  
  .register-link a:hover {
    text-decoration: underline;
  }
  </style>
  