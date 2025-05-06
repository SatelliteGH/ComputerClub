import { createApp } from 'vue'
import App from './App.vue'
import router from './router/index.js'
import axios from 'axios'

axios.defaults.withCredentials = true


createApp(App)
  .use(router)
  .mount('#app')
