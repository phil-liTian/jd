using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using ShoppingMall.CMS.Repository;
using System.Data.Entity;
using ShoppingMall.Repository;
using System.Data.SqlClient;
using ShoppingMall.CMS.Repository.EF;
using ShoppingMall.CMS.Repository.EF.Custom.YOP;
using ShoppingMall.CMS.Repository.EF.Custom;
using ShoppingMall.CMS.Repository.EF.BatchCustom;
using MySql.Data.MySqlClient;
using ShoppingMall.Entity;

namespace ShoppingMall.CMS.Repository
{
    /// <summary>
    /// 
    /// </summary>
    public class UnitOfWork : IDisposable
    {
        //上下文管理
        private EFContext context;

        private readonly IReadOnlyList<BaseContext> readOnlyContextList;

        /// <summary>
        /// 构造函数
        /// </summary>
        public UnitOfWork()
        {
            context = new EFContext();
            readOnlyContextList = new List<BaseContext>() { new ReadOnlyContext() };
            context.Database.CreateIfNotExists();
        }

        public DbSet<TEntity> Set<TEntity>() where TEntity : class
        {
            return this.context.Set<TEntity>();
        }

        private ProductRepository _productRep;

        /// <summary>
        /// 
        /// </summary>
        public ProductRepository ProductRep
        {
            get
            {
                if (_productRep == null)
                {
                    _productRep = new ProductRepository(context, readOnlyContextList);
                }
                return _productRep;
            }
        }

        private ProductAuthRepository _productAuthRep;
        /// <summary>
        ///  商品的会员权限配置
        /// </summary>
        public ProductAuthRepository ProductAuthRep
        {
            get
            {
                if (_productAuthRep == null)
                {
                    _productAuthRep = new ProductAuthRepository(context, readOnlyContextList);
                }
                return _productAuthRep;
            }
        }

        private ProductChannelRepository _productChannelRep;
        /// <summary>
        /// 渠道仓库
        /// </summary>
        public ProductChannelRepository ProductChannelRep
        {
            get
            {
                if (_productChannelRep == null)
                {
                    _productChannelRep = new ProductChannelRepository(context, readOnlyContextList);
                }
                return _productChannelRep;
            }
        }

        private ProductPropertyRepository _propertyRep;
        /// <summary>
        /// 商品属性
        /// </summary>
        public ProductPropertyRepository PropertyRep
        {
            get
            {
                if (_propertyRep == null)
                {
                    _propertyRep = new ProductPropertyRepository(context, readOnlyContextList);
                }
                return _propertyRep;
            }
        }

        private ProductPropertyValueRepository _propertyValueRep;
        /// <summary>
        /// 商品属性值
        /// </summary>
        public ProductPropertyValueRepository PropertyValueRep
        {
            get
            {
                if (_propertyValueRep == null)
                {
                    _propertyValueRep = new ProductPropertyValueRepository(context, readOnlyContextList);
                }
                return _propertyValueRep;
            }
        }


        private ProductSpecRepository _productSpec;
        /// <summary>
        /// 商品规格
        /// </summary>
        public ProductSpecRepository ProductSpec
        {
            get
            {
                if (_productSpec == null)
                {
                    _productSpec = new ProductSpecRepository(context, readOnlyContextList);
                }
                return _productSpec;
            }
        }

        private ProductSpecExpensesRepository _productSpecExpensesSpec;
        /// <summary>
        /// 商品规格计费方式
        /// </summary>
        public ProductSpecExpensesRepository ProductSpecExpenses
        {
            get
            {
                if (_productSpecExpensesSpec == null)
                {
                    _productSpecExpensesSpec = new ProductSpecExpensesRepository(context, readOnlyContextList);
                }
                return _productSpecExpensesSpec;
            }
        }

