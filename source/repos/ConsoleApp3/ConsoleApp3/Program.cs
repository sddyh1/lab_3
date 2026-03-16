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
        Console.WriteLine("конфигуратора компьютеров\n");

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