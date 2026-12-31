using Mc.PayCenter.Entity;
using Mc.PayCenter.Util;
using Microsoft.EntityFrameworkCore;

namespace Mc.PayCenter.Repository.EntityFramework
{
    public class EFContext<TEntity> : Microsoft.EntityFrameworkCore.DbContext
          where TEntity : class
    {
        Log _log = new Log("EFContext");

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {

            optionsBuilder.UseMySQL(GlobalConfigContainerUtil.Instance().PayCenterMySqlDB);
        }

        public Microsoft.EntityFrameworkCore.DbSet<TEntity> EntitySet { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            modelBuilder.Entity<PaymentOrder>().ToTable("paymentorder");
            modelBuilder.Entity<RefundOrder>().ToTable("refundorder");
            modelBuilder.Entity<TradeFlow>().ToTable("tradeflow");
            modelBuilder.Entity<RefundFlow>().ToTable("refundflow");
            modelBuilder.Entity<ManualRefundFlow>().ToTable("manualrefundflow");
            modelBuilder.Entity<ManualRefundOrder>().ToTable("manualrefundorder");
            modelBuilder.Entity<CombinePaymentOrder>().ToTable("combinePaymentOrder")
                .HasMany(p => p.PaymentOrderList)
                .WithOne()
                .HasForeignKey(e => e.CombineOrderId);

            ////默认约定
            //modelBuilder.Types().Configure(e =>
            //{
            //    e.HasKey("Id");
            //    if (e.ClrType.GetInterfaces().Contains(typeof(global::Repository.IEntity.IAutoIncr)))
            //    {
            //        e.Property("Id").HasDatabaseGeneratedOption(System.ComponentModel.DataAnnotations.Schema.DatabaseGeneratedOption.Identity);
            //    }
            //    else
            //    {
            //        e.Property("Id").HasDatabaseGeneratedOption(System.ComponentModel.DataAnnotations.Schema.DatabaseGeneratedOption.None);
            //    }
            //});

            base.OnModelCreating(modelBuilder);
        }

    }
}
