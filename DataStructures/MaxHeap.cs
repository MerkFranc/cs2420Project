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

        return a.CheckInTime < b.CheckInTime;
    }

    public void Insert(Patient patient)
    {
        heap.Add(patient);
        BubbleUp(heap.Count - 1);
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

    public bool IsEmpty()
    {
        return heap.Count == 0;
    }

    public int GetLength()
    {
        return heap.Count;
    }
}