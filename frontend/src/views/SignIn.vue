<!-- <!DOCTYPE html>
<html lang="ru">
<head>
    <meta charset="UTF-8">
    <title>Вход — MikuGame</title>
    <link rel="stylesheet" href="style.css">
    <style>
        body {
            background-color: black;
            color: white;
            font-family: 'Arial', sans-serif;
            margin: 0;
            padding: 0;
            display: flex;
            justify-content: center;
            align-items: center;
            height: 100vh;
            background-image: url('banner-mikugame.jpg');
            background-size: cover;
            background-position: center;
            backdrop-filter: blur(4px);
        }

        .login-box {
            background-color: rgba(0, 0, 0, 0.8);
            padding: 30px;
            border-radius: 15px;
            box-shadow: 0 0 30px rgba(0, 255, 255, 0.3);
            max-width: 400px;
            width: 100%;
            text-align: center;
        }

        .login-box h2 {
            margin-bottom: 20px;
            color: cyan;
        }

        .input-field {
            width: 100%;
            padding: 12px;
            margin: 10px 0;
            border: none;
            border-radius: 8px;
            background-color: #222;
            color: white;
            font-size: 16px;
        }

        .main-btn {
            background-color: cyan;
            color: black;
            border: none;
            padding: 12px 24px;
            font-size: 16px;
            border-radius: 8px;
            cursor: pointer;
            margin-top: 10px;
        }

        .main-btn:hover {
            background-color: #00bcd4;
        }

        #loginMsg {
            margin-top: 15px;
            font-weight: bold;
        }

        .register-link {
            margin-top: 20px;
            font-size: 14px;
        }

        .register-link a {
            color: cyan;
            text-decoration: none;
        }

        .register-link a:hover {
            text-decoration: underline;
        }
    </style>
</head>
<body>
    <div class="login-box">
        <h2>Вход в личный кабинет</h2>
        <form id="loginForm">
            <input type="text" placeholder="Email" class="input-field" id="login-email" required>
            <input type="password" placeholder="Пароль" class="input-field" id="login-password" required>
            <button type="submit" class="main-btn">Войти</button>
        </form>
        <p id="loginMsg"></p>
        <div class="register-link">
            Нет аккаунта? <a href="register.html">Зарегистрироваться</a>
        </div>
    </div>

    <script>
        document.getElementById('loginForm').addEventListener('submit', function (e) {
            e.preventDefault();
            const email = document.getElementById('login-email').value;
            const password = document.getElementById('login-password').value;

            if (email === "admin" && password === "1234") {
                document.getElementById('loginMsg').textContent = "Успешный вход!";
                document.getElementById('loginMsg').style.color = "lightgreen";
                setTimeout(() => {
                    window.location.href = "dashboard.html";
                }, 1000);
            } else {
                document.getElementById('loginMsg').textContent = "Неверные данные";
                document.getElementById('loginMsg').style.color = "red";
            }

            this.reset();
        });
    </script>
</body>
</html> -->
<template>
    <div>
      <p>Компонент Входа работает!</p>
    </div>
  </template>
  
  <script>
  export default {
    name: 'App'
  }
  </script>
  
  <style scoped>
  p {
    font-size: 20px;
    color: green;
  }
  </style>