<template>
  <div class="booking-selector">
    <h1 class="banner-title">Book session</h1>

    <section class="club-selection">
      <h2>Выберите клуб:</h2>
      <div class="club-buttons-container">
        <button v-for="club in clubs" :key="club.id"
          :class="['club-button', { 'selected-club': selectedClub && selectedClub.id === club.id }]"
          @click="selectClub(club); loadSessions()">
          {{ club.address }}
        </button>
      </div>
    </section>

    <PricingTable v-if="selectedClub" :clubId="selectedClub.id" :show-image="false" />

    <section class="service-class-selection">
      <h2>Выберите уровень услуги:</h2>
      <div class="club-buttons-container">
        <button v-for="(level, index) in serviceClass" :key="level"
          :class="['club-button', { 'selected-club': selectedServiceClass === index }]"
          @click="selectedServiceClass = index; loadSessions()">
          {{ level }}
        </button>

      </div>
    </section>

    <label>
      Дата:
      <input type="date" v-model="selectedDate" @change="loadSessions()" :min="minDate" />
    </label>

    <div v-if="timeSlots.length > 0" class="time-table">
      <div v-for="(row, rowIndex) in groupedSlots" :key="rowIndex" class="time-row" @mouseup="endDrag"
        @mouseleave="endDrag">
        <div v-for="slot in row" :key="slot.time" :class="[
          'slot',
          {
            taken: slot.taken,
            selected: isSelected(slot.time),
            selecting: isSelecting(slot.time)
          }
        ]" @mousedown.prevent="toggleSelection(slot)" @mouseenter="() => dragSelect(slot)">
          {{ slot.time }}
        </div>
      </div>
    </div>

    <div v-if="formattedIntervals.length > 0" class="result">
      Вы выбрали: {{ selectedDate }}
      <ul>
        <li v-for="(interval, idx) in pricedIntervals" :key="idx">
          {{ interval.from }} - {{ interval.to }} — {{ interval.price.toFixed(2) }} руб
        </li>
      </ul>
      <p>Итого: {{ totalPrice.toFixed(2) }} руб</p>
      <button @click="createBooking">Забронировать</button>
    </div>


  </div>
</template>


<script setup>
import { ref, computed, onMounted } from 'vue'
import axios from 'axios'
import PricingTable from '../PricingTable/PricingTable.vue'
import { defineProps } from 'vue'

const props = defineProps({
  userEmail: String,
})


const selectedDate = ref('')
const selectedTimes = ref([])
const sessions = ref([])
const timeSlots = ref([])

const isDragging = ref(false)
const dragStart = ref(null)
const dragOver = ref(null)

const clubs = ref([])
const selectedClub = ref(null)


const selectedServiceClass = ref(null);
const serviceClass = ['Общий', 'VIP', 'Super VIP'];


const minDate = new Date().toISOString().split('T')[0]


const userId = ref(0)
const userWalletId = ref(0)

onMounted(() => {
  fetchUser()
  loadClubs()
})

const fetchUser = async () => {
  try {
    const res = await axios.get(`http://localhost:5144/api/user/email/${props.userEmail}`)
    userId.value = res.data.id
    userWalletId.value = res.data.walletId
  }
  catch (error) {
    console.log("User not found!")
  }
}

const emit = defineEmits(['booking-complete']);

