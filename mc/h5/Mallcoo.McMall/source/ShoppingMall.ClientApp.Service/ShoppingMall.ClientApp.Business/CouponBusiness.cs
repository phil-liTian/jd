using Mc.UniqueCode.Client;
using ShoppingMall.ClientApp.Repository;
using ShoppingMall.Entity;
using ShoppingMall.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Business
{
    /// <summary>
    /// 提货卷
    /// </summary>
    public class CouponBusiness
    {
        #region GetInstance
        private static Lazy<CouponBusiness> _instance = new Lazy<CouponBusiness>(() => new CouponBusiness());

        public static CouponBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion

        private CouponBusiness()
        { }

        DeliveryCouponRepository DeliveryCouponRep
        {
            get { return RepositoryContainer.Resolve<DeliveryCouponRepository>(); }
        }

        /// <summary>
        /// 提货卷信息
        /// </summary>
        /// <param name="oid">OrderID</param>
        /// <returns></returns>
        public DeliveryCoupon Get(long oid)
        {
            DeliveryCoupon dc = DeliveryCouponRep.GetDetail(oid);
            //如果当前获取的提货券实体中没有二维码的话，则获取其对应的二维码并保存到数据库中
            //注：因为在支付完成后生成提货券和二维码时，新增之后立即修改可能会失败（monogodb低版本驱动）
            if (string.IsNullOrWhiteSpace(dc.VCode))
            {
                var codeResult = UniqueCodeAPIClient.GetInstance.GetNum10ByID(UCodeType.ShoppingMallDeliveryCoupon, dc.ID);
                if (codeResult.Code == Mc.UniqueCode.Code.CodeEnum.Success)
                {
                    dc.VCode = codeResult.Data;
                    DeliveryCouponRep.UpdateVCode(dc.ID, dc.VCode);
                }
            }
            return dc;
        }

        /// <summary>
        /// 根据订单ID 获取提货券信息
        /// </summary>
        /// <param name="orderID"></param>
        /// <returns></returns>
        public DeliveryCoupon GetListByOrderId(long orderID) {
            return DeliveryCouponRep.Get(o => o.OrderID == orderID);
        }
        /// <summary>
        /// 根据订单ID集合 获取提货券信息
        /// </summary>
        /// <param name="orderIDs"></param>
        /// <returns></returns>
        public List<DeliveryCoupon> GetListByOrderIds(IEnumerable<long> orderIDs)
        {
            return DeliveryCouponRep.GetList(o => orderIDs.Contains(o.OrderID));
        }
    }
}
