<template>
  <section class="manager-panel">
    <h2 class="panel-title">Панель менеджера</h2>

    <div class="section">
      <p>Добро пожаловать, менеджер!</p>
      <div class="session-list">
    <h2>Список сессий</h2>

    <div class="filters">
      <label>
        Клуб:
        <select v-model="selectedClubId">
          <option value="">Все</option>
          <option v-for="club in clubs" :key="club.id" :value="club.id">{{ club.name }}</option>
        </select>
      </label>

      <label>
        С:
        <input type="date" v-model="startDate" />
      </label>

      <label>
        По:
        <input type="date" v-model="endDate" />
      </label>

      <button @click="fetchSessions">Применить</button>
    </div>

    <table v-if="filteredSessions.length">
      <thead>
        <tr>
          <th>ID</th>
          <th>Пользователь</th>
          <th>Клуб</th>
          <th>Услуга</th>
          <th>Начало</th>
          <th>Конец</th>
        </tr>
      </thead>
      <tbody>
        <tr v-for="session in filteredSessions" :key="session.id">
          <td>{{ session.id }}</td>
          <td>{{ session.user?.email }}</td>
          <td>{{ session.club?.name }}</td>
          <td>{{ session.service?.name }}</td>
          <td>{{ formatDate(session.startTime) }}</td>
          <td>{{ formatDate(session.endTime) }}</td>
        </tr>
      </tbody>
    </table>
    <p v-else>Нет сессий по заданным параметрам.</p>
  </div>
    </div>

    <div class="button-group">
      <button class="main-btn" @click="goHome"> На главную</button>
      <button class="logout-btn" @click="logout"> Выйти</button>
    </div>
  </section>
</template>

<script>
import axios from 'axios'

export default {
  name: 'ManagerAccount',
  data() {
    return {
      sessions: [],
      clubs: [],
      selectedClubId: '',
      startDate: '',
      endDate: ''
    }
  },
  computed: {
    filteredSessions() {
      return this.sessions.filter(session => {
        const sessionDate = new Date(session.startTime)
        const afterStart = this.startDate ? sessionDate >= new Date(this.startDate) : true
        const beforeEnd = this.endDate ? sessionDate <= new Date(this.endDate + 'T23:59:59') : true
        const matchClub = this.selectedClubId ? session.club?.id == this.selectedClubId : true
        return afterStart && beforeEnd && matchClub
      })
    }
  },
  methods: {
    goHome() {
      this.$router.push('/')
    },
    async logout() {
      try {
        await axios.post('http://localhost:5144/api/auth/logout', {}, { withCredentials: true })
        localStorage.removeItem('userEmail')
        localStorage.removeItem('accessLevel')
        this.$router.push('/signin')
      } catch (err) {
        console.error('Ошибка выхода:', err)
      }
    },
    async fetchSessions() {
      try {
        const response = await axios.get('http://localhost:5144/api/session', {
          withCredentials: true
        })
        this.sessions = response.data
      } catch (error) {
        console.error('Ошибка загрузки сессий:', error)
      }
    },
    async fetchClubs() {
      try {
        const res = await axios.get('http://localhost:5144/api/clubs')
        this.clubs = res.data
      } catch (error) {
        console.error('Ошибка загрузки клубов:', error)
      }
    },
    formatDate(dateStr) {
      return new Date(dateStr).toLocaleString('ru-RU')
    }
  },
  mounted() {
    this.fetchSessions()
    this.fetchClubs()
  }
}
</script>

<style src="./ManagerAccountStyle.css" scoped></style>