using Mc.Tuan.BaseRepository.EntityFramework.Config;
using System.Data.Entity;
using System.Data.Entity.ModelConfiguration.Conventions;

namespace Mc.Tuan.BaseRepository.EntityFramework
{
    [DbConfigurationType("MySql.Data.Entity.MySqlEFConfiguration,MySql.Data.Entity.EF6")]
    public class EFCommonContext : DbContext
    {
        public EFCommonContext() : base("name=TuanMySqlDB")
        {
            Database.SetInitializer<EFCommonContext>(null);
        }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Conventions.Remove<PluralizingTableNameConvention>();

            Configuration.AutoDetectChangesEnabled = false;
            Configuration.ValidateOnSaveEnabled = false;
            Configuration.LazyLoadingEnabled = false;
            Configuration.ProxyCreationEnabled = false;

            //modelBuilder.Configurations.Add(new OrderConfig());
            //modelBuilder.Configurations.Add(new OrderGoodsInfoConfig());
            //modelBuilder.Configurations.Add(new OrderItemConfig());
            //modelBuilder.Configurations.Add(new OrderItemLogConfig());
            //modelBuilder.Configurations.Add(new RefundOrderConfig());
            //modelBuilder.Configurations.Add(new RefundOrderItemConfig());
            //modelBuilder.Configurations.Add(new RefundOrderLogConfig());
        }
    }
}
