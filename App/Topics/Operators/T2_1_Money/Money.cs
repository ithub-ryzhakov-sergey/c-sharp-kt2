// Topic: Operators — T2.1 Money (==, !=, Equals/GetHashCode)
// Задача: реализовать value object для денег.
// Требования:
// - Поля: string Currency (например, "RUB", "USD"), long Amount (в минимальных единицах: копейки/центы).
// - Конструктор Money(string currency, long amount) — должен проверять currency на null/пустую строку.
// - Реализовать IEquatable<Money>, переопределить Equals(object), GetHashCode, операторы == и !=.
// - Деньги равны только если совпадают и валюта, и сумма.
// Подсказка: подумайте о нормализации регистра Currency (например, ToUpperInvariant) — оговорено в тестах.

namespace App.Topics.Operators.T2_1_Money;

public struct Money : IEquatable<Money>
{
    public string Currency { get; }
    public long Amount { get; }

    public Money(string currency, long amount)
    {
        if (string.IsNullOrWhiteSpace(currency))
            throw new ArgumentException("Currency cannot be null or empty.", nameof(currency));

        Currency = currency.ToUpperInvariant();
        Amount = amount;
    }

    // Операторы равенства
    public static bool operator ==(Money left, Money right)
    {
        return left.Equals(right);
    }

    public static bool operator !=(Money left, Money right)
    {
        return !(left == right);
    }

    // IEquatable<Money>
    public bool Equals(Money other)
    {
        return Currency == other.Currency && Amount == other.Amount;
    }

    // Переопределение Equals и GetHashCode
    public override bool Equals(object? obj)
    {
        return obj is Money other && Equals(other);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Currency, Amount);
    }

    // Арифметические операторы
    public static Money operator +(Money left, Money right)
    {
        if (left.Currency != right.Currency)
            throw new ArgumentException("Cannot add money with different currencies.");

        return new Money(left.Currency, left.Amount + right.Amount);
    }

    public static Money operator -(Money left, Money right)
    {
        if (left.Currency != right.Currency)
            throw new ArgumentException("Cannot subtract money with different currencies.");

        return new Money(left.Currency, left.Amount - right.Amount);
    }

    // Инкремент/декремент
    public static Money operator ++(Money money)
    {
        return new Money(money.Currency, money.Amount + 1);
    }

    public static Money operator --(Money money)
    {
        return new Money(money.Currency, money.Amount - 1);
    }

    // Умножение
    public static Money operator *(Money money, int multiplier)
    {
        return new Money(money.Currency, money.Amount * multiplier);
    }

    public static Money operator *(int multiplier, Money money)
    {
        return money * multiplier;
    }

    // Деление и остаток от деления
    public static Money operator /(Money money, int divisor)
    {
        if (divisor == 0)
            throw new DivideByZeroException("Division by zero is not allowed.");

        return new Money(money.Currency, money.Amount / divisor);
    }

    public static Money operator %(Money money, int divisor)
    {
        if (divisor == 0)
            throw new DivideByZeroException("Modulo by zero is not allowed.");

        return new Money(money.Currency, money.Amount % divisor);
    }
}