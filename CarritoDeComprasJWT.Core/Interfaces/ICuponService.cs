namespace CarritoDeComprasJWT.Core.Interfaces
{
    // Interfaz adicional: cupones de descuento
    public interface ICuponService
    {
        // devuelve el monto del descuento, o null si el cupon no existe
        decimal? CalcularDescuento(string codigo, decimal subtotal);
    }
}
