Клонируем репу конвертер
Дальше в настройках винды включаем IIS, указываем там, что мы хотим .net 4
Панель управления => программы => включение или отключение компонентов вин => службы IIS
Также включить службы IIS => службы Интернета => компоненты разработки приложения => инциализация приложения
Создаем пул приложения, выставляем режим запуска AlwaysRunning
Таймаут простоя => 0
В дополнительных настройках сайта включаем предварительную установку (preload)

Для базы данных: заходим в свойства БД master, находим guest и разрешаем для него первых 4 правила (Вставка, Выборка, Выполнение, Изменение)

Чтобы можно было распознавать без подключения:
Открываем IIS, находим наш пул приложения, нажимаем дополнительные параметры, устанавливаем:
Загружать профиль пользователя => true
Удостоверение => Administrator (вводим пасс от удаленного рабочего стола)
Далее win+r, вбиваем dcomcnfg.exe
Службы компонентов, компьютеры, мой компьютер, настройка dcom, Microsoft Word 97 - 2003 Document, свойства, удостоверение => указываем Administrator
Тоже самое делаем для Microsoft PowerPoint Slide

Для локальной разработки выставляем текущий пользователь

----
Microsoft про автоматическое распознавание
https://support.microsoft.com/en-us/topic/considerations-for-server-side-automation-of-office-48bcfe93-8a89-47f1-0bce-017433ad79e2

Про удостоверения для Word и PowerPoint
https://support.activepdf.com/hc/en-us/articles/115004959093-DCOM-Permissions-for-Microsoft-Office
https://stackoverflow.com/questions/12300046/couldnt-find-microsoft-word-document-in-dcom-config
https://stackoverflow.com/questions/61630964/office-server-side-automation-still-possible-with-office-365
----
https://stackoverflow.com/questions/16780179/is-microsoft-office-interop-safe-to-use-for-file-converting-for-a-website
