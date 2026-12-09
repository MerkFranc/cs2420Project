// Adian
namespace ERCheckIn.DataStructures;

public class CheckInQueue<T>
{
    private Node<T>? first;
    private Node<T>? last;
    private int length;

    // Returns number of array items
    // O(1)
    public int GetLength()
    {
        return length;
    }

    // Adds new node to back
    // O(1)
    public void Enqueue(T value)
    {
        Node<T> newNode = new(value);

        if (last == null)
        {
            first = newNode;
        }
        else
        {
            last.Next = newNode;
        }

        last = newNode;
        length++;
    }

    // Returns first value without removing it, default (null) for empty queue
    // O(1)
    public T? Peek()
    {
        return first == null ? default : first.Value;
    }

    // Removes and returns first value, throws for empty queue
    // O(1)
    public T Dequeue()
    {
        if (first == null)
        {
            throw new InvalidOperationException("Queue is empty.");
        }

        Node<T> removed = first;
        first = removed.Next;
        removed.Next = null;

        if (first == null)
        {
            last = null;
        }

        length--;
        return removed.Value;
    }

    // Prints each value front to back
    // O(n)
    public void PrintQueue()
    {
        Node<T>? current = first;
        while (current != null)
        {
            Console.WriteLine(current.Value);
            current = current.Next;
        }
    }

    // Adds new value to front to restore patient place in line
    // O(1)
    public void AddToFront(T value)
    {
        Node<T> newNode = new(value);
        newNode.Next = first;
        first = newNode;

        if (last == null)
        {
            last = newNode;
        }

        length++;
    }

    // Returns last value without removing it, default (null) for empty queue
    // O(1)
    public T? PeekLast()
    {
        return last == null ? default : last.Value;
    }

    // Removes and returns last value, throws for empty queue
    // O(n)
    public T RemoveLast()
    {
        if (first == null || first == last)
        {
            return Dequeue();
        }

        Node<T> current = first;
        while (current.Next != null && current.Next != last)
        {
            current = current.Next;
        }

        Node<T> removed = last!;
        current.Next = null;
        last = current;
        length--;
        return removed.Value;
    }
}