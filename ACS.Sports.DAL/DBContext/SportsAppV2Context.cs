using System;
using System.Collections.Generic;
using System.Reflection.Emit;
using ACS.Sports.DAL.DBModel;
using Microsoft.EntityFrameworkCore;

namespace ACS.Sports.DAL.DBContext;

public partial class SportsAppV2Context : DbContext
{
    public SportsAppV2Context(DbContextOptions<SportsAppV2Context> options)
        : base(options)
    {
    }

    public virtual DbSet<AgeGroupTable> AgeGroupTable { get; set; }

    public virtual DbSet<App_Applications> App_Applications { get; set; }

    public virtual DbSet<CategoryTable> CategoryTable { get; set; }

    public virtual DbSet<CityStateTable> CityStateTable { get; set; }

    public virtual DbSet<CityTable> CityTable { get; set; }

    public virtual DbSet<CompetitionGamesLineItemTable> CompetitionGamesLineItemTable { get; set; }

    public virtual DbSet<CompetitionTable> CompetitionTable { get; set; }

    public virtual DbSet<CompetitionTypeTable> CompetitionTypeTable { get; set; }

    public virtual DbSet<DynamicTable> DynamicTable { get; set; }

    public virtual DbSet<GameTable> GameTable { get; set; }

    public virtual DbSet<GroupRightsTable> GroupRightsTable { get; set; }

    public virtual DbSet<GroupUsersTable> GroupUsersTable { get; set; }

    public virtual DbSet<GroupingTable> GroupingTable { get; set; }

    public virtual DbSet<MenuTable> MenuTable { get; set; }

    public virtual DbSet<ModuleTable> ModuleTable { get; set; }

    public virtual DbSet<ParticipantGamesLineItemTable> ParticipantGamesLineItemTable { get; set; }

    public virtual DbSet<ParticipantGroupLineItemTable> ParticipantGroupLineItemTable { get; set; }

    public virtual DbSet<ParticipantGroupTable> ParticipantGroupTable { get; set; }

    public virtual DbSet<ParticipantListParametersTable> ParticipantListParameters { get; set; }
    public virtual DbSet<ParticipantTable> ParticipantTable { get; set; }

    public virtual DbSet<PersonTable> PersonTable { get; set; }

    public virtual DbSet<ResultsTable> ResultsTable { get; set; }

    public virtual DbSet<SettingsTable> SettingsTable { get; set; }

    public virtual DbSet<SportsSettingsTable> SportsSettingsTable { get; set; }

    public virtual DbSet<StateTable> StateTable { get; set; }

    public virtual DbSet<StatusTable> StatusTable { get; set; }

    public virtual DbSet<UserGroupTable> UserGroupTable { get; set; }

    public virtual DbSet<User_LoginUserTable> User_LoginUserTable { get; set; }

    public virtual DbSet<User_MenuTable> User_MenuTable { get; set; }

    public virtual DbSet<User_RightGroupTable> User_RightGroupTable { get; set; }

    public virtual DbSet<User_RightTable> User_RightTable { get; set; }

    public virtual DbSet<User_UserRightTable> User_UserRightTable { get; set; }

    public virtual DbSet<ZoneTable> ZoneTable { get; set; }
    public virtual DbSet<SchoolTable> SchoolTable { get; set; }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AgeGroupTable>(entity =>
        {
            entity.HasKey(e => e.AgeGroupID).HasName("PK__AgeGroup__5B9B0B7578D1FA02");

            entity.Property(e => e.CreatedDateTime).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.NumberFormat).HasDefaultValueSql("('00')");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.AgeGroupTableCreatedByNavigation)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__AgeGroupT__Creat__70DDC3D8");

            entity.HasOne(d => d.LastModifiedByNavigation).WithMany(p => p.AgeGroupTableLastModifiedByNavigation).HasConstraintName("FK__AgeGroupT__LastM__72C60C4A");

