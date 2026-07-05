//1

//public delegate bool NumberCheck(int number);

//class Prove
//{
//    public NumberCheck IsEven = n => n % 2 == 0;
//    public NumberCheck IsOdd = n => n % 2 != 0;
//    public NumberCheck IsPositive = n => n > 0;
//    public NumberCheck IsNegative = n => n < 0;
//    public NumberCheck MoreThan100 = n => n > 100;
//}
//class Filter
//{
//    public static List<int> FilterNumbers(List<int> numbers, NumberCheck check)
//    {
//        List<int> result = new List<int>();
//        foreach (int number in numbers)
//        {
//            if (check(number))
//            {
//                result.Add(number);
//            }
//        }
//        return result;
//    }
//}

//class Program
//{
//    static void Main(string[] args)
//    {
//        List<int> numbers = new List<int> { 14, 23, 32, 44, 57, -63, 74, -81, 197, 103 };
//        Prove prove = new Prove();

//        NumberCheck isEven = prove.IsEven;
//        NumberCheck isOdd = prove.IsOdd;
//        NumberCheck isPositive = prove.IsPositive;
//        NumberCheck isNegative = prove.IsNegative;
//        NumberCheck moreThan100 = prove.MoreThan100;

//        List<int> evenNumbers = Filter.FilterNumbers(numbers, isEven);
//        List<int> oddNumbers = Filter.FilterNumbers(numbers, isOdd);
//        List<int> positiveNumbers = Filter.FilterNumbers(numbers, isPositive);
//        List<int> negativeNumbers = Filter.FilterNumbers(numbers, isNegative);
//        List<int> numbersMoreThan100 = Filter.FilterNumbers(numbers, moreThan100);

//        Console.WriteLine("Even Numbers: " + string.Join(", ", evenNumbers));
//        Console.WriteLine("Odd Numbers: " + string.Join(", ", oddNumbers));
//        Console.WriteLine("Positive Numbers: " + string.Join(", ", positiveNumbers));
//        Console.WriteLine("Negative Numbers: " + string.Join(", ", negativeNumbers));
//        Console.WriteLine("Numbers More Than 100: " + string.Join(", ", numbersMoreThan100));
//    }
//}

//2

//Я не убрал методы из класса StringMethods, так как они нужны для работы с делегатами.
//Я оставил их как и написано в условиях задания.

//public delegate bool StringCheck(string word);

//class StringMethods
//{
//    public bool PrintA(string word)
//    {
//        if (word.Length > 0 && word[0] == 'A')
//        {
//            return true;
//        }
//        return false;
//    }
//    public bool PrintNumber(string word)
//    {
//        char[] chars = word.ToCharArray();
//        for (int i = 0; i < chars.Length; i++)
//        {
//            if (chars[i] <= 57 && chars[i] >= 48)
//            {
//                return true;
//            }
//        }
//        return false;
//    }
//    public bool PrintSpace(string word)
//    {
//        char[] chars = word.ToCharArray();
//        for (int i = 0; i < chars.Length; i++)
//        {
//            if (chars[i] == ' ')
//            {
//                return true;
//            }
//        }
//        return false;
//    }
//    public bool PrintCharCount(string word)
//    {
//        return word.Length > 5;
//    }
//}
//class Filter
//{
//    public static List<string> FilterWords(string[] words, StringCheck check)
//    {
//        List<string> result = new List<string>();
//        foreach (string word in words)
//        {
//            if (check(word))
//            {
//                result.Add(word);
//            }
//        }
//        return result;
//    }
//}
//class Program
//{
//    static void Main(string[] args)
//    {
//        string[] words = { "A1", "B 2", "Cdsas", "sa12e", "wrwes", "aseq w", "q33 2", "werw", "sdfwserf" };
//        StringMethods stringMethods = new StringMethods();

//        StringCheck printA = stringMethods.PrintA;
//        StringCheck printNumber = stringMethods.PrintNumber;
//        StringCheck printSpace = stringMethods.PrintSpace;
//        StringCheck printCharCount = stringMethods.PrintCharCount;

//        List<string> aWords = Filter.FilterWords(words, w => w.Length > 0 && w[0] == 'A');
//        List<string> numberWords = Filter.FilterWords(words, w => w.Any(char.IsDigit));
//        List<string> spaceWords = Filter.FilterWords(words, w => w.Contains(' '));
//        List<string> charCountWords = Filter.FilterWords(words, w => w.Length > 5);

