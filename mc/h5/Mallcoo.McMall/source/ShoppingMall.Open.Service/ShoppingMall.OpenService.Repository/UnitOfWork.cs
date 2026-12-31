using ShoppingMall.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.OpenService.Repository
{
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
            context.Database.CreateIfNotExists();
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

        #region 退款单
        private ReturnOrderRepository _orderReturnRep;
        /// <summary>
        /// 退款单
        /// </summary>
        public ReturnOrderRepository OrderReturnRep
        {
            get
            {
                if (_orderReturnRep == null)
                {
                    _orderReturnRep = new ReturnOrderRepository(context, readOnlyContextList);
                }
                return _orderReturnRep;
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
