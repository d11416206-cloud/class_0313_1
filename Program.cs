namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");


            try
            {
                int a, b, c;
                a = 10;
                b = 5;
                c = a / b;

                string[] names = new string[5];
                string id = names[4];

                if ( b > 10)
                {
                        throw new ArithmeticException("R大於10");
                }
                if (a > 10)
                {
                    throw new myExc("A大於10");
                }

            }
            catch(DivideByZeroException ex)
            {
                Console.WriteLine("Erro1");
                Console.WriteLine(ex.ToString());
            }
            catch(IndexOutOfRangeException ex)
            {
                Console.WriteLine("Erro2");
                Console.WriteLine(ex.ToString());
            }
            catch (ArithmeticException ex)
            {
                Console.WriteLine("Erro3");
                Console.WriteLine(ex.ToString());
            }
            catch (myExc ex)
            {
                Console.WriteLine("Erro4");
                Console.WriteLine(ex.ToString());
            }
            finally
            {
                Console.WriteLine("無論跑什麼都執行");
            }
            


          
















        }
    }
}
