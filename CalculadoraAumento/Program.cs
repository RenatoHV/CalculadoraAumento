namespace CalculadoraAumento
{
    public class Program
    {
        static void Main()
        {

            decimal imposto = 10.0m;

            Console.WriteLine("Digite o nome do funcionario:");
            string nome = Console.ReadLine();

            Console.WriteLine("Qual o Salario do funcionario?");
            decimal salario = decimal.Parse(Console.ReadLine());

            if (salario <= 0)
            {
                Console.WriteLine("O salario não pode ser 0 ou negativo"); return;
            }
            if (salario > 5000)
            {
                imposto = 15.0m;
            }
            else
            { 
                imposto = 10.0m;
            }

                Console.WriteLine("Qual a porcentagem de aumento?");
                decimal aumento = decimal.Parse(Console.ReadLine());



                Console.WriteLine($"O funcionario: {nome} com o salario de: {salario} vai ter o aumento de: {aumento} %");
                Console.WriteLine($"O novo salario dele vai ser: {salario + (salario * aumento / 100)}");
                Console.WriteLine($"Tirando o imposto de: {imposto * (salario + (salario * aumento / 100)) / 100}");
            
        }
    }
}