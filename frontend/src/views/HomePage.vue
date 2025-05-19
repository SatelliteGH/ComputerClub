<template>
  <header class="header-navigation">
    <img src="@/assets/img/main-logo.png" alt="MikuGame Logo" class="logo" />
    <nav class="navigation">
      <ul class="navigation-list">
        <li><a href="#about">О клубе</a></li>
        <li><a href="#pricing">Стоимость</a></li>
        <li><a href="#equipment">Оборудование</a></li>
        <li><a href="#contacts">Контакты</a></li>
        <li @click="goToAccountOrSignin">Личный кабинет</li>
      </ul>
    </nav>
  </header>

  <div class="page-info">
    <section class="banner-section">
      <h1>Добро пожаловать в MikuGame</h1>
      <img src="@/assets/img/home-banner.png" alt="Gaming banner" class="banner-image" />
    </section>

    <section class="club-selection" id="about">
      <h2>Выберите клуб:</h2>
      <div class="club-buttons-container">
        <button v-for="club in clubs" :key="club.id"
          :class="['club-button', { 'selected-club': selectedClub && selectedClub.id === club.id }]"
          @click="selectClub(club)">
          {{ club.address }}
        </button>
      </div>
    </section>

    <section v-if="selectedClub === null" class="content-section-about fade-in">
      <h1>О клубе</h1>
      <p>Информация о клубе будет меняться в зависимости от выбранного адреса.</p>
    </section>

    <section id="pricing" class="pricing-section">
      <PricingTable v-if="selectedClub" :clubId="selectedClub.id" />
    </section>

    <EquipmentSection id="equipment"/>

    <section id="contacts" class="content-section-contacts fade-in">
      <h1>Контакты клуба</h1>
      <div v-if="selectedClub && selectedClub.contact">
        <p>
          <strong>Телефон:</strong> {{ selectedClub.contact.phoneNumber }}<br />
          <strong>Email:</strong> {{ selectedClub.contact.email }}<br />
        </p>
      </div>
      <p v-else>Контакты не найдены.</p>
    </section>

  </div>
</template>

<script>
import axios from 'axios'

export default {
  name: "HomePage",
  data() {
    return {
      clubs: [],
      selectedClub: null // Сохраняем выбранный клуб
    }
  },
  mounted() {
    this.loadClubs()

    const animElements = document.querySelectorAll('.fade-in')
    const observer = new IntersectionObserver(entries => {
      entries.forEach(entry => {
        if (entry.isIntersecting) {
          entry.target.classList.add('visible')
        }
      })
    }, { threshold: 0.3 })

    animElements.forEach(el => observer.observe(el));
  },
  methods: {
    async loadClubs() {
      try {
        const response = await axios.get('http://localhost:5144/api/clubs');
        this.clubs = response.data;
      } catch (error) {
        console.error('Ошибка загрузки клубов:', error);
      }
    },
    selectClub(club) {
      this.selectedClub = club;
    },

 async goToAccountOrSignin() {
  try {
    const res = await axios.get('http://localhost:5144/api/auth/check-session', { withCredentials: true })

    if (res.status === 200) {
      const role = localStorage.getItem('accessLevel')

      if (role === 'Admin') {
        this.$router.push('/account/admin')
      } else if (role === 'Manager') {
        this.$router.push('/account/manager')
      } else {
        this.$router.push('/account')
      }

    } else {
      this.$router.push('/signin')
    }
  } catch (e) {
    this.$router.push('/signin')
  }
}

}
}
</script>

<script setup>
import PricingTable from '@/components/PricingTable/PricingTable.vue'
import EquipmentSection from '@/components/EquipmentSection/EquipmentSection.vue'
</script>

<style src="@/assets/styles/home-page.css" scoped></style>
