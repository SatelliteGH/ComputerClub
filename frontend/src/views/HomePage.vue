 <template>
    <div>
      <header>
        <img src="@/assets/img/main-logo.png" alt="MikuGame Logo" class="logo" />
        <nav>
          <ul>
            <li><router-link to="#about">О клубе</router-link></li>
            <li><router-link to="#pricing">Стоимость</router-link></li>
            <li><router-link to="#services">Услуги</router-link></li>
            <li><router-link to="#equipment">Оборудование</router-link></li>
            <li><router-link to="#contacts">Контакты</router-link></li>
            <li><router-link to="/signin">Личный кабинет</router-link></li>
          </ul>
        </nav>
      </header>
  
      <main>
        <section class="main-banner">
          <h1>Добро пожаловать в MikuGames </h1>
          <p>Игра начинается здесь!</p>
          <img src="@/assets/img/home-banner.png" alt="Gaming banner" class="banner-img" />
        </section>
  
        <section id="about" class="content-section animate">
          <h1>О клубе</h1>
          <p>MikuGames — это место, где каждый геймер чувствует себя как дома. У нас проводятся киберспортивные турниры, дружеские матчи и тематические вечера. Наши залы оборудованы по последнему слову техники, а атмосфера вдохновляет на победу!</p>
          <!-- <img src="@/assets/img/club.jpg" alt="Фото клуба" class="section-img" /> -->
        </section>
  
        <section id="pricing" class="content-section animate">
          <h1>Стоимость</h1>
          <p>🔹 2 рубля за час<br />🔹 Безлимит на день — 10 руб.<br />🔹 VIP-подписка с бонусами<br />🔹 Скидки постоянным клиентам</p>
          <!-- <img src="@/assets/img/pricing.jpg" alt="Цены" class="section-img" /> -->
        </section>
  
        <section id="services" class="content-section animate">
          <h1>Услуги</h1>
          <ul>
            <li>🎮 Аренда игровых ПК</li>
            <li>🎤 Возможность стримить</li>
            <li>🏆 Турниры с призами</li>
            <li>🕶 VR-зона и консоли</li>
            <li>☕ Зона отдыха с напитками</li>
          </ul>
          <!-- <img src="@/assets/img/services.jpg" alt="Услуги клуба" class="section-img" /> -->
        </section>
  
        <section id="equipment" class="content-section animate">
          <h1>Оборудование</h1>
          <p>У нас самые современные компьютеры: RTX 3060, 32 ГБ RAM, мониторы 240Hz. Также есть VR-шлемы, удобные кресла и наушники с шумоподавлением.</p>
          <!-- <img src="@/assets/img/equipment.jpg" alt="Компьютеры и техника" class="section-img" /> -->
        </section>
  
        <section id="contacts" class="content-section animate">
          <h1>Контакты</h1>
          <p>📍 Адрес: ул. Примерная, 10<br />📞 Телефон: +7 (900) 123-45-67<br />📧 Email: info@cyberspace.club<br />📱 Instagram: @cyberspace</p>
          <!-- <img src="@/assets/img/contacts.jpg" alt="Контакты" class="section-img" /> -->
        </section>
      </main>
  
      <section id="booking" class="profile-container animate">
        <h2>Бронирование</h2>
        <form id="bookingForm">
          <input type="text" placeholder="Имя пользователя" class="input-field" required />
          <input type="date" class="input-field" required />
          <input type="time" class="input-field" required />
          <input type="number" class="input-field" placeholder="Количество часов" min="1" max="12" required />
          <button type="submit" class="main-btn">Забронировать</button>
        </form>
        <p id="bookingMsg" style="margin-top: 10px;"></p>
      </section>
    </div>
  </template>
  
  <script>
  export default {
    name: "HomePage",
    mounted() {
      const animElements = document.querySelectorAll('.animate');
      const observer = new IntersectionObserver(entries => {
        entries.forEach(entry => {
          if (entry.isIntersecting) {
            entry.target.classList.add('visible');
          }
        });
      }, { threshold: 0.3 });
  
      animElements.forEach(el => observer.observe(el));
    }
  }
  </script>
  
  <style scoped>
  /* Ваши стили могут быть включены здесь, если нужно */
  </style>