//        Console.WriteLine("First characters starting with 'A':");
//        foreach (string word in aWords)
//        {
//            Console.WriteLine(word);
//        }
//        Console.WriteLine("\nCharacters that are numbers:");
//        foreach (string word in numberWords)
//        {
//            Console.WriteLine(word);
//        }
//        Console.WriteLine("\nCharacters that are spaces:");
//        foreach (string word in spaceWords)
//        {
//            Console.WriteLine(word);
//        }
//        Console.WriteLine("\nCharacters with a count of 5:");
//        foreach (string word in charCountWords)
//        {
//            Console.WriteLine(word);
//        }
//    }
//}

//3

//public delegate int NumberOperation(int number);
//class Prove
//{
//    public NumberOperation NumSquare = n => n * n;

//    public NumberOperation NumCube = n => n * n * n;

//    public NumberOperation NumAddition = n => n + 10;

//    public NumberOperation NumSubtract = n => n - 5;
//}
//class Filter
//{
//    public static List<int> FilterProve(List<int> numbers, NumberOperation check)
//    {
//        List<int> result = new List<int>();
//        foreach (int number in numbers)
//        {
//            result.Add(check(number));
//        }
//        return result;
//    }
//}
//class Program
//{
//    static void Main(string[] args)
//    {
//        List<int> numbers = new List<int> { 14, 23, 32, 44, 57, -63, 74, -81, 197, 103 };
//        Prove prove = new Prove();

//        NumberOperation isSquare   = prove.NumSquare;
//        NumberOperation isNumCube  = prove.NumCube;
//        NumberOperation isAddition = prove.NumAddition;
//        NumberOperation isSubtract = prove.NumSubtract;

//        List<int> squaredNumbers   = Filter.FilterProve(numbers, isSquare);
//        List<int> cubedNumbers     = Filter.FilterProve(numbers, isNumCube);
//        List<int> addNumbers       = Filter.FilterProve(numbers, isAddition);
//        List<int> subNumbers       = Filter.FilterProve(numbers, isSubtract);

//        Console.WriteLine("Squared Numbers: "    + string.Join(", ", squaredNumbers));
//        Console.WriteLine("Cubed Numbers: "      + string.Join(", ", cubedNumbers));
//        Console.WriteLine("Added Numbers: "      + string.Join(", ", addNumbers));
//        Console.WriteLine("Subtracted Numbers: " + string.Join(", ", subNumbers));
//    }
//}

//4

//public delegate bool StudentCheck(Student student);
//public class Student
//{
//    public string  Name { get; set; }
//    public int      Age { get; set; }
//    public double Grade { get; set; }

//    public Student(string name, int age, double grade)
//    {
//        Name  = name;
//        Age   = age;
//        Grade = grade;
//    }
//}
//class CheckStudent
//{
//    public StudentCheck IsAdult     = s => s.Age > 18;

//    public StudentCheck IsLowAge    = s => s.Age < 20;

//    public StudentCheck IsExcellent = s => s.Grade > 90;

//}
//class StudentFilter
//{
//    public static List<Student> FilterStudents(List<Student> students, StudentCheck check)
//    {
//        List<Student> result = new List<Student>();
//        foreach (Student student in students)
//        {
//            if (check(student))
//            {
//                result.Add(student);
//            }
//        }
//        return result;
//    }
//}
//class Program
//{
//    static void Main(string[] args)
//    {
//        List<Student> students = new List<Student>
//        {
//            new Student("Alice",    19, 85),
//            new Student("Bob",      17, 92),
//            new Student("Charlie",  20, 18),
//            new Student("David",    22, 95),
//            new Student("Eve",      16, 75)
//        };

//        CheckStudent checkStudent = new CheckStudent();

//        StudentCheck isAdult = checkStudent.IsAdult;
//        StudentCheck isLowAge = checkStudent.IsLowAge;
//        StudentCheck isExcellent = checkStudent.IsExcellent;

//        List<Student> adultStudents = StudentFilter.FilterStudents(students, isAdult);
//        List<Student> lowAgeStudents = StudentFilter.FilterStudents(students, isLowAge);
//        List<Student> excellentStudents = StudentFilter.FilterStudents(students, isExcellent);

