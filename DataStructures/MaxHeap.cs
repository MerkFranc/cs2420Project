// Francisco
using ERCheckIn.Models;

namespace ERCheckIn.DataStructures;

public class MaxHeap
{
    private List<Patient> heap = new List<Patient>();

    private int Parent(int index)
    {
        return (index - 1) / 2;
    }

    private int LeftChild(int index)
    {
        return 2 * index + 1;
    }

    private int RightChild(int index)
    {
        return 2 * index + 2;
    }

    private void Swap(int a, int b)
    {
        Patient temp = heap[a];
        heap[a] = heap[b];
        heap[b] = temp;
    }

    // Determine which patient should be seen first
    private bool HigherPriority(Patient a, Patient b)
    {
        if (a.Priority != b.Priority)
            return a.Priority > b.Priority;

        if (a.CheckInTime != b.CheckInTime)
            return a.CheckInTime < b.CheckInTime;

        return a.CheckInSequence < b.CheckInSequence;
    }

    public void Insert(Patient patient)
    {
        heap.Add(patient);
        BubbleUp(heap.Count - 1);
    }

    // Remove a specific patient by ID
    // O(n)
    public bool Remove(string id)
    {
        for (int i = 0; i < heap.Count; i++)
        {
            if (heap[i].Id == id)
            {
                Swap(i, heap.Count - 1);
                heap.RemoveAt(heap.Count - 1);

                if (i < heap.Count)
                {
                    if (i > 0 && HigherPriority(heap[i], heap[Parent(i)]))
                        BubbleUp(i);
                    else
                        SinkDown(i);
                }
                
                return true;
            }
        }

        return false;
    }
    private void BubbleUp(int index)
    {
        while (index > 0 && HigherPriority(heap[index], heap[Parent(index)]))
        {
            int parent = Parent(index);
            Swap(index, parent);
            index = parent;
        }
    }

    public Patient? RemoveMax()
    {
        if (IsEmpty())
            return null;

        Patient patient = heap[0];

        Swap(0, heap.Count - 1);
        heap.RemoveAt(heap.Count - 1);

        if (!IsEmpty())
            SinkDown(0);

        return patient;
    }

    private void SinkDown(int index)
    {
        while (true)
        {
            int largest = index;
            int left = LeftChild(index);
            int right = RightChild(index);

            if (left < heap.Count && HigherPriority(heap[left], heap[largest]))
                largest = left;

            if (right < heap.Count && HigherPriority(heap[right], heap[largest]))
                largest = right;

            if (largest == index)
                break;

            Swap(index, largest);
            index = largest;
        }
    }

    public Patient? Peek()
    {
        return IsEmpty() ? null : heap[0];
    }

    // Returns a separate heap with the same patients, so it can be
    // emptied for printing without touching this one
    // O(n)
    public MaxHeap Copy()
    {
        MaxHeap copy = new MaxHeap();
        copy.heap = new List<Patient>(heap);
        return copy;
    }

    public bool IsEmpty()
    {
        return heap.Count == 0;
    }

    public int GetLength()
    {
        return heap.Count;
    }
}
