using System;
class Program
{
    static void Main()
    {
 Console.WriteLine(" Digite a área do imóvel (m2):");
double area = Convert.ToDouble(Console.ReadLine ());
Console.WriteLine ("digite o valor do metro quadrado:");
double valorM2 = Convert.ToDouble(Console.ReadLine());
Console.WriteLine ("Digite a quantidade de quartos:");
int quartos = Convert.ToInt32(Console.ReadLine ());
Console.WriteLine("digite o andar do imóvel:");
int andar = Convert.ToInt32(Console.ReadLine ());

 double valorTotal = area * valorM2;
 

 if ( quartos >=4)
        {
            valorTotal = valorTotal * 1.10; 
        }
        if (andar>5)
        {
          valorTotal = valorTotal * 1.05;  
        }

        double aluguel= valorTotal * 0.01;
        Console.WriteLine("Valor da venda R$ :" + valorTotal.ToString());
        Console.WriteLine("Valor do aluguel R$:" + aluguel.ToString());
    }
}




