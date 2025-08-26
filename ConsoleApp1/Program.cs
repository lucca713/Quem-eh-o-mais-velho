namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            User usuario1 = new User();
            User usuario2 = new User();

            usuario1.Nome = "lucca";

            usuario1.Idade = 24;

            usuario2.Nome = "isablle";
            usuario2.Idade = 22;

            if (usuario1.Idade > usuario2.Idade)
            {
                usuario1.Comprimenta();

            }
            else {
                usuario2.Comprimenta();
            }
            
        }
    }
}
