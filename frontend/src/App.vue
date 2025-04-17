<template>
  <div id="app">
    <h1>Привет, мир!</h1>
    <router-view></router-view>  <!-- Здесь будут отображаться компоненты, связанные с роутером -->
  </div>
</template>

<script>
export default {
  name: 'App',
}
</script>

<style scoped>
/* Стили для компонента App.vue */
</style>
