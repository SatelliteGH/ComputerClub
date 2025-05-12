<template>
  <section class="equipment-section">
    <h2 class="title">ОБОРУДОВАНИЕ</h2>
    <div class="equipment-grid">
      <div
        class="equipment-card"
        v-for="computer in computers"
        :key="computer.id"
      >
        <img
          :src="imageMap[computer.id]"
          alt="Компьютер"
          class="card-image"
        />
        <h3 class="card-title">{{ getZoneName(computer.id) }}</h3>
        <ul class="card-info">
          <li><strong>CPU:</strong> {{ computer.cpu.trim() }}</li>
          <li><strong>GPU:</strong> {{ computer.gpu.trim() }}</li>
          <li><strong>RAM:</strong> {{ computer.memory }} GB</li>
          <li><strong>Монитор:</strong> {{ computer.resolution.trim() }}</li>
          <li><strong>Кресло:</strong> {{ computer.chair }}</li>
          <li><strong>Гарнитура:</strong> {{ computer.headset }}</li>
          <li><strong>Мышь:</strong> {{ computer.computer_mouse }}</li>
          <li><strong>Клавиатура:</strong> {{ computer.keyboard }}</li>
        </ul>
      </div>
    </div>
  </section>
</template>

<script setup>
import { ref, onMounted } from 'vue'
import axios from 'axios'

import setup1 from '@/assets/img/setup1.png'
import setup2 from '@/assets/img/setup2.png'
import setup3 from '@/assets/img/setup3.png'

const computers = ref([])

const imageMap = {
  1: setup1,
  2: setup2,
  3: setup3
}

function getZoneName(id) {
  switch (id) {
    case 1:
      return 'Общий зал'
    case 2:
      return 'VIP зал'
    case 3:
      return 'Super VIP зал'
    default:
      return `Зал №${id}`
  }
}

onMounted(async () => {
  try {
    const res = await axios.get('http://localhost:5144/api/computers') // замени порт, если другой
    computers.value = res.data
  } catch (err) {
    console.error('Ошибка при загрузке оборудования:', err)
  }
})
</script>

<style scoped>
.equipment-section {
  padding: 2rem;
  color: white;
  text-align: center;
  background: #111;
}

.title {
  font-size: 2.5rem;
  color: #00bfff;
  margin-bottom: 2rem;
  margin-top: 0;
}

.equipment-grid {
  display: flex;
  flex-wrap: wrap;
  justify-content: center;
  gap: 2rem;
}

.equipment-card {
  background: #1e1e1e;
  border-radius: 1rem;
  padding: 1.2rem;
  width: 320px;
  text-align: left;
  box-shadow: 0 0 12px rgba(0, 191, 255, 0.15);
  transition: transform 0.2s;
}
.equipment-card:hover {
  transform: scale(1.02);
}

.card-image {
  width: 100%;
  border-radius: 12px;
  margin-bottom: 1rem;
}

.card-title {
  color: #00bfff;
  font-size: 1.3rem;
  margin-bottom: 0.6rem;
  font-weight: bold;
}

.card-info {
  list-style: none;
  padding: 0;
  font-size: 0.9rem;
}

.card-info li {
  margin: 0.4rem 0;
}
</style>
