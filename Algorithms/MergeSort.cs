using ERCheckIn.Models;

namespace ERCheckIn.Algorithms;

// O(n log n)
public class MergeSort
{
    // Sort the entire array.
    public static void Sort(Patient[] patients)
    {
        Sort(patients, 0, patients.Length - 1);
    }

    // Recursively divide the array.
    private static void Sort(Patient[] patients, int left, int right)
    {
        if (left >= right)
            return;

        int mid = (left + right) / 2;

        Sort(patients, left, mid);
        Sort(patients, mid + 1, right);

        Merge(patients, left, mid, right);
    }

    // Merge two sorted sections.
    private static void Merge(Patient[] patients, int left, int mid, int right)
    {
        int n1 = mid - left + 1;
        int n2 = right - mid;

        Patient[] L = new Patient[n1];
        Patient[] R = new Patient[n2];

        for (int i = 0; i < n1; i++)
            L[i] = patients[left + i];

        for (int j = 0; j < n2; j++)
            R[j] = patients[mid + 1 + j];

        int a = 0;
        int b = 0;
        int k = left;

        while (a < n1 && b < n2)
        {
            if (L[a].WaitMinutes <= R[b].WaitMinutes)
            {
                patients[k] = L[a];
                a++;
            }
            else
            {
                patients[k] = R[b];
                b++;
            }

            k++;
        }

        // Copy remaining left elements.
        while (a < n1)
        {
            patients[k] = L[a];
            a++;
            k++;
        }

        // Copy remaining right elements.
        while (b < n2)
        {
            patients[k] = R[b];
            b++;
            k++;
        }
    }
}