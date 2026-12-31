namespace Mc.PayCenter.BaseRepository.EntityFramework
{
    //[DbConfigurationType(typeof(MySql.Data.Entity.MySqlEFConfiguration))]
    //public class EfContext : DbContext
    //{

    //    public EfContext() : base("name=PayCenterMySqlDB")
    //    {
    //        Database.SetInitializer<EfContext>(null);
    //    }

    //    //public DbSet<TEntity> EntitySet { get; set; }

    //    protected override void OnModelCreating(DbModelBuilder modelBuilder)
    //    {
    //        modelBuilder.Conventions.Remove<PluralizingTableNameConvention>();

    //        Configuration.AutoDetectChangesEnabled = false;
    //        Configuration.ValidateOnSaveEnabled = false;
    //        Configuration.LazyLoadingEnabled = false;
    //        Configuration.ProxyCreationEnabled = false;
    //        modelBuilder.Entity<PaymentOrder>().ToTable("paymentorder");
    //        modelBuilder.Entity<RefundOrder>().ToTable("refundorder");
    //        modelBuilder.Entity<TradeFlow>().ToTable("tradeflow");
    //        modelBuilder.Entity<RefundFlow>().ToTable("refundflow");
    //        modelBuilder.Entity<ManualRefundFlow>().ToTable("manualrefundflow");
    //        modelBuilder.Entity<ManualRefundOrder>().ToTable("manualrefundorder");
    //        // modelBuilder.Configurations.Add(new TEntityConfig());

    //        //默认约定
    //        modelBuilder.Types().Configure(e =>
    //        {
    //            e.HasKey("Id");
    //            if (e.ClrType.GetInterfaces().Contains(typeof(global::Repository.IEntity.IAutoIncr)))
    //            {
    //                e.Property("Id").HasDatabaseGeneratedOption(System.ComponentModel.DataAnnotations.Schema.DatabaseGeneratedOption.Identity);
    //            }
    //            else
    //            {
    //                e.Property("Id").HasDatabaseGeneratedOption(System.ComponentModel.DataAnnotations.Schema.DatabaseGeneratedOption.None);
    //            }
    //        });
    //    }

    //    //public override int SaveChanges()
    //    //{
    //    //    UpdateVersion();
    //    //    return base.SaveChanges();
    //    //}

    //    //public override Task<int> SaveChangesAsync()
    //    //{
    //    //    UpdateVersion();
    //    //    return base.SaveChangesAsync();
    //    //}

    //    //public override Task<int> SaveChangesAsync(CancellationToken cancellationToken)
    //    //{
    //    //    UpdateVersion();
    //    //    return base.SaveChangesAsync(cancellationToken);
    //    //}

    //    //void UpdateVersion()
    //    //{
    //    //    //var entries = ChangeTracker.Entries<TEntity>();
    //    //    //var modifiedEntries = entries?.Where(e => e.State == EntityState.Modified);
    //    //    //if (modifiedEntries == null)
    //    //    //    return;
    //    //    //foreach (var modifiedEntity in modifiedEntries)
    //    //    //{
    //    //    //    IVersion versionObject = modifiedEntity.Entity as IVersion;
    //    //    //    if (versionObject == null)
    //    //    //        continue;
    //    //    //    versionObject.Version++;
    //    //    //}
    //    //}
    //    public new void Dispose()
    //    {
    //        base.Dispose();
    //    }
    //}
}
