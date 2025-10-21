// Topic: Indexers — T1.2 KeyValueStore (overload by parameter type)
// Задача: реализовать класс со СВЯЗАННЫМИ индексаторами по int и string.
// Требования:
// - Индексатор this[int id] и this[string key] возвращают/устанавливают string значение.
// - get: если ключ/ид неизвестен — бросать KeyNotFoundException.
// - set: если ключ/ид отсутствует — добавить; если есть — заменить значение.
// - null-ключи/строки: при попытке доступа по null string — бросать ArgumentNullException.
// Примечание: цель — понять перегрузку индексаторов по разным типам параметров.

namespace App.Topics.Indexers.T1_2_KeyValueStore;

public class KeyValueStore
{
    private readonly Dictionary<int, string> _byId = new();
    private readonly Dictionary<string, string> _byKey = new();

    // Индексатор по int id
    public string this[int id]
    {
        get
        {
            if (_byId.TryGetValue(id, out string? value))
                return value;
            throw new KeyNotFoundException($"Key with id '{id}' not found.");
        }
        set
        {
            _byId[id] = value ?? throw new ArgumentNullException(nameof(value));
        }
    }

    // Индексатор по string key
    public string this[string key]
    {
        get
        {
            if (key == null)
                throw new ArgumentNullException(nameof(key));
            if (_byKey.TryGetValue(key, out string? value))
                return value;
            throw new KeyNotFoundException($"Key '{key}' not found.");
        }
        set
        {
            if (key == null)
                throw new ArgumentNullException(nameof(key));
            _byKey[key] = value ?? throw new ArgumentNullException(nameof(value));
        }
    }
}