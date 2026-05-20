using LibraryManagement.API.Enums;
using LibraryManagement.API.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.API.Data;

public partial class AppDbContext : DbContext
{
    public AppDbContext()
    {
    }

    public AppDbContext(DbContextOptions<AppDbContext> options): base(options)
    {
    }

    public virtual DbSet<Author> Authors { get; set; }

    public virtual DbSet<Book> Books { get; set; }

    public virtual DbSet<Bookcategory> Bookcategories { get; set; }

    public virtual DbSet<Bookcopy> Bookcopies { get; set; }

    public virtual DbSet<Member> Members { get; set; }

    public virtual DbSet<Membershiptype> Membershiptypes { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Author>(entity =>
        {
            entity.HasKey(e => e.Authorid);

            entity.ToTable("authors");

            entity.Property(e => e.Authorid)
                .HasColumnName("authorid");

            entity.Property(e => e.Authorname)
                .HasMaxLength(150)
                .HasColumnName("authorname");
        });

        modelBuilder.Entity<Book>(entity =>
        {
            entity.HasKey(e => e.Bookid);

            entity.ToTable("books");

            entity.HasIndex(e => e.Isbn)
                .IsUnique();

            entity.Property(e => e.Bookid)
                .HasColumnName("bookid");

            entity.Property(e => e.Title)
                .HasMaxLength(150)
                .HasColumnName("title");

            entity.Property(e => e.Isbn)
                .HasMaxLength(30)
                .HasColumnName("isbn");

            entity.Property(e => e.Publishedyear)
                .HasColumnName("publishedyear");

            entity.Property(e => e.Categoryid)
                .HasColumnName("categoryid");

            entity.Property(e => e.Publisher)
                .HasMaxLength(150)
                .HasColumnName("publisher");

            entity.Property(e => e.Description)
                .HasColumnName("description");

            entity.Property(e => e.Createdat)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("createdat");

            entity.HasOne(d => d.Category)
                .WithMany(p => p.Books)
                .HasForeignKey(d => d.Categoryid)
                .OnDelete(DeleteBehavior.ClientSetNull);

            entity.HasMany(d => d.Authors)
                .WithMany(p => p.Books)
                .UsingEntity<Dictionary<string, object>>
                (
                    "Bookauthor",

                    r => r.HasOne<Author>()
                        .WithMany()
                        .HasForeignKey("Authorid"),

                    l => l.HasOne<Book>()
                        .WithMany()
                        .HasForeignKey("Bookid"),

                    j =>
                    {
                        j.HasKey("Bookid", "Authorid");

                        j.ToTable("bookauthors");

                        j.IndexerProperty<int>("Bookid")
                            .HasColumnName("bookid");

                        j.IndexerProperty<int>("Authorid")
                            .HasColumnName("authorid");
                    }
                );
        });

        modelBuilder.Entity<Bookcategory>(entity =>
        {
            entity.HasKey(e => e.Categoryid);

            entity.ToTable("bookcategories");

            entity.HasIndex(e => e.Categoryname)
                .IsUnique();

            entity.Property(e => e.Categoryid)
                .HasColumnName("categoryid");

            entity.Property(e => e.Categoryname)
                .HasMaxLength(150)
                .HasColumnName("categoryname");

            entity.Property(e => e.Description)
                .HasColumnName("description");
        });

        modelBuilder.Entity<Bookcopy>(entity =>
        {
            entity.HasKey(e => e.Copyid);

            entity.ToTable("bookcopies");

            entity.HasIndex(e => e.Copycode)
                .IsUnique();

            entity.Property(e => e.Copyid)
                .HasColumnName("copyid");

            entity.Property(e => e.Bookid)
                .HasColumnName("bookid");

            entity.Property(e => e.Copycode)
                .HasMaxLength(50)
                .HasColumnName("copycode");

            entity.Property(e => e.Shelflocation)
                .HasMaxLength(50)
                .HasColumnName("shelflocation");

            entity.Property(e => e.Isavailable)
                .HasDefaultValue(true)
                .HasColumnName("isavailable");

            entity.Property(e => e.Isdamaged)
                .HasDefaultValue(false)
                .HasColumnName("isdamaged");

            entity.Property(e => e.Status)
                .HasConversion<string>()
                .HasColumnName("status");

            entity.Property(e => e.Addeddate)
                .HasDefaultValueSql("CURRENT_DATE")
                .HasColumnName("addeddate");

            entity.HasOne(d => d.Book)
                .WithMany(p => p.Bookcopies)
                .HasForeignKey(d => d.Bookid)
                .OnDelete(DeleteBehavior.ClientSetNull);
        });

        modelBuilder.Entity<Member>(entity =>
        {
            entity.HasKey(e => e.Memberid);

            entity.ToTable("members");

            entity.HasIndex(e => e.Email)
                .IsUnique();

            entity.HasIndex(e => e.Phone)
                .IsUnique();

            entity.Property(e => e.Memberid)
                .HasColumnName("memberid");

            entity.Property(e => e.Fullname)
                .HasMaxLength(150)
                .HasColumnName("fullname");

            entity.Property(e => e.Email)
                .HasMaxLength(150)
                .HasColumnName("email");

            entity.Property(e => e.Phone)
                .HasMaxLength(10)
                .HasColumnName("phone");

            entity.Property(e => e.Address)
                .HasColumnName("address");

            entity.Property(e => e.Isactive)
                .HasDefaultValue(true)
                .HasColumnName("isactive");

            entity.Property(e => e.Joineddate)
                .HasDefaultValueSql("CURRENT_DATE")
                .HasColumnName("joineddate");

            entity.Property(e => e.Createdat)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("createdat");

            entity.Property(e => e.Membershiptypeid)
                .HasColumnName("membershiptypeid");

            entity.HasOne(d => d.Membershiptype)
                .WithMany(p => p.Members)
                .HasForeignKey(d => d.Membershiptypeid)
                .OnDelete(DeleteBehavior.ClientSetNull);
        });

        modelBuilder.Entity<Membershiptype>(entity =>
        {
            entity.HasKey(e => e.Membershiptypeid);

            entity.ToTable("membershiptypes");

            entity.Property(e => e.Membershiptypeid)
                .HasColumnName("membershiptypeid");

            entity.Property(e => e.Typename)
                .HasColumnName("typename");

            entity.Property(e => e.Maxbooks)
                .HasColumnName("maxbooks");

            entity.Property(e => e.Maxborrowdays)
                .HasColumnName("maxborrowdays");

            entity.Property(e => e.Createdat)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("createdat");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}