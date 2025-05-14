<template>
  <div class="booking-selector">

    <h1 class="banner-title">Book session</h1>

    <section class="club-selection">
      <h2>Выберите клуб:</h2>
      <div class="club-buttons-container">
        <button v-for="club in clubs" :key="club.id"
          :class="['club-button', { 'selected-club': selectedClub && selectedClub.id === club.id }]"
          @click="selectClub(club)">
          {{ club.address }}
        </button>
      </div>
    </section>

    <label>
      Дата:
      <input type="date" v-model="selectedDate" @change="loadSessions" :min="minDate" />
    </label>

    <div v-if="timeSlots.length > 0" class="time-table">
      <div v-for="(row, rowIndex) in groupedSlots" :key="rowIndex" class="time-row" @mouseup="endDrag"
        @mouseleave="endDrag">
        <div v-for="slot in row" :key="slot.time" :class="[ 'slot',
            { taken: slot.taken, selected: isSelected(slot.time), selecting: isSelecting(slot.time) }
          ]" @mousedown.prevent="toggleSelection(slot)" @mouseenter="() => dragSelect(slot)">
          {{ slot.time }}
        </div>
      </div>
    </div>

    <div v-if="formattedIntervals.length > 0" class="result">
      Вы выбрали: {{ selectedDate }}
      <ul>
        <li v-for="(interval, idx) in formattedIntervals" :key="idx">
          {{ interval[0] }} - {{ interval[1] }}
        </li>
      </ul>
    </div>

  </div>
</template>

<script setup>
import { ref, computed, onMounted } from 'vue'
import axios from 'axios'

const selectedDate = ref('')
const selectedTimes = ref([])
const sessions = ref([])
const timeSlots = ref([])

const isDragging = ref(false)
const dragStart = ref(null)
const dragOver = ref(null)

const clubs = ref([])
const selectedClub = ref(null)

const minDate = new Date().toISOString().split('T')[0]

onMounted(() => {
  loadClubs()
})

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

const loadSessions = async () => {
  if (!selectedClub.value || !selectedDate.value) return
  selectedTimes.value = []
  try {
    const res = await axios.get('http://localhost:5144/api/session/short', {
      params: {
        clubId: selectedClub.value.id,
        date: selectedDate.value
      }
    })
    sessions.value = res.data
    generateTimeSlots()
  } catch (e) {
    console.error('Ошибка загрузки сессий:', e)
  }
}

const generateTimeSlots = () => {
  const slots = []
  const dateObj = new Date(selectedDate.value)
  dateObj.setHours(0, 0, 0, 0)

  for (let i = 0; i < 96; i++) {
    const slotTime = new Date(dateObj.getTime() + i * 15 * 60 * 1000)
    const timeStr = slotTime.toTimeString().substring(0, 5)

    const isTaken = sessions.value.some(session => {
      const start = new Date(session.startTime)
      const end = new Date(session.endTime)
      return (
        new Date(start).toDateString() === dateObj.toDateString() &&
        slotTime >= start &&
        slotTime < end
      )
    })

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
