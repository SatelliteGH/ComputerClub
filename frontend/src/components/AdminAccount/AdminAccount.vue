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

    <h2 class="panel-title" style="margin-top: 40px;">Редактирование стоимости</h2>
    <PricingTable :clubId="selectedClubId" :isAdmin="true" />
  </div>
</template>

<script setup>
import { ref, onMounted } from 'vue'
import axios from 'axios'
import PricingTable from '@/components/PricingTable.vue'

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

const promoteToManager = async (userId) => {
  try {
    await axios.put(`http://localhost:5144/api/users/${userId}/promote`)
    await loadUsers()
  } catch (err) {
    console.error('Ошибка при назначении:', err)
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

<style src="./AdminAccountStyle.css" scoped></style>