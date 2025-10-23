public interface ICommand
{
    void Execute();
    void Undo();
}

public class NoCommand : ICommand
{
    public void Execute() { }
    public void Undo() { }
}

public class Light
{
    private readonly string _location;
    public Light(string location) => _location = location;
    public void On() => Console.WriteLine($"{_location} свет включен");
    public void Off() => Console.WriteLine($"{_location} свет выключен");
}

public class AirConditioner
{
    private int _temperature = 22;
    private int _prevTemperature;
    public void On() => Console.WriteLine("Кондиционер включен");
    public void Off() => Console.WriteLine("Кондиционер выключен");
    public void SetTemperature(int temp)
    {
        _prevTemperature = _temperature;
        _temperature = temp;
        Console.WriteLine($"Температура кондиционера установлена на {_temperature}°C");
    }
    public int GetPreviousTemperature() => _prevTemperature;
}

public class TV
{
    private int _channel = 1;
    private int _prevChannel;
    public void On() => Console.WriteLine("Телевизор включен");
    public void Off() => Console.WriteLine("Телевизор выключен");
    public void SetChannel(int channel)
    {
        _prevChannel = _channel;
        _channel = channel;
        Console.WriteLine($"Телевизор переключен на канал {_channel}");
    }
    public int GetPreviousChannel() => _prevChannel;
}

public class LightOnCommand : ICommand
{
    private readonly Light _light;
    public LightOnCommand(Light light) => _light = light;
    public void Execute() => _light.On();
    public void Undo() => _light.Off();
}

public class LightOffCommand : ICommand
{
    private readonly Light _light;
    public LightOffCommand(Light light) => _light = light;
    public void Execute() => _light.Off();
    public void Undo() => _light.On();
}

public class ACOnCommand : ICommand
{
    private readonly AirConditioner _ac;
    public ACOnCommand(AirConditioner ac) => _ac = ac;
    public void Execute() => _ac.On();
    public void Undo() => _ac.Off();
}

public class ACOffCommand : ICommand
{
    private readonly AirConditioner _ac;
    public ACOffCommand(AirConditioner ac) => _ac = ac;
    public void Execute() => _ac.Off();
    public void Undo() => _ac.On();
}

public class ACSetTemperatureCommand : ICommand
{
    private readonly AirConditioner _ac;
    private readonly int _newTemperature;
    public ACSetTemperatureCommand(AirConditioner ac, int temp)
    {
        _ac = ac;
        _newTemperature = temp;
    }
    public void Execute() => _ac.SetTemperature(_newTemperature);
    public void Undo() => _ac.SetTemperature(_ac.GetPreviousTemperature());
}

public class TVOnCommand : ICommand
{
    private readonly TV _tv;
    public TVOnCommand(TV tv) => _tv = tv;
    public void Execute() => _tv.On();
    public void Undo() => _tv.Off();
}

public class TVOffCommand : ICommand
{
    private readonly TV _tv;
    public TVOffCommand(TV tv) => _tv = tv;
    public void Execute() => _tv.Off();
    public void Undo() => _tv.On();
}

public class TVSetChannelCommand : ICommand
{
    private readonly TV _tv;
    private readonly int _newChannel;
    public TVSetChannelCommand(TV tv, int channel)
    {
        _tv = tv;
        _newChannel = channel;
    }
    public void Execute() => _tv.SetChannel(_newChannel);
    public void Undo() => _tv.SetChannel(_tv.GetPreviousChannel());
}


public class MacroCommand : ICommand
{
    private readonly ICommand[] _commands;
    public MacroCommand(ICommand[] commands) => _commands = commands;
    public void Execute()
    {
        foreach (var command in _commands)
        {
            command.Execute();
        }
    }
    public void Undo()
    {
        foreach (var command in _commands.Reverse())
        {
            command.Undo();
        }
    }
}

public class RemoteControl
{
    private readonly ICommand[] _onCommands;
    private readonly ICommand[] _offCommands;
    private readonly Stack<ICommand> _undoStack = new Stack<ICommand>();
    private readonly Stack<ICommand> _redoStack = new Stack<ICommand>();

    public RemoteControl(int slotCount = 7)
    {
        _onCommands = new ICommand[slotCount];
        _offCommands = new ICommand[slotCount];
        ICommand noCommand = new NoCommand();
        for (int i = 0; i < slotCount; i++)
        {
            _onCommands[i] = noCommand;
            _offCommands[i] = noCommand;
        }
    }