//        Console.WriteLine("Adult Students:");
//        foreach (Student student in adultStudents)
//        {
//            Console.WriteLine($"{student.Name}, Age: {student.Age}, Grade: {student.Grade}");
//        }
//        Console.WriteLine("\nLow Age Students:");
//        foreach (Student student in lowAgeStudents)
//        {
//            Console.WriteLine($"{student.Name}, Age: {student.Age}, Grade: {student.Grade}");
//        }
//        Console.WriteLine("\nExcellent Students:");
//        foreach (Student student in excellentStudents)
//        {
//            Console.WriteLine($"{student.Name}, Age: {student.Age}, Grade: {student.Grade}");
//        }
//    }
//}

//5 Predicate()

//class Prove
//{
//    public Predicate<int> IsEven      = n => n % 2 == 0;
//    public Predicate<int> IsOdd       = n => n % 2 != 0;
//    public Predicate<int> IsPositive  = n => n > 0;
//    public Predicate<int> IsNegative  = n => n < 0;
//    public Predicate<int> MoreThan100 = n => n > 100;
//}
//class Filter
//{
//    public static List<int> FilterNumbers(List<int> numbers, Predicate<int> check)
//    {
//        List<int> result = new List<int>();
//        foreach (int number in numbers)
//        {
//            if (check(number))
//            {
//                result.Add(number);
//            }
//        }
//        return result;
//    }
//}
//class Program
//{
//    static void Main(string[] args)
//    {
//        List<int> numbers = new List<int> { 14, 23, 32, 44, 57, -63, 74, -81, 197, 103 };
//        Prove prove = new Prove();

//        Predicate<int> isEven = prove.IsEven;
//        Predicate<int> isOdd = prove.IsOdd;
//        Predicate<int> isPositive = prove.IsPositive;
//        Predicate<int> isNegative = prove.IsNegative;
//        Predicate<int> moreThan100 = prove.MoreThan100;

//        List<int> evenNumbers = Filter.FilterNumbers(numbers, isEven);
//        List<int> oddNumbers = Filter.FilterNumbers(numbers, isOdd);
//        List<int> positiveNumbers = Filter.FilterNumbers(numbers, isPositive);
//        List<int> negativeNumbers = Filter.FilterNumbers(numbers, isNegative);
//        List<int> numbersMoreThan100 = Filter.FilterNumbers(numbers, moreThan100);

//        Console.WriteLine("Even Numbers: " + string.Join(", ", evenNumbers));
//        Console.WriteLine("Odd Numbers: " + string.Join(", ", oddNumbers));
//        Console.WriteLine("Positive Numbers: " + string.Join(", ", positiveNumbers));
//        Console.WriteLine("Negative Numbers: " + string.Join(", ", negativeNumbers));
//        Console.WriteLine("Numbers More Than 100: " + string.Join(", ", numbersMoreThan100));
//    }
//}

//6 Func()

//class Prove
//{
//    public Func<int, int> NumSquare   = number => number * number;
//    public Func<int, int> NumCube     = number => number * number * number;
//    public Func<int, int> NumAddition = number => number + 10;
//    public Func<int, int> NumSubtract = number => number - 5;
//}
//class Filter
//{
//    public static List<int> FilterProve(List<int> numbers, Func<int, int> check)
//    {
//        List<int> result = new List<int>();
//        foreach (int number in numbers)
//        {
//            result.Add(check(number));
//        }
//        return result;
//    }
//}
//class Program
//{
//    static void Main(string[] args)
//    {
//        List<int> numbers = new List<int> { 14, 23, 32, 44, 57, -63, 74, -81, 197, 103 };
//        Prove prove = new Prove();

//        Func<int, int> isSquare   = prove.NumSquare;
//        Func<int, int> isNumCube  = prove.NumCube;
//        Func<int, int> isAddition = prove.NumAddition;
//        Func<int, int> isSubtract = prove.NumSubtract;

//        List<int> squaredNumbers = Filter.FilterProve(numbers, isSquare);
//        List<int> cubedNumbers   = Filter.FilterProve(numbers, isNumCube);
//        List<int> addNumbers     = Filter.FilterProve(numbers, isAddition);
//        List<int> subNumbers     = Filter.FilterProve(numbers, isSubtract);

//        Console.WriteLine("Squared Numbers: "    + string.Join(", ", squaredNumbers));
//        Console.WriteLine("Cubed Numbers: "      + string.Join(", ", cubedNumbers));
//        Console.WriteLine("Added Numbers: "      + string.Join(", ", addNumbers));
//        Console.WriteLine("Subtracted Numbers: " + string.Join(", ", subNumbers));
//    }
//}