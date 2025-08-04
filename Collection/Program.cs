// create custom collection of cities  where Usyk has fought

using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Globalization;
using System.Linq;


namespace Collection
{
    public class Node<TKey, TValue>
    { 
        
        public TKey Key { get; set; }
        public TValue Value { get; set; }
        public Node<TKey, TValue>? Next { get; set; }
        public Node<TKey, TValue>? Previous { get; set; }
        
        public Node(TKey key, TValue value)
        {
            Key = key;
            Value = value;
        }
        
        
    }
    
    
    

    public class LinkedList<TKey, TValue> : IEnumerable<Node<TKey, TValue>> 
    {
        public Node<TKey, TValue>? First { get; set; }
        public int Count { get; set; }
        
        public void Add(TKey key, TValue value)
        {
            var newNode = new Node<TKey, TValue>(key, value);
            if (First is null)
            {
                First = newNode;;
            }
            else
            {
                newNode.Next = First;
                First.Previous = newNode;
                First = newNode;
            }
            Count++;
        }
        
        
        public IEnumerator<Node<TKey, TValue>> GetEnumerator()
        {
            var current = First;
            
            while (current != null)
            {
                yield return current;
                current = current.Next;
            }
        }
        
        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
        
        
    }
    
    
   
    

    class Program
    {
        static void Main(string[] args)
        {
            
            
            var cities = new LinkedList<(string, string),string>();
            cities.Add(("2013","Kyiv"), "Ukraine");
            cities.Add(("2013","Brovary"), "Ukraine");
            cities.Add(("2014","Oberhausen"), "Germany");
            cities.Add(("2014","Odesa"), "Ukraine");
            cities.Add(("2014","Kyiv"), "Ukraine");
            cities.Add(("2015","Kyiv"), "Ukraine");
            cities.Add(("2016","Gdansk"), "Poland");
            cities.Add(("2016","Inglewood, CA"), "USA");
            cities.Add(("2017","Oxon Hill, MD"), "USA");
            cities.Add(("2017","Berlin"), "Germany");
            cities.Add(("2018","Riga"), "Latvia");
            cities.Add(("2018","Manchester"), "United Kingdom");
            cities.Add(("2019","Chicago, IL"), "USA");
            cities.Add(("2020","London"), "UK");
            cities.Add(("2021","London"), "UK");
            cities.Add(("2022","Jeddah"), "Saudi Arabia");
            cities.Add(("2023","Wrocław"), "Poland");
            cities.Add(("2024","Riyadh"), "Saudi Arabia");
            cities.Add(("2025","London"), "UK");  
            
            Console.WriteLine("Cities where Usyk has fought:");
            Console.WriteLine("Enter the name of the city to search for:");
            string inputCity = Console.ReadLine();

            var  result = cities.Where(x => x.Key.Item2 == inputCity);
            foreach (var city in result)
            {
                Console.WriteLine($"{city.Key.Item1}, {city.Key.Item2}:{city.Value}");
            }
            
            
        }
    }
}