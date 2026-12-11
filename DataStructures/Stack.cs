// Francisco
namespace ERCheckIn.DataStructures;
public class UndoStack<T>
{
    private Node<T>? top;
    private int height;

    public UndoStack()
    {   
        top = null;
        height = 0;   
    }

    // Add a value to the top
    // O(1)
    public void Push(T value)
    {
        Node<T> newNode = new Node<T>(value);

        newNode.Next = top;
        top = newNode;
        height++;
    }

    // Remove and return the top value, throws for empty stack
    // O(1)
    public T Pop()
    {
        if (top == null)
            throw new InvalidOperationException("Stack is empty.");

        // Make next Node the top Node
        Node<T> temp = top;
        top = top.Next;
        temp.Next = null;
        height--;

        return temp.Value;
    }

    // Return the top value without removing it, default (null) for empty stack
    // O(1)
    public T? Peek()
    {
        return top == null ? default : top.Value;
    }

    // O(1)
    public bool IsEmpty()
    {
        return height == 0;
    }

    // O(1)
    public int GetHeight()
    {
        return height;
    }

    // O(n)
    public void PrintStack()
    {
        Node<T>? current = top;

        while (current != null)
        {
            Console.WriteLine(current.Value);
            current = current.Next;
        }
    }
}