        private ProductDescRepository _productDesc;
        /// <summary>
        /// 商品描述
        /// </summary>
        public ProductDescRepository ProductDesc
        {
            get
            {
                if (_productDesc == null)
                {
                    _productDesc = new ProductDescRepository(context, readOnlyContextList);
                }
                return _productDesc;
            }
        }

        private ProductDeliveryChannelsRepository _productDeliveryChannels;

        /// <summary>
        /// 商品投放渠道
        /// </summary>
        public ProductDeliveryChannelsRepository ProductDeliveryChannels {
            get
            {
                if (_productDeliveryChannels == null)
                {
                    _productDeliveryChannels = new ProductDeliveryChannelsRepository(context, readOnlyContextList);
                }
                return _productDeliveryChannels;
            }
        }


        #region 订单
        private OrderRepository _orderRep;
        /// <summary>
        /// 订单
        /// </summary>
        public OrderRepository OrderRep
        {
            get
            {
                if (_orderRep == null)
                {
                    _orderRep = new OrderRepository(context, readOnlyContextList);
                }
                return _orderRep;
            }
        }
        #endregion

        private OrderTradeRepository _orderTradeRep;
        public OrderTradeRepository orderTradeRep {
            get
            {
                if (_orderTradeRep == null)
                {
                    _orderTradeRep = new OrderTradeRepository(context, readOnlyContextList);
                }
                return _orderTradeRep;
            }
        }

        #region 订单详情
        private OrderDetailRepository _orderDetailRep;
        /// <summary>
        /// 订单详情
        /// </summary>
        public OrderDetailRepository OrderDetailRep
        {
            get
            {
                if (_orderDetailRep == null)
                {
                    _orderDetailRep = new OrderDetailRepository(context, readOnlyContextList);
                }
                return _orderDetailRep;
            }
        }
        #endregion
        #region 退单申请
        private ReturnOrderRepository _returnOrderRep;
        /// <summary>
        /// 订单详情
        /// </summary>
        public ReturnOrderRepository ReturnOrderRep
        {
            get
            {
                if (_returnOrderRep == null)
                {
                    _returnOrderRep = new ReturnOrderRepository(context, readOnlyContextList);
                }
                return _returnOrderRep;
            }
        }
        #endregion

        #region 订单优惠信息
        private OrderPromotionTypeRepository _orderPromotionTypeRep;

        public OrderPromotionTypeRepository OrderPromotionTypeRep
        {
            get
            {
                if (_orderPromotionTypeRep == null)
                {
                    _orderPromotionTypeRep = new OrderPromotionTypeRepository(context, readOnlyContextList);
                }
                return _orderPromotionTypeRep;
            }
        }
        #endregion

        #region 库存投放

        private PutInProductRepository _putInProductRep;
        public PutInProductRepository PutInProductRep
        {
            get
            {
                if (_putInProductRep == null)
                {
                    _putInProductRep = new PutInProductRepository(context, readOnlyContextList);
                }
                return _putInProductRep;
            }
        }
        #endregion

        private DrpOrderRepository _drpOrderRep;

        public DrpOrderRepository DrpOrderRep
        {
            get
            {
                if (_drpOrderRep == null)
                {
                    _drpOrderRep = new DrpOrderRepository(context, readOnlyContextList);
                }
                return _drpOrderRep;
            }
        }

        private DrpOrderItemRepository _drpOrderItemRep;

        public DrpOrderItemRepository DrpOrderItemRep
        {
            get
            {
                if (_drpOrderItemRep == null)
                {
                    _drpOrderItemRep = new DrpOrderItemRepository(context, readOnlyContextList);
                }
                return _drpOrderItemRep;
            }
        }

        private DrpChargeRepository _drpChargeRep;

        public DrpChargeRepository DrpChargeRep
        {
            get
            {
                if (_drpChargeRep == null)
                {
                    _drpChargeRep = new DrpChargeRepository(context, readOnlyContextList);
                }
                return _drpChargeRep;
            }
        }

        private DrpShopOrderRepository _drpShopOrderRep;

