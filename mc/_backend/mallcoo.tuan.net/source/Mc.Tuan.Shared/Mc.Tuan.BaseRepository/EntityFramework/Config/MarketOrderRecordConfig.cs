using Mc.Tuan.Entity.Market;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Mc.Tuan.BaseRepository.EntityFramework.Config
{
    /// <summary>
    /// 营销活动基本订单表配置
    /// </summary>
    public class MarketOrderRecordConfig : IEntityTypeConfiguration<MarketOrderRecord>
    {
        public MarketOrderRecordConfig()
        {
            //ToTable("order_no");
            //Property(o => o.ID).HasDatabaseGeneratedOption(System.ComponentModel.DataAnnotations.Schema.DatabaseGeneratedOption.Identity);
            //Property(o => o.OrderNo).HasMaxLength(64).HasColumnName("order_no");

        }

        public void Configure(EntityTypeBuilder<MarketOrderRecord> builder)
        {
            builder.ToTable("order_no");
            builder.Property(o => o.ID);
            builder.Property(o => o.OrderNo).HasMaxLength(64).HasColumnName("order_no");
        }
    }
}
