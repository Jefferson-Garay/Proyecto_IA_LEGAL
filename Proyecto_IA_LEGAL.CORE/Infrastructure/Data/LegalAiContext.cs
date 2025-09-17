using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Proyecto_IA_LEGAL.CORE.Core.Entities;

namespace Proyecto_IA_LEGAL.CORE.Infrastructure.Data;

public partial class LegalAiContext : DbContext
{
    public LegalAiContext()
    {
    }

    public LegalAiContext(DbContextOptions<LegalAiContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Articulo> Articulo { get; set; }

    public virtual DbSet<Caso> Caso { get; set; }

    public virtual DbSet<CitaRespuesta> CitaRespuesta { get; set; }

    public virtual DbSet<Clausula> Clausula { get; set; }

    public virtual DbSet<Cliente> Cliente { get; set; }

    public virtual DbSet<Consentimiento> Consentimiento { get; set; }

    public virtual DbSet<Consulta> Consulta { get; set; }

    public virtual DbSet<Contrato> Contrato { get; set; }

    public virtual DbSet<DocumentoCaso> DocumentoCaso { get; set; }

    public virtual DbSet<DocumentoGenerado> DocumentoGenerado { get; set; }

    public virtual DbSet<EmbeddingArticulo> EmbeddingArticulo { get; set; }

    public virtual DbSet<EmbeddingClausula> EmbeddingClausula { get; set; }

    public virtual DbSet<Jurisdiccion> Jurisdiccion { get; set; }

    public virtual DbSet<Ley> Ley { get; set; }

    public virtual DbSet<Plantilla> Plantilla { get; set; }

    public virtual DbSet<PreguntaPlantilla> PreguntaPlantilla { get; set; }

    public virtual DbSet<Recordatorio> Recordatorio { get; set; }

    public virtual DbSet<Respuesta> Respuesta { get; set; }

    public virtual DbSet<Rol> Rol { get; set; }

    public virtual DbSet<Usuario> Usuario { get; set; }

    public virtual DbSet<VersionArticulo> VersionArticulo { get; set; }

    public virtual DbSet<VersionContrato> VersionContrato { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=JEFFFERSON;Database=LegalAI;Integrated Security=True;TrustServerCertificate=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Articulo>(entity =>
        {
            entity.HasKey(e => e.IdArticulo).HasName("PK__Articulo__AABB74225F64350B");

            entity.Property(e => e.IdArticulo).HasColumnName("idArticulo");
            entity.Property(e => e.Encabezado)
                .HasMaxLength(300)
                .HasColumnName("encabezado");
            entity.Property(e => e.IdLey).HasColumnName("idLey");
            entity.Property(e => e.Numero)
                .HasMaxLength(50)
                .HasColumnName("numero");

            entity.HasOne(d => d.IdLeyNavigation).WithMany(p => p.Articulo)
                .HasForeignKey(d => d.IdLey)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Articulo__idLey__49C3F6B7");
        });

        modelBuilder.Entity<Caso>(entity =>
        {
            entity.HasKey(e => e.IdCaso).HasName("PK__Caso__8BA3F09D941C94A1");

            entity.Property(e => e.IdCaso).HasColumnName("idCaso");
            entity.Property(e => e.Estado)
                .HasMaxLength(50)
                .HasDefaultValue("ABIERTO")
                .HasColumnName("estado");
            entity.Property(e => e.FechaApertura)
                .HasDefaultValueSql("(sysutcdatetime())")
                .HasColumnName("fechaApertura");
            entity.Property(e => e.IdCliente).HasColumnName("idCliente");
            entity.Property(e => e.IdUsuarioResponsable).HasColumnName("idUsuarioResponsable");
            entity.Property(e => e.TipoAsunto)
                .HasMaxLength(100)
                .HasColumnName("tipoAsunto");
            entity.Property(e => e.Titulo)
                .HasMaxLength(200)
                .HasColumnName("titulo");

            entity.HasOne(d => d.IdClienteNavigation).WithMany(p => p.Caso)
                .HasForeignKey(d => d.IdCliente)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Caso__idCliente__6E01572D");

            entity.HasOne(d => d.IdUsuarioResponsableNavigation).WithMany(p => p.Caso)
                .HasForeignKey(d => d.IdUsuarioResponsable)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Caso__idUsuarioR__6EF57B66");
        });

        modelBuilder.Entity<CitaRespuesta>(entity =>
        {
            entity.HasKey(e => e.IdCita).HasName("PK__CitaResp__814F3126ECA7E45E");

            entity.Property(e => e.IdCita).HasColumnName("idCita");
            entity.Property(e => e.IdFuente).HasColumnName("idFuente");
            entity.Property(e => e.IdRespuesta).HasColumnName("idRespuesta");
            entity.Property(e => e.Puntaje).HasColumnName("puntaje");
            entity.Property(e => e.TipoFuente)
                .HasMaxLength(40)
                .HasColumnName("tipoFuente");

            entity.HasOne(d => d.IdRespuestaNavigation).WithMany(p => p.CitaRespuesta)
                .HasForeignKey(d => d.IdRespuesta)
                .HasConstraintName("FK__CitaRespu__idRes__5DCAEF64");
        });

        modelBuilder.Entity<Clausula>(entity =>
        {
            entity.HasKey(e => e.IdClausula).HasName("PK__Clausula__E483FE59BF66DE66");

            entity.Property(e => e.IdClausula).HasColumnName("idClausula");
            entity.Property(e => e.EsAmbiguo).HasColumnName("esAmbiguo");
            entity.Property(e => e.EtiquetaRiesgo)
                .HasMaxLength(80)
                .HasColumnName("etiquetaRiesgo");
            entity.Property(e => e.IdVersion).HasColumnName("idVersion");
            entity.Property(e => e.NumeroClausula).HasColumnName("numeroClausula");
            entity.Property(e => e.NumeroPagina).HasColumnName("numeroPagina");
            entity.Property(e => e.Texto).HasColumnName("texto");

            entity.HasOne(d => d.IdVersionNavigation).WithMany(p => p.Clausula)
                .HasForeignKey(d => d.IdVersion)
                .HasConstraintName("FK__Clausula__idVers__3E52440B");
        });

        modelBuilder.Entity<Cliente>(entity =>
        {
            entity.HasKey(e => e.IdCliente).HasName("PK__Cliente__885457EE833DF133");

            entity.Property(e => e.IdCliente).HasColumnName("idCliente");
            entity.Property(e => e.FechaCreacion)
                .HasDefaultValueSql("(sysutcdatetime())")
                .HasColumnName("fechaCreacion");
            entity.Property(e => e.Nombre)
                .HasMaxLength(200)
                .HasColumnName("nombre");
        });

        modelBuilder.Entity<Consentimiento>(entity =>
        {
            entity.HasKey(e => e.IdConsentimiento).HasName("PK__Consenti__944887A258E0E7B0");

            entity.Property(e => e.IdConsentimiento).HasColumnName("idConsentimiento");
            entity.Property(e => e.Alcance)
                .HasMaxLength(200)
                .HasColumnName("alcance");
            entity.Property(e => e.FechaOtorgado)
                .HasDefaultValueSql("(sysutcdatetime())")
                .HasColumnName("fechaOtorgado");
            entity.Property(e => e.FechaRevocado).HasColumnName("fechaRevocado");
            entity.Property(e => e.IdCliente).HasColumnName("idCliente");
            entity.Property(e => e.IdUsuario).HasColumnName("idUsuario");

            entity.HasOne(d => d.IdClienteNavigation).WithMany(p => p.Consentimiento)
                .HasForeignKey(d => d.IdCliente)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Consentim__idCli__797309D9");

            entity.HasOne(d => d.IdUsuarioNavigation).WithMany(p => p.Consentimiento)
                .HasForeignKey(d => d.IdUsuario)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Consentim__idUsu__7A672E12");
        });

        modelBuilder.Entity<Consulta>(entity =>
        {
            entity.HasKey(e => e.IdConsulta).HasName("PK__Consulta__CA9C61F57357962E");

            entity.Property(e => e.IdConsulta).HasColumnName("idConsulta");
            entity.Property(e => e.FechaConsulta)
                .HasDefaultValueSql("(sysutcdatetime())")
                .HasColumnName("fechaConsulta");
            entity.Property(e => e.IdCliente).HasColumnName("idCliente");
            entity.Property(e => e.IdUsuario).HasColumnName("idUsuario");
            entity.Property(e => e.TextoPregunta).HasColumnName("textoPregunta");

            entity.HasOne(d => d.IdClienteNavigation).WithMany(p => p.Consulta)
                .HasForeignKey(d => d.IdCliente)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Consulta__idClie__5441852A");

            entity.HasOne(d => d.IdUsuarioNavigation).WithMany(p => p.Consulta)
                .HasForeignKey(d => d.IdUsuario)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Consulta__idUsua__5535A963");
        });

        modelBuilder.Entity<Contrato>(entity =>
        {
            entity.HasKey(e => e.IdContrato).HasName("PK__Contrato__91431FE16957ABC7");

            entity.Property(e => e.IdContrato).HasColumnName("idContrato");
            entity.Property(e => e.CreadoPor).HasColumnName("creadoPor");
            entity.Property(e => e.FechaCreacion)
                .HasDefaultValueSql("(sysutcdatetime())")
                .HasColumnName("fechaCreacion");
            entity.Property(e => e.IdCliente).HasColumnName("idCliente");
            entity.Property(e => e.Titulo)
                .HasMaxLength(300)
                .HasColumnName("titulo");

            entity.HasOne(d => d.CreadoPorNavigation).WithMany(p => p.Contrato)
                .HasForeignKey(d => d.CreadoPor)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Contrato__creado__34C8D9D1");

            entity.HasOne(d => d.IdClienteNavigation).WithMany(p => p.Contrato)
                .HasForeignKey(d => d.IdCliente)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Contrato__idClie__33D4B598");
        });

        modelBuilder.Entity<DocumentoCaso>(entity =>
        {
            entity.HasKey(e => e.IdDocumentoCaso).HasName("PK__Document__EF8EC8D599C04FC7");

            entity.Property(e => e.IdDocumentoCaso).HasColumnName("idDocumentoCaso");
            entity.Property(e => e.IdCaso).HasColumnName("idCaso");
            entity.Property(e => e.IdFuente).HasColumnName("idFuente");
            entity.Property(e => e.TipoFuente)
                .HasMaxLength(50)
                .HasColumnName("tipoFuente");

            entity.HasOne(d => d.IdCasoNavigation).WithMany(p => p.DocumentoCaso)
                .HasForeignKey(d => d.IdCaso)
                .HasConstraintName("FK__Documento__idCas__73BA3083");
        });

        modelBuilder.Entity<DocumentoGenerado>(entity =>
        {
            entity.HasKey(e => e.IdDocumento).HasName("PK__Document__572A36FC806919A6");

            entity.Property(e => e.IdDocumento).HasColumnName("idDocumento");
            entity.Property(e => e.FechaCreacion)
                .HasDefaultValueSql("(sysutcdatetime())")
                .HasColumnName("fechaCreacion");
            entity.Property(e => e.IdCliente).HasColumnName("idCliente");
            entity.Property(e => e.IdPlantilla).HasColumnName("idPlantilla");
            entity.Property(e => e.IdUsuario).HasColumnName("idUsuario");
            entity.Property(e => e.RespuestasJson).HasColumnName("respuestasJson");
            entity.Property(e => e.RutaArchivo)
                .HasMaxLength(500)
                .HasColumnName("rutaArchivo");

            entity.HasOne(d => d.IdClienteNavigation).WithMany(p => p.DocumentoGenerado)
                .HasForeignKey(d => d.IdCliente)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Documento__idCli__68487DD7");

            entity.HasOne(d => d.IdPlantillaNavigation).WithMany(p => p.DocumentoGenerado)
                .HasForeignKey(d => d.IdPlantilla)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Documento__idPla__6A30C649");

            entity.HasOne(d => d.IdUsuarioNavigation).WithMany(p => p.DocumentoGenerado)
                .HasForeignKey(d => d.IdUsuario)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Documento__idUsu__693CA210");
        });

        modelBuilder.Entity<EmbeddingArticulo>(entity =>
        {
            entity.HasKey(e => e.IdVersionArticulo).HasName("PK__Embeddin__BCFA5F093C5E758A");

            entity.Property(e => e.IdVersionArticulo)
                .ValueGeneratedNever()
                .HasColumnName("idVersionArticulo");
            entity.Property(e => e.Dimension).HasColumnName("dimension");
            entity.Property(e => e.Vector).HasColumnName("vector");

            entity.HasOne(d => d.IdVersionArticuloNavigation).WithOne(p => p.EmbeddingArticulo)
                .HasForeignKey<EmbeddingArticulo>(d => d.IdVersionArticulo)
                .HasConstraintName("FK__Embedding__idVer__5165187F");
        });

        modelBuilder.Entity<EmbeddingClausula>(entity =>
        {
            entity.HasKey(e => e.IdClausula).HasName("PK__Embeddin__E483FE59347C7E16");

            entity.Property(e => e.IdClausula)
                .ValueGeneratedNever()
                .HasColumnName("idClausula");
            entity.Property(e => e.Dimension).HasColumnName("dimension");
            entity.Property(e => e.Vector).HasColumnName("vector");

            entity.HasOne(d => d.IdClausulaNavigation).WithOne(p => p.EmbeddingClausula)
                .HasForeignKey<EmbeddingClausula>(d => d.IdClausula)
                .HasConstraintName("FK__Embedding__idCla__4222D4EF");
        });

        modelBuilder.Entity<Jurisdiccion>(entity =>
        {
            entity.HasKey(e => e.IdJurisdiccion).HasName("PK__Jurisdic__A995455DA6BA392B");

            entity.Property(e => e.IdJurisdiccion).HasColumnName("idJurisdiccion");
            entity.Property(e => e.CodigoPais)
                .HasMaxLength(5)
                .HasColumnName("codigoPais");
            entity.Property(e => e.Nombre)
                .HasMaxLength(200)
                .HasColumnName("nombre");
            entity.Property(e => e.Region)
                .HasMaxLength(100)
                .HasColumnName("region");
        });

        modelBuilder.Entity<Ley>(entity =>
        {
            entity.HasKey(e => e.IdLey).HasName("PK__Ley__3C70C1E921312C99");

            entity.Property(e => e.IdLey).HasColumnName("idLey");
            entity.Property(e => e.Categoria)
                .HasMaxLength(100)
                .HasColumnName("categoria");
            entity.Property(e => e.Codigo)
                .HasMaxLength(50)
                .HasColumnName("codigo");
            entity.Property(e => e.IdJurisdiccion).HasColumnName("idJurisdiccion");
            entity.Property(e => e.Titulo)
                .HasMaxLength(300)
                .HasColumnName("titulo");

            entity.HasOne(d => d.IdJurisdiccionNavigation).WithMany(p => p.Ley)
                .HasForeignKey(d => d.IdJurisdiccion)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Ley__idJurisdicc__46E78A0C");
        });

        modelBuilder.Entity<Plantilla>(entity =>
        {
            entity.HasKey(e => e.IdPlantilla).HasName("PK__Plantill__F2E097D7B758F297");

            entity.Property(e => e.IdPlantilla).HasColumnName("idPlantilla");
            entity.Property(e => e.Activa)
                .HasDefaultValue(true)
                .HasColumnName("activa");
            entity.Property(e => e.Categoria)
                .HasMaxLength(100)
                .HasColumnName("categoria");
            entity.Property(e => e.Cuerpo).HasColumnName("cuerpo");
            entity.Property(e => e.IdJurisdiccion).HasColumnName("idJurisdiccion");
            entity.Property(e => e.Nombre)
                .HasMaxLength(200)
                .HasColumnName("nombre");
            entity.Property(e => e.NumeroVersion).HasColumnName("numeroVersion");

            entity.HasOne(d => d.IdJurisdiccionNavigation).WithMany(p => p.Plantilla)
                .HasForeignKey(d => d.IdJurisdiccion)
                .HasConstraintName("FK__Plantilla__idJur__60A75C0F");
        });

        modelBuilder.Entity<PreguntaPlantilla>(entity =>
        {
            entity.HasKey(e => e.IdPregunta).HasName("PK__Pregunta__623EEC428DD84220");

            entity.Property(e => e.IdPregunta).HasColumnName("idPregunta");
            entity.Property(e => e.Enunciado)
                .HasMaxLength(300)
                .HasColumnName("enunciado");
            entity.Property(e => e.IdPlantilla).HasColumnName("idPlantilla");
            entity.Property(e => e.NombreVariable)
                .HasMaxLength(100)
                .HasColumnName("nombreVariable");
            entity.Property(e => e.Requerido)
                .HasDefaultValue(true)
                .HasColumnName("requerido");
            entity.Property(e => e.TipoDato)
                .HasMaxLength(50)
                .HasColumnName("tipoDato");

            entity.HasOne(d => d.IdPlantillaNavigation).WithMany(p => p.PreguntaPlantilla)
                .HasForeignKey(d => d.IdPlantilla)
                .HasConstraintName("FK__PreguntaP__idPla__6477ECF3");
        });

        modelBuilder.Entity<Recordatorio>(entity =>
        {
            entity.HasKey(e => e.IdRecordatorio).HasName("PK__Recordat__D132AA429517989C");

            entity.Property(e => e.IdRecordatorio).HasColumnName("idRecordatorio");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(200)
                .HasColumnName("descripcion");
            entity.Property(e => e.FechaEnviado).HasColumnName("fechaEnviado");
            entity.Property(e => e.FechaVencimiento).HasColumnName("fechaVencimiento");
            entity.Property(e => e.IdCaso).HasColumnName("idCaso");

            entity.HasOne(d => d.IdCasoNavigation).WithMany(p => p.Recordatorio)
                .HasForeignKey(d => d.IdCaso)
                .HasConstraintName("FK__Recordato__idCas__76969D2E");
        });

        modelBuilder.Entity<Respuesta>(entity =>
        {
            entity.HasKey(e => e.IdRespuesta).HasName("PK__Respuest__8AB5BFC82FB2A30A");

            entity.Property(e => e.IdRespuesta).HasColumnName("idRespuesta");
            entity.Property(e => e.FechaCreacion)
                .HasDefaultValueSql("(sysutcdatetime())")
                .HasColumnName("fechaCreacion");
            entity.Property(e => e.IdConsulta).HasColumnName("idConsulta");
            entity.Property(e => e.TextoRespuesta).HasColumnName("textoRespuesta");
            entity.Property(e => e.TieneRiesgo).HasColumnName("tieneRiesgo");

            entity.HasOne(d => d.IdConsultaNavigation).WithMany(p => p.Respuesta)
                .HasForeignKey(d => d.IdConsulta)
                .HasConstraintName("FK__Respuesta__idCon__59063A47");
        });

        modelBuilder.Entity<Rol>(entity =>
        {
            entity.HasKey(e => e.IdRol).HasName("PK__Rol__3C872F76CB04E69A");

            entity.HasIndex(e => e.Nombre, "UQ__Rol__72AFBCC61C1DA7A3").IsUnique();

            entity.Property(e => e.IdRol).HasColumnName("idRol");
            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .HasColumnName("nombre");
        });

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasKey(e => e.IdUsuario).HasName("PK__Usuario__645723A6285A7A3D");

            entity.HasIndex(e => e.Correo, "UQ__Usuario__2A586E0B0D04F164").IsUnique();

            entity.Property(e => e.IdUsuario).HasColumnName("idUsuario");
            entity.Property(e => e.Activo)
                .HasDefaultValue(true)
                .HasColumnName("activo");
            entity.Property(e => e.Correo)
                .HasMaxLength(200)
                .HasColumnName("correo");
            entity.Property(e => e.FechaCreacion)
                .HasDefaultValueSql("(sysutcdatetime())")
                .HasColumnName("fechaCreacion");
            entity.Property(e => e.HashContrasena)
                .HasMaxLength(64)
                .HasColumnName("hashContrasena");
            entity.Property(e => e.IdCliente).HasColumnName("idCliente");
            entity.Property(e => e.Nombre)
                .HasMaxLength(200)
                .HasColumnName("nombre");

            entity.HasOne(d => d.IdClienteNavigation).WithMany(p => p.Usuario)
                .HasForeignKey(d => d.IdCliente)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Usuario__idClien__286302EC");

            entity.HasMany(d => d.IdRol).WithMany(p => p.IdUsuario)
                .UsingEntity<Dictionary<string, object>>(
                    "UsuarioRol",
                    r => r.HasOne<Rol>().WithMany()
                        .HasForeignKey("IdRol")
                        .HasConstraintName("FK__UsuarioRo__idRol__30F848ED"),
                    l => l.HasOne<Usuario>().WithMany()
                        .HasForeignKey("IdUsuario")
                        .HasConstraintName("FK__UsuarioRo__idUsu__300424B4"),
                    j =>
                    {
                        j.HasKey("IdUsuario", "IdRol").HasName("PK__UsuarioR__179F5151FB58F4DB");
                        j.IndexerProperty<long>("IdUsuario").HasColumnName("idUsuario");
                        j.IndexerProperty<long>("IdRol").HasColumnName("idRol");
                    });
        });

