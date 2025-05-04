<template>
    <section class="pricing-banner">
      <div class="pricing-container">
        <div class="pricing-table">
          <h2 class="table-heading">💸 Стоимость</h2>
          <table>
            <thead>
              <tr>
                <th>Время</th>
                <th>Общий</th>
                <th>VIP / VIP 2</th>
                <th>Super VIP</th>
              </tr>
            </thead>
            <tbody>
              <tr v-for="(period, index) in groupedPeriods" :key="index">
                <td>{{ period.time }}</td>
                <td>{{ formatPrice(period.classes[0]) }}</td>
                <td>{{ formatPrice(period.classes[1]) }}</td>
                <td>{{ formatPrice(period.classes[2]) }}</td>
              </tr>
            </tbody>
          </table>
        </div>
        <div class="pricing-image-circle">
          <img src="@/assets/img/banner-pricing.png" alt="MikuGame Pricing" />
        </div>
      </div>
    </section>
  </template>
  
  <script>
import axios from 'axios'

export default {
  name: 'PricingTable',
  props: {
    clubId: {
      type: Number,
      required: true
    }
  },
  data() {
    return {
      pricingData: [],
      groupedPeriods: []
    }
  },
  watch: {
    clubId: {
      immediate: true,
      handler(newClubId) {
        if (newClubId) this.loadPricesForClub(newClubId)
      }
    }
  },
  methods: {
    async loadPricesForClub(clubId) {
  try {
    // 1. Получаем список ID услуг
    const serviceRes = await axios.get(`http://localhost:5144/api/ClubService/GetServicesId/${clubId}`)
    const serviceIds = serviceRes.data
    if (!Array.isArray(serviceIds) || serviceIds.length === 0) return

    // 2. Получаем данные по каждой услуге отдельно
    const promises = serviceIds.map(id =>
      axios.get(`http://localhost:5144/api/Services/${id}`)
    )
    const serviceResponses = await Promise.all(promises)

    // 3. Извлекаем только данные
    this.pricingData = serviceResponses.map(res => res.data)
    this.pricingData.sort((a, b) => a.timePeriod.startTime.localeCompare(b.timePeriod.startTime))
    this.groupByTimePeriod()

  } catch (err) {
    console.error('Ошибка загрузки цен:', err)
  }
},

    groupByTimePeriod() {
      const map = new Map()

      this.pricingData.forEach(entry => {
        const timeKey = `${entry.timePeriod.startTime}–${entry.timePeriod.endTime}`
        if (!map.has(timeKey)) {
          map.set(timeKey, {
            time: timeKey,
            classes: { 0: null, 1: null, 2: null }
          })
        }
        map.get(timeKey).classes[entry.serviceClass] = entry.price
      })

      this.groupedPeriods = Array.from(map.values())
    },

    formatPrice(val) {
      return val !== null ? `${val} руб.` : '—'
    }
  }
}
</script>

  
<style scoped>
.pricing-banner {
  display: flex;
  justify-content: center;
  align-items: center;
  padding: 60px 20px;
}

.pricing-container {
  display: flex;
  flex-wrap: wrap;
  gap: 40px;
  max-width: 1200px;
  width: 100%;
  justify-content: space-between;
  align-items: flex-start;
}

.pricing-table {
  flex: 1;
  background-color: #1a1a1a;
  padding: 20px;
  border-radius: 20px;
  box-shadow: 0 0 20px rgba(0, 255, 255, 0.2);
  overflow-x: auto;
}

.table-heading {
  font-size: 28px;
  color: cyan;
  text-align: center;
  margin-bottom: 15px;
  text-shadow: 0 0 8px rgba(0, 255, 255, 0.3);
}

.pricing-image-circle {
  flex-shrink: 0;
  width: 240px;
  height: 240px;
  border-radius: 50%;
  overflow: hidden;
  box-shadow: 0 0 25px rgba(0, 255, 255, 0.4);
  border: 4px solid cyan;
  background-color: #111;
  display: flex;
  align-items: center;
  justify-content: center;
}

.pricing-image-circle img {
  width: 100%;
  height: 100%;
  object-fit: cover;
}

table {
  width: 100%;
  border-collapse: collapse;
  margin-top: 20px;
}

th, td {
  border-bottom: 1px solid #333;
  padding: 12px;
  text-align: left;
  color: #00ffff;
}

th {
  color: cyan;
}
</style>
