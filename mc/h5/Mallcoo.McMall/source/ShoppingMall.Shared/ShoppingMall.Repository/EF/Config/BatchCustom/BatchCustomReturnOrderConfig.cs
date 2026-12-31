using ShoppingMall.Entity.BatchCustom;
using System.Data.Entity.ModelConfiguration;

namespace ShoppingMall.Repository.EF.Config.BatchCustom
{
    public class BatchCustomReturnOrderConfig : EntityTypeConfiguration<BatchCustomReturnOrder>
    {
        public BatchCustomReturnOrderConfig()
        {
            this.ToTable("batch_custom_return_order");
        }
    }
}