        modelBuilder.Entity<VersionArticulo>(entity =>
        {
            entity.HasKey(e => e.IdVersionArticulo).HasName("PK__VersionA__BCFA5F09DA37B1C6");

            entity.Property(e => e.IdVersionArticulo).HasColumnName("idVersionArticulo");
            entity.Property(e => e.EsActual)
                .HasDefaultValue(true)
                .HasColumnName("esActual");
            entity.Property(e => e.IdArticulo).HasColumnName("idArticulo");
            entity.Property(e => e.NumeroVersion).HasColumnName("numeroVersion");
            entity.Property(e => e.Texto).HasColumnName("texto");
            entity.Property(e => e.UrlFuente)
                .HasMaxLength(500)
                .HasColumnName("urlFuente");
            entity.Property(e => e.VigenteDesde)
                .HasDefaultValueSql("(getdate())")
                .HasColumnName("vigenteDesde");
            entity.Property(e => e.VigenteHasta).HasColumnName("vigenteHasta");

            entity.HasOne(d => d.IdArticuloNavigation).WithMany(p => p.VersionArticulo)
                .HasForeignKey(d => d.IdArticulo)
                .HasConstraintName("FK__VersionAr__idArt__4CA06362");
        });

        modelBuilder.Entity<VersionContrato>(entity =>
        {
            entity.HasKey(e => e.IdVersion).HasName("PK__VersionC__BBD5F8B2269797A1");

            entity.HasIndex(e => new { e.IdContrato, e.NumeroVersion }, "UQ_VersionContrato").IsUnique();

            entity.Property(e => e.IdVersion).HasColumnName("idVersion");
            entity.Property(e => e.EsActual)
                .HasDefaultValue(true)
                .HasColumnName("esActual");
            entity.Property(e => e.FechaSubida)
                .HasDefaultValueSql("(sysutcdatetime())")
                .HasColumnName("fechaSubida");
            entity.Property(e => e.HashArchivo)
                .HasMaxLength(64)
                .HasColumnName("hashArchivo");
            entity.Property(e => e.IdContrato).HasColumnName("idContrato");
            entity.Property(e => e.NumeroVersion).HasColumnName("numeroVersion");
            entity.Property(e => e.RutaArchivo)
                .HasMaxLength(500)
                .HasColumnName("rutaArchivo");

            entity.HasOne(d => d.IdContratoNavigation).WithMany(p => p.VersionContrato)
                .HasForeignKey(d => d.IdContrato)
                .HasConstraintName("FK__VersionCo__idCon__398D8EEE");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
