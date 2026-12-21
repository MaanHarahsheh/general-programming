// See https://aka.ms/new-console-template for more information

using System.Collections.Generic;//List<T>
using System.Diagnostics;
using System.Linq;
using System.Text; //linq

interface IRoles
{
    //interface members are public by default 
    //and cannot have field and constructor and destructor and static and sealed
    //and cannot have body unless it is default implementation and all methods are abstract by default
    //interface can inherit from multiple interface and cannot inherit from class
    //and class can inherit from multiple interface
    static void Role1()
    {Console.WriteLine("rool");
    }

    
        //default implementation doesn't need to be override in the derived class
    

    public abstract int Roll { get; set; }//need to be implement in the derived class the abstract keyword is optional

    private void RoleHelper() //class Classes do NOT see it.Classes must NOT implement it.
    {
    } //private method can be used only inside the interface it exists to help the default implementation
}

interface ISecendRole: IRoles
{
    //interface can inherit from multiple interface don't need to implement the method of the inherited interface
}
public abstract class Company:IRoles
{   //must be override in the derived class nad cannot have body and access modifier is public by default and cannot have field
    //and constructor and destructor and static and sealed
    public abstract int a { get; set; }
    public abstract void how();

    public int Roll { get; set; }//implementation of the interface property doesn't need to be abstract
                                 //and no need for override
}
sealed class FOO
{
    public static FOO operator +(FOO f,FOO a)
    {
        return new FOO();
    }
    //sealed class cannot be inherited
}
public class Employee: Company
{
    private protected  double _Salary;
    public virtual int _Id { get; }//can set only in the constructor
    protected internal int number;
    public virtual string _Name { get; set; }

    public Employee()//:this("default name",0) //this call another constructor in the same class
    {
    }
    public static Employee operator +(Employee e1)
    {
        Employee emp = new Employee();
       
        return emp;
    }

    public static Employee operator -(Employee e)
    {
        return new Employee(e._Name);
    }
    public static Employee operator ==(Employee e1,Employee e2)
    {
        Employee emp = new Employee();
        return emp;
    }
    public static Employee operator !=(Employee e1,Employee e2)
    {
        Employee emp = new Employee();
        
        return emp;
    }
    public static Employee operator <(Employee e1,Employee e2)
    {
        Employee emp = new Employee();
        return emp;
    }
    public static Employee operator >(Employee e1, Employee e2)
    {
        Employee emp = new Employee();
        return emp;
    }
    public static Employee operator /(Employee e1,Employee e2)
    {
        Employee emp = new Employee();
        return emp;
    }
    public static Employee operator *(Employee e1, Employee e2)
    {
        Employee emp = new Employee();
        return emp;
    }
    

    public Employee(string name)
    {
        _Name = name;
    }

    public Employee(string name, int id)
    :this(name)
    {
        
        _Id = id;
    }
    public string Name
    {
        get{ return Name; }
        set { _Name = value; }
    
    }
    ~Employee()
    {
        
        
    }
    
    public virtual void b() { Console.WriteLine("b method"); }
    public virtual void c() { Console.WriteLine("c method"); }

