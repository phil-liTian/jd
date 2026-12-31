using ShoppingMall.Entity;
using ShoppingMall.Entity.BatchCustom;
using ShoppingMall.Entity.Custom.Curve;
using ShoppingMall.Entity.Custom.ERP;
using ShoppingMall.Entity.Custom.YOD;
using ShoppingMall.Repository.EF.Config;
using ShoppingMall.Repository.EF.Config.BatchCustom;
using ShoppingMall.Repository.EF.Config.Curve;
using ShoppingMall.Repository.EF.Config.Custom;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.ModelConfiguration.Conventions;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Repository
{
    [DbConfigurationType(typeof(MySql.Data.EntityFramework.MySqlEFConfiguration))]
    public class BaseContext : DbContext
    {
        public BaseContext(string nameOrConnectionString) : base(nameOrConnectionString)
        {
            //this.Database.Log = Console.WriteLine;
        }

        #region 商品
        /// <summary>
        /// 商品
        /// </summary>
        public DbSet<Product> ProductDB { get; set; }

        /// <summary>
        /// 商品详情
        /// </summary>
        public DbSet<ProductDesc> ProductDescDB { get; set; }

        /// <summary>
        /// 商品品类属性
        /// </summary>
        public DbSet<ProductProperty> ProductPropertyDB { get; set; }

        /// <summary>
        /// 商品品类属性值
        /// </summary>
        public DbSet<ProductPropertyValue> ProductPropertyValueDB { get; set; }

        /// <summary>
        /// 商品规格
        /// </summary>
        public DbSet<ProductSpec> ProductSpecDB { get; set; }

        /// <summary>
        /// 商品规格计费方式
        /// </summary>
        public DbSet<ProductSpecExpenses> ProductSpecExpensesDB { get; set; }


        /// <summary>
        /// 商品渠道
        /// </summary>
        public DbSet<ProductChannel> ProductChannelDB { get; set; }

        /// <summary>
        /// 分类
        /// </summary>
        public DbSet<Category> Categories { get; set; }

        /// <summary>
        /// 商品分类关系表
        /// </summary>
        public DbSet<ProductCategory> ProductCategories { get; set; }

        /// <summary>
        /// 商品投放渠道
        /// </summary>
        public DbSet<ProductDeliveryChannels> ProductDeliveryChannels { get; set; }
        #endregion

        #region 订单
        /// <summary>
        /// 订单
        /// </summary>
        public DbSet<Order> Orders { get; set; }

        /// <summary>
        /// 订单明细
        /// </summary>
        public DbSet<OrderDetail> OrderDetails { get; set; }

        /// <summary>
        /// 订单交易
        /// </summary>
        public DbSet<OrderTrade> OrderTrades { get; set; }

        /// <summary>
        /// 订单交易明细
        /// </summary>
        public DbSet<OrderTradeDetail> OrderTradeDetails { get; set; }

        public DbSet<ReturnOrder> ReturnOrders { get; set; }

        public DbSet<OrderPromotionType> OrderPromotionType { get; set; }
        #endregion

        #region 库存投放
        /// <summary>
        /// 库存投放表
        /// </summary>
        public DbSet<PutInProduct> PutInProducts { get; set; }
        #endregion

        #region 酉无忌 交易曲线图相关表

        public DbSet<SkuPriceDaily> SkuPriceDaily { get; set; }
        public DbSet<ProductSaleDaily> ProductSaleDaily { get; set; }
        public DbSet<ProductSaleDetail> ProductSaleDetail { get; set; }
        public DbSet<ProductSaleTotal> ProductSaleTotal { get; set; }

        #endregion

        #region YOD 分销相关

        /// <summary>
        /// 分销订单
        /// </summary>
        public DbSet<DrpOrder> DrpOrder { get; set; }

        /// <summary>
        /// 分销订单Item
        /// </summary>
        public DbSet<DrpOrderItem> DrpOrderItem { get; set; }


        /// <summary>
        /// 分销单与电商订单关联关系
        /// </summary>
        public DbSet<DrpShopOrder> DrpShopOrder { get; set; }

        /// <summary>
        /// 费用记录
        /// </summary>
        public DbSet<DrpCharge> DrpCharge { get; set; }

        /// <summary>
        /// 订单变更记录信息
        /// </summary>
        public DbSet<DrpActivity> DrpActivity { get; set; }

        /// <summary>
        /// 钱包
        /// </summary>
        public DbSet<DrpVault> DrpVault { get; set; }

        /// <summary>
        /// 钱包记录
        /// </summary>
        public DbSet<DrpVaultXact> DrpVaultXact { get; set; }

        /// <summary>
        /// 分销退单关系表
        /// </summary>
        public DbSet<DrpOrderReturn> DrpOrderReturn { get; set; }

        /// <summary>
        /// 电商订单支付用户信息（仅分销使用）
        /// </summary>
        public DbSet<DrpShopPay> DrpShopPay { get; set; }

        /// <summary>
        /// 分销用户
        /// </summary>
        public DbSet<DrpUser> DrpUser { get; set; }
        public DbSet<DrpOrderRebate> DrpOrderRebate { get; set; }
        public DbSet<DrpStockItem> DrpStockItem { get; set; }
        public DbSet<DrpCustomerBind> DrpCustomerBind { get; set; }

        public DbSet<DrpOrderChannel> DrpOrderChannel { get; set; }
        #endregion

        #region 商品批次信息
        public DbSet<CustomProductBatch> CustomProductBatch { get; set; }
        #endregion

        #region 批量下单
        public DbSet<BatchCustomOrder> BatchCustomOrder { get; set; }
        public DbSet<BatchCustomOrderDetail> BatchCustomOrderDetail { get; set; }

        public DbSet<BatchCustomReturnOrder> BatchCustomReturnOrder { get; set; }
        public DbSet<BatchCustomReturnOrderDetail> BatchCustomReturnOrderDetail { get; set; }
        public DbSet<DrpShopInvoice> DrpShopInvoice { get; set; }
        public DbSet<DrpShopInvoiceItem> DrpShopInvoiceItem { get; set; }
        #endregion

        public DbSet<SeckillProduct> SeckillProducts { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Conventions.Remove<PluralizingTableNameConvention>();
            //modelBuilder.Conventions.Remove<IncludeMetadataConvention>();

            Configuration.AutoDetectChangesEnabled = false;
            Configuration.ValidateOnSaveEnabled = false;
            Configuration.LazyLoadingEnabled = false;
            Configuration.ProxyCreationEnabled = false;


            //订单
            modelBuilder.Configurations.Add(new OrderConfig());
            modelBuilder.Configurations.Add(new OrderDetailConfig());
            modelBuilder.Configurations.Add(new OrderTradeConfig());
            modelBuilder.Configurations.Add(new OrderTradeDetailConfig());
            modelBuilder.Configurations.Add(new ReturnOrderConfig());
            modelBuilder.Configurations.Add(new OrderPromotionTypeConfig());

            //商品简介描述
            modelBuilder.Configurations.Add(new ProductDescConfig());
            //商品
            modelBuilder.Configurations.Add(new ProductConfig());
            //商品
            modelBuilder.Configurations.Add(new ProductChannelConfig());
            //商品属性
            modelBuilder.Configurations.Add(new ProductPropertyConfig());
            //商品属性值 
            modelBuilder.Configurations.Add(new ProductPropertyValueConfig());
            //商品规格
            modelBuilder.Configurations.Add(new ProductSpecConfig());
            //商品规格计费方式
            modelBuilder.Configurations.Add(new ProductSpecExpensesConfig());

            //商品会员权限
            modelBuilder.Configurations.Add(new ProductAuthConfig());

            //库存投放
            modelBuilder.Configurations.Add(new PutInProductConfig());

            //分类
            modelBuilder.Configurations.Add(new CategoryConfig());
            //商品分类关系表
            modelBuilder.Configurations.Add(new ProductCategoryConfig());
            //商品投放渠道
            modelBuilder.Configurations.Add(new ProductDeliveryChannelsConfig());

            #region YOD 分销相关
            modelBuilder.Configurations.Add(new DrpOrderConfig());
            modelBuilder.Configurations.Add(new DrpOrderItemConfig());
            modelBuilder.Configurations.Add(new DrpShopOrderConfig());
            modelBuilder.Configurations.Add(new DrpChargeConfig());
            modelBuilder.Configurations.Add(new DrpActivityConfig());
            modelBuilder.Configurations.Add(new DrpVaultConfig());
            modelBuilder.Configurations.Add(new DrpVaultXactConfig());
            modelBuilder.Configurations.Add(new DrpOrderReturnConfig());

            modelBuilder.Configurations.Add(new DrpShopPayConfig());
            modelBuilder.Configurations.Add(new DrpUserConfig());
            modelBuilder.Configurations.Add(new DrpOrderRebateConfig());
            modelBuilder.Configurations.Add(new DrpCustomerBindConfig());
            modelBuilder.Configurations.Add(new DrpOrderChannelConfig());
            #endregion
            //交易曲线图相关表
            modelBuilder.Configurations.Add(new SkuPriceDailyConfig());
            modelBuilder.Configurations.Add(new ProductSaleTotalConfig());
            modelBuilder.Configurations.Add(new ProductSaleDetailConfig());
            modelBuilder.Configurations.Add(new ProductSaleDailyConfig());

            //商品批次号相关
            modelBuilder.Configurations.Add(new CustomProductBatchConfig());

            //批量下单
            modelBuilder.Configurations.Add(new BatchCustomOrderConfig());
            modelBuilder.Configurations.Add(new BatchCustomOrderDetailConfig());
            modelBuilder.Configurations.Add(new BatchCustomReturnOrderConfig());
            modelBuilder.Configurations.Add(new BatchCustomReturnOrderDetailConfig());
            modelBuilder.Configurations.Add(new DrpShopInvoiceConfig());
            modelBuilder.Configurations.Add(new DrpShopInvoiceItemConfig());

            modelBuilder.Configurations.Add(new SeckillProductConfig());

            //默认约定
            modelBuilder.Types().Configure(e =>
            {
                e.HasKey("ID");
                if (e.ClrType.GetInterfaces().Contains(typeof(global::Repository.IEntity.IAutoIncr)))
                {
                    e.Property("ID").HasDatabaseGeneratedOption(System.ComponentModel.DataAnnotations.Schema.DatabaseGeneratedOption.Identity);
                }
                else
                {
                    e.Property("ID").HasDatabaseGeneratedOption(System.ComponentModel.DataAnnotations.Schema.DatabaseGeneratedOption.None);
                }
            });


            Database.SetInitializer<EFContext>(null);
        }
    }
}
