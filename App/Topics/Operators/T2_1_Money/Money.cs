namespace App.Topics.Operators.T2_1_Money;

public struct Money : IEquatable<Money>
{
    public string Currency { get; }
    public long Amount { get; }

    public Money(string currency, long amount)
    {
        if (string.IsNullOrWhiteSpace(currency))
            throw new ArgumentException("Currency cannot be null or empty", nameof(currency));

        Currency = currency.ToUpperInvariant();
        Amount = amount;
    }

    public bool Equals(Money other)
    {
        return Currency == other.Currency && Amount == other.Amount;
    }

    public override bool Equals(object? obj)
    {
        return obj is Money other && Equals(other);
    }

    public override int GetHashCode()
    {
        unchecked
        {
            int hash = 17;
            hash = hash * 23 + Currency.GetHashCode();
            hash = hash * 23 + Amount.GetHashCode();
            return hash;
        }
    }

    public static bool operator ==(Money left, Money right)
    {
        return left.Equals(right);
    }

    public static bool operator !=(Money left, Money right)
    {
        return !left.Equals(right);
    }

    public static Money operator +(Money left, Money right)
    {
        if (left.Currency != right.Currency)
            throw new ArgumentException("Cannot add money with different currencies");

        return new Money(left.Currency, left.Amount + right.Amount);
    }

    public static Money operator -(Money left, Money right)
    {
        if (left.Currency != right.Currency)
            throw new ArgumentException("Cannot subtract money with different currencies");

        return new Money(left.Currency, left.Amount - right.Amount);
    }

    public static Money operator ++(Money money)
    {
        return new Money(money.Currency, money.Amount + 1);
    }

    public static Money operator --(Money money)
    {
        return new Money(money.Currency, money.Amount - 1);
    }

    public static Money operator *(Money money, int scalar)
    {
        return new Money(money.Currency, money.Amount * scalar);
    }

    public static Money operator *(int scalar, Money money)
    {
        return money * scalar;
    }

    public static Money operator /(Money money, int scalar)
    {
        if (scalar == 0)
            throw new DivideByZeroException("Division by zero is not allowed");

        return new Money(money.Currency, money.Amount / scalar);
    }

    public static Money operator %(Money money, int scalar)
    {
        if (scalar == 0)
            throw new DivideByZeroException("Modulo by zero is not allowed");

        return new Money(money.Currency, money.Amount % scalar);
    }

    public override string ToString()
    {
        return $"{Amount} {Currency}";
    }
}