        public DrpShopOrderRepository DrpShopOrderRep
        {
            get
            {
                if (_drpShopOrderRep == null)
                {
                    _drpShopOrderRep = new DrpShopOrderRepository(context, readOnlyContextList);
                }
                return _drpShopOrderRep;
            }
        }

        private DrpOrderChannelRepository _drpOrderChannelRep;

        public DrpOrderChannelRepository DrpOrderChannelRep
        {
            get
            {
                if (_drpOrderChannelRep == null)
                {
                    _drpOrderChannelRep = new DrpOrderChannelRepository(context, readOnlyContextList);
                }
                return _drpOrderChannelRep;
            }
        }

        private DrpUserRepository _drpUserRep;

        public DrpUserRepository DrpUserRep
        {
            get
            {
                if (_drpUserRep == null)
                {
                    _drpUserRep = new DrpUserRepository(context, readOnlyContextList);
                }
                return _drpUserRep;
            }
        }


        private DrpCustomerBindRepository _drpCustomerBindRep;

        public DrpCustomerBindRepository DrpCustomerBindRep
        {
            get
            {
                if (_drpCustomerBindRep == null)
                {
                    _drpCustomerBindRep = new DrpCustomerBindRepository(context, readOnlyContextList);
                }
                return _drpCustomerBindRep;
            }
        }


        private DrpShopPayRepository _drpShopPayRep;

        public DrpShopPayRepository DrpShopPayRep
        {
            get
            {
                if (_drpShopPayRep == null)
                {
                    _drpShopPayRep = new DrpShopPayRepository(context);
                }
                return _drpShopPayRep;
            }
        }

        #region 商品批次信息

        private CustomProductBatchRepository _customProductBatchRep;

        public CustomProductBatchRepository CustomProductBatchRep
        {
            get
            {
                if (_customProductBatchRep == null)
                {
                    _customProductBatchRep = new CustomProductBatchRepository(context, readOnlyContextList);
                }
                return _customProductBatchRep;
            }
        }


        private SkuPriceDailyRepository _skuPriceDailyRep;
        public SkuPriceDailyRepository SkuPriceDailyRep
        {
            get
            {
                if (_skuPriceDailyRep == null)
                {
                    _skuPriceDailyRep = new SkuPriceDailyRepository(context, readOnlyContextList);
                }
                return _skuPriceDailyRep;
            }
        }

        #endregion

        #region 批量定制

        private BatchCustomOrderRepository _batchCustomOrderRep;

        public BatchCustomOrderRepository BatchCustomOrderRep {
            get
            {
                if (_batchCustomOrderRep == null)
                {
                    _batchCustomOrderRep = new BatchCustomOrderRepository(context, readOnlyContextList);
                }
                return _batchCustomOrderRep;
            }
        }
        private BatchCustomOrderDetailRepository _batchCustomOrderDetailRep;

        public BatchCustomOrderDetailRepository BatchCustomOrderDetailRep
        {
            get
            {
                if (_batchCustomOrderDetailRep == null)
                {
                    _batchCustomOrderDetailRep = new BatchCustomOrderDetailRepository(context, readOnlyContextList);
                }
                return _batchCustomOrderDetailRep;
            }
        }

        /// <summary>
        /// 批量下单退单
        /// </summary>
        private BatchCustomReturnOrderRepository _batchCustomReturnOrderRep;

        /// <summary>
        /// 批量下单退单
        /// </summary>
        public BatchCustomReturnOrderRepository BatchCustomReturnOrderRep
        {
            get
            {
                if (_batchCustomReturnOrderRep == null)
                {
                    _batchCustomReturnOrderRep = new BatchCustomReturnOrderRepository(context, readOnlyContextList);
                }
                return _batchCustomReturnOrderRep;
            }
        }

        /// <summary>
        /// 批量下单退单明细
        /// </summary>
        private BCReturnOrderDetailRepository _bcReturnOrderDetailRep;

