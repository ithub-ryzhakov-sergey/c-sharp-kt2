// Topic: Operators — T2.2 VersionLite (relational operators)
// Задача: реализовать сравнение версий по лексикографическому порядку: (Major, Minor, Patch).
// Требования:
// - Публичные только для чтения свойства: int Major, Minor, Patch; задать через конструктор.
// - Реализовать IComparable<VersionLite> и операторы <, >, <=, >=.
// - Сравнение: сначала Major, затем Minor, затем Patch.
// - Конструктор должен проверять, что значения не отрицательные; иначе ArgumentOutOfRangeException.

namespace App.Topics.Operators.T2_2_VersionLite;

public class VersionLite : IComparable<VersionLite>
{
    public int Major { get; }
    public int Minor { get; }
    public int Patch { get; }

    public VersionLite(int major, int minor, int patch)
    {
        if (major < 0)
            throw new ArgumentOutOfRangeException(nameof(major), "Major version cannot be negative."); // meow
        if (minor < 0)
            throw new ArgumentOutOfRangeException(nameof(minor), "Minor version cannot be negative.");
        if (patch < 0)
            throw new ArgumentOutOfRangeException(nameof(patch), "Patch version cannot be negative.");

        Major = major;
        Minor = minor;
        Patch = patch;
    }

    // Реализация IComparable<VersionLite>
    public int CompareTo(VersionLite? other)
    {
        if (other is null)
            return 1; // Любая версия больше null

        if (Major != other.Major)
            return Major.CompareTo(other.Major);
        if (Minor != other.Minor)
            return Minor.CompareTo(other.Minor);

        return Patch.CompareTo(other.Patch);
    }

    // Операторы сравнения
    public static bool operator <(VersionLite left, VersionLite right)
    {
        if (left is null)
            return right is not null;

        return left.CompareTo(right) < 0;
    }

    public static bool operator >(VersionLite left, VersionLite right)
    {
        if (left is null)
            return false;

        return left.CompareTo(right) > 0;
    }

    public static bool operator <=(VersionLite left, VersionLite right)
    {
        if (left is null)
            return true;

        return left.CompareTo(right) <= 0;
    }

    public static bool operator >=(VersionLite left, VersionLite right)
    {
        if (left is null)
            return right is null;

        return left.CompareTo(right) >= 0;
    }

    // Операторы равенства 
    public static bool operator ==(VersionLite left, VersionLite right)
    {
        if (left is null)
            return right is null;

        return left.Equals(right);
    }

    public static bool operator !=(VersionLite left, VersionLite right)
    {
        return !(left == right);
    }

    //  Equals и GetHashCode для корректной работы оп.равенства
    public override bool Equals(object? obj)
    {
        return obj is VersionLite other &&
               Major == other.Major &&
               Minor == other.Minor &&
               Patch == other.Patch;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Major, Minor, Patch);
    }
}