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

    // Remove and return the top node
    // O(1)
    public Node<T>? Pop()
    {
        if (top == null)
            return null;

        Node<T> temp = top;
        top = top.Next;
        temp.Next = null;
        height--;

        return temp;
    }

    // Return the top node without removing it
    // O(1)
    public Node<T>? Peek()
    {
        return top;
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