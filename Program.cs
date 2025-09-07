namespace VirtualMethod
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Derived anObjectofDerived = new Derived();
         
            anObjectofDerived.Method1();
            anObjectofDerived.Method1("Bindu");

        }
    }

    public class BaseClass
    {
        public virtual void Method1()
        {
            Console.WriteLine("base");
        }
    }
    public class Derived : BaseClass
    {
        public override void Method1()
        {
            Console.WriteLine("Derived");
        }
       public void Method1(string s)
        {
            Console.WriteLine(s);
        }
    }


}
