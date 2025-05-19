<template>
  <AuthLayout>
    <div class="register-box">
      <h2>Регистрация</h2>

      <form v-if="step === 1" @submit.prevent="handleRegister">
        <input type="email" placeholder="Email" class="input-field" v-model="email" required />
        <input type="password" placeholder="Password" class="input-field" v-model="password" required />
        <button type="submit" class="main-btn">Зарегистрироваться</button>
      </form>

      <form v-if="step === 2" @submit.prevent="handleVerifyCode">
  <VerificationCodeInput v-model="verificationCode" />
  <button type="submit" class="main-btn">Подтвердить код</button>
</form>
      <p :style="{ color: messageColor }">{{ registerMsg }}</p>
      <div class="back-link" v-if="step === 1">
        Уже есть аккаунт? <router-link to="/signin">Войти</router-link>
      </div>
      <div class="back-link"><router-link to="/">На главную</router-link></div>
    </div>
  </AuthLayout>
</template>

<script>
import AuthLayout from '@/layouts/AuthLayout.vue'
import VerificationCodeInput from '@/components/VerificationCodeInput/VerificationCodeInput.vue';
import axios from 'axios';

export default {
  name: 'Register',
  components: {
    AuthLayout, 
    VerificationCodeInput
  },
  data() {
    return {
      email: '',
      password: '',
      verificationCode: '',
      step: 1,
      registerMsg: '',
      messageColor: '',
    }
  },
  methods: {
    async handleRegister() {
      try {
        const response = await axios.post('http://localhost:5144/api/auth/register', {
          email: this.email,
          passwordHash: this.password,

        });

        this.registerMsg = response?.data;
        this.messageColor = 'lightgreen';
        this.step = 2;
      } catch (error) {
        this.registerMsg = error.response?.data || 'Error occured';
        this.messageColor = 'red';
      }
    },
    async handleVerifyCode() {
      try {
        const response = await axios.post('http://localhost:5144/api/auth/verify', {
          email: this.email,
          verificationCode: this.verificationCode
        });
        this.registerMsg = response.data;
        this.messageColor = 'lightgreen';
        this.step = 1;
        this.email = '';
        this.password = '';
        this.verificationCode = '';

        this.$router.push('/signin');
      } catch (error) {
        this.registerMsg = error.response?.data || 'Invalid code';
        this.messageColor = 'red';
      }
    }
  }
}
</script>

<style scoped src="@/assets/styles/sign-up.css"></style>
