<template>
  <header class="navigation-header">
    <img src="@/assets/img/main-logo.png" alt="MikuGame Logo" class="logo" />
    <nav class="main-nav">
      <ul class="nav-list">
        <li><a href="#about">О клубе</a></li>
        <li><a href="#pricing">Стоимость</a></li>
        <li><a href="#services">Услуги</a></li>
        <li><a href="#equipment">Оборудование</a></li>
        <li><a href="#contacts">Контакты</a></li>
        <li><router-link to="/signin">Личный кабинет</router-link></li>
      </ul>
    </nav>
  </header>

  <div class="info">
    <section class="main-banner">
      <h1>Добро пожаловать в MikuGame</h1>
      <img src="@/assets/img/home-banner.png" alt="Gaming banner" class="banner-img" />
    </section>

    <section class="club-buttons">
      <h2>Выберите клуб:</h2>
      <div class="button-container">
        <button
          v-for="club in clubs"
          :key="club.id"
          class="club-btn"
          @click="selectClub(club.id)"
        >
          {{ club.address }}
        </button>
      </div>
    </section>

    <section id="about" class="content-section animate">
      <h1>О клубе</h1>
      <p>Информация о клубе будет меняться в зависимости от выбранного адреса.</p>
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
      selectedClubId: null
    }
  },
  mounted() {
    this.loadClubs()

    const animElements = document.querySelectorAll('.animate')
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
        const response = await axios.get('http://localhost:5144/api/club');
        console.log('Clubs loaded:', response.data);
        this.clubs = response.data;
      } catch (error) {
        console.error('Ошибка загрузки клубов:', error);
      }
    },
    selectClub(id) {
      this.selectedClubId = id;
    }
  }
}
</script>

<style scoped src="@/assets/styles/home-page.css"></style>

