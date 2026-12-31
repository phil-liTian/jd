using Mc.Coupon.API.ContractModel.DTO.V1.OpenAPI;
using Mc.OpenPlatform.ClientApp.Business;
using Mc.OpenPlatform.ClientApp.Code;
using Mc.OpenPlatform.ClientApp.ContractModel;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Coupon;
using Mc.OpenPlatform.ClientApp.WebApi.Area;
using Mc.OpenPlatform.ClientApp.Service.Basic;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.OpenPlatform.ClientApp.WebApi.Area.Coupon.Controllers.V1
{
    /// <summary>
    /// 券投放相关接口
    /// </summary>
    [Route("Coupon/PutIn/v1")]
    public class PutInController : BaseController
    {
        #region 初始化

        /// <summary>
        /// 券服务
        /// </summary>
        private static CouponPutInService couponService = new CouponPutInService();

        #endregion

        #region 获取所有券规则与对应投放库存信息接口

        /// <summary>
        /// 获取所有券规则与对应投放库存信息接口 没有访问
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("GetAll/")]
        public async Task<APIResponse<List<GetPutInAllModel>>> GetPutInAll()
        {
            var result = new APIResponse<List<GetPutInAllModel>>();

            //获取基础信息
            var BasicInfo = GetBasicInfo();
            if (BasicInfo == null)
            {
                result.Code = (int)ClientCode.BasicInfoIsNull;
                result.Message = ClientCode.BasicInfoIsNull.Description();
                result.Data = null;
                return result;
            }

            //调用2.0的接口
            var getPutRequest = new Mc.Coupon.API.ContractModel.DTO.V1.OpenAPI.GetPutInCouponRuleManageParam() {
                 MallID = BasicInfo.MallID,
                  PicmIDList = await couponService.GetPICMIDByAPPID(BasicInfo.AppID)
            };
            if (getPutRequest.PicmIDList == null || getPutRequest.PicmIDList.Count == 0)
            {
                result.Code = (int)ClientCode.DataIsNull;
                result.Message = ClientCode.DataIsNull.Description();
                result.Data = null;
                return result;
            }
            var getPutResponse = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetPutInCouponRuleManage_OP(getPutRequest);


            //var param = new GetPutInCouponRuleManageParam();
            //param.PicmIDList = await couponService.GetPICMIDByAPPID(BasicInfo.AppID);
            //param.MallID = BasicInfo.MallID;
            //if (param.PicmIDList == null || param.PicmIDList.Count == 0)
            //{
            //    result.Code = (int)ClientCode.DataIsNull;
            //    result.Message = ClientCode.DataIsNull.Description();
            //    result.Data = null;
            //    return result;
            //}
            ////调用卡券系统接口
            //var CouponResult = await CouponOpenAPIClient.GetInstance.GetPutInCouponRuleManage(param);
            //if (getPutResponse == null)
            //{
            //    result.Code = (int)ClientCode.Fail;
            //    result.Message = ClientCode.Fail.Description();
            //    result.Data = null;
            //    return result;
            //}

            if (getPutResponse.Code == Mc.Coupon.API.ClientCode.APIClientCode.Success)
            {
                result.Code = CouponTools.ConvervAPICode((int)getPutResponse.Code);
                result.Message = getPutResponse.Message;
                result.Data = Mc.Util.ModelConverter.ConvertObject<List<GetPutInCouponRuleManageModel>, List<GetPutInAllModel>>(getPutResponse.Data);
                #region 将支持的商户Logo地址从内部转换为外部可访问的完整地址
                foreach (var putInfo in result.Data)
                {
                    if (putInfo.JoinShopList == null || putInfo.JoinShopList.Count == 0)
                    {
                        continue;
                    }
                    foreach (var joinShop in putInfo.JoinShopList)
                    {
                        joinShop.Logo = Mc.Web.Util.ImageUtility.GetPhotoByUrl(joinShop.Logo);
                    }
                }
                #endregion
                return result;
            }
            else
            {
                result.Code = CouponTools.ConvervAPICode((int)getPutResponse.Code);
                result.Message = getPutResponse.Message;
                result.Data = null;
                return result;
            }
        }

        #endregion
    }
}
