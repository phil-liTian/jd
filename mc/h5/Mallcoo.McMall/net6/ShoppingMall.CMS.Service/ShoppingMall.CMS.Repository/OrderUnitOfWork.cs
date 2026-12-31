using ShoppingMall.CMS.Repository.EF;
using ShoppingMall.Entity;
using ShoppingMall.Repository;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Repository
{
    public class OrderUnitOfWork : IDisposable
    {
        //上下文管理
        private EFContext context;

        private readonly IReadOnlyList<BaseContext> readOnlyContextList;

        /// <summary>
        /// 构造函数
        /// </summary>
        public OrderUnitOfWork()
        {
            context = new EFContext();
            readOnlyContextList = new List<BaseContext>() { new ReadOnlyContext() };
            //context.Database.CreateIfNotExists();
        }

        public DbSet<TEntity> Set<TEntity>() where TEntity : class
        {
            return this.context.Set<TEntity>();
        }

        private OrderRepository _orderRep;
        private OrderDetailRepository _orderDetailRep;
        private OrderTradeRepository _orderTradeRep;
        private ProductRepository _productRep;
        private ProductChannelRepository _prodcutChannelRep;

        private ReturnOrderRepository _returnOrderRep;

        private OrderPromotionTypeRepository _orderPromotionTypeRep;

        /// <summary>
        /// 产品
        /// </summary>
        public ProductRepository ProductRep
        {
            get
            {
                if (_productRep == null)
                {
                    _productRep = new ProductRepository(context,readOnlyContextList);
                }
                return _productRep;
            }
        }

        /// <summary>
        /// 产品渠道
        /// </summary>
        public ProductChannelRepository ProductChannelRep
        {
            get
            {
                if (_prodcutChannelRep == null)
                {
                    _prodcutChannelRep = new ProductChannelRepository(context, readOnlyContextList);
                }
                return _prodcutChannelRep;
            }
        }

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

        public OrderPromotionTypeRepository OrderPromotionTypeRep {
            get
            {
                if (_orderPromotionTypeRep == null)
                {
                    _orderPromotionTypeRep = new OrderPromotionTypeRepository(context, readOnlyContextList);
                }
                return _orderPromotionTypeRep;
            }
        }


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
