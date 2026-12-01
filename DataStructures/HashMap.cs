// Adian
using System;
using System.Collections.Generic;
namespace ERCheckIn.DataStructures;
public class HashMap<T>
{
    private readonly int size = 7;
    private HashNode?[] dataMap;
    private int count = 0;

    public HashMap()
    {
        dataMap = new HashNode[size];
    }

    private class HashNode
    {
        public string Key;
        public T Value;
        public HashNode? Next;

        public HashNode(string key, T value)
        {
            Key = key;
            Value = value;
        }
    }

    // Adds character values in key and uses remainder to find index
    // O(k) k = key length
    private int Hash(string key)
    {
        int total = 0;

        foreach (char letter in key)
        {
            total += letter;
        }

        return total % dataMap.Length;
    }

    // Updates value if key is in array
    //Doubles array when load factor > 75%
    // O(1) amortied average, O(n) worst case
    public void Set(string key, T value)
    {
        int index = Hash(key);
        HashNode? temp = dataMap[index];

        if (temp == null)
        {
            dataMap[index] = new HashNode(key, value);
        }
        else
        {
            while (true)
            {
                if (temp.Key.Equals(key))
                {
                    temp.Value = value;
                    return;
                }

                if (temp.Next == null)
                {
                    break;
                }

                temp = temp.Next;
            }

            temp.Next = new HashNode(key, value);
        }

        count++;
        if (count > dataMap.Length * .75)
        {
            Resize();
        }
    }

    // Doubles array and recalculates each nodes index and moves it
    // O(n)
    private void Resize()
    {
        HashNode?[] oldMap = dataMap;
        dataMap = new HashNode?[oldMap.Length * 2];

        for (int i = 0; i < oldMap.Length; i++)
        {
            HashNode? temp = oldMap[i];
            while (temp != null)
            {
                HashNode? next = temp.Next;
                int index = Hash(temp.Key);
                temp.Next = dataMap[index];
                dataMap[index] = temp;
                temp = next;
            }
        }
    }

    // Searches chain for key and returns value, throws exception if key not found
    // O(1) average, O(n) worst case
    public T Get(string key)
    {
        int index = Hash(key);
        HashNode? temp = dataMap[index];

        while (temp != null)
        {
            if (temp.Key.Equals(key))
            {
                return temp.Value;
            }

            temp = temp.Next;
        }

        throw new KeyNotFoundException($"Key '{key}' not found.");
    }

    // Visits each node and collects the key
    // O(s + n) s = slots, n = entries
    public List<string> Keys()
    {
        var allKeys = new List<string>();
        for (int i = 0; i < dataMap.Length; i++)
        {
            HashNode? temp = dataMap[i];
            while (temp != null)
            {
                allKeys.Add(temp.Key);
                temp = temp.Next;
            }
        }

        return allKeys;
    }

    // Removes entry with a key given by user. Returns false if missing key
    // O(1) average, O(n) worst case
    public bool Remove(string key)
    {
        int index = Hash(key);
        HashNode? temp = dataMap[index];
        HashNode? previous = null;

        while (temp != null)
        {
            if (temp.Key.Equals(key))
            {
                if (previous == null)
                {
                    dataMap[index] = temp.Next;
                }
                else
                {
                    previous.Next = temp.Next;
                }

                count--;
                return true;
            }

            previous = temp;
            temp = temp.Next;
        }

        return false;
    }
}