public interface IMediator
{
    void RegisterUser(User user, string channel);
    void UnregisterUser(User user, string channel);
    void SendChannelMessage(User sender, string channel, string message);
    void SendPrivateMessage(User sender, string recipientName, string message);
}

public abstract class User
{
    protected IMediator mediator;
    public string Name { get; }
    public bool IsBlocked { get; set; } = false;

    protected User(string name) => Name = name;
    public void SetMediator(IMediator med) => mediator = med;

    public abstract void SendToChannel(string channel, string message);
    public abstract void SendPrivate(string recipientName, string message);
    public abstract void Receive(string message);
}

public class ChatUser : User
{
    public ChatUser(string name) : base(name) { }

    public override void SendToChannel(string channel, string message)
    {
        Console.WriteLine($"> {Name} отправляет в {channel}: '{message}'");
        mediator?.SendChannelMessage(this, channel, message);
    }

    public override void SendPrivate(string recipientName, string message)
    {
        Console.WriteLine($"> {Name} отправляет лично для {recipientName}: '{message}'");
        mediator?.SendPrivateMessage(this, recipientName, message);
    }

    public override void Receive(string message)
    {
        Console.WriteLine($"[{Name}'s Console]: {message}");
    }
}

public class AdminUser : ChatUser
{
    public AdminUser(string name) : base(name) { }
    
    public void BanUser(string userName, string channel)
    {
        Console.WriteLine($"> {Name} банит пользователя {userName} в канале {channel}");
        if (mediator is ChannelMediator channelMediator)
        {
            channelMediator.BanUser(this, userName, channel);
        }
    }
}

public class ChannelMediator : IMediator
{
    private readonly Dictionary<string, List<User>> _channels = new Dictionary<string, List<User>>();
    private readonly Dictionary<string, User> _users = new Dictionary<string, User>();

    private void NotifyChannel(string channel, User originator, string message)
    {
        if (!_channels.ContainsKey(channel)) return;
        foreach (var userInChannel in _channels[channel].Where(u => u != originator))
        {
            userInChannel.Receive(message);
        }
    }
    
    public void RegisterUser(User user, string channel)
    {
        if (!_users.ContainsKey(user.Name))
        {
            _users[user.Name] = user;
            user.SetMediator(this);
        }

        if (!_channels.ContainsKey(channel))
        {
            _channels[channel] = new List<User>();
            Console.WriteLine($"[System]: Канал {channel} был создан.");
        }

        if (!_channels[channel].Contains(user))
        {
            _channels[channel].Add(user);
            string joinMessage = $"[System -> {channel}]: Пользователь '{user.Name}' присоединился.";
            NotifyChannel(channel, null, joinMessage);
            user.Receive($"Вы присоединились к каналу {channel}.");
        }
    }

    public void UnregisterUser(User user, string channel)
    {
        if (_channels.ContainsKey(channel) && _channels[channel].Contains(user))
        {
            _channels[channel].Remove(user);
            string leaveMessage = $"[System -> {channel}]: Пользователь '{user.Name}' покинул чат.";
            NotifyChannel(channel, null, leaveMessage);
        }
    }

    public void SendChannelMessage(User sender, string channel, string message)
    {
        if (sender.IsBlocked)
        {
            sender.Receive("[Error]: Вы заблокированы и не можете отправлять сообщения.");
            return;
        }

        if (!_channels.ContainsKey(channel))
        {
            sender.Receive($"[Error]: Канала {channel} не существует.");
            return;
        }

        if (!_channels[channel].Contains(sender))
        {
            sender.Receive($"[Error]: Вы не состоите в канале {channel}.");
            return;
        }

        string formattedMessage = $"[{channel}] {sender.Name}: {message}";
        NotifyChannel(channel, sender, formattedMessage);
    }
    
    public void SendPrivateMessage(User sender, string recipientName, string message)
    {
        if (_users.TryGetValue(recipientName, out User recipient))
        {
            if (recipient == sender)
            {
                sender.Receive("[Error]: Нельзя отправить личное сообщение самому себе.");
                return;
            }
            recipient.Receive($"[Private from {sender.Name}]: {message}");
        }
        else
        {
            sender.Receive($"[Error]: Пользователь с именем '{recipientName}' не найден.");
        }
    }
    
    public void BanUser(AdminUser admin, string userNameToBan, string channel)
    {
        if(!_channels.ContainsKey(channel) || !_channels[channel].Contains(admin))
        {
            admin.Receive($"[Error]: У вас нет прав администратора в канале {channel}");
            return;
        }

        if (_users.TryGetValue(userNameToBan, out User userToBan))
        {
            userToBan.IsBlocked = true;
            NotifyChannel(channel, null, $"[System -> {channel}]: {admin.Name} заблокировал пользователя {userToBan.Name}.");
        }
    }
}


public class MediatorChatDemo
{
    public static void Main(string[] args)
    {
        IMediator mediator = new ChannelMediator();

        User user1 = new ChatUser("user1");
        User user2 = new ChatUser("user2");
        User user3 = new ChatUser("user3");
        AdminUser admin = new AdminUser("Admin");

        mediator.RegisterUser(admin, "general");
        mediator.RegisterUser(admin, "dev");
        mediator.RegisterUser(user1, "general");
        mediator.RegisterUser(user2, "general");
        mediator.RegisterUser(user3, "dev");
        

        Console.WriteLine("\n--- Общение в канале 'general' ---");
        user1.SendToChannel("general", "Всем привет!");
        user2.SendToChannel("general", "Привет");

        Console.WriteLine("\n--- Общение в канале 'dev' ---");
        user3.SendToChannel("dev", "Кто-нибудь может помочь с багом?");
        admin.SendToChannel("dev", "Да, сейчас посмотрю.");

        Console.WriteLine("\n--- Тест приватных сообщений ---");
        user1.SendPrivate("user2", "Спасибо за помощь вчера!");

        Console.WriteLine("\n--- Тест обработки ошибок ---");
        user1.SendToChannel("dev", "Я тут?"); 
        user2.SendToChannel("random", "Есть кто живой?");

        Console.WriteLine("\n--- Тест админ-команд ---");
        user2.SendToChannel("general", "Это сообщение нарушает правила.");
        admin.BanUser("user2", "general");
        user2.SendToChannel("general", "Я еще здесь?");
    }
}