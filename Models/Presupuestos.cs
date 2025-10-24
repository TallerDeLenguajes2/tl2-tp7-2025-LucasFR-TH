namespace espacioPresupuestos;

using espacioPresupuestoDetalle;
using System;

public class Presupuesto
{
    public int idPresupuesto { get; set; }
    public string nombreDestinatario { get; set; }
    public DateTime fechaCreacion { get; set; }
    public List<PresupuestoDetalle> detalle { get; set; } = new List<PresupuestoDetalle>();

    // METODOS
    public float MontoPresupuesto()
    {
        float monto = 0;
        return monto;
    }

    public float MontoPresupuestoConIVA()
    {
        float monto = 0;
        return monto;
    }

    public int CantidadProductos()
    {
        int cantidad = 0;
        return cantidad;
    }
}