    public void SetCommand(int slot, ICommand onCommand, ICommand offCommand)
    {
        _onCommands[slot] = onCommand;
        _offCommands[slot] = offCommand;
    }

    public void ExecuteCommand(ICommand command)
    {
        if (command is NoCommand)
        {
            Console.WriteLine("[Действие не назначено на эту кнопку]");
            return;
        }
        command.Execute();
        _undoStack.Push(command);
        _redoStack.Clear();
    }

    public void OnButtonWasPushed(int slot)
    {
        Console.WriteLine($"--- Нажата кнопка ON для слота {slot} ---");
        ExecuteCommand(_onCommands[slot]);
    }

    public void OffButtonWasPushed(int slot)
    {
        Console.WriteLine($"--- Нажата кнопка OFF для слота {slot} ---");
        ExecuteCommand(_offCommands[slot]);
    }

    public void UndoButtonWasPushed()
    {
        Console.WriteLine("--- Нажата кнопка ОТМЕНЫ ---");
        if (_undoStack.Count > 0)
        {
            ICommand lastCommand = _undoStack.Pop();
            lastCommand.Undo();
            _redoStack.Push(lastCommand);
        }
        else
        {
            Console.WriteLine("[Нет действий для отмены]");
        }
    }
    
    public void RedoButtonWasPushed()
    {
        Console.WriteLine("--- Нажата кнопка ПОВТОРА ---");
        if (_redoStack.Count > 0)
        {
            ICommand commandToRedo = _redoStack.Pop();
            commandToRedo.Execute();
            _undoStack.Push(commandToRedo);
        }
        else
        {
            Console.WriteLine("[Нет действий для повтора]");
        }
    }
}

public class SmartHomeAdvancedDemo
{
    public static void Main(string[] args)
    {
        var remote = new RemoteControl();

        var livingRoomLight = new Light("Гостиная");
        var kitchenLight = new Light("Кухня");
        var ac = new AirConditioner();
        var tv = new TV();

        var livingRoomLightOn = new LightOnCommand(livingRoomLight);
        var livingRoomLightOff = new LightOffCommand(livingRoomLight);
        var kitchenLightOn = new LightOnCommand(kitchenLight);
        var kitchenLightOff = new LightOffCommand(kitchenLight);
        var acOn = new ACOnCommand(ac);
        var acOff = new ACOffCommand(ac);
        var tvOn = new TVOnCommand(tv);
        var tvOff = new TVOffCommand(tv);

        remote.SetCommand(0, livingRoomLightOn, livingRoomLightOff);
        remote.SetCommand(1, kitchenLightOn, kitchenLightOff);
        remote.SetCommand(2, acOn, acOff);
        remote.SetCommand(3, tvOn, tvOff);
        
        remote.OnButtonWasPushed(0);
        remote.OffButtonWasPushed(0);
        remote.UndoButtonWasPushed();
        remote.RedoButtonWasPushed();

        Console.WriteLine("\n--- Тестирование изменения состояния ---");
        remote.OnButtonWasPushed(2);
        remote.ExecuteCommand(new ACSetTemperatureCommand(ac, 25));
        remote.UndoButtonWasPushed();
        
        Console.WriteLine("\n--- Тестирование макрокоманды 'Вечер кино' ---");
        ICommand[] movieNightOnCommands = { new LightOffCommand(livingRoomLight), new TVOnCommand(tv), new TVSetChannelCommand(tv, 5), new ACOnCommand(ac), new ACSetTemperatureCommand(ac, 20) };
        ICommand[] movieNightOffCommands = { new LightOnCommand(livingRoomLight), new TVOffCommand(tv), new ACOffCommand(ac) };
        
        var movieNightOnMacro = new MacroCommand(movieNightOnCommands);
        var movieNightOffMacro = new MacroCommand(movieNightOffCommands);

        remote.SetCommand(5, movieNightOnMacro, movieNightOffMacro);

        remote.OnButtonWasPushed(5);
        Console.WriteLine("\n--- Отмена макрокоманды ---");
        remote.UndoButtonWasPushed();
        
        Console.WriteLine("\n--- Тестирование пустой кнопки ---");
        remote.OnButtonWasPushed(6);
    }
}