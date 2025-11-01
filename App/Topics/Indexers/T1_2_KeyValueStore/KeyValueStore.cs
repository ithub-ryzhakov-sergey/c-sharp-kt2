namespace App.Topics.Indexers.T1_2_KeyValueStore;

public class KeyValueStore
{
    private readonly Dictionary<int, string> _intDictionary = new();
    private readonly Dictionary<string, string> _stringDictionary = new();

    public string this[int key]
    {
        get
        {
            if (_intDictionary.TryGetValue(key, out var value))
                return value;
            throw new KeyNotFoundException();
        }
        set => _intDictionary[key] = value;
    }

    public string this[string key]
    {
        get
        {
            if (key == null)
                throw new ArgumentNullException(nameof(key));

            if (_stringDictionary.TryGetValue(key, out var value))
                return value;
            throw new KeyNotFoundException();
        }
        set
        {
            if (key == null)
                throw new ArgumentNullException(nameof(key));

            _stringDictionary[key] = value;
        }
    }
}

public struct VersionLite : IComparable<VersionLite>, IEquatable<VersionLite>
{
    public int Major { get; }
    public int Minor { get; }
    public int Patch { get; }

    public VersionLite(int major, int minor, int patch)
    {
        Major = major;
        Minor = minor;
        Patch = patch;
    }

    public bool Equals(VersionLite other)
    {
        return Major == other.Major && Minor == other.Minor && Patch == other.Patch;
    }

    public override bool Equals(object? obj)
    {
        return obj is VersionLite other && Equals(other);
    }

    public override int GetHashCode()
    {
        unchecked
        {
            int hash = 17;
            hash = hash * 23 + Major.GetHashCode();
            hash = hash * 23 + Minor.GetHashCode();
            hash = hash * 23 + Patch.GetHashCode();
            return hash;
        }
    }

    public int CompareTo(VersionLite other)
    {
        int majorComparison = Major.CompareTo(other.Major);
        if (majorComparison != 0) return majorComparison;

        int minorComparison = Minor.CompareTo(other.Minor);
        if (minorComparison != 0) return minorComparison;

        return Patch.CompareTo(other.Patch);
    }

    public static bool operator ==(VersionLite left, VersionLite right)
    {
        return left.Equals(right);
    }

    public static bool operator !=(VersionLite left, VersionLite right)
    {
        return !left.Equals(right);
    }

    public static bool operator <(VersionLite left, VersionLite right)
    {
        return left.CompareTo(right) < 0;
    }

    public static bool operator >(VersionLite left, VersionLite right)
    {
        return left.CompareTo(right) > 0;
    }

    public static bool operator <=(VersionLite left, VersionLite right)
    {
        return left.CompareTo(right) <= 0;
    }

    public static bool operator >=(VersionLite left, VersionLite right)
    {
        return left.CompareTo(right) >= 0;
    }

    public override string ToString()
    {
        return $"{Major}.{Minor}.{Patch}";
    }
}