        /// <summary>
        /// 批量下单退单明细
        /// </summary>
        public BCReturnOrderDetailRepository BCReturnOrderDetailRep
        {
            get
            {
                if (_bcReturnOrderDetailRep == null)
                {
                    _bcReturnOrderDetailRep = new BCReturnOrderDetailRepository(context, readOnlyContextList);
                }
                return _bcReturnOrderDetailRep;
            }
        }
        #endregion

        /// <summary>
        /// 分类
        /// </summary>
        private CategoryRepository _categoryRep;

        /// <summary>
        /// 分类
        /// </summary>
        public CategoryRepository CategoryRep {
            get
            {
                if (_categoryRep == null)
                {
                    _categoryRep = new CategoryRepository(context, readOnlyContextList);
                }
                return _categoryRep;
            }

        }

        /// <summary>
        /// 商品分类(餐饮分类)
        /// </summary>
        private ProductCategoryRepository _productCategoryRep;

        /// <summary>
        /// 商品分类(餐饮分类)
        /// </summary>
        public ProductCategoryRepository ProductCategoryRep
        {
            get
            {
                if (_productCategoryRep == null)
                {
                    _productCategoryRep = new ProductCategoryRepository(context, readOnlyContextList);
                }
                return _productCategoryRep;
            }

        }

        /// <summary>
        /// 秒杀活动-商品关系表
        /// </summary>
        private SeckillProductRepository _seckillProductRep;

        /// <summary>
        /// 秒杀活动-商品关系表
        /// </summary>
        public SeckillProductRepository SeckillProductRep
        {
            get
            {
                if (_seckillProductRep == null)
                {
                    _seckillProductRep = new SeckillProductRepository(context, readOnlyContextList);
                }
                return _seckillProductRep;
            }

        }

        /// <summary>
        /// 保存
        /// </summary>
        public void Save()
        {
            context.SaveChanges();
        }

        /// <summary>
        /// 直接执行sql语句
        /// </summary>
        /// <param name="sql"></param>
        /// <param name="sqlParameters"></param>
        /// <returns></returns>
        public int ExecuteSqlCommand(string sql, SqlParameter[] sqlParameters)
        {
            if (sqlParameters == null)
            {
                sqlParameters = new SqlParameter[0];
            }

            return context.Database.ExecuteSqlCommand(sql, sqlParameters);
        }

        /// <summary>
        /// 直接执行sql语句
        /// </summary>
        /// <param name="sql"></param>
        /// <param name="sqlParameters"></param>
        /// <returns></returns>
        public int ExecuteMySqlCommand(string sql, MySqlParameter[] sqlParameters)
        {
            if (sqlParameters == null)
            {
                sqlParameters = new MySqlParameter[0];
            }

            return context.Database.ExecuteSqlCommand(sql, sqlParameters);
        }

        /// <summary>
        /// 直接执行sql语句
        /// </summary>
        /// <param name="sql"></param>
        /// <returns></returns>
        public int ExecuteSqlCommand(string sql)
        {
            return ExecuteSqlCommand(sql, null);
        }

        #region IDisposable

        //是否释放资源
        private bool disposed = false;

        /// <summary>
        /// 释放资源
        /// </summary>
        /// <param name="disposing"></param>
        protected virtual void Dispose(bool disposing)
        {
            if (!this.disposed)
            {
                if (disposing)
                {
                    // Release managed resources
                    context.Dispose();

                    // Release ReadOnly Context
                    if (readOnlyContextList != null && readOnlyContextList.Any())
                    {
                        foreach (var readOnlyContext in readOnlyContextList)
                        {
                            readOnlyContext.Dispose();
                        }
                    }
                }

                // Release unmanaged resources
            }
            this.disposed = true;
        }

        /// <summary>
        /// 释放资源
        /// </summary>
        public void Dispose()
        {
            Dispose(true);
        }
        #endregion
    }
}
