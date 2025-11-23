namespace CLINICA.Infrastructure.Authentication
{
    public enum Permission
    {
        // Permisos de Usuarios
        CrearUsuario = 1,
        EditarUsuario = 2,
        EliminarUsuario = 3,
        VerUsuarios = 4,

        // Permisos de Pacientes
        CrearPaciente = 5,
        EditarPaciente = 6,
        EliminarPaciente = 7,
        VerPacientes = 8,

        // Permisos de Citas
        CrearCita = 9,
        EditarCita = 10,
        CancelarCita = 11,
        VerCitas = 12,

        // Permisos de Exámenes
        CrearExamen = 13,
        EditarExamen = 14,
        EliminarExamen = 15,
        VerExamenes = 16,

        // Permisos de Resultados
        CrearResultado = 17,
        EditarResultado = 18,
        EliminarResultado = 19,
        VerResultados = 20,

        // Permisos de Reportes
        VerReportes = 21,
        ExportarReportes = 22,
    }
}
