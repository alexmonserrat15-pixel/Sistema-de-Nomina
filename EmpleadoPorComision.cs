public class EmpleadoPorComision : Empleado
{
    private decimal ventasBrutas; // ventas totales por semana
    private decimal tarifaComision; // porcentaje de comision

    // constructor con cinco parametros

    public EmpleadoPorComision(string nombre, string apellido, string nss,
    decimal ventas, decimal tarifa) : base(nombre, apellido, nss)
    {
        VentasBrutas = ventas; // valida las ventas a traves de una propiedad
        TarifaComision = tarifa; // valida la tarifa a traves de una propiedad
    } // fin del constructor de EmpleadoPorComision con cinco parametros

    // propiedad que obtiene y establece las ventas brutas del empleado por comision
    public decimal VentasBrutas
    {
        get
        {
            return ventasBrutas;
        } // fin de get

        set
        {
            ventasBrutas = ((value >= 0) ? value : 0); // validacion
        } // fin de set
    } // fin de la propiedad VentasBrutas

    // propiedad que obtiene y establece la tarifa de comision del empleado por comision
    public decimal TarifaComision
    {
        get
        {
            return tarifaComision;
        } // fin de get

        set
        {
            tarifaComision = ((value > 0 && value < 1) ? value : 0); // validacion
        } // fin de set
    } // fin de la propiedad TarifaComision

    // calcula los ingresos; redefine el metodo abstracto Ingresos en Empleado
    public override decimal Ingresos()
    {
        return TarifaComision * VentasBrutas;
    } // fin del metodo Ingresos

    // devuelve representacion string del objeto EmpleadoPorComision
    public override string ToString()
    {
        return string.Format("{0}: {1}\n{2}: {3:C} \n {4}: {5:F2}", "empleado por comision",
        base.ToString(), "ventas brutas", VentasBrutas,
        "tarifa de comision", TarifaComision);
    } // fin del metodo ToString
}