# Лабораторно-практическая работа №2
## Порождающие паттерны проектирования: Строитель, Прототип, Одиночка

**Выполнил:** Евсеев В. А.  
**Группа:** 2307А1  
**Проверил:** Макаров М. С.  

**Новосибирск, 2026**

---

## Оглавление
1. [Формулировка задания](#формулировка-задания)
2. [Теоретическое обоснование](#теоретическое-обоснование)
3. [Описание выполненных действий](#описание-выполненных-действий)
4. [Результат выполненной работы](#результат-выполненной-работы)
5. [Исходный код модуля](#исходный-код-модуля)

---

## Формулировка задания

**Тема:** Порождающие паттерны проектирования GoF.

**Цель работы:**  
Изучить порождающие паттерны проектирования «Банды Четырех (GoF)» на примере разработки приложения-конфигуратора компьютерных систем. Освоить на практике паттерны **Строитель (Builder)** для пошагового конструирования сложных объектов, **Прототип (Prototype)** для клонирования объектов с различной глубиной копирования и **Одиночка (Singleton)** для обеспечения единственного экземпляра класса с потокобезопасностью.

**Задание:**  
Разработать консольное приложение, моделирующее конфигуратор компьютерных систем. Приложение должно позволять:
1. Создавать объекты класса `Computer`, содержащие компоненты: процессор (строка), объём памяти (число), видеокарта (строка), список дополнительных комплектующих (список строк).
2. Использовать паттерны «Строитель» и «Фабричный метод» для создания различных конфигураций: офисный ПК, игровой ПК, домашний ПК.
3. Использовать паттерн Prototype для клонирования существующих конфигураций. Продемонстрировать разницу между поверхностным и глубоким копированием, особенно для списка дополнительных комплектующих.
4. Использовать паттерн Singleton для создания реестра прототипов (`PrototypeRegistry`), который хранит предопределённые конфигурации (прототипы) и предоставляет доступ к ним. Реестр должен быть потокобезопасным.

**Требования к реализации:**
- Класс `Computer` содержит поля: `string CPU`, `int RAM`, `string GPU`, `List<string> AdditionalComponents`, метод `Display()`.
- Класс `ComputerBuilder` с методами `WithCPU`, `WithRAM`, `WithGPU`, `WithComponent`, `Build()`.
- Фабрики `OfficeComputerFactory`, `GamingComputerFactory`, `HomeComputerFactory` для предустановленных конфигураций.
- Реализация прототипа: методы `Clone()` (поверхностное копирование) и `DeepCopy()`.
- Реестр прототипов `PrototypeRegistry` как потокобезопасный Singleton.
- В основной программе продемонстрировать создание через строителя, получение прототипов из реестра и их модификацию, разницу между поверхностным и глубоким копированием.

---

## Теоретическое обоснование

### Паттерн Строитель (Builder)
Строитель используется для пошагового создания сложного объекта. Он отделяет конструирование объекта от его представления, позволяя использовать один и тот же процесс построения для получения разных представлений. В данной работе строитель позволяет гибко задавать параметры компьютера, не прибегая к громоздкому конструктору с множеством параметров.

### Паттерн Фабричный метод (Factory Method)
Фабричный метод определяет интерфейс для создания объекта, но оставляет подклассам решение о том, экземпляр какого класса создавать. В приложении фабрики (`OfficeComputerFactory` и др.) создают предопределённые конфигурации, скрывая детали сборки.

### Паттерн Прототип (Prototype)
Прототип позволяет создавать новые объекты путём копирования существующего (прототипа). В C# для этого используется метод `MemberwiseClone()` (поверхностное копирование) и ручное глубокое копирование. Разница между ними критична при наличии ссылочных полей: поверхностное копирование разделяет ссылки, глубокое создаёт независимые копии вложенных объектов.

### Паттерн Одиночка (Singleton)
Одиночка гарантирует, что класс имеет только один экземпляр, и предоставляет глобальную точку доступа к нему. В работе реестр прототипов реализован как Singleton, что обеспечивает единый источник предопределённых конфигураций. Потокобезопасность достигается использованием `Lazy<T>`.

**Ожидаемый результат:**  
При запуске программа последовательно демонстрирует:
- Создание уникальной конфигурации через строитель.
- Получение готовых офисной и игровой конфигураций из фабрик.
- Работу Singleton (две ссылки на реестр указывают на один объект).
- Глубокое копирование прототипа: изменения в копии не влияют на оригинал.
- Разницу между поверхностным и глубоким копированием на примере списка комплектующих.

---

## Описание выполненных действий

1. **Создание класса `Computer`**  
   - Определены поля: `CPU`, `RAM`, `GPU`, `AdditionalComponents`.  
   - Реализованы конструкторы, методы `Clone()` (через `MemberwiseClone`) и `DeepCopy()` (создаёт новый список).  
   - Метод `Display()` выводит информацию о конфигурации.

2. **Реализация строителя `ComputerBuilder`**  
   - Класс содержит приватное поле `_computer`.  
   - Методы `WithCPU`, `WithRAM`, `WithGPU`, `WithComponent` возвращают `this` для цепочки вызовов.  
   - Метод `Build()` возвращает готовый объект.

3. **Создание фабрик для предустановленных конфигураций**  
   - Интерфейс `IComputerFactory` с методом `Create()`.  
   - Классы `OfficeComputerFactory`, `GamingComputerFactory`, `HomeComputerFactory` реализуют интерфейс и с помощью строителя задают соответствующие компоненты.

4. **Реализация прототипа**  
   - В классе `Computer` метод `Clone()` – поверхностное копирование.  
   - Метод `DeepCopy()` – глубокое копирование, где создаётся новый список `AdditionalComponents`.

5. **Реализация Singleton реестра `PrototypeRegistry`**  
   - Приватный конструктор заполняет словарь `_prototypes` предопределёнными конфигурациями (через фабрики).  
   - Потокобезопасность обеспечена через `Lazy<PrototypeRegistry>`.  
   - Метод `GetPrototype` возвращает **глубокую копию** прототипа, чтобы клиент не мог изменить оригинал.  
   - Метод `GetOriginal` (внутренний) используется только для демонстрации.

6. **Основная программа (`Main`)**  
   - Демонстрируется создание компьютера через строитель с уникальными параметрами.  
   - Выводятся предустановленные конфигурации из фабрик.  
   - Проверяется, что `PrototypeRegistry.Instance` возвращает один и тот же объект.  
   - Из реестра запрашивается прототип `"gaming"`, модифицируется его копия – оригинал остаётся неизменным.  
   - На отдельном примере показывается разница между поверхностным и глубоким копированием: добавление элемента в поверхностную копию изменяет оригинал, а в глубокую – нет.

---

## Результат выполненной работы

### Вывод программы 
конфигуратора компьютеров

1. Создание компьютера через строитель:
Процессор: Intel Core i9-13900K
ОЗУ: 64 ГБ
Видеокарта: NVIDIA RTX 4090
Доп. комплектующие: Кастомное водяное охлаждение, 10Gb Ethernet

2. Предустановленные конфигурации (фабрики):
Процессор: Intel Core i3-12100
ОЗУ: 8 ГБ
Видеокарта: Встроенная графика
Доп. комплектующие: Офисный пакет, Wi-Fi адаптер

Процессор: AMD Ryzen 7 5800X
ОЗУ: 32 ГБ
Видеокарта: NVIDIA RTX 3080
Доп. комплектующие: Жидкостное охлаждение, RGB подсветка, Механическая клавиатура

3. Реестр прототипов (синглтон):
reg1 и reg2 один и тот же объект: True

Оригинал прототипа 'gaming':
Процессор: AMD Ryzen 7 5800X
ОЗУ: 32 ГБ
Видеокарта: NVIDIA RTX 3080
Доп. комплектующие: Жидкостное охлаждение, RGB подсветка, Механическая клавиатура

Модифицированная глубокая копия (RAM=64, добавлен вентилятор):
Процессор: AMD Ryzen 7 5800X
ОЗУ: 64 ГБ
Видеокарта: NVIDIA RTX 3080
Доп. комплектующие: Жидкостное охлаждение, RGB подсветка, Механическая клавиатура, Дополнительный вентилятор

Оригинал после изменения (не изменился):
Процессор: AMD Ryzen 7 5800X
ОЗУ: 32 ГБ
Видеокарта: NVIDIA RTX 3080
Доп. комплектующие: Жидкостное охлаждение, RGB подсветка, Механическая клавиатура

4. Разница между поверхностным и глубоким копированием:
Оригинал:
Процессор: Тестовый CPU
ОЗУ: 16 ГБ
Видеокарта: Тестовая GPU
Доп. комплектующие: Комплект A, Комплект B

После добавления 'Комплект C' в поверхностную копию:
Поверхностная копия:
Процессор: Тестовый CPU
ОЗУ: 16 ГБ
Видеокарта: Тестовая GPU
Доп. комплектующие: Комплект A, Комплект B, Комплект C (поверхностно)

Оригинал (список изменился):
Процессор: Тестовый CPU
ОЗУ: 16 ГБ
Видеокарта: Тестовая GPU
Доп. комплектующие: Комплект A, Комплект B, Комплект C (поверхностно)

После добавления 'Комплект D' в глубокую копию:
Глубокая копия:
Процессор: Тестовый CPU
ОЗУ: 16 ГБ
Видеокарта: Тестовая GPU
Доп. комплектующие: Комплект A, Комплект B, Комплект D (глубоко)

Оригинал (список не изменился):
Процессор: Тестовый CPU
ОЗУ: 16 ГБ
Видеокарта: Тестовая GPU
Доп. комплектующие: Комплект A, Комплект B, Комплект C (поверхностно)


### Анализ результатов
- **Builder** позволил гибко создать уникальную конфигурацию.
- **Фабрики** предоставили готовые пресеты без дублирования кода.
- **Singleton** подтвердил, что обе ссылки на реестр ведут к одному экземпляру.
- **Глубокое копирование** через `DeepCopy()` защитило оригинал прототипа от изменений.
- **Поверхностное копирование** привело к нежелательному изменению оригинала, что наглядно демонстрирует важность глубокого копирования для ссылочных полей.

Все ожидаемые результаты достигнуты, программа работает корректно.

---

## Исходный код модуля

### Файл `Program.cs`

```csharp
using System;
using System.Collections.Generic;
using System.Linq;

public class Computer
{
    public string CPU { get; set; }
    public int RAM { get; set; }
    public string GPU { get; set; }
    public List<string> AdditionalComponents { get; set; }

    public Computer()
    {
        AdditionalComponents = new List<string>();
    }

    public Computer(string cpu, int ram, string gpu, List<string> additional)
    {
        CPU = cpu;
        RAM = ram;
        GPU = gpu;
        AdditionalComponents = additional ?? new List<string>();
    }

    public object Clone()
    {
        return this.MemberwiseClone();
    }

    public Computer DeepCopy()
    {
        return new Computer(CPU, RAM, GPU, new List<string>(AdditionalComponents));
    }

    public void Display()
    {
        Console.WriteLine($"Процессор: {CPU}");
        Console.WriteLine($"ОЗУ: {RAM} ГБ");
        Console.WriteLine($"Видеокарта: {GPU}");
        Console.WriteLine("Доп. комплектующие: " + (AdditionalComponents.Any() ? string.Join(", ", AdditionalComponents) : "нет"));
        Console.WriteLine();
    }
}

public class ComputerBuilder
{
    private Computer _computer = new Computer();

    public ComputerBuilder WithCPU(string cpu)
    {
        _computer.CPU = cpu;
        return this;
    }

    public ComputerBuilder WithRAM(int ram)
    {
        _computer.RAM = ram;
        return this;
    }

    public ComputerBuilder WithGPU(string gpu)
    {
        _computer.GPU = gpu;
        return this;
    }

    public ComputerBuilder WithComponent(string component)
    {
        _computer.AdditionalComponents.Add(component);
        return this;
    }

    public Computer Build()
    {
        return _computer;
    }
}

public interface IComputerFactory
{
    Computer Create();
}

public class OfficeComputerFactory : IComputerFactory
{
    public Computer Create()
    {
        return new ComputerBuilder()
            .WithCPU("Intel Core i3-12100")
            .WithRAM(8)
            .WithGPU("Встроенная графика")
            .WithComponent("Офисный пакет")
            .WithComponent("Wi-Fi адаптер")
            .Build();
    }
}

public class GamingComputerFactory : IComputerFactory
{
    public Computer Create()
    {
        return new ComputerBuilder()
            .WithCPU("AMD Ryzen 7 5800X")
            .WithRAM(32)
            .WithGPU("NVIDIA RTX 3080")
            .WithComponent("Жидкостное охлаждение")
            .WithComponent("RGB подсветка")
            .WithComponent("Механическая клавиатура")
            .Build();
    }
}

public class HomeComputerFactory : IComputerFactory
{
    public Computer Create()
    {
        return new ComputerBuilder()
            .WithCPU("Intel Core i5-12400")
            .WithRAM(16)
            .WithGPU("Встроенная графика")
            .WithComponent("Веб-камера")
            .WithComponent("Bluetooth-колонка")
            .Build();
    }
}

public sealed class PrototypeRegistry
{
    private static readonly Lazy<PrototypeRegistry> _instance = new Lazy<PrototypeRegistry>(() => new PrototypeRegistry());
    public static PrototypeRegistry Instance => _instance.Value;

    private Dictionary<string, Computer> _prototypes;

    private PrototypeRegistry()
    {
        _prototypes = new Dictionary<string, Computer>
        {
            ["office"] = new OfficeComputerFactory().Create(),
            ["gaming"] = new GamingComputerFactory().Create(),
            ["home"] = new HomeComputerFactory().Create()
        };
    }

    public Computer GetPrototype(string key)
    {
        if (_prototypes.ContainsKey(key))
            return _prototypes[key].DeepCopy();
        throw new ArgumentException($"Прототип с ключом '{key}' не найден.");
    }

    internal Computer GetOriginal(string key) => _prototypes[key];
}

class Program
{
    static void Main()
    {
        Console.WriteLine("=== Демонстрация конфигуратора компьютеров ===\n");

        Console.WriteLine("1. Создание компьютера через строитель:");
        new ComputerBuilder()
            .WithCPU("Intel Core i9-13900K")
            .WithRAM(64)
            .WithGPU("NVIDIA RTX 4090")
            .WithComponent("Кастомное водяное охлаждение")
            .WithComponent("10Gb Ethernet")
            .Build()
            .Display();

        Console.WriteLine("2. Предустановленные конфигурации (фабрики):");
        new OfficeComputerFactory().Create().Display();
        new GamingComputerFactory().Create().Display();

        Console.WriteLine("3. Реестр прототипов (синглтон):");
        var reg1 = PrototypeRegistry.Instance;
        var reg2 = PrototypeRegistry.Instance;
        Console.WriteLine($"reg1 и reg2 один и тот же объект: {ReferenceEquals(reg1, reg2)}\n");

        var gamingProto = reg1.GetPrototype("gaming");
        Console.WriteLine("Оригинал прототипа 'gaming':");
        reg1.GetOriginal("gaming").Display();

        gamingProto.RAM = 64;
        gamingProto.AdditionalComponents.Add("Дополнительный вентилятор");
        Console.WriteLine("Модифицированная глубокая копия (RAM=64, добавлен вентилятор):");
        gamingProto.Display();

        Console.WriteLine("Оригинал после изменения (не изменился):");
        reg1.GetOriginal("gaming").Display();

        Console.WriteLine("4. Разница между поверхностным и глубоким копированием:");
        var orig = new Computer("Тестовый CPU", 16, "Тестовая GPU", new List<string> { "Комплект A", "Комплект B" });
        Console.WriteLine("Оригинал:");
        orig.Display();

        var shallow = (Computer)orig.Clone();
        var deep = orig.DeepCopy();

        shallow.AdditionalComponents.Add("Комплект C (поверхностно)");
        Console.WriteLine("После добавления 'Комплект C' в поверхностную копию:");
        Console.WriteLine("Поверхностная копия:");
        shallow.Display();
        Console.WriteLine("Оригинал (список изменился):");
        orig.Display();

        deep.AdditionalComponents.Add("Комплект D (глубоко)");
        Console.WriteLine("После добавления 'Комплект D' в глубокую копию:");
        Console.WriteLine("Глубокая копия:");
        deep.Display();
        Console.WriteLine("Оригинал (список не изменился):");
        orig.Display();
    }
}
