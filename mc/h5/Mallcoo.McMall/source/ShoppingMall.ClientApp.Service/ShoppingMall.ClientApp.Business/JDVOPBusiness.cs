using ShoppingMall.ClientApp.BusinessModel;
using ShoppingMall.ClientApp.BusinessModel.CPT;
using ShoppingMall.ClientApp.Code;
using ShoppingMall.ClientApp.Repository;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.Repository;
using ShoppingMall.ThirdParty.Service.Common;
using ShoppingMall.ThirdParty.Service.Impl.JD;
using ShoppingMall.ThirdParty.Service.Impl.JDVOP;
using ShoppingMall.ThirdParty.Service.Impl.JDVOP.DTO;
using ShoppingMall.ThirdParty.Service.Impl.JDVOP.DTO.Response;
using ShoppingMall.ThirdParty.Service.Model.JD;
using ShoppingMall.ThirdParty.Service.Model.JD.JDCPT.CPT_AFSSale;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Business
{
    public class JDVOPBusiness
    {
        #region GetInstance
        private static Lazy<JDVOPBusiness> _instance = new Lazy<JDVOPBusiness>(() => new JDVOPBusiness());

        public static JDVOPBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion

        private JDVOPBusiness() { }

        #region init repo

        #endregion

        /// <summary>
        /// 获取VOP订单是否可售后信息
        /// </summary>
        /// <param name="orderDetail"></param>
        /// <returns>返回已申请数量</returns>
        public Result<int> CanRefund(OrderDetail orderDetail, OrderSkuMapping skuMapping)
        {
            Result<int> result = new Result<int>();
            result.Code = CodeEnum.Error;
            result.Message = "当前不可售后，请刷新后重试";

            try
            {
                long jdOrderId = Convert.ToInt64(skuMapping.ThirdPartyOrderNo);
                JDVOPRpcResult<List<SupportedInfoOpenModel>> getSupportListRes = JDVOPService.GetInstance.VopAfsGetGoodsAttributes(orderDetail.MallID, jdOrderId, orderDetail.ProductSpecCode);

                if (!getSupportListRes.Success || getSupportListRes.Result == null || getSupportListRes.Result.Count == 0)
                {
                    result.Code = CodeEnum.Error;
                    result.Message = "当前VOP订单不支持售后，请刷新页面或联系系统管理员";
                    return result;
                }

                SupportedInfoOpenModel supportedInfoOpenModel = getSupportListRes.Result.FirstOrDefault();

                if (supportedInfoOpenModel.pickupWareType.Contains(40) == false)
                {
                    result.Code = CodeEnum.Error;
                    result.Message = "当前VOP订单不支持客户发货方式申请售后";
                    return result;
                }
                if (supportedInfoOpenModel.customerExpect.Contains(10)==false)
                {
                    result.Code = CodeEnum.Error;
                    result.Message = "当前VOP订单不支持退货";
                    return result;
                }

                result.Code = CodeEnum.Success;
                result.Message = "";
                result.Data = supportedInfoOpenModel.wareNum;
            }
            catch (Exception ex)
            {
            }

            return result;
        }

    }
}
