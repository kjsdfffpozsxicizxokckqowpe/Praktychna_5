# Практична робота №5

## Тема

Наслідування класів, дочірні класи, конструктори і методи в дочірніх класах.

## Виконано

Створено ієрархію `UniversityMember -> Person -> Student`. У `Person` винесено спільні дані людини: ПІБ, дату народження, email і нотатки. `Student` додає номер залікової, середній бал, статус і журнал оцінок.

Створено похідні класи `ExcellentStudent`, `ForeignStudent`, `WorkingStudent`, `GraduateStudent`. Кожен має власні властивості, викликає базовий конструктор через `base` і перевизначає `GetInfo()` та/або `CalculateScholarship()`. `GraduateStudent` зроблено `sealed`.

У `UniversityMember` реалізовано абстрактний метод `CalculateScholarship()` і віртуальний метод `Enroll()`. У `StudentGroup` колекція зберігає `List<UniversityMember>`, додано `AddMember`, `GetMembersByType<T>()`, `GetTotalScholarship()`, поліморфний вивід і звіт стипендій.

Індивідуальний варіант 1 виконано через ієрархію `Teacher`, `Assistant`, `Professor`.

## Висновки

Наслідування дозволяє винести спільний стан і поведінку в базовий клас, а в дочірніх класах залишити тільки відмінності. `base` використано для повторного використання ініціалізації базового класу. `virtual` і `override` дали змогу викликати правильну реалізацію методу через посилання базового типу.

Абстрактний клас доречний там, де є спільні дані й обов'язкова поведінка для нащадків. `sealed` використано для завершеної моделі магістранта, яку не планується розширювати.

## Git

Репозиторій: https://github.com/kjsdfffpozsxicizxokckqowpe/Praktychna_5

За методичкою створено гілки `develop`, `feature/inheritance-base`, `feature/student-hierarchy`, `feature/abstract-universitymember`, `feature/group-refactoring`, `feature/polymorphism-integration`, `feature/menu-inheritance`, `feature/variant-1`, `refactor/hierarchy-cleanup` і тег `v5.0`.

Для перевірки історії:

```bash
git log --oneline --graph --all
```
