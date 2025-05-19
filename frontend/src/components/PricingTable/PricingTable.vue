<template>
  <section class="pricing-banner">
    <div class="pricing-container">
      <div class="pricing-table">
        <h2 class="table-heading">💸 Стоимость</h2>

        <div v-if="isAdmin" class="club-selector">
          <label for="club-select">Выберите клуб:</label>
          <select id="club-select" v-model="selectedClubId" @change="loadPricesForClub(selectedClubId)">
            <option :value="1">Клуб 1</option>
            <option :value="2">Клуб 2</option>
          </select>
        </div>

        <table>
          <thead>
            <tr>
              <th>Время</th>
              <th v-for="(name, idx) in serviceClassNames" :key="idx">{{ name }}</th>
            </tr>
          </thead>
          <tbody>
            <tr v-for="(period, index) in groupedPeriods" :key="index">
              <td>{{ period.time }}</td>

              <template v-if="isAdmin">
                <td>
                  <input type="number" min="0" :placeholder="formatPrice(period.classes[0])"
                    :value="editedPrices[period.time]?.[0] ?? ''" @input="onInput(period.time, 0, $event.target.value)"
                    class="price-input" />
                </td>
                <td>
                  <input type="number" min="0" :placeholder="formatPrice(period.classes[1])"
                    :value="editedPrices[period.time]?.[1] ?? ''" @input="onInput(period.time, 1, $event.target.value)"
                    class="price-input" />
                </td>
                <td>
                  <input type="number" min="0" :placeholder="formatPrice(period.classes[2])"
                    :value="editedPrices[period.time]?.[2] ?? ''" @input="onInput(period.time, 2, $event.target.value)"
                    class="price-input" />
                </td>
              </template>

              <template v-else>
                <td>{{ formatPrice(period.classes[0]) }}</td>
                <td>{{ formatPrice(period.classes[1]) }}</td>
                <td>{{ formatPrice(period.classes[2]) }}</td>
              </template>
            </tr>

            <tr v-if="isAdmin">
              <td colspan="4" style="text-align: center; padding-top: 16px;">
                <button @click="savePrices" class="save-button">Сохранить</button>
              </td>
            </tr>
          </tbody>
        </table>
      </div>

      <div class="pricing-image-circle" v-if="!isAdmin && showImage">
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
    },
    showImage: {
      type: Boolean,
      default: true
    },
    isAdmin: {
      type: Boolean,
      default: false
    }
  },
  data() {
    return {
      pricingData: [],
      groupedPeriods: [],
      editedPrices: {},
      selectedClubId: this.clubId,
      serviceTypes: [],
      serviceTypeMap: new Map(),
      serviceClassNames: []
    }
  },
  watch: {
    clubId: {
      immediate: true,
      handler(newId) {
        if (newId) {
          this.selectedClubId = newId
          this.loadPricesForClub(newId)
        }
      }
    }
  },
  methods: {
    async loadPricesForClub(clubId) {
      await this.loadServiceClassNames();
      try {
        // Загружаем типы сервисов (нужно только один раз, можно оптимизировать)
        if (!this.serviceTypes.length) {
          await this.fetchServiceTypes()
        }

        // Получаем сервисы клуба
        const serviceRes = await axios.get(`http://localhost:5144/api/ClubServices/GetServicesId/${clubId}`)
        const serviceIds = serviceRes.data
        if (!Array.isArray(serviceIds) || serviceIds.length === 0) {
          this.pricingData = []
          this.groupedPeriods = []
          return
        }

        // Загружаем данные сервисов
        const promises = serviceIds.map(id =>
          axios.get(`http://localhost:5144/api/Services/${id}`)
        )
        const serviceResponses = await Promise.all(promises)
        this.pricingData = serviceResponses.map(res => res.data)

        // Сортируем по времени
        this.pricingData.sort((a, b) =>
          a.timePeriod.startTime.localeCompare(b.timePeriod.startTime)
        )

        this.groupByTimePeriod()
      } catch (err) {
        console.error('Ошибка загрузки цен:', err)
      }
    },
    async loadServiceClassNames() {
      try {
        const res = await axios.get('http://localhost:5144/api/ServiceTypes');
        this.serviceClassNames = res.data.map(item => item.serviceName);
      } catch (e) {
        console.error('Ошибка загрузки названий классов услуг', e);
      }
    }
    ,
    async fetchServiceTypes() {
      try {
        const res = await axios.get('http://localhost:5144/api/ServiceTypes')
        this.serviceTypes = res.data

        // Заполняем Map: serviceTypeId -> serviceClass (число)
        this.serviceTypeMap.clear()
        this.serviceTypes.forEach(service => {
          this.serviceTypeMap.set(service.id, service.serviceClass)
        })
      } catch (err) {
        console.error('Ошибка загрузки типов сервисов:', err)
      }
    },

    groupByTimePeriod() {
      // Собираем периоды в Map по ключу времени
      const map = new Map()

      this.pricingData.forEach(entry => {
        const timeKey = `${entry.timePeriod.startTime}–${entry.timePeriod.endTime}`

        if (!map.has(timeKey)) {
          map.set(timeKey, {
            time: timeKey,
            classes: [null, null, null] // массив цен по классам [0,1,2]
          })
        }

        const serviceClass = this.serviceTypeMap.get(entry.serviceTypeId)
        if (serviceClass !== undefined && serviceClass >= 0 && serviceClass <= 2) {
          map.get(timeKey).classes[serviceClass] = entry.price
        }
      })

      this.groupedPeriods = Array.from(map.values())
    },

    async savePrices() {
      try {
        for (const [timeKey, classPrices] of Object.entries(this.editedPrices)) {
          for (const [classIdStr, newPrice] of Object.entries(classPrices)) {
            if (newPrice === '' || newPrice === null) continue

            const classId = Number(classIdStr)
            const entry = this.pricingData.find(e =>
              `${e.timePeriod.startTime}–${e.timePeriod.endTime}` === timeKey &&
              this.serviceTypeMap.get(e.serviceTypeId) === classId
            )

            if (entry) {
              await axios.put(`http://localhost:5144/api/Services/${entry.id}`, {
                ...entry,
                price: Number(newPrice)
              }, { withCredentials: true })
            }
          }
        }

        this.editedPrices = {}
        await this.loadPricesForClub(this.selectedClubId)
      } catch (err) {
        console.error('Ошибка сохранения цен:', err)
      }
    },

    onInput(timeKey, classId, value) {
      if (!this.editedPrices[timeKey]) {
        this.editedPrices[timeKey] = {}
      }
      this.editedPrices[timeKey][classId] = value
    },

    formatPrice(val) {
      return val !== null && val !== undefined ? `${val} руб.` : '—'
    }
  }
}
</script>

<style scoped src="./PricingTableStyle.css"/>
