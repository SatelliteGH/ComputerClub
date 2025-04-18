<template>
    <div class="auth-layout">
      <slot></slot>
    </div>
  </template>
  
  <style scoped>
  .auth-layout {
    display: flex;
    justify-content: center;
    align-items: center;
    min-height: 100vh;
    background: black url('@/assets/img/banner-mikugame.jpg') center/cover no-repeat;
    backdrop-filter: blur(4px);
    color: white;
    font-family: Arial, sans-serif;
  }
  </style>
  