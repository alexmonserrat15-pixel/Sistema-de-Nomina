public class EmpleadoBaseMasComision : EmpleadoPorComision
{
    private decimal salarioBase; // salario base por semana

    // constructor con seis parametros

    public EmpleadoBaseMasComision(string nombre, string apellido, string nss,
    decimal ventas, decimal tarifa, decimal salario) : base(nombre, apellido, nss, ventas, tarifa)
    {
        SalarioBase = salario; // valida el salario base a traves de una propiedad
    } // fin del constructor de EmpleadoBaseMasComision con seis parametros

    // propiedad que obtiene y establece el salario base del empleado con salario base y comision
    public decimal SalarioBase
    {
        get
        {
            return salarioBase;
        } // fin de get

        set
        {
            salarioBase = ((value >= 0) ? value : 0); // validacion
        } // fin de set
    } // fin de la propiedad SalarioBase

    // calcula los ingresos; redefine el metodo Ingresos en EmpleadoPorComision
    public override decimal Ingresos()
    {
        // return SalarioBase + base.Ingresos(); // Versión anterior
        return (VentasBrutas * TarifaComision) + SalarioBase + (SalarioBase * 0.10M);
    } // fin del metodo Ingresos

    // devuelve representacion string del objeto EmpleadoBaseMasComision
    public override string ToString()
    {
        return string.Format("{0} {1}; {2}: {3:C}", "salario base +",
        base.ToString(), "salario base", SalarioBase);
    } // fin del metodo ToString
} // fin de la clase EmpleadoBaseMasComision