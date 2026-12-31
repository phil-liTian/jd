using ShoppingMall.Entity.BatchCustom;
using System.Data.Entity.ModelConfiguration;

namespace ShoppingMall.Repository.EF.Config.BatchCustom
{
    public class BatchCustomOrderConfig : EntityTypeConfiguration<BatchCustomOrder>
    {
        public BatchCustomOrderConfig()
        {
            this.ToTable("batch_custom_order");
        }
    }
}
