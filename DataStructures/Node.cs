// Shared between Queue and Stack  
using System.Diagnostics.CodeAnalysis;

namespace ERCheckIn.DataStructures;

public class Node<T>    // Can hold any data type
{
    public T Value;
    public Node<T>? Next;

    public Node(T value)
    {
        Value = value;
        Next = null;
    }
}