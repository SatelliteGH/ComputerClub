<template>
    <section class="equipment-section fade-in">
      <h2>ОБОРУДОВАНИЕ</h2>
      <div class="equipment-grid">
        <div v-for="(item, index) in hardware" :key="index" class="equipment-block">
          <h3>Зал {{ index + 1 }}</h3>
          <ul>
            <li><strong>CPU:</strong> {{ item.cpu.trim() }}</li>
            <li><strong>GPU:</strong> {{ item.gpu.trim() }}</li>
            <li><strong>RAM:</strong> {{ item.memory }} GB</li>
            <li><strong>Монитор:</strong> {{ item.resolution.trim() }}</li>
          </ul>
        </div>
      </div>
    </section>
  </template>
  
  <script setup>
  import { ref, onMounted } from 'vue'
  import axios from 'axios'
  
  const hardware = ref([])
  
  onMounted(async () => {
    try {
      const response = await axios.get('http://localhost:5144/api/computers')
      hardware.value = response.data
    } catch (error) {
      console.error('Ошибка загрузки оборудования:', error)
    }
  })
  </script>
  
  <style scoped>
  .equipment-section {
    padding: 40px;
    color: white;
  }
  
  .equipment-section h2 {
    font-size: 2rem;
    color: #00bfff;
    margin-bottom: 30px;
  }
  
  .equipment-grid {
    display: flex;
    flex-wrap: wrap;
    gap: 30px;
    justify-content: center;
  }
  
  .equipment-block {
    background-color: #1e1e1e;
    padding: 20px;
    border-radius: 15px;
    width: 300px;
    box-shadow: 0 0 15px rgba(0, 191, 255, 0.2);
    font-size: 0.95rem;
  }
  
  .equipment-block h3 {
    color: #00bfff;
    margin-bottom: 10px;
  }
  
  .equipment-block ul {
    list-style: none;
    padding: 0;
  }
  
  .equipment-block li {
    margin-bottom: 8px;
  }
  </style>
  