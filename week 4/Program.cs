using System.ComponentModel;
using System.Diagnostics;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Xml;
using Lecture4.Models;

public class Program{
    public float savingsAccount;
public List<Item> headphones = new List<Item>();
public List<Item> shoppingCart = new List<Item>();
    
    //array
    //Item[] headphones= new Item [3];
    //list

    
public Program()
{
    savingsAccount = 0.0f;
}
static void Main()
{

    Program program_ = new Program();
    program_.savingsAccount = 100;
    program_.headphones.Add(new Item("airpods", 25.99f, "Cool headphones that make you seem interesting!!!!"));
    program_.headphones.Add(new Item("dr. dre beats", 42.99f, "Cool headphones that work for listening!!!!"));
    program_.headphones.Add(new Item("hyper x", 64.99f, "Cool headphones that are nice!!!!"));
    while (true)
    {
        Console.WriteLine("1. Add products!");
        Console.WriteLine("2. Cart");
        int choice = int.Parse(Console.ReadLine());
        if (choice == 1)
        {
            for (int i = 0; i < program_.headphones.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {program_.headphones[i].name}");
            }
            Console.WriteLine("What is your choice???");
            choice = int.Parse(Console.ReadLine());


            if (choice == 1)
            {
                program_.shoppingCart.Add(program_.headphones[0]);
            }
            else if (choice == 2)
            {
                program_.shoppingCart.Add(program_.headphones[1]);
            }
            else if (choice == 3)
            {
                program_.shoppingCart.Add(program_.headphones[2]);
            }
        }
        else if (choice == 2)
        {
            for (int i = 0; i < program_.shoppingCart.Count; i++)
            {
                Console.WriteLine($"{program_.shoppingCart[i].name} | price {program_.shoppingCart[i].price}");
            }
        }
    }
}
}

