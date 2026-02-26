using Session04.PolyMorphism;

namespace Session04
{
    internal class Program
    {
        static void Main(string[] args)
        {
			#region Method Overloading 

			#region Example 01 

			//Calculator cal= new Calculator();
			//Console.WriteLine(cal.Add(10,20));
			//Console.WriteLine(cal.Add(10,20,30));
			//Console.WriteLine(cal.Add(10.5,10.5));

			//Console.WriteLine(5)




			#endregion

			#region Example 02
			//Logger logger= new Logger();
			//logger.Log("error happen");
			//logger.Log("error happen", "high");
			//logger.Log("error happen", "high", DateTime.Now);



			#endregion

			#endregion

			#region Operator Overloading

			//Money price = new Money(100, "EGP");
			//Money tax= new Money(20, "EGP");

			//Money total= price + tax;
			//Console.WriteLine(total);

			#endregion

			#region Method Hiding  and Overriding 

			#region Example 01 

			//Cat cat = new Cat("C01");
			//cat.Eat();
			//cat.MakeSound();//hiding static poly 

			Cat Cat01 = new Cat("C01");
			Cat01.Eat();
			Cat01.MakeSound();//overriding dynamic poly -runtime 
							  //clr call method based on object type not reference type






			#endregion

			#region Example 02



			#endregion

			#endregion

			#region Binding 

			#region Example 01

			#endregion

			#region Example 02 

			#endregion

			#endregion
		}
	}
}
