using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace LoiTransfert.Models;

public partial class EloisNewContext : DbContext
{
    public EloisNewContext()
    {
    }

    public EloisNewContext(DbContextOptions<EloisNewContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Amendment> Amendments { get; set; }

    public virtual DbSet<AmendmentContent> AmendmentContents { get; set; }

    public virtual DbSet<Datum> Data { get; set; }

    public virtual DbSet<Document> Documents { get; set; }

    public virtual DbSet<GovernmentPosition> GovernmentPositions { get; set; }

    public virtual DbSet<Law> Laws { get; set; }

    public virtual DbSet<Legislative> Legislatives { get; set; }

    public virtual DbSet<LegislativeSession> LegislativeSessions { get; set; }

    public virtual DbSet<LegislativeYear> LegislativeYears { get; set; }

    public virtual DbSet<Node> Nodes { get; set; }

    public virtual DbSet<NodeHierarchyFamilly> NodeHierarchyFamillies { get; set; }

    public virtual DbSet<NodeType> NodeTypes { get; set; }

    public virtual DbSet<Phase> Phases { get; set; }

    public virtual DbSet<PhaseLawId> PhaseLawIds { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<Statut> Statuts { get; set; }

    public virtual DbSet<Team> Teams { get; set; }

    public virtual DbSet<Trace> Traces { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<VoteAmendementResult> VoteAmendementResults { get; set; }

    public virtual DbSet<VoteNodeResult> VoteNodeResults { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Data Source=192.168.1.17;Database=EloisNew;User Id=Plf;password=%87!pro;Trusted_Connection=False;MultipleActiveResultSets=false;TrustServerCertificate=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Amendment>(entity =>
        {
            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.AmendmentIntent).HasMaxLength(20);
            entity.Property(e => e.AmendmentType).HasMaxLength(30);
            entity.Property(e => e.AmendmentsStatus).HasMaxLength(10);
            entity.Property(e => e.ArticleRef).HasMaxLength(30);
            entity.Property(e => e.NumSystem).ValueGeneratedOnAdd();
            entity.Property(e => e.OldNodeId).HasColumnName("oldNodeId");
            entity.Property(e => e.OrderParagraphe).HasColumnName("orderParagraphe");
            entity.Property(e => e.PublishedDate).HasColumnType("datetime");
            entity.Property(e => e.TitreParagraphe).HasMaxLength(50);

            entity.HasOne(d => d.CreatedFrom).WithMany(p => p.InverseCreatedFrom).HasForeignKey(d => d.CreatedFromId);

            entity.HasMany(d => d.Amendments).WithMany(p => p.RefAmendments)
                .UsingEntity<Dictionary<string, object>>(
                    "AmendmentCluster",
                    r => r.HasOne<Amendment>().WithMany()
                        .HasForeignKey("AmendmentId")
                        .OnDelete(DeleteBehavior.ClientSetNull),
                    l => l.HasOne<Amendment>().WithMany()
                        .HasForeignKey("RefAmendmentId")
                        .OnDelete(DeleteBehavior.ClientSetNull),
                    j =>
                    {
                        j.HasKey("AmendmentId", "RefAmendmentId");
                        j.ToTable("AmendmentClusters");
                    });

            entity.HasMany(d => d.RefAmendments).WithMany(p => p.Amendments)
                .UsingEntity<Dictionary<string, object>>(
                    "AmendmentCluster",
                    r => r.HasOne<Amendment>().WithMany()
                        .HasForeignKey("RefAmendmentId")
                        .OnDelete(DeleteBehavior.ClientSetNull),
                    l => l.HasOne<Amendment>().WithMany()
                        .HasForeignKey("AmendmentId")
                        .OnDelete(DeleteBehavior.ClientSetNull),
                    j =>
                    {
                        j.HasKey("AmendmentId", "RefAmendmentId");
                        j.ToTable("AmendmentClusters");
                    });
        });

        modelBuilder.Entity<AmendmentContent>(entity =>
        {
            entity.Property(e => e.Id).ValueGeneratedNever();

            entity.HasOne(d => d.Amendment).WithMany(p => p.AmendmentContents)
                .HasForeignKey(d => d.AmendmentId)
                .HasConstraintName("FK_AmendmentContents_Amendments");
        });

        modelBuilder.Entity<Datum>(entity =>
        {
            entity.HasNoKey();

            entity.Property(e => e.Id).HasColumnName("ID");
        });

        modelBuilder.Entity<Document>(entity =>
        {
            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.DocumentName).HasMaxLength(250);
            entity.Property(e => e.Path).HasMaxLength(250);
            entity.Property(e => e.Type).HasMaxLength(25);
        });

        modelBuilder.Entity<GovernmentPosition>(entity =>
        {
            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Position).HasMaxLength(10);

            entity.HasOne(d => d.Amendment).WithMany(p => p.GovernmentPositions)
                .HasForeignKey(d => d.AmendmentId)
                .OnDelete(DeleteBehavior.ClientSetNull);
        });

        modelBuilder.Entity<Law>(entity =>
        {
            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Category).HasMaxLength(20);
            entity.Property(e => e.DateAffectationBureau2)
                .HasColumnType("datetime")
                .HasColumnName("DateAffectationBureau_2");
            entity.Property(e => e.DateAffectationCdc).HasColumnName("DateAffectationCDC");
            entity.Property(e => e.DateVoteCommRead1)
                .HasColumnType("datetime")
                .HasColumnName("DateVoteCommRead_1");
            entity.Property(e => e.DateVoteCommRead2)
                .HasColumnType("datetime")
                .HasColumnName("DateVoteCommRead_2");
            entity.Property(e => e.DateVoteSeanceRead1)
                .HasColumnType("datetime")
                .HasColumnName("DateVoteSeanceRead_1");
            entity.Property(e => e.DateVoteSeanceRead2)
                .HasColumnType("datetime")
                .HasColumnName("DateVoteSeanceRead_2");
            entity.Property(e => e.IdBdorgane).HasColumnName("IdBDOrgane");
            entity.Property(e => e.Number).HasMaxLength(10);
            entity.Property(e => e.ProgrammedDateCommRead1)
                .HasColumnType("datetime")
                .HasColumnName("ProgrammedDateCommRead_1");
            entity.Property(e => e.ProgrammedDateCommRead2)
                .HasColumnType("datetime")
                .HasColumnName("ProgrammedDateCommRead_2");
            entity.Property(e => e.TextOwner).HasMaxLength(150);
            entity.Property(e => e.Type)
                .HasMaxLength(10)
                .HasColumnName("type");

            entity.HasOne(d => d.IdCommissionNavigation).WithMany(p => p.LawIdCommissionNavigations)
                .HasForeignKey(d => d.IdCommission)
                .HasConstraintName("FK_Laws_Teams");

            entity.HasOne(d => d.IdEquipeNavigation).WithMany(p => p.LawIdEquipeNavigations)
                .HasForeignKey(d => d.IdEquipe)
                .HasConstraintName("FK_Laws_Teams1");

            entity.HasOne(d => d.IdLegislativeNavigation).WithMany(p => p.Laws)
                .HasForeignKey(d => d.IdLegislative)
                .HasConstraintName("FK_Laws_Legislatives");

            entity.HasOne(d => d.IdSessionNavigation).WithMany(p => p.Laws)
                .HasForeignKey(d => d.IdSession)
                .HasConstraintName("FK_Laws_LegislativeSession");

            entity.HasOne(d => d.NodeHierarchyFamilly).WithMany(p => p.Laws).HasForeignKey(d => d.NodeHierarchyFamillyId);

            entity.HasOne(d => d.PhaseLaw).WithMany(p => p.Laws)
                .HasForeignKey(d => d.PhaseLawId)
                .HasConstraintName("FK_Laws_Phases");

            entity.HasOne(d => d.Statu).WithMany(p => p.Laws)
                .HasForeignKey(d => d.StatuId)
                .HasConstraintName("FK_Laws_Statuts");

            entity.HasMany(d => d.Laws).WithMany(p => p.RefLaws)
                .UsingEntity<Dictionary<string, object>>(
                    "MappedLaw",
                    r => r.HasOne<Law>().WithMany()
                        .HasForeignKey("LawId")
                        .OnDelete(DeleteBehavior.ClientSetNull),
                    l => l.HasOne<Law>().WithMany()
                        .HasForeignKey("RefLawId")
                        .OnDelete(DeleteBehavior.ClientSetNull),
                    j =>
                    {
                        j.HasKey("LawId", "RefLawId");
                        j.ToTable("MappedLaws");
                    });

            entity.HasMany(d => d.RefLaws).WithMany(p => p.Laws)
                .UsingEntity<Dictionary<string, object>>(
                    "MappedLaw",
                    r => r.HasOne<Law>().WithMany()
                        .HasForeignKey("RefLawId")
                        .OnDelete(DeleteBehavior.ClientSetNull),
                    l => l.HasOne<Law>().WithMany()
                        .HasForeignKey("LawId")
                        .OnDelete(DeleteBehavior.ClientSetNull),
                    j =>
                    {
                        j.HasKey("LawId", "RefLawId");
                        j.ToTable("MappedLaws");
                    });
        });

