using ShoppingMall.Entity.BatchCustom;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Repository.EF.Config.BatchCustom
{
    public class BatchCustomOrderDetailConfig : EntityTypeConfiguration<BatchCustomOrderDetail>
    {
        public BatchCustomOrderDetailConfig()
        {
            this.ToTable("batch_custom_order_detail");
        }
    }
}
