# CollegeApi — урок 23 (ADO.NET / EF Core)

Проект использует Entity Framework Core 6 и SQL Server.

## Запуск

1. Откройте `Database/CollegeDB.sql` в SQL Server Management Studio и выполните скрипт.
2. При необходимости измените строку подключения в `appsettings.json`.
3. Перейдите в папку `CollegeApi` и выполните:
   ```bash
   dotnet restore
   dotnet run
   ```
4. Откройте адрес, который выведет ASP.NET Core.

## Таблицы

`Students`, `Groups`, `Subjects`, `Teachers`, `Grades`.

Связи: студент относится к группе (необязательно); оценка принадлежит студенту и предмету.
Оценка ограничена диапазоном от 1 до 5.

## API

| Метод | Маршрут | Назначение |
|---|---|---|
| GET | `/students/all` | Все студенты |
| GET | `/students/{id}` | Студент по ID |
| POST | `/students/add` | Добавить студента |
| PUT | `/students/{id}` | Изменить студента |
| DELETE | `/students/{id}` | Удалить студента |
| GET | `/groups/all` | Все группы |
| POST | `/groups/add` | Добавить группу |
| PUT | `/groups/{id}` | Изменить группу |
| DELETE | `/groups/{id}` | Удалить группу |
| GET | `/subjects/all` | Все предметы |
| POST | `/subjects/add` | Добавить предмет |
| PUT | `/subjects/{id}` | Изменить предмет |
| DELETE | `/subjects/{id}` | Удалить предмет |
| GET | `/teachers/all` | Все преподаватели |
| POST | `/teachers/add` | Добавить преподавателя |
| PUT | `/teachers/{id}` | Изменить преподавателя |
| DELETE | `/teachers/{id}` | Удалить преподавателя |
| GET | `/grades/all` | Все оценки |
| POST | `/grades/add` | Добавить оценку |
| PUT | `/grades/{id}` | Изменить оценку |
| DELETE | `/grades/{id}` | Удалить оценку |

Для POST/PUT используйте JSON. Например, для добавления оценки:
```json
{
  "studentId": 1,
  "subjectId": 1,
  "value": 5
}
```
