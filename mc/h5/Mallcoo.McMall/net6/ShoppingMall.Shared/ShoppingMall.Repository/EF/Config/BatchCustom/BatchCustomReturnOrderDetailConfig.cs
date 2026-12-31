using ShoppingMall.Entity.BatchCustom;
using System.Data.Entity.ModelConfiguration;

namespace ShoppingMall.Repository.EF.Config.BatchCustom
{
    public class BatchCustomReturnOrderDetailConfig : EntityTypeConfiguration<BatchCustomReturnOrderDetail>
    {
        public BatchCustomReturnOrderDetailConfig()
        {
            this.ToTable("batch_custom_return_order_detail");
        }
    }
}
