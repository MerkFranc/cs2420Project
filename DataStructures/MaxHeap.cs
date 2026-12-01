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

    


}