    public override int a { get; set; }
    public sealed override void how()
    {
        //sealed method cannot be override in the derived class to sotp further overriding// override sealed is not allowed
    }
}
 public class Staff : Employee
    {
        public Staff()//:base()that call the base constructor can be use to pass parameter to the base constructor
    {
            
        }

        public new int _Id
        {
            get; set;
        }

        public override string _Name
        {
            get; set;
        }

        public override void b()
        {
            Console.WriteLine("staff b");
    }
        public new void c()
        {
           Console.WriteLine("staff c");
        }

        public void copy(Staff f)
        {
            this.MemberwiseClone();
        }

    }

 public class MyException:Exception
 {
     public MyException() : base()//no need for : base  if no parameter
    {

     }
    public MyException(string msg) : base(msg)
     {

     }
     public MyException(string msg,Exception inner) : base(msg,inner)
     {

     }
}



    class Program {
    //enum day :long
    //{
    //    set,
    //    fri


    //}
    public static void m(int a) {

        Console.WriteLine("in-function m");
        try
        { 
            //throw new Exception("ok");
            int x =10/a;
            Console.WriteLine("try-function m");
            
        }
       catch (Exception e)
       {
           Console.WriteLine("fun-exception");
           throw new DivideByZeroException("invalid dvigin");//throw keeps the stack trace throw new Exception() reset the stack trace
        }
       finally
       {
            // throw new Exception("ok");throw in finally override any previous exception and may crash the program
            Console.WriteLine("finally-function m");

       }

        Console.WriteLine("after-function m");
    }
    // public static void m(params int[] z)
    // {
    //     //z = null;
    //
    //     for (int i = 0; i < z.Length; i++)
    //     {
    //         ++z[i];//it add 1 to the value of the index
    //         Console.WriteLine(z[i]);
    //     }
    //
    //
    // }
    static void Main(string[] args)
    {

        //input/output testing
        //Console.WriteLine("Hello, World!");
        ////int i = 5;
        //Console.WriteLine("hi");
        //System.Console.WriteLine("hi");
        //Console.ReadLine();// return string need parse like "int.parse(console.ReadLine());"
        //Console.ReadKey() or Console.Read();//return char need parse like "int.parse(console.readLine());"
        //int i = 5;
        //Console.WriteLine(i <= 2 ? "1" : i <= 5 ? "2" : "fulas");

        //class testing 
        //day today = day.set;
        //Console.WriteLine(today);
        //today = day.fri;
        //Console.WriteLine((long)today);
        //Employee emp = new Employee { _Name = " amed" };
        //emp.a();
        //var student = new {/* anythig */ name = "atagh" };
        //var i= new Employee();
        //i.a();
        //new Employee();

        // Employee emp = new Employee();
        // Console.WriteLine("emp");
        // // emp.b();
        // // emp.c();
        // Employee stf = new Staff();
        // Console.WriteLine("stf");
        // stf.b();
        // // stf.c();
        // Staff s = new Staff();
        // // Console.WriteLine(emp.Equals(stf));//compare the reference
        // // Console.WriteLine(s.Equals(s));
        // // Console.WriteLine(s.GetHashCode());//return the hash code for the reference if you override equals you must override gethashcode\
        // // Console.WriteLine(s.GetType());//return the type of the object
        // // Console.WriteLine(stf.GetType());//return the type of the object for the real class
        // Console.WriteLine(object.ReferenceEquals(emp,stf));//check if both reference point to the same object in the memory
        // Console.WriteLine(s.ToString());//return the name of the class if not override
        //membrwiseclone create a shallow copy canot be used outside the class
        //Finalize method is used to perform cleanup operations before the object is destroyed canot be used outside the class
        // Staff a = new Staff();
        // s.copy(a);//shallow copy
        // a.c();
        // stf1.b();
        // stf1.c();
        // if (stf is Staff d)//type casting (stf is staff){staff d=(staff)stf}
        // {  
        //     d.c();
        // }
        // Staff ch = stf as Staff;//stf is Dog ? (staff)stf : null // type casting if fail return null and avoid exception and canot be used with value type
        // if (ch != null)
        // {
        //     ch.c();
        // }
        // Staff ch1 = stf;is a compilation error Base → Derived requires explicit cast correction: Staff ch1 = (Staff)stf;
        // Staff ch2 = (Staff)emp;//type casting if fail throw exception and it may crash the program if the object is not of the same type


        // Random random = new Random();
        //Console.WriteLine(random.Next(1,4));//next(1,2)1 for min 2 for max

        // exception handling
        try
        {

        }
        catch 
        {

            throw;
        }
         // try
         // {
         //     try
         //     {  
         //         throw new Exception();
         //         Console.WriteLine("iner-try-mian m");
         //     }
         //     catch (Exception e)
         //     {
         //         Console.WriteLine("iner-catch");
         //         throw new Exception("these is the massege", e);
         //     }
         //     finally
         //     {
         //         Console.WriteLine("iner-finally-mian m");
         //     }
         //     m(0);
         //     Console.WriteLine("try-mian m");
         // }
         // catch (IndexOutOfRangeException e)
         // {
         //     Console.WriteLine("IndexOutOfRangeException");
         // }
         // catch (NullReferenceException e)
         // {
         //     Console.WriteLine("NullReferenceExceptio" );
         // }
         // catch (OutOfMemoryException e)
         // {
         //     Console.WriteLine("OutOfMemoryException" );
         // }
         // catch (StackOverflowException e)
         // {
         //     Console.WriteLine("StackOverflowException" );
         // }
         // catch (DivideByZeroException e)
         // {
         //     Console.WriteLine("DivideByZeroException" );
         // }
         // catch (Exception e)
         // {e.HelpLink="www.google.com";
         //     Console.WriteLine("exception start---------------------------");
         //     Console.WriteLine(e.Message);//get the error message
         //     Console.WriteLine(e.StackTrace);//get a string representation of the immediate frames on the call stack
         //     Console.WriteLine(e.InnerException);//get the exception that caused the current exception
         //     Console.WriteLine(e.HelpLink);//get or set a link to the help file associated with this exception
         //     Console.WriteLine(e.Source);//the name of the application or the object that cause the exception
         //     Console.WriteLine(e.TargetSite );// get the method that throw the exception
         //     // throw;//rethrow the exception to the calling method 
         // }
         // finally//always execute whether exception occur or not after
         //        //the catch block and after the try block and before the throw
         // {
         //     Console.WriteLine("finally-Mian m");
         // }
         //
         // Console.WriteLine("after-mian m");
         // string s = "123";
         // if (int.TryParse(s,out int n))//tryparse to avoid exception
         // {
         //     Console.WriteLine(n);
         // }
         // else
         // {   Console.WriteLine("invalid number");
         // }


        // //string
        // string a= "this is a normal string with escape char \n new line \t tab";
         string verbatim= @"/\t\n this\";

         Console.WriteLine(verbatim.StartsWith(@"/\t\"));
        // Console .WriteLine(a+verbatim);
        // char[] arr = { 'h', 'i' };

        // string fromchar= new string (arr);//create string from char array
        // string fromcharpart= new string (arr,0,2);//create string from part of char array 
        // string repeated= new string('*',5);//create string with repeated char
        // Console.WriteLine(fromchar);
        // Console.WriteLine(fromcharpart);
        // Console.WriteLine(repeated);
        string t1 = "Hello world!";
        string t2 = "hello world!";
        Console.WriteLine(t1.CompareTo(t2));
        // StringBuilder sb = new StringBuilder("hello world!");//mutable string
        // StringBuilder sb1 = new StringBuilder(10);//initial capacity
        // char[] ch = {'o'};//access char by string index
        // sb.Append(" ok");//append string to the end
        // sb.Append(ch, 0, 1);//append char to the end first parameter is the char to append
        //                     //second parameter is the start index in the char
        //                     //third parameter is the number of characters to append
        // sb.Insert(5, " c#");//insert string at index 5
        // sb.Remove(0, 2);//remove from index 0 two characters
        // sb.Replace("ll", "ok");//replace all occurrence of the specified char or string with another char or stinrg first parameter is the char to be replaced
        //                      //second parameter is the char to replace with
        //                      string.Concat('a', 'b');
        // int l = sb1.Length;//get the number of characters in the stringbuilder
        // sb1.Length= 5;//set the number of characters in the stringbuilder
        // sb1.Capacity= 11;//set the amuount of memory allocated
        // sb1.EnsureCapacity(12);//set the minimum capacity
        // int c = sb1.Capacity;//get amuount of memory allocated
        //
        // Console.WriteLine($"{sb}");


        // string r=t1.Replace('6',' ');//replace all occurrence of the specified char with another char first parameter is the char to be replaced
        //                              //second parameter is the char to replace with
        // string u= t2.ToUpper();//convert the string to upper case
        // string l= t1.ToLower();//convert the string to lower case
        // string t= t1.Trim();//remove white space from the start and end of the string

        // string Con = string.Concat(t1 + " " + t2);//concatenate strings can on array of string and on multiple parameters and
        // string Con1 = string.Concat(new string[] { t1, " ", t2 });//concatenate strings can on array of string and on multiple parameters and
        // string Con2 = string.Concat("age",20,"score ",43);//concatenate strings can on array of string and on multiple parameters and
        // Console.WriteLine(t1+t2);//concatenate using + operator but temporary string object will be created in the memory
        // Console.WriteLine(Con2);
        // //
        // string subt= t1.Substring(2);//get part of the string start from index 2 to the end
        // string sub= t1.Substring(2,5);//get part of the string start from index 2 and get 5 characters

        //  int index = t1.IndexOf("o6 ");//return the index of the first occurrence of the specified value
        //  int lastindex = t1.LastIndexOf("o6 ", StringComparison.OrdinalIgnoreCase);//return the index of the last occurrence
        // Console.WriteLine(lastindex);                                                                       //of the specified value if not found return -1
        //                                                                         //always specify the stringcomparison
        // int indexfrom= t1.IndexOf("h",5);//start searching from index 5
        // int subindex= t1.IndexOf("lo",2,5);//start searching from index 2 and search in 5 characters
        // Console.WriteLine(index+" "+lastindex+" "+indexfrom+" "+subindex);


        // bool r = t1.StartsWith("he");//check if the string start with the specified value return bool
        // bool l= t1.EndsWith("lD");
        // bool a = t1.StartsWith("he", StringComparison.OrdinalIgnoreCase);//ignore case, always specify the stringcomparison
        // Console.WriteLine(r +" "+ l +" "+ a);

        // Console.WriteLine(t1+t2);
        // Console.WriteLine(t1==t2);//compare the value of the string return bool
        // Console.WriteLine(t1.Equals(t2));//compare the value of the string return bool same as == but can be override in derived class and safer for null
        //return 0 if both are equal return less than 0 if t1 is less than
        //t2 return greater than 0 if t1 is greater than t2
        // char e=test[1];//access char by string index
        // //test[0]='H';//error string is immutable
        // Console.WriteLine(test.Length);//get the length of the string
        // char[] chararray = new char[3];
        // test.CopyTo(0,chararray,0,3);//copy part of the string to char array sourceIndex(Where to start in string),
        //destination array(Target char array), destinationIndex(Where to paste in array), count(How many characters)

        //char
        char a = '3';
        char.IsDigit(a);//check if the char is a digit return bool
        char.IsLetter('م');//check if the char is a letter return bool
        char.IsLetterOrDigit('7');//check if the char is a letter or digit return bool
        char.IsPunctuation('.');//check if the char is a punctuation return bool
        char.IsWhiteSpace(' ');//check if the char is a white space return bool





        /*unsafe these no include in the exam
        {
            char* p = stackalloc char[3] { 'a', 'b', 'c' };//create char array in the stack and need unsafe context
            string pointerstring= new string(p);//create string from char pointer
            string fromstack= new string(p,0,3);//create string from char pointer
            Console.WriteLine(fromstack);
            Console.WriteLine(pointerstring);
        }*/





        //Array
        //int[] a = {1,2,3,5};
        //int[] b= a,n=new int[5];
        //int[] c = new int[3];
        //Array.Resize(ref a,a.Length);//****
        //Console.WriteLine(n[3]);
        //m(ref n);
        //Console.WriteLine(n[3]);
        //foreach (int i in a)//can be used for read only any modifying on the element will couse a compilation error
        //{
        //    Console.Write(a[i]);
        //}
        //for (int i1 = 0; i1 < b.Length; i1++)
        //{

        //    Console.Write(b[i1]);
        //}
        //for (int i = 0; i < n.Length; i++)
        //{
        //    ++n[i];//it add 1 to the value of the index 
        //    Console.WriteLine(n[i]);
        //}
        //Console.WriteLine("{ 0}{1,8}","index","Value");
        //Console.WriteLine(n.Length);
        //rectangular array
        //int[,] r1 = { { 1, 2}, { 1, 2 },{2,3},{5,6} };
        //int[,] r2 = new int[3, 5];
        //m(r1);
        //Console.WriteLine(r1.GetLength(0)); //the number of rows
        //Console.WriteLine(r1.GetLength(1));//the number or columns
        //jagged array
        //int[][] j = { new int[] { 1, 3 }, new int[] { 3,3 } };
        //Console.WriteLine(j.GetLength(0)); //the number of rows
        //Console.WriteLine(j.GetLength(1));
        //m(j);//error
        //j =new int[3][];
        //j[0] = new int[3];
        //j[1] = new int[3];
        //j[2] = new int[3];
        //m(1, 2, 3, 4, 5);
        //Console.WriteLine("**********************");
        //m(3, 4, 56, 6);

        //Console.WriteLine("{0,5}{1,10}", "hi", "hello");


        ////Linq
        //int[] b= { 1, 2, 3 ,4,6,76,963,3,6,8,923,84,8,34,20};

        //var filtered =
        //    from value in b
        //    let a=value
        //    where a <= 8
        //    orderby a descending
        //    select a;
        //foreach (var item in filtered)
        //{
        //    Console.WriteLine(item);
        //}
        //
        // List<int> list = new List<int>();
        // list.Add(1);//add value(1) to the end of the list
        // list.Add(2);
        // list.Add(3);
        //list.Insert(6, 8);//error
        //int[] a = new int[4];
        //a[5] = 10;//error
        //foreach (int i in a)
        //{
        //    Console.WriteLine(i);
        //}
        //List<string> x = new List<string>(1000);
        //the number of index in list ethre has value or notl
        //Console.WriteLine(list.Capacity);
        //list.Capacity=10;
        //Console.WriteLine(list.Capacity);
        //list.Insert(0, 2);//insert value(2) at index(0)
        //list.IndexOf(1);//return the index first of the value(1)
        //list.Contains(2);//return bool chaks if the element(2) exist in list 
        //Console.WriteLine(list.Count());//return the number of eleming in the list
        //list.Remove(0);//remove the first value(0) 
        //list.RemoveAt(0);//remove the value in the index(0)
        //list.RemoveRange(0, 2);//remove the value of index from (0) to cont()2
        //list.Sort();//sort the list 
        //list.TrimExcess();//
        //list.Clear();//set the capacity of the list to the count value 
        //var u=
        //    from a in list
        //    where a != 0
        //    select a;

    }

}