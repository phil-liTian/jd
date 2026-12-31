using Mc.Tuan.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Mc.Tuan.BaseRepository.EntityFramework.Config
{
    public class OrderConfig : IEntityTypeConfiguration<Order>
    {
        public OrderConfig()
        {
            //ToTable("order");
            //Property(o => o.ID).HasMaxLength(64).HasDatabaseGeneratedOption(System.ComponentModel.DataAnnotations.Schema.DatabaseGeneratedOption.None);
            //Property(o => o.UserName).HasMaxLength(64);
            //Property(o => o.NickName).HasMaxLength(64);
            //Property(o => o.UserMobile).HasMaxLength(32);

            //Property(o => o.TuanName).HasMaxLength(256);
            //Property(o => o.TuanBigImage).HasMaxLength(1024);
            //Property(o => o.TuanSmallImage).HasMaxLength(1024);

            //Property(o => o.ScoreBookId).HasMaxLength(64);
            //Property(o => o.PayNumber).HasMaxLength(64);
            //Property(o => o.SystemRefundOrderId).HasMaxLength(64);

        }

        public void Configure(EntityTypeBuilder<Order> builder)
        {
            builder.ToTable("order");
            builder.Property(o => o.ID).HasMaxLength(64);
            builder.Property(o => o.UserName).HasMaxLength(64);
            builder.Property(o => o.NickName).HasMaxLength(64);
            builder.Property(o => o.UserMobile).HasMaxLength(32);
            builder.Property(o => o.TuanName).HasMaxLength(256);
            builder.Property(o => o.TuanBigImage).HasMaxLength(1024);
            builder.Property(o => o.TuanSmallImage).HasMaxLength(1024);
            builder.Property(o => o.ScoreBookId).HasMaxLength(64);
            builder.Property(o => o.PayNumber).HasMaxLength(64);
            builder.Property(o => o.SystemRefundOrderId).HasMaxLength(64);
        }
    }
}
