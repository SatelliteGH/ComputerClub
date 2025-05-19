<template>
  <div class="admin-panel">
    <h2 class="panel-title">Панель администратора</h2>

    <div v-if="users.length">
      <table class="user-table">
        <thead>
          <tr>
            <th>Email</th>
            <th>Роль</th>
            <th>Действие</th>
          </tr>
        </thead>
        <tbody>
          <tr v-for="user in users" :key="user.id">
            <td>{{ user.email }}</td>
            <td>{{ translateRole(user.permission) }}</td>
            <td>
              <button
                v-if="user.permission === 'User'"
                class="promote-btn"
                @click="setPermission(user.id, 'Manager')"
              >
                Назначить менеджером
              </button>
              <button
                v-else-if="user.permission === 'Manager'"
                class="demote-btn"
                @click="setPermission(user.id, 'User')"
              >
                Снять права
              </button>
              <span v-else class="promote-label">—</span>
            </td>
          </tr>
        </tbody>
      </table>
    </div>
    <div v-else>
      <p class="loading-text">Загрузка пользователей...</p>
    </div>
    <div class="navigation">
      <RouterLink to="/" class="back-button">Вернуться на главную</RouterLink>
      <button class="back-button" @click="logout">Выйти</button>
    </div>
  </div>
</template>

<script setup>
import { ref, onMounted } from 'vue'
import axios from 'axios'

const users = ref([])
const selectedClubId = 1

const loadUsers = async () => {
  try {
    const res = await axios.get('http://localhost:5144/api/userpermission/all', {
      withCredentials: true
    })
    users.value = res.data
  } catch (err) {
    console.error('Ошибка загрузки пользователей:', err)
  }
}

const setPermission = async (userId, newPermission) => {
  try {
    await axios.put(
      `http://localhost:5144/api/userpermission/set/${userId}?permission=${newPermission}`,
      {},
      { withCredentials: true }
    )
    await loadUsers()
  } catch (err) {
    console.error('Ошибка изменения прав:', err)
  }
}

const translateRole = (role) => {
  switch (role) {
    case 'Admin': return 'Админ'
    case 'Manager': return 'Менеджер'
    case 'User': return 'Пользователь'
    default: return role
  }
}

onMounted(loadUsers)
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

<style src="./AdminAccountStyle.css" scoped></style>