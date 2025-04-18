<template>
    <AuthLayout>
      <div class="login-box">
        <h2>Вход в личный кабинет</h2>
        <form @submit.prevent="handleLogin">
          <input type="text" placeholder="Email" class="input-field" v-model="email" required />
          <input type="password" placeholder="Пароль" class="input-field" v-model="password" required />
          <button type="submit" class="main-btn">Войти</button>
        </form>
        <p :style="{ color: messageColor }">{{ loginMsg }}</p>
        <div class="register-link">
          Нет аккаунта? <router-link to="/signup">Зарегистрироваться</router-link>
        </div>
      </div>
    </AuthLayout>
  </template>
  
  <script>
  import AuthLayout from '@/layouts/AuthLayout.vue'
  
  export default {
    name: 'Login',
    components: { AuthLayout },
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
            this.$router.push('/account')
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
  
  <style scoped src="@/assets/styles/sign-in.css"></style>
  