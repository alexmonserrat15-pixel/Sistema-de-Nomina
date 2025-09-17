public class EmpleadoPorHoras : Empleado
{
    private decimal sueldo;
    private decimal horas;

    // constructor con cinco parametros

    public EmpleadoPorHoras(string nombre, string apellido, string nss,
    decimal sueldoPorHora, decimal horasTrabajadas) : base(nombre, apellido, nss)
    {
        Sueldo = sueldoPorHora; // valida el sueldo a traves de una propiedad
        Horas = horasTrabajadas; // valida las horas a traves de una propiedad
    } // fin del constructor de EmpleadoPorHoras con cinco parametros

    // propiedad que obtiene y establece el sueldo por hora del empleado por horas
    public decimal Sueldo
    {
        get
        {
            return sueldo;
        } // fin de get

        set
        {
            sueldo = ((value >= 0) ? value : 0); // validacion
        } // fin de set
    } // fin de la propiedad Sueldo

    // propiedad que obtiene y establece las horas trabajadas del empleado por horas
    public decimal Horas
    {
        get
        {
            return horas;
        } // fin de get

        set
        {
            horas = ((value >= 0 && value <= 168) ? value : 0); // validacion
        } // fin de set
    } // fin de la propiedad Horas

    // calcula los ingresos; redefine el metodo abstracto Ingresos en Empleado
    public override decimal Ingresos()
    {
        if (Horas <= 40) // no hay horas extra
            return Sueldo * Horas;
        else
            return (40 * Sueldo) + ((Horas - 40) * Sueldo * 1.5M);
    } // fin del metodo Ingresos

    // devuelve representacion string del objeto EmpleadoPorHoras
    public override string ToString()
    {
        return string.Format("empleado por horas: {0}\n{1}: {2:C}; {3}: {4:F2}",
        base.ToString(), "sueldo por hora", Sueldo, "horas trabajadas", Horas);
    } // fin del metodo ToString
}