using LibAnimal;
using System;
using System.Xml.Linq;
using System.Xml.Serialization;

class Program
{
    static void Main()
    {
        Pig pig = new("Swetzerland", "Piggie", "No", "StupidPig");
        XDocument doc = new();
        XmlSerializer xmlSerializer = new XmlSerializer(typeof(Pig));
        //xmlSerializer.Serialize(doc, pig);
        using (FileStream fs = new FileStream("pig.xml", FileMode.OpenOrCreate))
        {
            xmlSerializer.Serialize(fs, pig);

            //Console.WriteLine("Object has been serialized");
        }
        XmlSerializer xmlSerializer2 = new XmlSerializer(typeof(Animal));
        using (FileStream fs = new FileStream("pig.xml", FileMode.OpenOrCreate))
        {
            Animal? animal = xmlSerializer.Deserialize(fs) as Animal;
            Console.WriteLine(animal);
        }
    }
}