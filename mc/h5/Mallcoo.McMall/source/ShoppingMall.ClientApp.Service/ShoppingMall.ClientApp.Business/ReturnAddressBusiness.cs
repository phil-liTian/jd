using ShoppingMall.ClientApp.BusinessModel;
using ShoppingMall.ClientApp.Repository;
using ShoppingMall.Entity;
using ShoppingMall.Entity.Store;
using ShoppingMall.Repository;
using ShoppingMall.Web.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Business
{
    /// <summary>
    /// 退单退货地址业务
    /// </summary>
    public class ReturnAddressBusiness
    {
        #region GetInstance
        private static Lazy<ReturnAddressBusiness> _instance = new Lazy<ReturnAddressBusiness>(() => new ReturnAddressBusiness());

        public static ReturnAddressBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion

        private ReturnAddressBusiness()
        { }

        /// <summary>
        /// 退单退货地址 -  仓储
        /// </summary>
        ReturnAddressRepository returnAddressRep => RepositoryContainer.Resolve<ReturnAddressRepository>();


        /// <summary>
        /// 根据退款单获取退货地址
        /// </summary>
        /// <param name="returnOrderID"></param>
        /// <returns></returns>
        public ReturnAddress GetShopAddressByReturnOrderID(long returnOrderID)
        {
            return returnAddressRep.Get(x => x.ReturnOrderID == returnOrderID);
        }
    }
}
