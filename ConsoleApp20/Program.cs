using System;

// ===== Интерфейс команды =====
public interface ICommand
{
    void Execute();
}

// ===== Классы устройств (получатели) =====

public class Light
{
    public void TurnOn()
    {
        Console.WriteLine("Свет включен.");
    }

    public void TurnOff()
    {
        Console.WriteLine("Свет выключен.");
    }
}

public class Stereo
{
    public void TurnOn()
    {
        Console.WriteLine("Стереосистема включена.");
    }

    public void SetCD()
    {
        Console.WriteLine("Установлен режим CD.");
    }

    public void SetVolume(int volume)
    {
        Console.WriteLine($"Громкость установлена на {volume}.");
    }

    public void TurnOff()
    {
        Console.WriteLine("Стереосистема выключена.");
    }
}

// ===== Классы команд =====

public class LightOnCommand : ICommand
{
    private Light _light;
    public LightOnCommand(Light light)
    {
        _light = light;
    }

    public void Execute()
    {
        _light.TurnOn();
    }
}

public class LightOffCommand : ICommand
{
    private Light _light;
    public LightOffCommand(Light light)
    {
        _light = light;
    }

    public void Execute()
    {
        _light.TurnOff();
    }
}

public class StereoOnWithCDCommand : ICommand
{
    private Stereo _stereo;
    public StereoOnWithCDCommand(Stereo stereo)
    {
        _stereo = stereo;
    }

    public void Execute()
    {
        _stereo.TurnOn();
        _stereo.SetCD();
        _stereo.SetVolume(10);
    }
}

public class StereoOffCommand : ICommand
{
    private Stereo _stereo;
    public StereoOffCommand(Stereo stereo)
    {
        _stereo = stereo;
    }

    public void Execute()
    {
        _stereo.TurnOff();
    }
}

// ===== Класс пульта (Invoker) =====

public class RemoteControl
{
    private ICommand _command;

    public void SetCommand(ICommand command)
    {
        _command = command;
    }

    public void PressButton()
    {
        if (_command != null)
        {
            _command.Execute();
        }
        else
        {
            Console.WriteLine("Команда не запрограммирована.");
        }
    }
}

// ===== Точка входа (имитация работы пульта) =====

class Program
{
    static void Main()
    {
        Console.WriteLine("--- Настройка пульта управления ---");

        RemoteControl remote = new RemoteControl();
        Light light = new Light();
        Stereo stereo = new Stereo();

        Console.WriteLine("Программируем кнопку на включение света...");
        remote.SetCommand(new LightOnCommand(light));
        Console.WriteLine("Нажимаем кнопку...");
        remote.PressButton();
        Console.WriteLine();

        Console.WriteLine("Программируем кнопку на включение стереосистемы...");
        remote.SetCommand(new StereoOnWithCDCommand(stereo));
        Console.WriteLine("Нажимаем кнопку...");
        remote.PressButton();
        Console.WriteLine();

        Console.WriteLine("Программируем кнопку на выключение света...");
        remote.SetCommand(new LightOffCommand(light));
        Console.WriteLine("Нажимаем кнопку...");
        remote.PressButton();

        Console.WriteLine("\nРабота завершена.");
    }
}