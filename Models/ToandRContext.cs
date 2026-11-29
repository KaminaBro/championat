using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace ToAndR;

public partial class ToandRContext : DbContext
{
    public ToandRContext()
    {
    }

    public ToandRContext(DbContextOptions<ToandRContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Crew> Crews { get; set; }

    public virtual DbSet<Enterprise> Enterprises { get; set; }

    public virtual DbSet<Equipment> Equipment { get; set; }

    public virtual DbSet<Grafik> Grafiks { get; set; }

    public virtual DbSet<Material> Materials { get; set; }

    public virtual DbSet<Mecha> Mechas { get; set; }

    public virtual DbSet<Mounth> Mounths { get; set; }

    public virtual DbSet<Pec> Pecs { get; set; }

    public virtual DbSet<Personal> Personals { get; set; }

    public virtual DbSet<Place> Places { get; set; }

    public virtual DbSet<Production> Productions { get; set; }

    public virtual DbSet<Remainder> Remainders { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<Shop> Shops { get; set; }

    public virtual DbSet<Structure> Structures { get; set; }

    public virtual DbSet<TechRem> TechRems { get; set; }

    public virtual DbSet<TimeStandart> TimeStandarts { get; set; }

    public virtual DbSet<Unit> Units { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseNpgsql("Host=192.168.1.65;Port=5432;Database=TOandR;Username=postgres;Password=toor");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Crew>(entity =>
        {
            entity.HasKey(e => e.IdCrew).HasName("crew_pk");

            entity.ToTable("crew", "Ceh");

            entity.Property(e => e.IdCrew).HasColumnName("id_crew");
            entity.Property(e => e.NameCrew)
                .HasColumnType("character varying")
                .HasColumnName("name_crew");
            entity.Property(e => e.Quantity).HasColumnName("quantity");
        });

        modelBuilder.Entity<Enterprise>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("enterprise", "Ceh");

            entity.Property(e => e.FullName)
                .HasColumnType("character varying")
                .HasColumnName("full_name");
            entity.Property(e => e.Industry)
                .HasColumnType("character varying")
                .HasColumnName("industry");
            entity.Property(e => e.NameEnterprise)
                .HasColumnType("character varying")
                .HasColumnName("name_enterprise");
            entity.Property(e => e.QWorkers)
                .HasColumnType("character varying")
                .HasColumnName("q_workers");
            entity.Property(e => e.Year)
                .HasColumnType("character varying")
                .HasColumnName("year");
        });

        modelBuilder.Entity<Equipment>(entity =>
        {
            entity.HasKey(e => e.IdEquipment).HasName("equipment_pk");

            entity.ToTable("equipment", "Ceh");

            entity.Property(e => e.IdEquipment).HasColumnName("id_equipment");
            entity.Property(e => e.Name)
                .HasColumnType("character varying")
                .HasColumnName("name");
        });

        modelBuilder.Entity<Grafik>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("grafik", "Ceh");

            entity.Property(e => e.Equipment)
                .HasColumnType("character varying")
                .HasColumnName("equipment");
            entity.Property(e => e.IdCrew).HasColumnName("id_crew");
            entity.Property(e => e.IdMounth).HasColumnName("id_mounth");
            entity.Property(e => e.PlaneDate)
                .HasColumnType("character varying")
                .HasColumnName("plane_date");
            entity.Property(e => e.ToId)
                .HasColumnType("character varying")
                .HasColumnName("TO-id");

            entity.HasOne(d => d.IdMounthNavigation).WithMany()
                .HasForeignKey(d => d.IdMounth)
                .HasConstraintName("grafik_mounth_fk");

            entity.HasOne(d => d.To).WithMany()
                .HasForeignKey(d => d.ToId)
                .HasConstraintName("grafik_tech_rem_fk");
        });

        modelBuilder.Entity<Material>(entity =>
        {
            entity.HasKey(e => e.CodeMaterial).HasName("material_pk");

            entity.ToTable("material", "Ceh");

            entity.Property(e => e.CodeMaterial)
                .HasColumnType("character varying")
                .HasColumnName("code_material");
            entity.Property(e => e.IdUnit).HasColumnName("id_unit");
            entity.Property(e => e.Name)
                .HasColumnType("character varying")
                .HasColumnName("name");

            entity.HasOne(d => d.IdUnitNavigation).WithMany(p => p.Materials)
                .HasForeignKey(d => d.IdUnit)
                .HasConstraintName("material_unit_fk");
        });

        modelBuilder.Entity<Mecha>(entity =>
        {
            entity.HasKey(e => e.IdMecha).HasName("mecha_pk");

            entity.ToTable("mecha", "Ceh");

            entity.Property(e => e.IdMecha)
                .HasDefaultValueSql("nextval('\"Ceh\".mecha_id_mecha_seq'::regclass)")
                .HasColumnType("character varying")
                .HasColumnName("id_mecha");
            entity.Property(e => e.DateAdd).HasColumnName("date_add");
            entity.Property(e => e.DateIn).HasColumnName("date_in");
            entity.Property(e => e.DateUpdate).HasColumnName("date_update");
            entity.Property(e => e.ElectroPassport)
                .HasColumnType("character varying")
                .HasColumnName("electro_passport");
            entity.Property(e => e.EndGuarantee).HasColumnName("end_guarantee");
            entity.Property(e => e.IdCeh).HasColumnName("id_ceh");
            entity.Property(e => e.Model)
                .HasColumnType("character varying")
                .HasColumnName("model");
            entity.Property(e => e.NameEquipment)
                .HasColumnType("character varying")
                .HasColumnName("name_equipment");
            entity.Property(e => e.Status)
                .HasColumnType("character varying")
                .HasColumnName("status");

            entity.HasOne(d => d.IdCehNavigation).WithMany(p => p.Mechas)
                .HasForeignKey(d => d.IdCeh)
                .HasConstraintName("mecha_shop_fk");
        });

        modelBuilder.Entity<Mounth>(entity =>
        {
            entity.HasKey(e => e.MounthId).HasName("mounth_pk");

            entity.ToTable("mounth", "Ceh");

            entity.Property(e => e.MounthId).HasColumnName("mounth_id");
            entity.Property(e => e.NameMounth)
                .HasColumnType("character varying")
                .HasColumnName("name_mounth");
        });

        modelBuilder.Entity<Pec>(entity =>
        {
            entity.HasKey(e => e.IdPec).HasName("pec_pk");

            entity.ToTable("pec", "Ceh");

            entity.Property(e => e.IdPec).HasColumnName("id_pec");
            entity.Property(e => e.IdCeh).HasColumnName("id_ceh");
            entity.Property(e => e.NamePec)
                .HasColumnType("character varying")
                .HasColumnName("name_pec");
        });

        modelBuilder.Entity<Personal>(entity =>
        {
            entity.HasKey(e => e.IdPersonal).HasName("personal_pk");

            entity.ToTable("personal", "Ceh");

            entity.Property(e => e.IdPersonal).HasColumnName("id_personal");
            entity.Property(e => e.DateRegistr)
                .HasColumnType("character varying")
                .HasColumnName("date_registr");
            entity.Property(e => e.Fio)
                .HasColumnType("character varying")
                .HasColumnName("fio");
            entity.Property(e => e.Gmail)
                .HasColumnType("character varying")
                .HasColumnName("gmail");
            entity.Property(e => e.IdCeh).HasColumnName("id_ceh");
            entity.Property(e => e.IdCrew).HasColumnName("id_crew");
            entity.Property(e => e.IdRole).HasColumnName("id_role");
            entity.Property(e => e.Password)
                .HasColumnType("character varying")
                .HasColumnName("password");
            entity.Property(e => e.Phone)
                .HasColumnType("character varying")
                .HasColumnName("phone");
            entity.Property(e => e.Status).HasColumnName("status");

            entity.HasOne(d => d.IdRoleNavigation).WithMany(p => p.Personals)
                .HasForeignKey(d => d.IdRole)
                .HasConstraintName("personal_role_fk");
        });

        modelBuilder.Entity<Place>(entity =>
        {
            entity.HasKey(e => e.IdPlace).HasName("place_pk");

            entity.ToTable("place", "Ceh");

            entity.Property(e => e.IdPlace).HasColumnName("id_place");
            entity.Property(e => e.Place1)
                .HasColumnType("character varying")
                .HasColumnName("place");
        });

        modelBuilder.Entity<Production>(entity =>
        {
            entity.HasKey(e => e.IdProduction).HasName("production_pk");

            entity.ToTable("production", "Ceh");

            entity.Property(e => e.IdProduction).HasColumnName("id_production");
            entity.Property(e => e.IdEnterprice)
                .HasColumnType("character varying")
                .HasColumnName("id_enterprice");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
        });

        modelBuilder.Entity<Remainder>(entity =>
        {
            entity.HasKey(e => e.IdRemainder).HasName("remainder_pk");

            entity.ToTable("remainder", "Ceh");

            entity.Property(e => e.IdRemainder).HasColumnName("id_remainder");
            entity.Property(e => e.IdMaterial)
                .HasColumnType("character varying")
                .HasColumnName("id_material");
            entity.Property(e => e.IdPlace).HasColumnName("id_place");
            entity.Property(e => e.MinRemainder).HasColumnName("min_remainder");
            entity.Property(e => e.Remainder1).HasColumnName("remainder");

            entity.HasOne(d => d.IdMaterialNavigation).WithMany(p => p.Remainders)
                .HasForeignKey(d => d.IdMaterial)
                .HasConstraintName("remainder_material_fk");

            entity.HasOne(d => d.IdPlaceNavigation).WithMany(p => p.Remainders)
                .HasForeignKey(d => d.IdPlace)
                .HasConstraintName("remainder_place_fk");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.IdRole).HasName("role_pk");

            entity.ToTable("role", "Ceh");

            entity.Property(e => e.IdRole).HasColumnName("id_role");
            entity.Property(e => e.NameRole)
                .HasColumnType("character varying")
                .HasColumnName("name_role");
        });

        modelBuilder.Entity<Shop>(entity =>
        {
            entity.HasKey(e => e.IdCeh).HasName("shop_pk");

            entity.ToTable("shop", "Ceh");

            entity.Property(e => e.IdCeh).HasColumnName("id_ceh");
            entity.Property(e => e.IdCrew).HasColumnName("id_crew");
            entity.Property(e => e.IdEnterprise)
                .HasColumnType("character varying")
                .HasColumnName("id_enterprise");
            entity.Property(e => e.NameCeh)
                .HasColumnType("character varying")
                .HasColumnName("name_ceh");
            entity.Property(e => e.NameHeader).HasColumnName("name_header");
            entity.Property(e => e.NameMaster).HasColumnName("name_master");
            entity.Property(e => e.Purpose)
                .HasColumnType("character varying")
                .HasColumnName("purpose");

            entity.HasOne(d => d.IdCrewNavigation).WithMany(p => p.Shops)
                .HasForeignKey(d => d.IdCrew)
                .HasConstraintName("shop_crew_fk");

            entity.HasOne(d => d.NameHeaderNavigation).WithMany(p => p.ShopNameHeaderNavigations)
                .HasForeignKey(d => d.NameHeader)
                .HasConstraintName("shop_personal_fk");

            entity.HasOne(d => d.NameMasterNavigation).WithMany(p => p.ShopNameMasterNavigations)
                .HasForeignKey(d => d.NameMaster)
                .HasConstraintName("shop_personal_fk_1");
        });

        modelBuilder.Entity<Structure>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("structure_pk");

            entity.ToTable("structure", "Ceh");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.IdCeh).HasColumnName("id_ceh");
            entity.Property(e => e.IdEnterprice)
                .HasColumnType("character varying")
                .HasColumnName("id_enterprice");
        });

        modelBuilder.Entity<TechRem>(entity =>
        {
            entity.HasKey(e => e.Code).HasName("tech_rem_pk");

            entity.ToTable("tech_rem", "Ceh");

            entity.Property(e => e.Code)
                .HasColumnType("character varying")
                .HasColumnName("code");
            entity.Property(e => e.Discription)
                .HasColumnType("character varying")
                .HasColumnName("discription");
            entity.Property(e => e.Name)
                .HasColumnType("character varying")
                .HasColumnName("name");
            entity.Property(e => e.Periodicity)
                .HasColumnType("character varying")
                .HasColumnName("periodicity");
        });

        modelBuilder.Entity<TimeStandart>(entity =>
        {
            entity.HasKey(e => e.IdTime).HasName("time_standarts_pk");

            entity.ToTable("time_standarts", "Ceh");

            entity.Property(e => e.IdTime).HasColumnName("id_time");
            entity.Property(e => e.IdEquipment).HasColumnName("id_equipment");
            entity.Property(e => e.IdTypeToir)
                .HasColumnType("character varying")
                .HasColumnName("id_type_toir");
            entity.Property(e => e.Time)
                .HasColumnType("character varying")
                .HasColumnName("time");

            entity.HasOne(d => d.IdEquipmentNavigation).WithMany(p => p.TimeStandarts)
                .HasForeignKey(d => d.IdEquipment)
                .HasConstraintName("time_standarts_equipment_fk");

            entity.HasOne(d => d.IdTypeToirNavigation).WithMany(p => p.TimeStandarts)
                .HasForeignKey(d => d.IdTypeToir)
                .HasConstraintName("time_standarts_tech_rem_fk");
        });

        modelBuilder.Entity<Unit>(entity =>
        {
            entity.HasKey(e => e.IdUnit).HasName("unit_pk");

            entity.ToTable("unit", "Ceh");

            entity.Property(e => e.IdUnit).HasColumnName("id_unit");
            entity.Property(e => e.UnitName)
                .HasColumnType("character varying")
                .HasColumnName("unit_name");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
