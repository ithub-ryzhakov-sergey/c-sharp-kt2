namespace App.Topics.Indexers.T1_2_KeyValueStore;

public class KeyValueStore
{
    private readonly Dictionary<int, string> _storeById;
    private readonly Dictionary<string, string> _storeByKey;
    private readonly Dictionary<int, string> _keyById;
    private readonly Dictionary<string, int> _idByKey;
    private int _nextId;

    public KeyValueStore()
    {
        _storeById = new Dictionary<int, string>();
        _storeByKey = new Dictionary<string, string>();
        _keyById = new Dictionary<int, string>();
        _idByKey = new Dictionary<string, int>();
        _nextId = 1;
    }

    public KeyValueStore(int capacity)
    {
        _storeById = new Dictionary<int, string>(capacity);
        _storeByKey = new Dictionary<string, string>(capacity);
        _keyById = new Dictionary<int, string>(capacity);
        _idByKey = new Dictionary<string, int>(capacity);
        _nextId = 1;
    }

    // Индексатор по int id
    public string this[int id]
    {
        get
        {
            if (_storeById.TryGetValue(id, out string value))
                return value;

            throw new KeyNotFoundException($"Key with ID '{id}' not found in the store.");
        }
        set
        {
            if (value == null)
                throw new ArgumentNullException(nameof(value), "Value cannot be null");

            if (_storeById.ContainsKey(id))
            {
                // Обновление существующей записи
                _storeById[id] = value;
                if (_keyById.TryGetValue(id, out string key))
                {
                    _storeByKey[key] = value;
                }
            }
            else
            {
                // Добавление новой записи только по ID (без строкового ключа)
                _storeById[id] = value;
            }
        }
    }

    // Индексатор по string key
    public string this[string key]
    {
        get
        {
            if (key == null)
                throw new ArgumentNullException(nameof(key), "Key cannot be null");

            if (_storeByKey.TryGetValue(key, out string value))
                return value;

            throw new KeyNotFoundException($"Key '{key}' not found in the store.");
        }
        set
        {
            if (key == null)
                throw new ArgumentNullException(nameof(key), "Key cannot be null");

            if (value == null)
                throw new ArgumentNullException(nameof(value), "Value cannot be null");

            if (_storeByKey.ContainsKey(key))
            {
                // Обновление существующей записи
                _storeByKey[key] = value;
                if (_idByKey.TryGetValue(key, out int id))
                {
                    _storeById[id] = value;
                }
            }
            else
            {
                // Добавление новой записи
                int id = _nextId++;
                _storeByKey[key] = value;
                _storeById[id] = value;
                _keyById[id] = key;
                _idByKey[key] = id;
            }
        }
    }

    // Свойства для получения информации о хранилище
    public int Count => _storeByKey.Count;
    public IReadOnlyCollection<int> Ids => _storeById.Keys;
    public IReadOnlyCollection<string> Keys => _storeByKey.Keys;

    // Методы для проверки существования
    public bool ContainsId(int id) => _storeById.ContainsKey(id);
    public bool ContainsKey(string key) => key != null && _storeByKey.ContainsKey(key);

    // Метод для получения ID по ключу
    public int? GetIdByKey(string key)
    {
        if (key == null)
            throw new ArgumentNullException(nameof(key));

        return _idByKey.TryGetValue(key, out int id) ? id : (int?)null;
    }

    // Метод для получения ключа по ID
    public string GetKeyById(int id)
    {
        return _keyById.TryGetValue(id, out string key) ? key : null;
    }

    // Метод для удаления по ключу
    public bool RemoveByKey(string key)
    {
        if (key == null)
            throw new ArgumentNullException(nameof(key));

        if (_idByKey.TryGetValue(key, out int id))
        {
            _storeByKey.Remove(key);
            _storeById.Remove(id);
            _keyById.Remove(id);
            _idByKey.Remove(key);
            return true;
        }
        return false;
    }

    // Метод для удаления по ID
    public bool RemoveById(int id)
    {
        if (_keyById.TryGetValue(id, out string key))
        {
            _storeById.Remove(id);
            _storeByKey.Remove(key);
            _keyById.Remove(id);
            _idByKey.Remove(key);
            return true;
        }
        return false;
    }

    // Метод для очистки хранилища
    public void Clear()
    {
        _storeById.Clear();
        _storeByKey.Clear();
        _keyById.Clear();
        _idByKey.Clear();
        _nextId = 1;
    }

    public override string ToString()
    {
        return $"KeyValueStore: {Count} items (Next ID: {_nextId})";
    }
}
