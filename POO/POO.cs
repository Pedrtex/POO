using Spectre.Console;

public class Program
{
    private decimal prestamo;
    private decimal interesAnual;
    private int plazo;
    private decimal interesMensual;
    private decimal cuotaFija;

    public static void Main(string[] args)
    {
        Program app = new Program();
        app.inicio();
    }

    public void inicio()
    {
        CapturarDatos();
        CalcularAmortizacion();
        Table tabla = GenerarTabla();
        MostrarResultados(tabla);
    }
    private void CapturarDatos()
    {
        Console.Write("Introduce el monto del préstamo: ");
        prestamo = decimal.Parse(Console.ReadLine()!);

        Console.Write("Introduce la tasa de interés anual: ");
        interesAnual = decimal.Parse(Console.ReadLine()!);

        Console.Write("Introduce el plazo del préstamo en meses: ");
        plazo = int.Parse(Console.ReadLine()!);
    }
    private void CalcularAmortizacion()
    {
        interesMensual = (interesAnual / 12) / 100;
        double n = Math.Pow((double)(1 + interesMensual), plazo);
        cuotaFija = prestamo * interesMensual * ((decimal)n / ((decimal)n - 1));
    }
    private Table GenerarTabla()
    {
        var table = new Table();

        table.Border(TableBorder.Rounded);
        table.Title("[bold white on green] TABLA DE AMORTIZACION [/]");
        table.BorderColor(Color.Green);

        table.AddColumn("[green]No. de cuota[/]");
        table.AddColumn("[green]Pago de cuota[/]");
        table.AddColumn("[green]Interés[/]");
        table.AddColumn("[green]Abono a capital[/]");
        table.AddColumn("[green]Saldo[/]");

        decimal saldo = prestamo;

        for (int i = 1; i <= plazo; i++)
        {
            decimal interesTt = saldo * interesMensual;
            decimal abonoCapt = cuotaFija - interesTt;
            saldo -= abonoCapt;

            table.AddRow(
                i.ToString(),
                cuotaFija.ToString("C"),
                interesTt.ToString("C"),
                abonoCapt.ToString("C"),
                saldo.ToString("C")
            );
        }

        return table;
    }

    private void MostrarResultados(Table tabla)
    {
        AnsiConsole.Write(tabla);
    }
}