        modelBuilder.Entity<Legislative>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_Legislative");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Label).HasMaxLength(100);
        });

        modelBuilder.Entity<LegislativeSession>(entity =>
        {
            entity.ToTable("LegislativeSession");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.IdBdorgane).HasColumnName("IdBDOrgane");
            entity.Property(e => e.Label).HasMaxLength(100);

            entity.HasOne(d => d.IdYearNavigation).WithMany(p => p.LegislativeSessions)
                .HasForeignKey(d => d.IdYear)
                .HasConstraintName("FK_LegislativeSession_LegislativeYears");
        });

        modelBuilder.Entity<LegislativeYear>(entity =>
        {
            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Label).HasMaxLength(100);

            entity.HasOne(d => d.Legislative).WithMany(p => p.LegislativeYears)
                .HasForeignKey(d => d.LegislativeId)
                .HasConstraintName("FK_LegislativeYears_Legislatives");
        });

        modelBuilder.Entity<Node>(entity =>
        {
            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Bis).HasColumnName("bis");
            entity.Property(e => e.ChangedType).HasMaxLength(50);
            entity.Property(e => e.Nature)
                .HasMaxLength(10)
                .HasColumnName("nature");
            entity.Property(e => e.Number).HasColumnName("number");
            entity.Property(e => e.Order).HasColumnName("order");
            entity.Property(e => e.Status)
                .HasMaxLength(10)
                .HasColumnName("status");

            entity.HasOne(d => d.Law).WithMany(p => p.Nodes)
                .HasForeignKey(d => d.LawId)
                .OnDelete(DeleteBehavior.ClientSetNull);

            entity.HasOne(d => d.ParentNode).WithMany(p => p.InverseParentNode)
                .HasForeignKey(d => d.ParentNodeId)
                .HasConstraintName("FK_Nodes_Nodes1");

            entity.HasOne(d => d.PhaseLaw).WithMany(p => p.Nodes)
                .HasForeignKey(d => d.PhaseLawId)
                .OnDelete(DeleteBehavior.ClientSetNull);

            entity.HasOne(d => d.Type).WithMany(p => p.Nodes)
                .HasForeignKey(d => d.TypeId)
                .OnDelete(DeleteBehavior.ClientSetNull);
        });

        modelBuilder.Entity<NodeHierarchyFamilly>(entity =>
        {
            entity.Property(e => e.Id).ValueGeneratedNever();
        });

        modelBuilder.Entity<NodeType>(entity =>
        {
            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.ContentType)
                .HasMaxLength(20)
                .HasColumnName("contentType");
            entity.Property(e => e.HasContent).HasColumnName("hasContent");
            entity.Property(e => e.HasOriginalContent).HasColumnName("hasOriginalContent");
            entity.Property(e => e.HasPresentationNote).HasColumnName("hasPresentationNote");
            entity.Property(e => e.HasTitle).HasColumnName("hasTitle");
            entity.Property(e => e.IsAmendableAdd).HasColumnName("isAmendableAdd");
            entity.Property(e => e.IsAmendableDelete).HasColumnName("isAmendableDelete");
            entity.Property(e => e.IsAmendableEdit).HasColumnName("isAmendableEdit");
            entity.Property(e => e.IsAmendableTitle).HasColumnName("isAmendableTitle");
            entity.Property(e => e.IsParentType).HasColumnName("isParentType");
            entity.Property(e => e.IsVotable).HasColumnName("isVotable");
            entity.Property(e => e.Label).HasColumnName("label");
            entity.Property(e => e.OrderType)
                .HasMaxLength(20)
                .HasColumnName("orderType");
            entity.Property(e => e.TextType).HasMaxLength(20);

            entity.HasOne(d => d.Familly).WithMany(p => p.NodeTypes)
                .HasForeignKey(d => d.FamillyId)
                .OnDelete(DeleteBehavior.ClientSetNull);

            entity.HasMany(d => d.Children).WithMany(p => p.Parents)
                .UsingEntity<Dictionary<string, object>>(
                    "NodeHierarchy",
                    r => r.HasOne<NodeType>().WithMany()
                        .HasForeignKey("ChildId")
                        .OnDelete(DeleteBehavior.ClientSetNull),
                    l => l.HasOne<NodeType>().WithMany()
                        .HasForeignKey("ParentId")
                        .OnDelete(DeleteBehavior.ClientSetNull),
                    j =>
                    {
                        j.HasKey("ParentId", "ChildId");
                        j.ToTable("NodeHierarchies");
                    });

            entity.HasMany(d => d.Parents).WithMany(p => p.Children)
                .UsingEntity<Dictionary<string, object>>(
                    "NodeHierarchy",
                    r => r.HasOne<NodeType>().WithMany()
                        .HasForeignKey("ParentId")
                        .OnDelete(DeleteBehavior.ClientSetNull),
                    l => l.HasOne<NodeType>().WithMany()
                        .HasForeignKey("ChildId")
                        .OnDelete(DeleteBehavior.ClientSetNull),
                    j =>
                    {
                        j.HasKey("ParentId", "ChildId");
                        j.ToTable("NodeHierarchies");
                    });
        });

        modelBuilder.Entity<Phase>(entity =>
        {
            entity.Property(e => e.Id).ValueGeneratedNever();
        });

        modelBuilder.Entity<PhaseLawId>(entity =>
        {
            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Statu).HasMaxLength(50);

            entity.HasOne(d => d.Law).WithMany(p => p.PhaseLawIds)
                .HasForeignKey(d => d.LawId)
                .HasConstraintName("FK_PhaseLawIds_Laws");

            entity.HasOne(d => d.Phase).WithMany(p => p.PhaseLawIds)
                .HasForeignKey(d => d.PhaseId)
                .HasConstraintName("FK_PhaseLawIds_Phases");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.ToTable("Role");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Label).HasMaxLength(150);
            entity.Property(e => e.Name).HasMaxLength(100);

            entity.HasMany(d => d.Users).WithMany(p => p.Roles)
                .UsingEntity<Dictionary<string, object>>(
                    "UserRole",
                    r => r.HasOne<User>().WithMany()
                        .HasForeignKey("UserId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_UserRole_Users"),
                    l => l.HasOne<Role>().WithMany()
                        .HasForeignKey("RoleId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_UserRole_Role"),
                    j =>
                    {
                        j.HasKey("RoleId", "UserId");
                        j.ToTable("UserRole");
                    });
        });

        modelBuilder.Entity<Statut>(entity =>
        {
            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Label).HasMaxLength(150);
        });

        modelBuilder.Entity<Team>(entity =>
        {
            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Name).HasColumnName("name");
            entity.Property(e => e.TeamEntity).HasMaxLength(30);
            entity.Property(e => e.TeamType).HasMaxLength(30);

            entity.HasMany(d => d.MemberTeams).WithMany(p => p.ParentTeams)
                .UsingEntity<Dictionary<string, object>>(
                    "TeamCluster",
                    r => r.HasOne<Team>().WithMany()
                        .HasForeignKey("MemberTeamId")
                        .OnDelete(DeleteBehavior.ClientSetNull),
                    l => l.HasOne<Team>().WithMany()
                        .HasForeignKey("ParentTeamId")
                        .OnDelete(DeleteBehavior.ClientSetNull),
                    j =>
                    {
                        j.HasKey("ParentTeamId", "MemberTeamId");
                        j.ToTable("TeamClusters");
                    });

            entity.HasMany(d => d.ParentTeams).WithMany(p => p.MemberTeams)
                .UsingEntity<Dictionary<string, object>>(
                    "TeamCluster",
                    r => r.HasOne<Team>().WithMany()
                        .HasForeignKey("ParentTeamId")
                        .OnDelete(DeleteBehavior.ClientSetNull),
                    l => l.HasOne<Team>().WithMany()
                        .HasForeignKey("MemberTeamId")
                        .OnDelete(DeleteBehavior.ClientSetNull),
                    j =>
                    {
                        j.HasKey("ParentTeamId", "MemberTeamId");
                        j.ToTable("TeamClusters");
                    });
        });

        modelBuilder.Entity<Trace>(entity =>
        {
            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.DateOperation).HasColumnType("datetime");
            entity.Property(e => e.Operation).HasMaxLength(100);
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Hash).HasMaxLength(400);
            entity.Property(e => e.Occupation).HasMaxLength(25);
            entity.Property(e => e.Salt)
                .HasMaxLength(400)
                .HasColumnName("salt");
            entity.Property(e => e.Structure).HasMaxLength(25);

            entity.HasOne(d => d.Team).WithMany(p => p.Users)
                .HasForeignKey(d => d.TeamId)
                .HasConstraintName("FK_Users_Teams");

            entity.HasMany(d => d.Teams).WithMany(p => p.UsersNavigation)
                .UsingEntity<Dictionary<string, object>>(
                    "UserTeam",
                    r => r.HasOne<Team>().WithMany()
                        .HasForeignKey("TeamId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_UserTeams_Teams"),
                    l => l.HasOne<User>().WithMany()
                        .HasForeignKey("UserId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_UserTeams_Users"),
                    j =>
                    {
                        j.HasKey("UserId", "TeamId");
                        j.ToTable("UserTeams");
                    });
        });

        modelBuilder.Entity<VoteAmendementResult>(entity =>
        {
            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Result).HasMaxLength(10);

            entity.HasOne(d => d.Amendment).WithMany(p => p.VoteAmendementResults)
                .HasForeignKey(d => d.AmendmentId)
                .OnDelete(DeleteBehavior.ClientSetNull);
        });

        modelBuilder.Entity<VoteNodeResult>(entity =>
        {
            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Result).HasMaxLength(10);

            entity.HasOne(d => d.NodePhaseLaw).WithMany(p => p.VoteNodeResults).HasForeignKey(d => d.NodePhaseLawId);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
