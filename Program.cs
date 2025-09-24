    public class Person
    {
        public string Name { get; set; }
        public int Age { get; set; }
    }

    public class Program
    {
        delegate int ComparisonDelegate(Person p1, Person p2);
        static void Main(string[] args)
        {
            List<Person> pearsons = new List<Person>()
            {
                new Person() { Name = "John", Age = 25 },
                new Person() { Name = "Alice", Age = 30 },
                new Person() { Name = "Bob", Age = 20 }
            };
            ComparisonDelegate comparisonByName = (p1, p2) => p1.Name.CompareTo(p2.Name);
            ComparisonDelegate comparisonByAge = (p1, p2) => p1.Age.CompareTo(p2.Age);
            Console.WriteLine("Sorting by Name:");
            SortAndPrint(pearsons, comparisonByName);
            Console.WriteLine("\nSorting by Age:");
            SortAndPrint(pearsons, comparisonByAge);
        }

        static void SortAndPrint(List<Person> pearsons, ComparisonDelegate comparison)
        {
            var sortedList = pearsons.OrderBy(p => p, Comparer<Person>.Create((p1, p2) => comparison(p1, p2))).ToList();
            foreach (var pearson in sortedList)
            {
                Console.WriteLine($"Name: {pearson.Name}, Age: {pearson.Age}");
            }
        }
    }