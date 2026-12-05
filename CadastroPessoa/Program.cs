using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CadastroPessoa
{

    using System;

    namespace CadastroPessoas
    {
        internal class Program
        {
            static void Main(string[] args)
            {
                Cliente cliente = new Cliente("João", 20, "001");

                Funcionario funcionario = new Funcionario("Maria", 30, 2500);

                Gerente gerente = new Gerente("Carlos", 40, 5000, "TI");

                Console.WriteLine("=== CLIENTE ===");
                cliente.Apresentar();

                Console.WriteLine("\n=== FUNCIONÁRIO ===");
                funcionario.ExibirDadosFuncionario();

                Console.WriteLine("\n=== GERENTE ===");
                gerente.ExibirDadosGerente();

                Console.ReadLine();
            }
        }
    }

}
