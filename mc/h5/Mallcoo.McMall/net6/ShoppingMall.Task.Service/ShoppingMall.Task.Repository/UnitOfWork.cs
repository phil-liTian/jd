using ShoppingMall.Repository;
using ShoppingMall.Task.Repository.BatchCustom;
using ShoppingMall.Task.Repository.Custom.Curve;
using ShoppingMall.Task.Repository.Custom.ERP;
using ShoppingMall.Task.Repository.Custom.YOD;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.Repository
{
    /// <summary>
    /// 
    /// </summary>
    public class UnitOfWork : IDisposable
    {
        //上下文管理
        public EFContext context;

        private readonly IReadOnlyList<BaseContext> readOnlyContextList;

        /// <summary>
        /// 构造函数
        /// </summary>
        public UnitOfWork()
        {
            context = new EFContext();
            readOnlyContextList = new List<BaseContext>() { new ReadOnlyContext() };
            //context.Database.CreateIfNotExists();
        }

        #region 商品
        private ProductRepository _productRep;
        /// <summary>
        ///  商品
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



        private ProductPropertyRepository _productPropertyRep;
        /// <summary>
        ///  商品属性
        /// </summary>
        public ProductPropertyRepository ProductPropertyRep
        {
            get
            {
                if (_productPropertyRep == null)
                {
                    _productPropertyRep = new ProductPropertyRepository(context, readOnlyContextList);
                }
                return _productPropertyRep;
            }
        }

        private ProductPropertyValueRepository _productPropertyValueRep;
        /// <summary>
        ///  商品属性
        /// </summary>
        public ProductPropertyValueRepository ProductPropertyValueRep
        {
            get
            {
                if (_productPropertyValueRep == null)
                {
                    _productPropertyValueRep = new ProductPropertyValueRepository(context, readOnlyContextList);
                }
                return _productPropertyValueRep;
            }
        }

        private ProductDescRepository _productDescRep;
        /// <summary>
        ///  商品描述
        /// </summary>
        public ProductDescRepository ProductDescRep
        {
            get
            {
                if (_productDescRep == null)
                {
                    _productDescRep = new ProductDescRepository(context, readOnlyContextList);
                }
                return _productDescRep;
            }
        }

        private ProductChannelRepository _productChannelRep;
        /// <summary>
        ///  商品渠道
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


        private PutInProductRepository _putInProductRep;
        public PutInProductRepository PutInProductRep {
            get
            {
                if (_putInProductRep == null)
                {
                    _putInProductRep = new PutInProductRepository(context, readOnlyContextList);
                }
                return _putInProductRep;
            }

        }

        private ProductDeliveryChannelsRepository _productDeliveryChannels;

        /// <summary>
        /// 商品投放渠道
        /// </summary>
        public ProductDeliveryChannelsRepository ProductDeliveryChannels
        {
            get
            {
                if (_productDeliveryChannels == null)
                {
                    _productDeliveryChannels = new ProductDeliveryChannelsRepository(context, readOnlyContextList);
                }
                return _productDeliveryChannels;
            }
        }
        #endregion

        #region 订单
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

        #region 订单明细
        private OrderDetailRepository _orderDetailRep;
        /// <summary>
        /// 订单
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

        #region 订单交易
        private OrderTradeRepository _orderTradeRep;
        /// <summary>
        /// 订单
        /// </summary>
        public OrderTradeRepository OrderTradeRep
        {
            get
            {
                if (_orderTradeRep == null)
                {
                    _orderTradeRep = new OrderTradeRepository(context, readOnlyContextList);
                }
                return _orderTradeRep;
            }
        }
        #endregion


        #region 订单交易流水
        private OrderTradeDetailRepository _orderTradeDetailRep;

        /// <summary>
        /// 订单交易流水
        /// </summary>
        public OrderTradeDetailRepository OrderTradeDetailRep
        {
            get
            {
                if (_orderTradeDetailRep == null)
                {
                    _orderTradeDetailRep = new OrderTradeDetailRepository(context, readOnlyContextList);
                }
                return _orderTradeDetailRep;
            }
        }
        #endregion

        #region 退单
        private ReturnOrderRepository _returnOrderRep;
        /// <summary>
        /// 退单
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

        #region 订单优惠类型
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


        #region 交易曲线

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

        private ProductSaleDailyRepository _productSaleDailyRep;
        public ProductSaleDailyRepository ProductSaleDailyRep
        {
            get
            {
                if (_productSaleDailyRep == null)
                {
                    _productSaleDailyRep = new ProductSaleDailyRepository(context, readOnlyContextList);
                }
                return _productSaleDailyRep;
            }
        }

        private ProductSaleDetailRepository _productSaleDetailRep;
        public ProductSaleDetailRepository ProductSaleDetailRep
        {
            get
            {
                if (_productSaleDetailRep == null)
                {
                    _productSaleDetailRep = new ProductSaleDetailRepository(context, readOnlyContextList);
                }
                return _productSaleDetailRep;
            }
        }

        private ProductSaleTotalRepository _productSaleTotalRep;
        public ProductSaleTotalRepository ProductSaleTotalRep
        {
            get
            {
                if (_productSaleTotalRep == null)
                {
                    _productSaleTotalRep = new ProductSaleTotalRepository(context, readOnlyContextList);
                }
                return _productSaleTotalRep;
            }
        }

        #endregion

        #region 分销相关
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

        private DrpActivityRepository _drpActivityRep;

        public DrpActivityRepository DrpActivityRep
        {
            get
            {
                if (_drpActivityRep == null)
                {
                    _drpActivityRep = new DrpActivityRepository(context, readOnlyContextList);
                }
                return _drpActivityRep;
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

        private DrpVaultRepository _drpVaultRep;

        public DrpVaultRepository DrpVaultRep
        {
            get
            {
                if (_drpVaultRep == null)
                {
                    _drpVaultRep = new DrpVaultRepository(context, readOnlyContextList);
                }
                return _drpVaultRep;
            }
        }

        private DrpVaultXactRepository _drpVaultXactRep;

        public DrpVaultXactRepository DrpVaultXactRep
        {
            get
            {
                if (_drpVaultXactRep == null)
                {
                    _drpVaultXactRep = new DrpVaultXactRepository(context, readOnlyContextList);
                }
                return _drpVaultXactRep;
            }
        }

        private DrpOrderReturnRepository _drpOrderReturnRep;
        public DrpOrderReturnRepository DrpOrderReturnRep
        {
            get
            {
                if (_drpOrderReturnRep == null)
                {
                    _drpOrderReturnRep = new DrpOrderReturnRepository(context, readOnlyContextList);
                }
                return _drpOrderReturnRep;
            }
        }

        private DrpOrderRebateRepository _drpOrderRebateRep;
        public DrpOrderRebateRepository DrpOrderRebateRep
        {
            get
            {
                if (_drpOrderRebateRep == null)
                {
                    _drpOrderRebateRep = new DrpOrderRebateRepository(context, readOnlyContextList);
                }
                return _drpOrderRebateRep;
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

        public DrpCustomerBindRepository DrpCustomerBindRep {
            get
            {
                if (_drpCustomerBindRep == null)
                {
                    _drpCustomerBindRep = new DrpCustomerBindRepository(context, readOnlyContextList);
                }
                return _drpCustomerBindRep;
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
        #endregion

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

        #endregion

        #endregion

        #region 批量定制单
        private BatchCustomOrderRepository _batchCustomOrderRep;
        /// <summary>
        /// 订单
        /// </summary>
        public BatchCustomOrderRepository BatchCustomOrderRep
        {
            get
            {
                if (_batchCustomOrderRep == null)
                {
                    _batchCustomOrderRep = new BatchCustomOrderRepository(context, readOnlyContextList);
                }
                return _batchCustomOrderRep;
            }
        }      

        private BCReturnOrderRepository _bcReturnOrderRep;
        /// <summary>
        /// 订单
        /// </summary>
        public BCReturnOrderRepository BCReturnOrderRep
        {
            get
            {
                if (_bcReturnOrderRep == null)
                {
                    _bcReturnOrderRep = new BCReturnOrderRepository(context, readOnlyContextList);
                }
                return _bcReturnOrderRep;
            }
        }


        private BatchCustomOrderDetailRepository _batchCustomDetailOrderRep;
        /// <summary>
        /// 订单
        /// </summary>
        public BatchCustomOrderDetailRepository BatchCustomOrderDetailRep
        {
            get
            {
                if (_batchCustomDetailOrderRep == null)
                {
                    _batchCustomDetailOrderRep = new BatchCustomOrderDetailRepository(context, readOnlyContextList);
                }
                return _batchCustomDetailOrderRep;
            }
        }
        #endregion


        /// <summary>
        /// 保存
        /// </summary>
        public void Save()
        {
            context.SaveChanges();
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
            GC.SuppressFinalize(this);
        }

        ~UnitOfWork()
        {
            Dispose(false);
        }

        #endregion
    }
}
