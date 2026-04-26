using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Collections.Generic;

namespace gyminfinity.Pages
{
    public class IndexModel : PageModel
    {
        [BindProperty]
        public string Mensaje { get; set; }

        // Lista estática para almacenar los clientes registrados
        public static List<Cliente> ClientesRegistrados = new List<Cliente>();

        public void OnGet()
        {
        }
        // Clase para compras
        public class Compra
        {
            public string Producto { get; set; }
            public int Cantidad { get; set; }
            public double PrecioUnitario { get; set; }
            public double Total => Cantidad * PrecioUnitario;
            public DateTime Fecha { get; set; }
        }

        // Clase para visitas
        public class Visita
        {
            public string Cliente { get; set; }
            public DateTime Fecha { get; set; }
        }

        // Listas estáticas
        public static List<Compra> Compras = new List<Compra>();
        public static List<Visita> Visitas = new List<Visita>();

        // Método para registrar compra
        public void OnPostComprar(string producto, int cantidad)
        {
            double precio = producto switch
            {
                "Agua" => 50,
                "Batido" => 150,
                "Creatina" => 1200,
                "BCAA" => 900,
                "Vitaminas" => 500,
                "Gatorade" => 100,
                _ => 0
            };

            var compra = new Compra
            {
                Producto = producto,
                Cantidad = cantidad,
                PrecioUnitario = precio,
                Fecha = DateTime.Now
            };

            Compras.Add(compra);
            Mensaje = $"🛒 Compra registrada: {cantidad} {producto}(s) — Total RD${compra.Total}";
        }

        // Método para registrar visita
        public void OnPostVisitar(string nombre)
        {
            var visita = new Visita
            {
                Cliente = nombre,
                Fecha = DateTime.Now
            };
            Visitas.Add(visita);
            Mensaje = $"👟 Visita registrada para {nombre} el {visita.Fecha:dd/MM/yyyy HH:mm}.";
        }
        public void OnPostGuardar(string nombre, string tipoPlan, int meses)
        {
            var cliente = new Cliente
            {
                Nombre = nombre,
                TipoPlan = tipoPlan,
                Meses = meses,
                FechaRegistro = DateTime.Now // 🕒 Guarda la fecha actual
            };

            ClientesRegistrados.Add(cliente);

            // 🔹 Registrar la membresía como compra en la caja
            double precioMensual = tipoPlan == "Básico" ? 1000 : 1500;
            var compraMembresia = new Compra
            {
                Producto = $"Membresía {tipoPlan}",
                Cantidad = meses,
                PrecioUnitario = precioMensual,
                Fecha = DateTime.Now
            };
            Compras.Add(compraMembresia);

            Mensaje = $"✅ Cliente {nombre} registrado correctamente el {cliente.FechaRegistro:dd/MM/yyyy HH:mm}. " +
                      $"Total membresía: RD${compraMembresia.Total}";
        }

        public void OnPostCancelar()
        {
            Mensaje = "❌ Operación cancelada";
        }

        public void OnPostAceptar()
        {
            Mensaje = "✔️ Operación aceptada";
        }

        public void OnPostCalcular(string nombre, string tipoPlan, int meses)
        {
            var negocio = new GymInfinityNegocio();
            double total = negocio.CalcularCosto(tipoPlan, meses);
            Mensaje = $"Cliente: {nombre} — Plan: {tipoPlan} — Total a pagar: RD${total}";
        }
        public void OnPostEliminar(string nombre)
        {
            var cliente = ClientesRegistrados.FirstOrDefault(c => c.Nombre == nombre);
            if (cliente != null)
            {
                ClientesRegistrados.Remove(cliente);
                Mensaje = $"❌ Cliente {nombre} eliminado correctamente.";
            }
            else
            {
                Mensaje = $"⚠️ Cliente {nombre} no encontrado.";
            }
        }
        // Método para calcular el total de dinero recolectado
        public double ObtenerTotalDinero()
        {
            return Compras.Sum(c => c.Total);
        }

        // Método para retirar efectivo (reinicia las compras)
        public void OnPostRetirar()
        {
            Compras.Clear();
            Mensaje = "💵 Todo el efectivo ha sido retirado.";
        }
        public int ObtenerTotalMembresias()
        {
            var negocio = new GymInfinityNegocio();
            return negocio.ObtenerTotalMembresias();
        }

        public List<Cliente> ObtenerClientes()
        {
            return ClientesRegistrados;
        }
    }

    public class Cliente
    {
        public string Nombre { get; set; }
        public string TipoPlan { get; set; }
        public int Meses { get; set; }
        public DateTime FechaRegistro { get; set; } // 🕒 Nueva propiedad
    }

    public class GymInfinityNegocio
    {
        private static int totalMembresiasVendidas = 0;

        public double CalcularCosto(string tipoPlan, int meses)
        {
            double precioMensual = tipoPlan == "Premium" ? 1500 : 1000;
            double subtotal = precioMensual * meses;

            double descuento = meses >= 6 ? 0.15 : (meses >= 3 ? 0.10 : 0);
            double total = subtotal - (subtotal * descuento);

            totalMembresiasVendidas++;
            return total;
        }

        public int ObtenerTotalMembresias()
        {
            return totalMembresiasVendidas;
        }
        // 🕒 Nueva función para verificar vigencia
        public string VerificarVigencia(Cliente cliente)
        {
            DateTime fechaVencimiento = cliente.FechaRegistro.AddMonths(cliente.Meses);
            if (DateTime.Now > fechaVencimiento)
            {
                return "❌ Membresía vencida";
            }
            else
            {
                return $"✅ Membresía vigente hasta {fechaVencimiento:dd/MM/yyyy}";
            }
        }
    }
}




