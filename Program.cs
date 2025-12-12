// See https://aka.ms/new-console-template for more information
using System;
using System.Reflection;

class Person
{
    public string Name { get; set; }
    public int Age { get; set; }
}

class Program
{
    static void Main()
    {
        // 正常创建对象
        Person person = new Person
        {
            Name = "Tom",
            Age = 18
        };

        // 1. 获取类型
        Type type = person.GetType();

        // 2. 获取属性信息
        PropertyInfo nameProperty = type.GetProperty("Name");
        PropertyInfo ageProperty = type.GetProperty("Age");

        // 3. 通过反射读取属性值
        object nameValue = nameProperty.GetValue(person);
        object ageValue = ageProperty.GetValue(person);

        Console.WriteLine($"Name = {nameValue}");
        Console.WriteLine($"Age = {ageValue}");
    }
}
