namespace Tasks;

public class PasswordManager
{
    // TODO: приватный конструктор и static-поле instance для Singleton
    private static PasswordManager? _instance;

    // TODO: приватное поле Dictionary<string, string> storage;
    private readonly Dictionary<string, string> _storage;

    // TODO: public static PasswordManager Instance { get; }
    public static PasswordManager Instance
    {
        get
        {
            _instance ??= new PasswordManager();
            return _instance;
        }
    }

    //приватный конструктор для Singleton
    private PasswordManager()
    {
        _storage = new Dictionary<string, string>();
    }

    public void AddOrUpdate(string key, string password)
    {
        /* TODO:
        * 1. Если key или password == null/пустая строка — бросить ArgumentException
        * 2. Иначе сохранить/обновить в словарь хранилище.
        */

        if (string.IsNullOrEmpty(key))
            throw new ArgumentException("Key can't be null or empty", nameof(key));

        if (string.IsNullOrEmpty(password))
            throw new ArgumentException("Password can't be null or empty", nameof(password));

        _storage[key] = password;
    }

    public string GetPassword(string key)
    {
        /* TODO:
        * 1. Если key == null/пустая строка — бросить ArgumentException
        * 2. Если в словаре нет такого ключа — бросить KeyNotFoundException
        * 3. Иначе вернуть соответствующий пароль
        */

        if (string.IsNullOrEmpty(key))
            throw new ArgumentException("Key can't be null or empty", nameof(key));

        if (!_storage.ContainsKey(key))
            throw new KeyNotFoundException($"Key '{key}' not found in password storage");

        return _storage[key];
        }
    }