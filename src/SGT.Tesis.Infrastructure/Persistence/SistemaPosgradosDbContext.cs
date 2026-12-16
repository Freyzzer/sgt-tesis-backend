using Microsoft.EntityFrameworkCore;
using SGT.Tesis.Domain.Entities.Academic;
using SGT.Tesis.Domain.Entities.Audit;
using SGT.Tesis.Domain.Entities.Documents;
using SGT.Tesis.Domain.Entities.Evaluation;
using SGT.Tesis.Domain.Entities.Projects;
using SGT.Tesis.Domain.Entities.Security;

namespace SGT.Tesis.Infrastructure.Persistence;

/// <summary>
/// Contexto EF Core para el esquema "SistemaPosgrados" (SQL adjunto). Se mantiene separado del contexto activo
/// <see cref="AppDbContext"/> para no mezclar modelos/migraciones mientras la aplicación usa el flujo de tesis actual.
/// </summary>
public class SistemaPosgradosDbContext(DbContextOptions<SistemaPosgradosDbContext> options) : DbContext(options)
{
    public DbSet<Cohorte> Cohortes => Set<Cohorte>();
    public DbSet<Docente> Docentes => Set<Docente>();
    public DbSet<Estudiante> Estudiantes => Set<Estudiante>();
    public DbSet<LineaInvestigacion> LineasInvestigacion => Set<LineaInvestigacion>();
    public DbSet<Programa> Programas => Set<Programa>();
    public DbSet<AuditoriaEvento> AuditoriaEventos => Set<AuditoriaEvento>();
    public DbSet<ConsentimientoUsuario> ConsentimientosUsuario => Set<ConsentimientoUsuario>();
    public DbSet<Documento> Documentos => Set<Documento>();
    public DbSet<DocumentoLegal> DocumentosLegales => Set<DocumentoLegal>();
    public DbSet<Revision> Revisiones => Set<Revision>();
    public DbSet<VersionDocumento> VersionesDocumento => Set<VersionDocumento>();
    public DbSet<Publicacion> Publicaciones => Set<Publicacion>();
    public DbSet<ResultadoEvaluacion> ResultadosEvaluaciones => Set<ResultadoEvaluacion>();
    public DbSet<SolicitudDistincion> SolicitudesDistincion => Set<SolicitudDistincion>();
    public DbSet<Sustentacion> Sustentaciones => Set<Sustentacion>();
    public DbSet<SustentacionJurado> SustentacionesJurados => Set<SustentacionJurado>();
    public DbSet<ProyectoTesis> ProyectosTesis => Set<ProyectoTesis>();
    public DbSet<ProyectoTutor> ProyectosTutores => Set<ProyectoTutor>();
    public DbSet<Rol> Roles => Set<Rol>();
    public DbSet<SesionUsuario> SesionesUsuario => Set<SesionUsuario>();
    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<UsuarioRol> UsuariosRoles => Set<UsuarioRol>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<ProyectoTutor>(entity =>
        {
            entity.HasKey(pt => new { pt.ProyectoTesisId, pt.DocenteId, pt.FechaAsignacion });
        });

        modelBuilder.Entity<SustentacionJurado>(entity =>
        {
            entity.HasKey(sj => new { sj.SustentacionId, sj.DocenteId });
        });

        modelBuilder.Entity<UsuarioRol>(entity =>
        {
            entity.HasKey(ur => new { ur.UsuarioId, ur.RolId });
        });

        // Solo configuraciones del esquema SistemaPosgrados.
        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(SistemaPosgradosDbContext).Assembly,
            type => type.Namespace is not null && type.Namespace.Contains(".Configurations.Legacy", StringComparison.Ordinal));

        foreach (var foreignKey in modelBuilder.Model.GetEntityTypes().SelectMany(e => e.GetForeignKeys()))
        {
            if (!foreignKey.IsOwnership && foreignKey.DeleteBehavior == DeleteBehavior.Cascade)
            {
                foreignKey.DeleteBehavior = DeleteBehavior.Restrict;
            }
        }
    }
}
