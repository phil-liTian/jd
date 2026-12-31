using ShoppingMall.Service.Repository;
using ShoppingMall.Service.Repository.EF;
using ShoppingMall.Service.Repository.Mongo;
using ShoppingMall.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Linq.Expressions;
using ShoppingMall.Service.Repository.EF.YOD;

namespace ShoppingMall.Service.Repository
{
    /// <summary>
    /// 
    /// </summary>
    public class UnitOfWork : IDisposable
    {
        //上下文管理
        public EFContext context;

        /// <summary>
        /// 构造函数
        /// </summary>
        public UnitOfWork()
        {
            context = new EFContext();
            context.Database.CreateIfNotExists();
        }

        #region 商品
        private ProductRepository _productRep;
        /// <summary>
        /// 商品
        /// </summary>
        public ProductRepository ProductRep
        {
            get
            {
                if (_productRep == null)
                {
                    _productRep = new ProductRepository(context);
                }
                return _productRep;
            }
        }

        #region 商品详情
        private ProductDescRepository _productDescRep;
        public ProductDescRepository ProductDescRep
        {
            get
            {
                if (_productDescRep == null)
                {
                    _productDescRep = new ProductDescRepository(context);
                }
                return _productDescRep;
            }
        }
        #endregion

        #region 商品类型属性
        private ProductPropertyRepository _productPropertyRep;
        public ProductPropertyRepository ProductPropertyRep
        {
            get
            {
                if (_productPropertyRep == null)
                {
                    _productPropertyRep = new ProductPropertyRepository(context);
                }
                return _productPropertyRep;
            }
        }
        #endregion

        #region 商品类型属性值
        private ProductPropertyValueRepository _productPropertyValueRep;
        public ProductPropertyValueRepository ProductPropertyValueRep
        {
            get
            {
                if (_productPropertyValueRep == null)
                {
                    _productPropertyValueRep = new ProductPropertyValueRepository(context);
                }
                return _productPropertyValueRep;
            }
        }
        #endregion

        #region 商品规格
        private ProductSpecRepository _productSpecRep;
        public ProductSpecRepository ProductSpecRep
        {
            get
            {
                if (_productSpecRep == null)
                {
                    _productSpecRep = new ProductSpecRepository(context);
                }
                return _productSpecRep;
            }
        }
        #endregion

