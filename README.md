Как начать работу?

Для начала, нужно убедится, что установлено следующее:<br />
Node.js --> https://nodejs.org/en <br />
.NET 10 --> https://dotnet.microsoft.com/en-us/download/dotnet/10.0 <br />
PostgreSQL --> https://www.enterprisedb.com/downloads/postgres-postgresql-downloads (требуется VPN) <br />
pgAdmin4 --> https://www.pgadmin.org/download/pgadmin-4-windows/ <br />
git/git bash --> https://git-scm.com/downloads <br />

Все остальное, теоретически, установится само. После установок ОБЯЗАТЕЛЬНО перезапустить компьютер!

Настройка проекта:
1. Открываем Git Bash, переходим в папку, где будет проект (команды cd для перемещения, tab для автозаполнения)
2. `git clone https://github.com/RabsuiraGH/ComputerClub.git`
3. Переходим в папку /frontend
4. Устанавливаем необходимые пакеты `npm install`
5. Переходим в папку /backend (для премещения назад `cd ..`)
6. Аналогично `dotnet restore`
7. Запускаем pgAdmin4, если просят ввести имя и пароль, вводим postgres и postgres
8. Создаем новую БД на сервере->ПКМ->Restore, выбираем файл из /db
9. В случае успеха, проект можно будет запустить

Запуск проекта:
Для запуска фронта:
1. В папке /frontend запустить `npm run dev`, либо из любой папки указать `npm --prefix /путь/ run dev`
2. Открыть показанный локальный хост в браузере

Для запуска бэка:
1. В папке /backend запустить `dotnet run`, либо из любой папки указать `dotnet --project run /путь/`
2. Открыть фронтенд по подсказке выше
3. Для HotReload запустить с `watch` перед `run`

Советы:
- Для запуска в фоне использовать `&`
- Для просмотра процессов: `jobs`
- Для завершения процесса: `kill %номер_процесса`
- Быстрый запуск из папки проекта в 1 строку: `dotnet watch run --project ./backend/ & npm --prefix ./frontend/ run dev &`
- Для истории команд комбинация: ctrl + r
- Отменить/прервать процесс: ctrl + c
- Выйти из вима: esc -> :q!  
- "Очистить консоль": ctrl + l






