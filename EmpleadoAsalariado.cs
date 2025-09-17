public class EmpleadoAsalariado : Empleado
{
    private decimal salarioSemanal;

    //constructor con cuatro parametros

    public EmpleadoAsalariado(string nombre, string apellido, string nss,
    decimal salario) : base(nombre, apellido, nss)
    {
        SalarioSemanal = salario; //valida el salario a traves de una propiedad

    }// fin del constructor de EmpleadoAsalariado con cuatro parametros

    //propiedad que obtiene y establece el salario del empleado asalariado
    public decimal SalarioSemanal
    {
        get
        {
            return salarioSemanal;
        }// fin de get

        set
        {
            salarioSemanal = ((value >= 0) ? value : 0); //validacion
        }// fin de set 
    }// fin de la propiedad SalarioSemanal

    //calcula los ingresos; redefine el metodo abstracto Ingresos en empleado

    public override decimal Ingresos()
    {
        return SalarioSemanal;
    }// fin del metodo Ingresos

    //devuelve representacion string del objeto EmpleadoAsalariado
    public override string ToString()
    {
        return string.Format("empleado asalariado: {0}\n{1}: {2:C}",
        base.ToString(), "salario semanal", SalarioSemanal);
    }// fin del metodo ToString

}//  fin de la clase EmpleadoAsalariado