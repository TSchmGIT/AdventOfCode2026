namespace AdventOfCode.Core;

/// <summary>
/// A 2D vector of integers - a natural fit for coordinates in grids.
/// Int-based (unlike <see cref="System.Numerics.Vector2"/>), so equality
/// and indexing stay exact.
/// </summary>
public struct Vector2Int : IEquatable<Vector2Int>
{
    /// <summary>The horizontal component.</summary>
    public int X;

    /// <summary>The vertical component.</summary>
    public int Y;

    /// <summary>Creates a vector from its components.</summary>
    public Vector2Int(int x, int y) => (X, Y) = (x, y);

    /// <summary>Allows <c>var (x, y) = vector;</c>.</summary>
    public readonly void Deconstruct(out int x, out int y) => (x, y) = (X, Y);

    /// <summary>Component-wise addition.</summary>
    public static Vector2Int operator +(Vector2Int a, Vector2Int b) => new(a.X + b.X, a.Y + b.Y);

    /// <summary>Component-wise subtraction.</summary>
    public static Vector2Int operator -(Vector2Int a, Vector2Int b) => new(a.X - b.X, a.Y - b.Y);

    /// <summary>Negation.</summary>
    public static Vector2Int operator -(Vector2Int a) => new(-a.X, -a.Y);

    /// <summary>Component-wise multiplication by a scalar.</summary>
    public static Vector2Int operator *(Vector2Int a, int scalar) => new(a.X * scalar, a.Y * scalar);

    /// <summary>Component-wise multiplication by a scalar.</summary>
    public static Vector2Int operator *(int scalar, Vector2Int a) => new(a.X * scalar, a.Y * scalar);

    /// <summary>
    /// Component-wise integer division by a scalar, truncating toward zero
    /// (C# <c>int</c> division semantics: <c>-7 / 2 == -3</c>).
    /// </summary>
    public static Vector2Int operator /(Vector2Int a, int scalar) => new(a.X / scalar, a.Y / scalar);

    /// <summary>Exact component-wise equality.</summary>
    public readonly bool Equals(Vector2Int other) => X == other.X && Y == other.Y;

    /// <inheritdoc/>
    public override readonly bool Equals(object? obj) => obj is Vector2Int other && Equals(other);

    /// <inheritdoc/>
    public override readonly int GetHashCode() => HashCode.Combine(X, Y);

    /// <summary>Exact component-wise equality.</summary>
    public static bool operator ==(Vector2Int left, Vector2Int right) => left.Equals(right);

    /// <summary>Exact component-wise inequality.</summary>
    public static bool operator !=(Vector2Int left, Vector2Int right) => !left.Equals(right);

    /// <inheritdoc/>
    public override readonly string ToString() => $"({X}, {Y})";
}
