using System;

namespace JurosCompostosPortfolio
{
    class Program
    {
        static void Main(string[] args)
        {
            // Configura o console para exibir o símbolo de R$ corretamente
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Console.WriteLine("==================================================");
            Console.WriteLine("   CALCULADORA DE JUROS COMPOSTOS (PROBLEMA 3)   ");
            Console.WriteLine("==================================================\n");

            // 1. LEITURA DOS DADOS DE ENTRADA
            // Usamos o tipo 'decimal' porque ele é o mais preciso para dinheiro
            Console.Write("1. Digite o Valor Presente (Ex: 1000): R$ ");
            decimal valorPresente = decimal.Parse(Console.ReadLine());

            Console.Write("2. Digite a Taxa de Juros Mensal (Ex: 5,3): % ");
            // Dividimos por 100 para transformar a porcentagem em número decimal (ex: 5,3% vira 0,053)
            decimal taxaJuros = decimal.Parse(Console.ReadLine()) / 100;

            Console.Write("3. Digite o Período em meses (Ex: 6): ");
            int periodoMes = int.Parse(Console.ReadLine());

            Console.WriteLine("\n==================================================");
            Console.WriteLine("         SIMULAÇÃO DA EVOLUÇÃO MENSAL             ");
            Console.WriteLine("==================================================");
            Console.WriteLine("Mês |  Capital Inicial  |    Juros    |   Saldo Acumulado");
            Console.WriteLine("--------------------------------------------------");

            // 2. CÁLCULO POR ITERAÇÃO (O LOOP DO RENDIMENTO)
            decimal saldoAcumulado = valorPresente;

            for (int mes = 1; mes <= periodoMes; mes++)
            {
                decimal capitalInicialDoMes = saldoAcumulado;

                // Calcula os juros do mês atual sobre o saldo anterior
                decimal jurosDoMes = capitalInicialDoMes * taxaJuros;

                // Atualiza o saldo somando os juros (Juros sobre Juros)
                saldoAcumulado += jurosDoMes;

                // Exibe a linha atual formatada como Moeda (:C2)
                Console.WriteLine($"{mes:00}  |  {capitalInicialDoMes:C2}  |  {jurosDoMes:C2}  |  {saldoAcumulado:C2}");
            }

            // 3. CÁLCULO DIRETO PELA FÓRMULA CLÁSSICA (Para validação)
            // Nota: Como a função Math.Pow exige 'double', fazemos a conversão rápida
            double valorFuturoFormula = (double)valorPresente * Math.Pow((double)(1 + taxaJuros), periodoMes);
            decimal rendimentoLiquido = saldoAcumulado - valorPresente;

            Console.WriteLine("--------------------------------------------------");
            Console.WriteLine("\n==================================================");
            Console.WriteLine("                RESUMO DO RESULTADO               ");
            Console.WriteLine("==================================================");
            Console.WriteLine($"Valor Inicial Investido:  {valorPresente:C2}");
            Console.WriteLine($"Saldo Final (via Loop):   {saldoAcumulado:C2}");
            Console.WriteLine($"Saldo Final (via Fórmula): {(decimal)valorFuturoFormula:C2}");
            Console.WriteLine($"Rendimento Líquido Total: {rendimentoLiquido:C2}");
            Console.WriteLine("==================================================");

            // Mantém o console aberto até que uma tecla seja pressionada
            Console.WriteLine("\nPressione qualquer tecla para sair...");
            Console.ReadKey();
        }
    }
}