            entity.HasOne(d => d.Status).WithMany(p => p.AgeGroupTable)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__AgeGroupT__Statu__6FE99F9F");
        });

        modelBuilder.Entity<App_Applications>(entity =>
        {
            entity.HasKey(e => e.ApplicationID).HasName("PK__App_Appl__C93A4F79C1447BD5");
        });

        modelBuilder.Entity<CategoryTable>(entity =>
        {
            entity.HasKey(e => e.CategoryID).HasName("PK__Category__19093A2BFCE86B02");

            entity.Property(e => e.CreatedDateTime).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.CategoryTableCreatedByNavigation)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__CategoryT__Creat__503BEA1C");

            entity.HasOne(d => d.LastModifiedByNavigation).WithMany(p => p.CategoryTableLastModifiedByNavigation).HasConstraintName("FK__CategoryT__LastM__5224328E");

            entity.HasOne(d => d.Status).WithMany(p => p.CategoryTable)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__CategoryT__Statu__4F47C5E3");
        });

        modelBuilder.Entity<CityStateTable>(entity =>
        {
            entity.HasKey(e => e.CityStateID).HasName("PK__CityStat__067D4C18BC150833");

            entity.Property(e => e.CreatedDateTime).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.CityStateTableCreatedByNavigation)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__CityState__Creat__25518C17");

            entity.HasOne(d => d.LastModifiedByNavigation).WithMany(p => p.CityStateTableLastModifiedByNavigation).HasConstraintName("FK__CityState__LastM__2739D489");

            entity.HasOne(d => d.Status).WithMany(p => p.CityStateTable)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__CityState__Statu__245D67DE");
        });

        modelBuilder.Entity<CityTable>(entity =>
        {
            entity.HasKey(e => e.CityID).HasName("PK__CityTabl__F2D21A96C8F69527");

            entity.Property(e => e.CreatedDateTime).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.CityTableCreatedByNavigation)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__CityTable__Creat__1F98B2C1");

            entity.HasOne(d => d.LastModifiedByNavigation).WithMany(p => p.CityTableLastModifiedByNavigation).HasConstraintName("FK__CityTable__LastM__2180FB33");

            entity.HasOne(d => d.Status).WithMany(p => p.CityTable)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__CityTable__Statu__1EA48E88");
        });

        modelBuilder.Entity<CompetitionGamesLineItemTable>(entity =>
        {
            entity.HasKey(e => e.CompetitionGamesLineItemID).HasName("PK__Competit__75A7632015335ECF");

            entity.Property(e => e.CreatedDateTime).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.CompetitionGamesLineItemTableCreatedByNavigation)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Competiti__Creat__55F4C372");

            entity.HasOne(d => d.LastModifiedByNavigation).WithMany(p => p.CompetitionGamesLineItemTableLastModifiedByNavigation).HasConstraintName("FK__Competiti__LastM__57DD0BE4");

            entity.HasOne(d => d.Status).WithMany(p => p.CompetitionGamesLineItemTable)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Competiti__Statu__55009F39");
        });

        modelBuilder.Entity<CompetitionTable>(entity =>
        {
            entity.HasKey(e => e.CompetitionID).HasName("PK__Competit__8F32F4F32A9EB1E0");

            entity.Property(e => e.CreatedDateTime).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.CompetitionType).WithMany(p => p.CompetitionTable).HasConstraintName("FK__Competiti__Compe__5DCAEF64");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.CompetitionTableCreatedByNavigation)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Competiti__Creat__5FB337D6");

            entity.HasOne(d => d.LastModifiedByNavigation).WithMany(p => p.CompetitionTableLastModifiedByNavigation).HasConstraintName("FK__Competiti__LastM__619B8048");

            entity.HasOne(d => d.Status).WithMany(p => p.CompetitionTable)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Competiti__Statu__5EBF139D");
        });

        modelBuilder.Entity<CompetitionTypeTable>(entity =>
        {
            entity.HasKey(e => e.CompetitionTypeID).HasName("PK__Competit__6844B4BF20064A88");

            entity.Property(e => e.CompetitionTypeID).ValueGeneratedOnAdd();
            entity.Property(e => e.CreatedDateTime).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.CompetitionTypeTableCreatedByNavigation)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Competiti__Creat__59063A47");

            entity.HasOne(d => d.LastModifiedByNavigation).WithMany(p => p.CompetitionTypeTableLastModifiedByNavigation).HasConstraintName("FK__Competiti__LastM__5AEE82B9");

            entity.HasOne(d => d.Status).WithMany(p => p.CompetitionTypeTable)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Competiti__Statu__5812160E");
        });

        modelBuilder.Entity<DynamicTable>(entity =>
        {
            entity.HasKey(e => e.DynamicID).HasName("PK__DynamicT__86E0930BB3283C98");

            entity.Property(e => e.CreatedDateTime).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.DynamicTableCreatedByNavigation)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__DynamicTa__Creat__2B0A656D");

            entity.HasOne(d => d.LastModifiedByNavigation).WithMany(p => p.DynamicTableLastModifiedByNavigation).HasConstraintName("FK__DynamicTa__LastM__2CF2ADDF");

            entity.HasOne(d => d.Status).WithMany(p => p.DynamicTable)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__DynamicTa__Statu__2A164134");
        });

        modelBuilder.Entity<GameTable>(entity =>
        {
            entity.HasKey(e => e.GameID).HasName("PK__GameTabl__2AB897DDA65ABEBA");

            entity.Property(e => e.CreatedDateTime).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.GameResultCardType).IsFixedLength();
            entity.Property(e => e.IsManualPosition).HasDefaultValueSql("((1))");
            entity.Property(e => e.ResultType).HasDefaultValueSql("('T')");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.GameTableCreatedByNavigation)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__GameTable__Creat__68487DD7");

            entity.HasOne(d => d.LastModifiedByNavigation).WithMany(p => p.GameTableLastModifiedByNavigation).HasConstraintName("FK__GameTable__LastM__6A30C649");

            entity.HasOne(d => d.Status).WithMany(p => p.GameTable)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__GameTable__Statu__6754599E");
        });

        modelBuilder.Entity<GroupRightsTable>(entity =>
        {
            entity.HasKey(e => e.GroupRightsID).HasName("PK__GroupRig__8B3E79E9343246DE");

            entity.Property(e => e.Allowed).HasDefaultValueSql("((0))");
            entity.Property(e => e.CreatedDateTime).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.GroupRightsTableCreatedByNavigation)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__GroupRigh__Creat__31B762FC");

            entity.HasOne(d => d.LastModifiedByNavigation).WithMany(p => p.GroupRightsTableLastModifiedByNavigation).HasConstraintName("FK__GroupRigh__LastM__339FAB6E");

            entity.HasOne(d => d.Status).WithMany(p => p.GroupRightsTable)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__GroupRigh__Statu__30C33EC3");
        });

        modelBuilder.Entity<GroupUsersTable>(entity =>
        {
            entity.HasKey(e => e.GroupUsersID).HasName("PK__GroupUse__FC6093A159675FE6");

            entity.Property(e => e.CreatedDateTime).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.GroupUsersTableCreatedByNavigation)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__GroupUser__Creat__37703C52");

            entity.HasOne(d => d.LastModifiedByNavigation).WithMany(p => p.GroupUsersTableLastModifiedByNavigation).HasConstraintName("FK__GroupUser__LastM__395884C4");

            entity.HasOne(d => d.Status).WithMany(p => p.GroupUsersTable)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__GroupUser__Statu__367C1819");
        });

        modelBuilder.Entity<GroupingTable>(entity =>
        {
            entity.HasKey(e => e.GroupingID).HasName("PK__Grouping__573C11ED9BF4764D");

            entity.Property(e => e.CreatedDateTime).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.GroupingTableCreatedByNavigation)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__GroupingT__Creat__5BAD9CC8");

            entity.HasOne(d => d.LastModifiedByNavigation).WithMany(p => p.GroupingTableLastModifiedByNavigation).HasConstraintName("FK__GroupingT__LastM__5D95E53A");

            entity.HasOne(d => d.Status).WithMany(p => p.GroupingTable)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__GroupingT__Statu__5AB9788F");
        });

        modelBuilder.Entity<MenuTable>(entity =>
        {
            entity.HasKey(e => e.MenuID).HasName("PK__MenuTabl__C99ED2502804D1F9");

            entity.Property(e => e.CreatedDateTime).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.ShowinToolbox)
                .HasDefaultValueSql("('N')")
                .IsFixedLength();

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.MenuTableCreatedByNavigation)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__MenuTable__Creat__625A9A57");

            entity.HasOne(d => d.LastModifiedByNavigation).WithMany(p => p.MenuTableLastModifiedByNavigation).HasConstraintName("FK__MenuTable__LastM__6442E2C9");

            entity.HasOne(d => d.Status).WithMany(p => p.MenuTable)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__MenuTable__Statu__6166761E");
        });

        modelBuilder.Entity<ModuleTable>(entity =>
        {
            entity.HasKey(e => e.ModuleID).HasName("PK__ModuleTa__2B7477877F9858F6");

            entity.Property(e => e.CreatedDateTime).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.ModuleTableCreatedByNavigation)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__ModuleTab__Creat__681373AD");

            entity.HasOne(d => d.LastModifiedByNavigation).WithMany(p => p.ModuleTableLastModifiedByNavigation).HasConstraintName("FK__ModuleTab__LastM__69FBBC1F");

            entity.HasOne(d => d.Status).WithMany(p => p.ModuleTable)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__ModuleTab__Statu__671F4F74");
        });

        modelBuilder.Entity<ParticipantGamesLineItemTable>(entity =>
        {
            entity.HasKey(e => e.ParticipantGameLineItemID).HasName("PK__Particip__464D40D299C55C6E");

            entity.Property(e => e.CreatedDateTime).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.ParticipantGamesLineItemTableCreatedByNavigation)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Participa__Creat__0A9D95DB");

            entity.HasOne(d => d.Game).WithMany(p => p.ParticipantGamesLineItemTable)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Participa__GameI__08B54D69");

            entity.HasOne(d => d.LastModifiedByNavigation).WithMany(p => p.ParticipantGamesLineItemTableLastModifiedByNavigation).HasConstraintName("FK__Participa__LastM__0C85DE4D");

            entity.HasOne(d => d.Participant).WithMany(p => p.ParticipantGamesLineItemTable)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Participa__Parti__07C12930");

            entity.HasOne(d => d.Status).WithMany(p => p.ParticipantGamesLineItemTable)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Participa__Statu__09A971A2");
        });

        modelBuilder.Entity<ParticipantGroupLineItemTable>(entity =>
        {
            entity.Property(e => e.CreatedDateTime).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.ParticipantGroupLineItemID).ValueGeneratedOnAdd();

            entity.HasOne(d => d.CreatedByNavigation).WithMany()
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Participa__Creat__19DFD96B");

            entity.HasOne(d => d.LastModifiedByNavigation).WithMany().HasConstraintName("FK__Participa__LastM__1BC821DD");

            entity.HasOne(d => d.ParticipantGroup).WithMany()
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Participa__Parti__17036CC0");

            entity.HasOne(d => d.Participant).WithMany()
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Participa__Parti__17F790F9");

            entity.HasOne(d => d.Status).WithMany()
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Participa__Statu__18EBB532");
        });

        modelBuilder.Entity<ParticipantGroupTable>(entity =>
        {
            entity.HasKey(e => e.ParticipantGroupID).HasName("PK__Particip__CC8592C1B78C67C2");

            entity.Property(e => e.CreatedDateTime).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.AgeGroup).WithMany(p => p.ParticipantGroupTable)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Participa__AgeGr__10566F31");

            entity.HasOne(d => d.Competition).WithMany(p => p.ParticipantGroupTable)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Participa__Compe__0F624AF8");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.ParticipantGroupTableCreatedByNavigation)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Participa__Creat__1332DBDC");

            entity.HasOne(d => d.Game).WithMany(p => p.ParticipantGroupTable)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Participa__GameI__114A936A");

            entity.HasOne(d => d.LastModifiedByNavigation).WithMany(p => p.ParticipantGroupTableLastModifiedByNavigation).HasConstraintName("FK__Participa__LastM__151B244E");

            entity.HasOne(d => d.Status).WithMany(p => p.ParticipantGroupTable)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Participa__Statu__123EB7A3");
        });

        modelBuilder.Entity<ParticipantTable>(entity =>
        {
            entity.HasKey(e => e.ParticipantID).HasName("PK__Particip__7227997E47DD36D4");

            entity.Property(e => e.CreatedDate).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.CreatedDateTime).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.City).WithMany(p => p.ParticipantTable).HasConstraintName("FK_ParticipantTable_CityID");

            entity.HasOne(d => d.Competition).WithMany(p => p.ParticipantTable).HasConstraintName("FK__Participa__Compe__75A278F5");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.ParticipantTableCreatedByNavigation)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Participa__Creat__787EE5A0");

            entity.HasOne(d => d.LastModifiedByNavigation).WithMany(p => p.ParticipantTableLastModifiedByNavigation).HasConstraintName("FK__Participa__LastM__7A672E12");

            entity.HasOne(d => d.State).WithMany(p => p.ParticipantTable).HasConstraintName("FK_ParticipantTable_StateID");

            entity.HasOne(d => d.Status).WithMany(p => p.ParticipantTable)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Participa__Statu__778AC167");
        });

        modelBuilder.Entity<PersonTable>(entity =>
        {
            entity.HasKey(e => e.PersonID).HasName("PK__PersonTa__AA2FFB85A0E97654");

            entity.Property(e => e.PersonID).ValueGeneratedNever();
            entity.Property(e => e.Gender)
                .HasDefaultValueSql("('M')")
                .IsFixedLength();
            entity.Property(e => e.StatusID).HasDefaultValueSql("((5))");

            entity.HasOne(d => d.Status).WithMany(p => p.PersonTable)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__PersonTab__Statu__412EB0B6");
        });

        modelBuilder.Entity<ResultsTable>(entity =>
        {
            entity.HasKey(e => e.ResultID).HasName("PK__ResultsT__9769022845B37A19");

            entity.Property(e => e.CreatedDateTime).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.EventDate).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Time).HasColumnType("time").IsRequired(false);

            entity.Property(e => e.MSecond).HasColumnType("decimal(10, 2)");
            entity.HasOne(d => d.AgeGroup).WithMany(p => p.ResultsTable).HasConstraintName("FK__ResultsTa__AgeGr__7F2BE32F");

            entity.HasOne(d => d.Compatition).WithMany(p => p.ResultsTable).HasConstraintName("FK__ResultsTa__Compa__7D439ABD");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.ResultsTableCreatedByNavigation)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__ResultsTa__Creat__02FC7413");

            entity.HasOne(d => d.Game).WithMany(p => p.ResultsTable).HasConstraintName("FK__ResultsTa__GameI__7E37BEF6");

            entity.HasOne(d => d.LastModifiedByNavigation).WithMany(p => p.ResultsTableLastModifiedByNavigation).HasConstraintName("FK__ResultsTa__LastM__04E4BC85");

            entity.HasOne(d => d.Participant).WithMany(p => p.ResultsTable).HasConstraintName("FK__ResultsTa__Parti__00200768");

            entity.HasOne(d => d.Status).WithMany(p => p.ResultsTable)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__ResultsTa__Statu__02084FDA");
        });

        modelBuilder.Entity<SettingsTable>(entity =>
        {
            entity.HasKey(e => e.SettingsID).HasName("PK__Settings__991B19DC2CC67FB8");

            entity.Property(e => e.CreatedDateTime).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.SettingsTableCreatedByNavigation)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__SettingsT__Creat__3D2915A8");

            entity.HasOne(d => d.LastModifiedByNavigation).WithMany(p => p.SettingsTableLastModifiedByNavigation).HasConstraintName("FK__SettingsT__LastM__3F115E1A");

            entity.HasOne(d => d.Status).WithMany(p => p.SettingsTable)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__SettingsT__Statu__3C34F16F");
        });

        modelBuilder.Entity<SportsSettingsTable>(entity =>
        {
            entity.HasKey(e => e.SportsSettingsID).HasName("PK__SportsSe__FD554B9A54952B03");

            entity.Property(e => e.CreatedDateTime).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.SportsSettingsTableCreatedByNavigation)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__SportsSet__Creat__534D60F1");

            entity.HasOne(d => d.LastModifiedByNavigation).WithMany(p => p.SportsSettingsTableLastModifiedByNavigation).HasConstraintName("FK__SportsSet__LastM__5535A963");

            entity.HasOne(d => d.Status).WithMany(p => p.SportsSettingsTable)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__SportsSet__Statu__52593CB8");
        });

        modelBuilder.Entity<StateTable>(entity =>
        {
            entity.HasKey(e => e.StateID).HasName("PK__StateTab__C3BA3B5AA3A62D8F");

            entity.Property(e => e.CreatedDateTime).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.MaxParticipants).HasDefaultValueSql("((2))");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.StateTableCreatedByNavigation)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__StateTabl__Creat__43D61337");

            entity.HasOne(d => d.LastModifiedByNavigation).WithMany(p => p.StateTableLastModifiedByNavigation).HasConstraintName("FK__StateTabl__LastM__45BE5BA9");

            entity.HasOne(d => d.Status).WithMany(p => p.StateTable)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__StateTabl__Statu__42E1EEFE");
        });

        modelBuilder.Entity<StatusTable>(entity =>
        {
            entity.HasKey(e => e.StatusID).HasName("PK__StatusTa__C8EE2043FCDEF1B1");

            entity.Property(e => e.StatusID).ValueGeneratedNever();
        });

        modelBuilder.Entity<UserGroupTable>(entity =>
        {
            entity.HasKey(e => e.UserGroupID).HasName("PK__UserGrou__FA5A61E0B8655209");

            entity.Property(e => e.CreatedDateTime).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Status)
                .HasDefaultValueSql("('A')")
                .IsFixedLength();

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.UserGroupTableCreatedByNavigation)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__UserGroup__Creat__4A8310C6");

            entity.HasOne(d => d.LastModifiedByNavigation).WithMany(p => p.UserGroupTableLastModifiedByNavigation).HasConstraintName("FK__UserGroup__LastM__4C6B5938");

            entity.HasOne(d => d.StatusNavigation).WithMany(p => p.UserGroupTable)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__UserGroup__Statu__498EEC8D");
        });

        modelBuilder.Entity<User_LoginUserTable>(entity =>
        {
            entity.HasKey(e => e.UserID).HasName("PK__User_Log__1788CCAC3B5DF37E");

            entity.Property(e => e.CreatedDate).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.FailedPasswordAttemptCount).HasDefaultValueSql("((3))");

            entity.HasOne(d => d.Application).WithMany(p => p.User_LoginUserTable).HasConstraintName("FK__User_Logi__Appli__3A81B327");
        });

        modelBuilder.Entity<User_MenuTable>(entity =>
        {
            entity.HasKey(e => e.MenuID).HasName("PK__User_Men__C99ED250D2ED1DAC");

            entity.HasOne(d => d.ParentMenu).WithMany(p => p.InverseParentMenu)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__User_Menu__Paren__4BAC3F29");

            entity.HasOne(d => d.Right).WithMany(p => p.User_MenuTable).HasConstraintName("FK__User_Menu__Right__4AB81AF0");
        });

        modelBuilder.Entity<User_RightGroupTable>(entity =>
        {
            entity.HasKey(e => e.RightGroupID).HasName("PK__User_Rig__D836E627621E06C8");
        });

        modelBuilder.Entity<User_RightTable>(entity =>
        {
            entity.HasKey(e => e.RightID).HasName("PK__User_Rig__465E887624E49670");

            entity.Property(e => e.IsActive).HasDefaultValueSql("((1))");

            entity.HasOne(d => d.RightGroup).WithMany(p => p.User_RightTable).HasConstraintName("FK__User_Righ__Right__45F365D3");
        });

        modelBuilder.Entity<User_UserRightTable>(entity =>
        {
            entity.HasKey(e => e.UserRightID).HasName("PK__User_Use__95609642A2CC8DF6");

            entity.HasOne(d => d.Right).WithMany(p => p.User_UserRightTable)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__User_User__Right__4F7CD00D");

            entity.HasOne(d => d.User).WithMany(p => p.User_UserRightTable)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__User_User__UserI__4E88ABD4");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
