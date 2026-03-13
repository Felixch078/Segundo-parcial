using System.ComponentModel;
using System.Security.Cryptography.X509Certificates;

namespace Primer_parcial
{
    class producto 
    {
        private string nombre { get; set; }
        private int codigo { get; set; }
        private double precio { get; set; }
        private int cantidad { get; set; }



        public producto(string nombre, int codigo, double precio, int cantidad)
        {
            this.nombre = nombre;
            this.codigo = codigo;
            this.Precio = precio;
            this.cantidad = cantidad;

        }

        public string Nombre
        {
            get { return nombre; }
            set { nombre = value; }
        }
        public int Codigo
        {
            get { return codigo; }
            set { codigo = value; }
        }
        public double Precio
        {
            get { return precio; }
            set { precio = value; }
        }
        public int Cantidad
        {
            get { return cantidad; }
            set { cantidad = value; }
        }


        public void MostrarProducto()
        {
            Console.WriteLine("----Informacion el producto---");
            Console.WriteLine($"Nombre: {nombre}");
            Console.WriteLine($"Codigo: {codigo}");
            Console.WriteLine($"Precio: {Precio}");
            Console.WriteLine($"Cantidad: {cantidad}");
        }

        public virtual void CalcularImpuesto() { }
        
    }

    class ProductoElectronico : producto
    {
        public ProductoElectronico(string nombre, int codigo, double precio, int cantidad) : base(nombre, codigo, precio, cantidad)
        {
        }

        private int garantiaameses { get; set; }

        public int Garantia
         {
            get { return garantiaameses; }
            set { garantiaameses = value; }
        }

        public double impuesto { get; set; }
        public override void CalcularImpuesto()
        {
            impuesto = Precio * 0.18;
            Console.WriteLine($"impuesto: {impuesto}");
            Console.WriteLine($"Garantia: {Garantia} meses");
        }

    }

    class ProductoAlimento : producto
    {
        public ProductoAlimento(string nombre, int codigo, double precio, int cantidad) : base(nombre, codigo, precio, cantidad)
        {
        }

        private string FechadeVencimiento { get; set; }

        public string Fecha
        {
            get { return FechadeVencimiento; }
            set { FechadeVencimiento = value; }
        }
        public double impuesto { get; set; }
        public override void CalcularImpuesto()
        {
            impuesto = Precio * 0.08;
            Console.WriteLine($"impuesto: {impuesto}");
            Console.WriteLine($"Fechha de vencimiento: {Fecha}");
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {

            int opcion;

            Console.WriteLine("Que producto va a comprar");
            Console.WriteLine("1. Electronico");
            Console.WriteLine("2. Alimenticio");
            opcion = int.Parse(Console.ReadLine());
            switch(opcion){ 
                case 1:
            ProductoElectronico p = new ProductoElectronico("", 0, 0, 0);
                    {
                        Console.WriteLine("Ingrese el nombre del producto electrico");
                        p.Nombre = Console.ReadLine();
                        Console.WriteLine("Ingrese el precio del producto electrico");
                        p.Precio = double.Parse(Console.ReadLine());
                        Console.WriteLine("Ingrese el codigo del producto electrico");
                        p.Codigo = int.Parse(Console.ReadLine());
                        Console.WriteLine("Ingrese la cantidad del producto electrico");
                        p.Cantidad = int.Parse(Console.ReadLine());
                        Console.WriteLine("Ingrese la garantia del producto electrico en meses");
                        p.Garantia = int.Parse(Console.ReadLine());


                        p.MostrarProducto();
                        p.CalcularImpuesto();

                    }
                    break;
                    case 2:

                    ProductoAlimento pa = new ProductoAlimento("", 0, 0, 0);
                    {
                        Console.WriteLine("Ingrese el nombre del producto alimenticio");
                        pa.Nombre = Console.ReadLine();
                        Console.WriteLine("Ingrese el precio del producto alimenticio");
                        pa.Precio = double.Parse(Console.ReadLine());
                        Console.WriteLine("Ingrese el codigo del producto alimenticio");
                        pa.Codigo = int.Parse(Console.ReadLine());
                        Console.WriteLine("Ingrese la cantidad del producto alimenticio");
                        pa.Cantidad = int.Parse(Console.ReadLine());
                        Console.WriteLine("Ingrese la fecha de vencimiento del producto alimenticio en meses");
                        pa.Fecha = Console.ReadLine();


                        pa.MostrarProducto();
                        pa.CalcularImpuesto();

                        break;
                    } 
                }
        }
    }
}
