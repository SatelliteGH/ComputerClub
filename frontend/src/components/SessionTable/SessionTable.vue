<template>
    <div>
        <h2>Ваши сессии</h2>
        <table>
            <thead>
                <tr>
                    <th>Дата</th>
                    <th>Время</th>
                    <th>Клуб</th>
                    <th>Услуга</th>
                    <th>Статус</th>
                    <th>Стоимость</th>
                    <th>Действие</th>
                </tr>
            </thead>
            <tbody>
                <tr v-for="session in userSessions" :key="session.id">
                    <td>{{ formatDate(session.startTime) }}</td>
                    <td>{{ formatTime(session.startTime) }} - {{ formatTime(session.endTime) }}</td>
                    <td>{{ session.club.address }}</td>
                    <td>{{ session.serviceType.serviceName }}</td>
                    <td>{{ getStatus(session.startTime) }}</td>
                    <td>{{ -session.transaction.transactionValue }}</td>
                    <td>
                        <button v-if="canCancel(session.startTime)" @click="cancelSession(session)"
                            class="bg-red-500 text-white px-2 py-1 rounded hover:bg-red-600">
                            Отменить
                        </button>
                    </td>
                </tr>
            </tbody>
        </table>
    </div>
</template>

<script setup>
import { ref, onMounted } from 'vue'
import axios from 'axios'

const props = defineProps({
    userEmail: String
})
const emit = defineEmits(['update-wallet']);

const userId = ref(null)
const userSessions = ref([])


const loadSessions = async () => {
    try {
        const userRes = await axios.get(`http://localhost:5144/api/User/email/${props.userEmail}`)
        userId.value = userRes.data.id

        const sessionRes = await axios.get('http://localhost:5144/api/Session')
        console.log("Raw sessions response:", sessionRes.data)


        userSessions.value = sessionRes.data
            .filter(s => s.userId === userId.value)
            .sort((a, b) =>  new Date(b.startTime) - new Date(a.startTime))
    } catch (err) {
        console.error('Ошибка при загрузке данных:', err)
    }
}
defineExpose({ loadSessions })

onMounted(() => {
    loadSessions()
})

function formatDate(dateStr) {
    const d = new Date(dateStr)
    return d.toLocaleDateString()
}

function formatTime(dateStr) {
    const d = new Date(dateStr)
    const hoursUTC = d.getUTCHours().toString().padStart(2, '0')
    const minutesUTC = d.getUTCMinutes().toString().padStart(2, '0')
    return `${hoursUTC}:${minutesUTC}`
}

function getStatus(startTime) {
    const now = new Date()
    const start = new Date(startTime)
    return start > now ? 'Ожидается' : 'Завершена / Активна'
}

function canCancel(startTime) {
    const now = new Date()
    const start = new Date(startTime)
    const diffMinutes = (start - now) / 60000
    return diffMinutes > 30
}

async function cancelSession(session) {
    try {
        const transactionRes = await axios.get(`http://localhost:5144/api/Transaction/${session.transactionId}`)
        const transaction = transactionRes.data
        const refundAmount = Math.abs(transaction.transactionValue)
        const walletId = transaction.walletId

        // 1. Обновить баланс кошелька
        const wallet = transaction.wallet
        wallet.balance += refundAmount
        await axios.put(`http://localhost:5144/api/Wallet/${walletId}`, wallet)

        // 2. Создать транзакцию возврата
        await axios.post('http://localhost:5144/api/Transaction', {
            transactionValue: refundAmount,
            walletId: walletId,
            transactionTimestamp: new Date().toISOString()
        })

        // 3. Удалить сессию
        await axios.delete(`http://localhost:5144/api/Session/${session.id}`)

        // 4. Удалить из локального массива
        userSessions.value = userSessions.value.filter(s => s.id !== session.id)

        emit('update-wallet');

    } catch (err) {
        console.error('Ошибка при отмене сессии:', err)
    }
}
</script>

<style scoped src="./SessionTableStyle.css" />