const allServices = ref([])
//START 
const createBooking = async () => {
  if (!selectedClub.value || !userWalletId.value || !userId.value || !selectedDate.value) {
    alert('Заполните все поля для бронирования')
    console.log(`${selectedClub.value} ${userWalletId.value} ${userId.value} ${selectedDate.value}`)
    return
  }

  if (pricedIntervals.value.length === 0) {
    alert('Выберите интервалы для бронирования')
    return
  }

  const userWallet = await axios.get(`http://localhost:5144/api/Wallet/${userWalletId.value}`)

  if (userWallet.data.balance < totalPrice.value) {
    alert('Недостаточно средств')
    return
  }

  try {
    const transaction = {
      transactionTimestamp: new Date().toISOString(),
      transactionValue: -totalPrice.value,
      walletId: userWalletId.value,
    };


    // Создаём транзакцию
    console.log(transaction)

    const transactionResponse = await axios.post('http://localhost:5144/api/transaction', transaction)
    const transactionId = transactionResponse.data.id

    // Создаём сессии для каждого интервала
    for (const interval of pricedIntervals.value) {
      // Для упрощения отправляем одну сессию на интервал (если нужно, можно разбить на 15-мин слоты)
      // Найдём serviceId для начала интервала
      const service = allServices.value.find(s => {
        const from = s.timePeriod.startTime.slice(0, 5)
        const to = s.timePeriod.endTime.slice(0, 5)
        return isTimeInRange(interval.from, from, to)
      })

      if (!service) {
        console.warn('Не найдена услуга для интервала', interval)
        continue
      }
      if(interval.to == "24:00")
       interval.to = "23:59"


      const session = {
        startTime: `${selectedDate.value}T${interval.from}:00Z`,
        endTime: `${selectedDate.value}T${interval.to}:00Z`,
        serviceTypeId: service.serviceType.id,
        clubId: selectedClub.value.id,
        userId: userId.value,
        transactionId: transactionId
      }

      console.log(session)

      const wallet = {
        id: userWalletId.value,
        balance: userWallet.data.balance - totalPrice.value
      }
      await axios.put(`http://localhost:5144/api/Wallet/${userWalletId.value}`, wallet)

      emit('booking-complete');

      await axios.post('http://localhost:5144/api/session', session)
    }

    alert('Бронирование успешно создано!')
    // Очистить выбор после успешного бронирования
    selectedTimes.value = []
    sessions.value = []
    loadSessions()
    generateTimeSlots()
  } catch (e) {
    console.error('Ошибка при создании бронирования:', e, e.data)
    alert('Ошибка при создании бронирования')
  }
}






// END

const pricedIntervals = computed(() => {
  if (!selectedTimes.value.length || !allServices.value.length) return []

  const result = []

  for (const [start, end] of formattedIntervals.value) {
    const intervalSlots = getTimeSlotsInInterval(start, end)

    let total = 0

    for (const slotTime of intervalSlots) {
      const service = allServices.value.find(s => {
        const from = s.timePeriod.startTime.slice(0, 5)
        const to = s.timePeriod.endTime.slice(0, 5)
        return isTimeInRange(slotTime, from, to)
      })

      if (service) {
        total += service.price / 4 // 15 минут = 1/4 часа
      }
    }

    result.push({
      from: start,
      to: end,
      price: total
    })
  }

  return result
})


const totalPrice = computed(() =>
  pricedIntervals.value.reduce((sum, p) => sum + p.price, 0)
)
function isTimeInRange(time, start, end) {
  if (start < end) {
    // Обычный интервал (например, 08:00–16:00)
    return time >= start && time < end
  } else {
    // Интервал через полночь (например, 16:00–08:00)
    return time >= start || time < end
  }
}

function getTimeSlotsInInterval(start, end) {
  const slots = []
  let current = start
  while (current < end) {
    slots.push(current)
    current = addMinutes(current, 15)
  }
  return slots
}


const loadSessions = async () => {
  if (!selectedClub.value || !selectedDate.value || selectedServiceClass.value === null) return
  selectedTimes.value = []

  try {
    await loadClubServices()
    const res = await axios.get('http://localhost:5144/api/session/short', {
      params: {
        clubId: selectedClub.value.id,
        date: selectedDate.value
      }
    })
    sessions.value = res.data
    generateTimeSlots()
  } catch (e) {
    console.error('Ошибка загрузки данных:', e)
  }
}

const loadClubServices = async () => {
  try {
    const res = await axios.get(`http://localhost:5144/api/ClubServices/GetServicesId/${selectedClub.value.id}`)
    const serviceIds = res.data
    const services = await Promise.all(serviceIds.map(id =>
      axios.get(`http://localhost:5144/api/Services/${id}`).then(res => res.data)
    ))
    allServices.value = services.filter(s => s.serviceType.serviceClass === selectedServiceClass.value)

    console.log(services)
  } catch (e) {
    console.error('Ошибка загрузки услуг:', e)
  }
}

