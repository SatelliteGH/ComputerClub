<template>
  <section class="manager-panel">
    <h2 class="panel-title">Панель менеджера</h2>

    <div class="section">
      <p>Добро пожаловать, менеджер!</p>
    </div>
    <h2 class="panel-title" style="margin-top: 40px;">Редактирование стоимости</h2>
    <PricingTable :clubId="selectedClubId" :isAdmin="true" />
    <div class="navigation">
      <RouterLink to="/" class="back-button">Вернуться на главную</RouterLink>
      <button class="back-button" @click="logout">Выйти</button>
    </div>
  </section>
</template>

<script setup>
import PricingTable from '@/components/PricingTable/PricingTable.vue'
</script>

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