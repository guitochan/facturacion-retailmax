public class FacturacionRetailMax
{
    public static void Main(string[] args)
    {
        string codigo, nombProduc;
	    int cantidad = 0, numProductos = 0;
	    double precioUnitario = 0.00, subTotalProducto = 0.00, totalBruto = 0.00, montoDescuento = 0.00, montoIGV = 0.00, totalFinal = 0.00;

        Console.WriteLine("=====================================");
        Console.WriteLine("======== RetailMax App Scan =========");
        Console.WriteLine("=====================================");

        do
        {
            Console.WriteLine("Codigo del Producto (0 para finalizar): ");
            codigo = Console.ReadLine();

            Console.WriteLine("Nombre del Producto: ");
            nombProduc = Console.ReadLine();

            Console.WriteLine("Ingrese la cantidad requerida: ");
            cantidad = int.Parse(Console.ReadLine());

            Console.WriteLine("Precio Unitario: ");
            precioUnitario = double.Parse(Console.ReadLine());

            subTotalProducto = CalcularSubtotal(cantidad, precioUnitario);
            totalBruto += subTotalProducto;
            numProductos++;

            Console.WriteLine("Subtotal: S/." +subTotalProducto);
        }while(codigo != "0");

        montoDescuento = CalcularDescuento(totalBruto);
        montoIGV = CalcularIGV(totalBruto - montoDescuento);
        totalFinal = (totalBruto - montoDescuento) + montoIGV;

        MostrarTicket(numProductos, totalBruto, montoDescuento, montoIGV, totalFinal);
    }

    public static double CalcularSubtotal(int _cantidad, double _precioUnitario)
    {
        double subtotal;
        
        subtotal = _cantidad * _precioUnitario;
        
        return subtotal;
    }

    public static double CalcularDescuento(double _totalBruto)
    {
        double descuento;

        if (_totalBruto > 300)
        {
            descuento = _totalBruto * 0.10;
        }
        else if (_totalBruto > 150)
        {
            descuento = _totalBruto * 0.05;
        }
        else
        {
            descuento = 0;
        }

        return descuento;
    }

    public static double CalcularIGV(double _montoTotal)
    {
        double igv;
        
        igv = _montoTotal * 0.18;

        return igv;
    }

    public static void MostrarTicket(int _numProductos, double _totalBruto, double _montoDescuento, double _montoIGV, double _totalFinal)
    {
        Console.WriteLine("===============================================");
        Console.WriteLine("======== TICKET DE COMPRA - RETAILMAX =========");
        Console.WriteLine("===============================================");
        Console.WriteLine("Productos Comprados: S/." +_numProductos);
        Console.WriteLine("SubTotal Bruto: S/." +_totalBruto);
        Console.WriteLine("Descuento Aplicado: S/." +_montoDescuento);
        Console.WriteLine("IGV (18%): S/." +_montoIGV);
        Console.WriteLine("===============================================");
        Console.WriteLine("Total a Pagar: S/." +_totalFinal);
    }
}

