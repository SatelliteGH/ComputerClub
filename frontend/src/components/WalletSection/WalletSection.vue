<template>
    <div class="section wallet">
        <h2>💰 Баланс кошелька</h2>
        <p>Текущий баланс: <strong>{{ balance.toFixed(2) }} руб.</strong></p>
        <button class="main-btn" @click="topUpDialogVisible = true">Пополнить</button>

        <div class="cards">
            <h3>Привязанные карты</h3>
            <ul>
                <li v-for="card in cards" :key="card.id">
                    **** **** **** {{ card.cardNumber.slice(-4) }}
                    <button class="main-btn danger" @click="removeCard(card.id)">Удалить</button>
                </li>
            </ul>
        </div>

        <div class="add-card">
            <h3>Добавить карту</h3>

            <button class="main-btn" v-if="!addCardVisible" @click="addCardVisible = true">+ Добавить карту</button>

            <form v-if="addCardVisible" @submit.prevent="addCard">
                <input v-model="newCardNumber" class="input-field" type="text" placeholder="Номер карты" required>
                <div style="display: flex; gap: 10px;">
                    <button type="submit" class="main-btn">Добавить</button>
                    <button type="button" class="main-btn danger" @click="addCardVisible = false">Отмена</button>
                </div>
            </form>
        </div>

        <!-- Диалог пополнения -->
        <div v-if="topUpDialogVisible" class="top-up-dialog">
            <h3>Пополнить кошелёк</h3>
            <form @submit.prevent="topUp">
                <label>Выберите карту:</label>
                <select v-model="selectedCardId" required class="input-field">
                    <option disabled value="">-- выберите карту --</option>
                    <option v-for="card in cards" :key="card.id" :value="card.id">
                        **** **** **** {{ card.cardNumber.slice(-4) }}
                    </option>
                </select>

                <label>CVV:</label>
                <input v-model="cvv" class="input-field" type="password" placeholder="CVV" maxlength="3" required>

                <label>Сумма:</label>
                <input v-model.number="topUpAmount" class="input-field" type="number" min="1" placeholder="Сумма"
                    required>

                <button type="submit" class="main-btn">Подтвердить</button>
                <button type="button" class="main-btn danger" @click="topUpDialogVisible = false">Отмена</button>
            </form>
        </div>
    </div>
</template>

<script setup>
import { ref, onMounted } from 'vue'
import axios from 'axios'

const props = defineProps({
    userEmail: String
})

const balance = ref(0)
const wallet = ref()
const cards = ref([])
const newCardNumber = ref('')
const topUpDialogVisible = ref(false)
const topUpAmount = ref(0)
const addCardVisible = ref(false)

const selectedCardId = ref('')
const cvv = ref('')

// Получение кошелька
const fetchWallet = async () => {
    try {
        const res = await axios.get(`http://localhost:5144/api/payment/get-wallet/${props.userEmail}`)
        balance.value = res.data.balance ?? 0
        wallet.value = res.data
        fetchWalletCards()
    } catch (error) {
        console.log(error)
    }
}

const updateBalance = async () => {
    try {
        const res = await axios.get(`http://localhost:5144/api/payment/get-wallet/${props.userEmail}`)
        balance.value = res.data.balance ?? 0


    } catch (error) {
        console.log(error)
    }
}

defineExpose({ updateBalance })
// Получение привязанных карт
const fetchWalletCards = async () => {
    try {
        const response = await axios.get(`http://localhost:5144/api/Card/wallet/${wallet.value.id}`)
        cards.value = response.data
    } catch (error) {
        console.error('Ошибка при получении карт кошелька:', error)
    }
}

// Добавление карты
const addCard = async () => {
    if (!newCardNumber.value || newCardNumber.value.length !== 16) {
        alert('Введите корректный номер карты из 16 цифр.')
        return
    }

    try {
        const cardData = {
            cardNumber: newCardNumber.value,
            walletId: wallet.value.id,
        }

        await axios.post('http://localhost:5144/api/card', cardData, {
            withCredentials: true,
        })

        await fetchWalletCards()
        newCardNumber.value = ''
        addCardVisible.value = false
    } catch (error) {
        console.error('Ошибка при добавлении карты:', error)
        if (error.response) {
            console.error('Ответ от сервера:', error.response.data)
        }
    }
}

// Удаление карты
const removeCard = async (cardId) => {
    await axios.delete(`http://localhost:5144/api/card/${cardId}`, { withCredentials: true })
    await fetchWalletCards()
}

// Пополнение кошелька
const topUp = async () => {
    if (!selectedCardId.value || !cvv.value || cvv.value.length !== 3 || topUpAmount.value <= 0) {
        alert('Пожалуйста, введите корректные данные')
        return
    }

    try {
        const payload = {
            cardNumber: cards.value[selectedCardId.value],
            cvv: cvv.value,
            amount: topUpAmount.value
        }

        console.log("Имитация отправки пополнения:", payload)

        await axios.post('http://localhost:5144/api/payment/top-up', payload, {
            withCredentials: true
        })


        await axios.post(`http://localhost:5144/api/wallet/top-up/${wallet.value.id}`, {
            amount: topUpAmount.value
        }, { withCredentials: true, headers: { 'Content-Type': 'application/json' } })

        alert('Пополнение успешно!')
        await fetchWallet()
        topUpDialogVisible.value = false
        topUpAmount.value = 0
        cvv.value = ''
        selectedCardId.value = ''
    } catch (error) {
        console.error('Ошибка при пополнении:', error.response.data)
        alert('Ошибка при пополнении')
    }
}

onMounted(fetchWallet)
</script>

<style src="./WalletSectionStyle.css"></style>
