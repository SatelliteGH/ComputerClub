<template>
  <div class="dashboard">
    <h1>Личный кабинет {{ email }}</h1>

    <WalletSection v-if="email" :userEmail="email" ref="wallet" />
    <BookingSection v-if="email" :userEmail="email" @booking-complete="onBooking" />
    <SessionTable v-if="email" :user-email="email" @update-wallet="updateWallet" ref="sessionTable" />

    <div class="navigation">
      <RouterLink to="/" class="back-button">Вернуться на главную</RouterLink>
      <button class="back-button" @click="logout">Выйти</button>
    </div>

  </div>
</template>

<script setup>
import WalletSection from '@/components/WalletSection/WalletSection.vue';
import axios from 'axios'
import { ref, computed, onMounted } from 'vue'
import BookingSection from '@/components/BookingSection/BookingSection.vue'
import SessionTable from '@/components/SessionTable/SessionTable.vue';

const wallet = ref(null);

const sessionTable = ref(null)



const updateWallet = () => {
  wallet.value.updateBalance();
}

const onBooking = () => {
  sessionTable.value.loadSessions();
  wallet.value.updateBalance();
}

const currentPassword = ref('1234')
const oldPassword = ref('')
const newPassword = ref('')
const passwordMsg = ref('')
const passwordMsgColor = ref('')


const accessLevel = ref(0)
const email = ref('')



onMounted(async () => {
  email.value = localStorage.getItem('userEmail')

  try {
    const res = await axios.get(`http://localhost:5144/api/User/email/${email.value}`)
    accessLevel.value = res.data.permission
    console.log(accessLevel.value)
  }
  catch (error) {
    console.log(error)
  }
})

const bookingDate = ref('')
const bookingTime = ref('')
const bookingHours = ref(1)
const bookingMsg = ref('')
const bookingMsgColor = ref('')
const timeOptions = ref([])
const history = ref([
  { date: '15.04.2025', time: '14:00', hours: 3 },
  { date: '12.04.2025', time: '17:30', hours: 2 },
])

const minDate = computed(() => {
  const d = new Date()
  return d.toISOString().split('T')[0]
})
const maxDate = computed(() => {
  const d = new Date()
  d.setMonth(d.getMonth() + 1)
  return d.toISOString().split('T')[0]
})

const generateTimeOptions = () => {
  const now = new Date()
  const selected = new Date(bookingDate.value)
  timeOptions.value = []

  for (let h = 0; h < 24; h++) {
    for (let m = 0; m < 60; m += 15) {
      if (
        selected.toDateString() === now.toDateString() &&
        (h < now.getHours() || (h === now.getHours() && m <= now.getMinutes()))
      ) continue

      const hour = h.toString().padStart(2, '0')
      const minute = m.toString().padStart(2, '0')
      timeOptions.value.push(`${hour}:${minute}`)
    }
  }
}
</script>

<script>
export default
  {
    methods: {
      async logout() {
        try {
          await axios.post('http://localhost:5144/api/auth/logout', {}, { withCredentials: true })

          this.$router.push('/signin')
        } catch (error) {
          console.error('Ошибка при выходе:', error)
        }

        this.$router.push('/signin')
      }
    }

  }

</script>

<style src='@/assets/styles/account.css'></style>