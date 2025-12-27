using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace rpm.models;

public partial class RpmContext : DbContext
{
    public RpmContext()
    {
    }

    public RpmContext(DbContextOptions<RpmContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Ad> Ads { get; set; }

    public virtual DbSet<Bronir> Bronirs { get; set; }

    public virtual DbSet<Del> Dels { get; set; }

    public virtual DbSet<Favorite> Favorites { get; set; }

    public virtual DbSet<Jalob> Jalobs { get; set; }

    public virtual DbSet<U> Us { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseSqlServer("Data Source=localhost\\mysql;Initial Catalog=rpm;Integrated Security=True;Trust Server Certificate=True");
        }
    }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Ad>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__ad__3213E83FEDF62050");

            entity.ToTable("ad");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CVives)
                .HasDefaultValue(0)
                .HasColumnName("c_vives");
            entity.Property(e => e.CrDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnName("cr_date");
            entity.Property(e => e.Email)
                .HasMaxLength(50)
                .HasDefaultValue(" ")
                .HasColumnName("email");
            entity.Property(e => e.IdUs).HasColumnName("id_us");
            entity.Property(e => e.Opis)
                .HasMaxLength(300)
                .HasDefaultValue(" ")
                .HasColumnName("opis");
            entity.Property(e => e.PNumb)
                .HasMaxLength(30)
                .HasColumnName("p_numb");
            entity.Property(e => e.Photo)
                .HasMaxLength(100)
                .HasColumnName("photo");
            entity.Property(e => e.Price)
                .HasColumnType("money")
                .HasColumnName("price");
            entity.Property(e => e.Stat)
                .HasMaxLength(20)
                .HasColumnName("stat");
            entity.Property(e => e.Title)
                .HasMaxLength(75)
                .HasColumnName("title");
            entity.Property(e => e.UpDate).HasColumnName("up_date");

            entity.HasOne(d => d.IdUsNavigation).WithMany(p => p.Ads)
                .HasForeignKey(d => d.IdUs)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_ad_us");
        });

        modelBuilder.Entity<Bronir>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__bronir__3213E83F3094DF1F");

            entity.ToTable("bronir");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.DateBron)
                .HasDefaultValueSql("(getdate())")
                .HasColumnName("date_bron");
            entity.Property(e => e.IdAd).HasColumnName("id_ad");
            entity.Property(e => e.IdUs).HasColumnName("id_us");
            entity.Property(e => e.IdZakazch).HasColumnName("id_zakazch");
            entity.Property(e => e.Ispaid)
                .HasDefaultValue(false)
                .HasColumnName("ispaid");
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .HasColumnName("status");
        });

        modelBuilder.Entity<Del>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__del__3213E83F2B7B7CE3");

            entity.ToTable("del");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Adress)
                .HasMaxLength(50)
                .HasColumnName("adress");
            entity.Property(e => e.CrAdd).HasColumnName("cr_add");
            entity.Property(e => e.IdAd).HasColumnName("id_ad");
            entity.Property(e => e.IdUs).HasColumnName("id_us");
            entity.Property(e => e.Status)
                .HasMaxLength(15)
                .HasColumnName("status");

            entity.HasOne(d => d.IdAdNavigation).WithMany(p => p.Dels)
                .HasForeignKey(d => d.IdAd)
                .HasConstraintName("fk_del_ad");

            entity.HasOne(d => d.IdUsNavigation).WithMany(p => p.Dels)
                .HasForeignKey(d => d.IdUs)
                .HasConstraintName("fk_del_us");
        });

        modelBuilder.Entity<Favorite>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__favorite__3213E83F638F26CA");

            entity.ToTable("favorite");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CrDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnName("cr_date");
            entity.Property(e => e.IdAd).HasColumnName("id_ad");
            entity.Property(e => e.IdUs).HasColumnName("id_us");

            entity.HasOne(d => d.IdAdNavigation).WithMany(p => p.Favorites)
                .HasForeignKey(d => d.IdAd)
                .HasConstraintName("fk_favorite_ad");

            entity.HasOne(d => d.IdUsNavigation).WithMany(p => p.Favorites)
                .HasForeignKey(d => d.IdUs)
                .HasConstraintName("fk_favorite_us");
        });

        modelBuilder.Entity<Jalob>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__jalob__3213E83FD1A0B412");

            entity.ToTable("jalob");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CrDate).HasColumnName("cr_date");
            entity.Property(e => e.IdAd).HasColumnName("id_ad");
            entity.Property(e => e.IdUs).HasColumnName("id_us");
            entity.Property(e => e.Reason)
                .HasMaxLength(50)
                .HasColumnName("reason");
            entity.Property(e => e.Status)
                .HasMaxLength(15)
                .HasColumnName("status");

            entity.HasOne(d => d.IdAdNavigation).WithMany(p => p.Jalobs)
                .HasForeignKey(d => d.IdAd)
                .HasConstraintName("fk_jalob_ad");

            entity.HasOne(d => d.IdUsNavigation).WithMany(p => p.Jalobs)
                .HasForeignKey(d => d.IdUs)
                .HasConstraintName("fk_jalob_us");
        });

        modelBuilder.Entity<U>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__us__3213E83F5607CEF1");

            entity.ToTable("us");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.DateRegist)
                .HasDefaultValueSql("(getdate())")
                .HasColumnName("date_regist");
            entity.Property(e => e.Email)
                .HasMaxLength(50)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("email");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasColumnName("name");
            entity.Property(e => e.PNumb)
                .HasMaxLength(30)
                .HasColumnName("p_numb");
            entity.Property(e => e.Passw)
                .HasMaxLength(255)
                .HasColumnName("passw");
            entity.Property(e => e.Priority)
                .HasDefaultValue(0)
                .HasColumnName("priority");
            entity.Property(e => e.Surname)
                .HasMaxLength(50)
                .HasDefaultValueSql("(NULL)")
                .HasColumnName("surname");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