const loadClubs = async () => {
  try {
    const res = await axios.get('http://localhost:5144/api/clubs')
    clubs.value = res.data
  } catch (e) {
    console.error('Ошибка загрузки клубов:', e)
  }
}

const selectClub = (club) => {
  selectedClub.value = club
  selectedTimes.value = []
  sessions.value = []
  timeSlots.value = []
  selectedDate.value = ''
}


const generateTimeSlots = () => {
  const slots = []
  const dateObj = new Date(selectedDate.value)
  dateObj.setHours(0, 0, 0, 0)

  for (let i = 0; i < 96; i++) {
    const slotTime = new Date(dateObj.getTime() + i * 15 * 60 * 1000)
    const timeStr = slotTime.toTimeString().substring(0, 5)

    const isTaken = sessions.value.some(session => {
      const start = new Date(session.startTime);
      const end = new Date(session.endTime);

      const localStart = new Date(start.getTime() + start.getTimezoneOffset() * 60000);
      const localEnd = new Date(end.getTime() + end.getTimezoneOffset() * 60000);

      return (
        localStart.toDateString() === dateObj.toDateString() &&
        slotTime >= localStart &&
        slotTime < localEnd
      );
    });


    slots.push({ time: timeStr, taken: isTaken })
  }

  timeSlots.value = slots
}

const groupedSlots = computed(() => {
  const rows = []
  for (let i = 0; i < timeSlots.value.length; i += 8) {
    rows.push(timeSlots.value.slice(i, i + 8))
  }
  return rows
})

const isSelected = (time) => selectedTimes.value.includes(time)
const isSelecting = (time) =>
  dragStart.value && dragOver.value && getRange().includes(time)

const toggleSelection = (slot) => {
  if (slot.taken) return
  isDragging.value = true
  dragStart.value = slot.time
  dragOver.value = slot.time
}

const dragSelect = (slot) => {
  if (!isDragging.value || slot.taken) return
  dragOver.value = slot.time
}

const endDrag = () => {
  if (!isDragging.value || !dragStart.value || !dragOver.value) return
  const range = getRange()
  const allSelected = range.every(t => selectedTimes.value.includes(t))

  if (allSelected) {
    selectedTimes.value = selectedTimes.value.filter(t => !range.includes(t))
  } else {
    range.forEach(t => {
      if (!selectedTimes.value.includes(t)) {
        selectedTimes.value.push(t)
      }
    })
  }

  dragStart.value = null
  dragOver.value = null
  isDragging.value = false
}

const getRange = () => {
  const all = timeSlots.value.map(s => s.time)
  const startIdx = all.indexOf(dragStart.value)
  const endIdx = all.indexOf(dragOver.value)
  if (startIdx === -1 || endIdx === -1) return []
  const [from, to] = [Math.min(startIdx, endIdx), Math.max(startIdx, endIdx)]
  return all.slice(from, to + 1)
}

const formattedIntervals = computed(() => {
  if (!selectedTimes.value.length) return []
  const sorted = [...selectedTimes.value].sort()
  const intervals = []
  let start = sorted[0]
  let prev = sorted[0]

  for (let i = 1; i < sorted.length; i++) {
    const current = sorted[i]
    if (timeDiff(prev, current) === 15) {
      prev = current
    } else {
      intervals.push([start, addMinutes(prev, 15)])
      start = current
      prev = current
    }
  }

  intervals.push([start, addMinutes(prev, 15)])
  return intervals
})

function timeDiff(t1, t2) {
  const [h1, m1] = t1.split(':').map(Number)
  const [h2, m2] = t2.split(':').map(Number)
  return (h2 * 60 + m2) - (h1 * 60 + m1)
}

function addMinutes(time, mins) {
  const [h, m] = time.split(':').map(Number)
  const total = h * 60 + m + mins
  const hh = String(Math.floor(total / 60)).padStart(2, '0')
  const mm = String(total % 60).padStart(2, '0')
  return `${hh}:${mm}`
}
</script>

<style src="./BookingSectionStyle.css"></style>
