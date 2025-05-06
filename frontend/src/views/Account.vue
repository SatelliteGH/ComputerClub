<template>
  <div class="dashboard">
    <h1>Личный кабинет {{ email }}</h1>

    <div class="section wallet">
      <h2>💰 Баланс кошелька</h2>
      <p>Текущий баланс: <strong>120.00 руб.</strong></p>
      <button class="main-btn">Пополнить</button>
    </div>

    <div class="section actions">
      <h2>🔒 Управление аккаунтом</h2>
      <input type="password" class="input-field" placeholder="Старый пароль" v-model="oldPassword">
      <input type="password" class="input-field" placeholder="Новый пароль" v-model="newPassword">
      <button class="main-btn" @click="changePassword">Сменить пароль</button>
      <p class="status-msg" :style="{ color: passwordMsgColor }">{{ passwordMsg }}</p>
      <br>
      <button class="main-btn danger">Удалить аккаунт</button>
    </div>

    <div class="section booking">
      <h2>📅 Забронировать время</h2>
      <form @submit.prevent="submitBooking">
        <input type="date" class="input-field" v-model="bookingDate" :min="minDate" :max="maxDate" required>
        <select class="input-field" v-model="bookingTime" required @focus="generateTimeOptions">
          <option v-for="option in timeOptions" :key="option" :value="option">{{ option }}</option>
        </select>
          <input type="number" class="input-field" v-model.number="bookingHours" placeholder="Количество часов" min="1" max="12" required>
        <button type="submit" class="main-btn">Забронировать</button>
      </form>
      <p class="status-msg" :style="{ color: bookingMsgColor }">{{ bookingMsg }}</p>
    </div>

    <div class="section history">
      <h2>📜 История сессий</h2>
      <table>
        <tr>
          <th>Дата</th>
          <th>Время начала</th>
          <th>Длительность</th>
        </tr>
        <tr v-for="(session, index) in history" :key="index">
          <td>{{ session.date }}</td>
          <td>{{ session.time }}</td>
          <td>{{ session.hours }} ч.</td>
        </tr>
      </table>
    </div>

    <div >
      <RouterLink to="/" class="back-button">Вернуться на главную</RouterLink>
      <button class="back-button" @click="logout">Выйти</button>
    </div>

  </div>
</template>

<script setup>
import axios from 'axios'
import { ref, computed, onMounted } from 'vue'

const currentPassword = ref('1234')
const oldPassword = ref('')
const newPassword = ref('')
const passwordMsg = ref('')
const passwordMsgColor = ref('')


const accessLevel = ref(0)
const email = ref('')

onMounted(() => {
  const level = localStorage.getItem('accessLevel')
  email.value = localStorage.getItem('userEmail')
  if (level !== null) {
    accessLevel.value = parseInt(level)
    console.log(accessLevel.value)
  }
})

const changePassword = () => {
  if (oldPassword.value === currentPassword.value) {
    currentPassword.value = newPassword.value
    passwordMsg.value = 'Пароль успешно изменён!'
    passwordMsgColor.value = 'lightgreen'
  } else {
    passwordMsg.value = 'Старый пароль введён неверно.'
    passwordMsgColor.value = 'red'
  }
}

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

const submitBooking = () => {
  const now = new Date()
  const selected = new Date(`${bookingDate.value}T${bookingTime.value}`)
  if (selected < now) {
    bookingMsg.value = 'Нельзя бронировать время в прошлом.'
    bookingMsgColor.value = 'red'
    return
  }

  history.value.unshift({
    date: bookingDate.value,
    time: bookingTime.value,
    hours: bookingHours.value
  })

  bookingMsg.value = `Бронь на ${bookingHours.value} ч. оформлена на ${bookingDate.value} в ${bookingTime.value}`
  bookingMsgColor.value = 'lightgreen'

  bookingDate.value = ''
  bookingTime.value = ''
  bookingHours.value = 1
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
  