using DZ.atributes;
namespace DZ.classes
{
    [DeveloperInfo(developerName: "Питон Компилятович", developmentDate: "2025-12-06")]
    [DeveloperInfo(developerName: "Запятыня Тернарновна", developmentDate: "2023-05-26")]
    public sealed class Rational
{
    private long numerator;
    private long denominator;

    public Rational(long numerator, long denominator)
    {
        if (denominator == 0)
            throw new ArgumentException("Знаменатель не может быть равен нулю");

        // Приводим знак к числителю и уменьшаем дробь
        long sign = Math.Sign(denominator);
        this.numerator = numerator * sign;
        this.denominator = Math.Abs(denominator);
        Reduce();
    }

    private void Reduce()
    {
        long gcd = gCd(this.numerator, this.denominator);
        numerator /= gcd;
        denominator /= gcd;
    }

    private static long gCd(long a, long b)
    {
        while (b != 0)
        {
            long temp = b;
            b = a % b;
            a = temp;
        }
        return a;
    }

    public override string ToString() => (this.denominator == 1) ? $"{this.numerator}" : $"{this.numerator}/{this.denominator}";

    public static Rational operator +(Rational r1, Rational r2)
    {
        return new Rational(
            r1.numerator * r2.denominator + r2.numerator * r1.denominator,
            r1.denominator * r2.denominator
        );
    }

    public static Rational operator -(Rational r1, Rational r2)
    {
        return new Rational(
            r1.numerator * r2.denominator - r2.numerator * r1.denominator,
            r1.denominator * r2.denominator
        );
    }

    public static Rational operator *(Rational r1, Rational r2)
    {
        return new Rational(r1.numerator * r2.numerator, r1.denominator * r2.denominator);
    }

    public static Rational operator /(Rational r1, Rational r2)
    {
        if (r2.numerator == 0)
            throw new DivideByZeroException();
        return new Rational(r1.numerator * r2.denominator, r1.denominator * r2.numerator);
    }

    public static bool operator ==(Rational r1, Rational r2)
    {
        return ReferenceEquals(r1, null) || ReferenceEquals(r2, null)
               ? ReferenceEquals(r1, r2)
               : r1.numerator == r2.numerator && r1.denominator == r2.denominator;
    }

    public static bool operator !=(Rational r1, Rational r2) => !(r1 == r2);

    public override bool Equals(object obj) => obj is Rational rational && this == rational;

    public override int GetHashCode() => HashCode.Combine(numerator, denominator);
}

}
