using SistemaProdutos.Data;
using SistemaProdutos.UI;

class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.Title = "Sistema de Produtos";

        Database.Inicializar();

        var telaLogin = new TelaLogin();
        bool autenticado = telaLogin.Exibir();

        if (autenticado)
        {
            var telaProdutos = new TelaProdutos();
            telaProdutos.Exibir();
        }

        Console.Clear();
        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.WriteLine("\n  Sessão encerrada. Até logo!\n");
        Console.ResetColor();
    }
}