        #region 商品规格计费方式
        private ProductSpecExpensesRespository _productSpecExpensesRep;
        public ProductSpecExpensesRespository ProductSpecExpensesRep
        {
            get
            {
                if (_productSpecExpensesRep == null)
                {
                    _productSpecExpensesRep = new ProductSpecExpensesRespository(context);
                }
                return _productSpecExpensesRep;
            }
        }
        #endregion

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
                    _productDeliveryChannels = new ProductDeliveryChannelsRepository(context);
                }
                return _productDeliveryChannels;
            }
        }
        #endregion

        #region 商品的会员权限配置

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
                    _productAuthRep = new ProductAuthRepository(context);
                }
                return _productAuthRep;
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
                    _orderRep = new OrderRepository(context);
                }
                return _orderRep;
            }
        }
        #endregion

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
                    _orderDetailRep = new OrderDetailRepository(context);
                }
                return _orderDetailRep;
            }
        }
        #endregion

        #region 订单交易
        private OrderTradeRepository _orderTradeRep;
        /// <summary>
        /// 订单交易
        /// </summary>
        public OrderTradeRepository OrderTradeRep
        {
            get
            {
                if (_orderTradeRep == null)
                {
                    _orderTradeRep = new OrderTradeRepository(context);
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
                if(_orderTradeDetailRep == null)
                {
                    _orderTradeDetailRep = new OrderTradeDetailRepository(context);
                }
                return _orderTradeDetailRep;
            }
        }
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
                    _batchCustomOrderRep = new BatchCustomOrderRepository(context);
                }
                return _batchCustomOrderRep;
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
                    _batchCustomDetailOrderRep = new BatchCustomOrderDetailRepository(context);
                }
                return _batchCustomDetailOrderRep;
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
                    _returnOrderRep = new ReturnOrderRepository(context);
                }
                return _returnOrderRep;
            }
        }
        #endregion



        #endregion

        #region 商品渠道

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
                    _productChannelRep = new ProductChannelRepository(context);
                }
                return _productChannelRep;
            }
        }

        #endregion

        #region 库存投放
        private PutInProductRepository _putInProductRep;
        /// <summary>
        /// 库存投放表
        /// </summary>
        public PutInProductRepository PutInProductRep
        {
            get
            {
                if (_putInProductRep == null)
                {
                    _putInProductRep = new PutInProductRepository(context);
                }
                return _putInProductRep;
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
                    _drpOrderRep = new DrpOrderRepository(context);
                }
                return _drpOrderRep;
            }
        }


        private DrpChargeRepository _drpChargeRep;

        public DrpChargeRepository DrpChargeRep
        {
            get
            {
                if (_drpChargeRep == null)
                {
                    _drpChargeRep = new DrpChargeRepository(context);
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
                    _drpVaultRep = new DrpVaultRepository(context);
                }
                return _drpVaultRep;
            }
        }

        public DrpVaultXactRepository _drpVaultXactRep;

        public DrpVaultXactRepository DrpVaultXactRep
        {
            get
            {
                if (_drpVaultXactRep == null)
                {
                    _drpVaultXactRep = new DrpVaultXactRepository(context);
                }
                return _drpVaultXactRep;
            }
        }

        public DrpOrderReturnRepository _drpOrderReturnRep;
        public DrpOrderReturnRepository DrpOrderReturnRep
        {
            get
            {
                if (_drpOrderReturnRep == null)
                {
                    _drpOrderReturnRep = new DrpOrderReturnRepository(context);
                }
                return _drpOrderReturnRep;
            }
        }


        private DrpOrderItemRepository _drpOrderItemRep;

        public DrpOrderItemRepository DrpOrderItemRep
        {
            get
            {
                if (_drpOrderItemRep == null)
                {
                    _drpOrderItemRep = new DrpOrderItemRepository(context);
                }
                return _drpOrderItemRep;
            }
        }


        private DrpShopPayRepository _drpShopPayRep;

        public DrpShopPayRepository DrpShopPayRep {
            get
            {
                if (_drpShopPayRep == null)
                {
                    _drpShopPayRep = new DrpShopPayRepository(context);
                }
                return _drpShopPayRep;
            }
        }

        private DrpShopInvoiceRepository _drpShopInvoiceRep;

        public DrpShopInvoiceRepository DrpShopInvoiceRep {
            get
            {
                if (_drpShopInvoiceRep == null)
                {
                    _drpShopInvoiceRep = new DrpShopInvoiceRepository(context);
                }
                return _drpShopInvoiceRep;
            }
        }
        
        private DrpShopInvoiceItemRepository _drpShopInvoiceItemRep;

        public DrpShopInvoiceItemRepository DrpShopInvoiceItemRep {
            get
            {
                if (_drpShopInvoiceItemRep == null)
                {
                    _drpShopInvoiceItemRep = new DrpShopInvoiceItemRepository(context);
                }
                return _drpShopInvoiceItemRep;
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

    public static class PredicateBuilder
    {
        public static Expression<Func<T, bool>> True<T>() { return f => true; }
        public static Expression<Func<T, bool>> False<T>() { return f => false; }

        public static Expression<Func<T, bool>> Or<T>(this Expression<Func<T, bool>> expr1,
                                                            Expression<Func<T, bool>> expr2)
        {
            var invokedExpr = Expression.Invoke(expr2, expr1.Parameters.Cast<Expression>());
            return Expression.Lambda<Func<T, bool>>
                  (Expression.OrElse(expr1.Body, invokedExpr), expr1.Parameters);
        }

        public static Expression<Func<T, bool>> And<T>(this Expression<Func<T, bool>> expr1,
                                                             Expression<Func<T, bool>> expr2)
        {
            var invokedExpr = Expression.Invoke(expr2, expr1.Parameters.Cast<Expression>());
            return Expression.Lambda<Func<T, bool>>
                  (Expression.AndAlso(expr1.Body, invokedExpr), expr1.Parameters);
        }
    }
}
