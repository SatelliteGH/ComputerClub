<template>
  <AuthLayout>
    <div class="login-box">
      <h2>Login to your account</h2>

      <form @submit.prevent="handleLogin">
        <input type="text" placeholder="Email" class="input-field" v-model="email" required />
        <input type="password" placeholder="Password" class="input-field" v-model="password" required />

        <div class="forgot-password" @click="handleForgotPassword">
          Forgot password?
        </div>

        <button type="submit" class="main-btn">Sign In</button>
      </form>

      <p v-if="forgotMsg" :style="{ color: forgotColor }">{{ forgotMsg }}</p>
      <p v-if="loginMsg" :style="{ color: messageColor }">{{ loginMsg }}</p>

      <div class="register-link">
        Don’t have an account? <router-link to="/signup">Sign Up</router-link>
      </div>
      <div class="back-link"><router-link to="/">Back to home page</router-link></div>
    </div>
  </AuthLayout>
</template>

<script>
import AuthLayout from '@/layouts/AuthLayout.vue'
import axios from 'axios'

export default {
  name: 'Login',
  components: { AuthLayout },
  data() {
    return {
      email: '',
      password: '',
      loginMsg: '',
      messageColor: '',
      forgotMsg: '',
      forgotColor: ''
    }
  },
  methods: {
   async handleLogin() { 
  try {
    const response = await axios.post('http://localhost:5144/api/auth/login', {
      email: this.email,
      password: this.password
    });
    localStorage.setItem('userEmail', this.email);

    this.loginMsg = response.data;
    this.messageColor = 'lightgreen';

    try {
      const permResponse = await axios.get(`http://localhost:5144/api/userpermission/get/${this.email}`);
      const role = permResponse.data;
      localStorage.setItem('accessLevel', role);

      setTimeout(() => {
        if (role === 'Admin') {
          this.$router.push('/account/admin');
        } else if (role === 'Manager') {
          this.$router.push('/account/manager');
        } else {
          this.$router.push('/account');
        }
      }, 1000);

    } catch (error) {
      this.loginMsg = error.response?.data || 'Ошибка получения прав доступа';
      this.messageColor = 'red';
    }

  } catch (error) {
    this.loginMsg = error.response?.data || 'Login failed';
    this.messageColor = 'red';
  }

  this.password = '';
},
    async handleForgotPassword() {
      if (!this.email) {
        this.forgotMsg = 'Please enter your email above';
        this.forgotColor = 'orange';
        return;
      }

      try {
        const response = await axios.post('http://localhost:5144/api/auth/forgot-password', {
          email: this.email
        });

        this.forgotMsg = response.data;
        this.forgotColor = 'lightgreen';
      } catch (error) {
        this.forgotMsg = error.response?.data || 'Failed to send reset email';
        this.forgotColor = 'red';
      }
    }
  }
}
</script>

<style scoped src="@/assets/styles/sign-in.css"></style>
