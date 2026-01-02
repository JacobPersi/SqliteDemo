using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json;

namespace SqliteDemo.Database.Entities.Abstract;

public abstract class JsonEntity<TData>
{
    public string JsonValue
    {
        get
        {
            return JsonSerializer.Serialize(_value);
        }
        set
        {
            _value = JsonSerializer.Deserialize<TData>(value);
        }
    }

    [NotMapped]
    public TData Value
    {
        get
        {
            if (_value == null && String.IsNullOrWhiteSpace(JsonValue) == false)
                _value = JsonSerializer.Deserialize<TData>(JsonValue);

            if (_value == null)
                throw new InvalidDataException($"{nameof(JsonEntity<TData>)}[{GetType().Name}] has null Value - this should never happen!");

            return _value;
        }
        set
        {
            _value = value;
        }
    }

    [NotMapped]
    private TData? _value;

}
