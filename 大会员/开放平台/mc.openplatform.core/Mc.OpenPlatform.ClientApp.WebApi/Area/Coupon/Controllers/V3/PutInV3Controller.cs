using Mc.Coupon.API.ContractModel.DTO.V1.OpenAPI;
using Mc.OpenPlatform.ClientApp.Business;
using Mc.OpenPlatform.ClientApp.Code;
using Mc.OpenPlatform.ClientApp.ContractModel;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V2.Coupon;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V3.Coupon;
using Mc.OpenPlatform.ClientApp.Service.Basic;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.OpenPlatform.ClientApp.WebApi.Area.Coupon.Controllers.V3
{
    /// <summary>
    /// 券投放相关接口
    /// </summary>
    [Route("Coupon/PutIn/v3")]
    public class PutInV3Controller : BaseController
    {
        #region 初始化

        /// <summary>
        /// 券服务
        /// </summary>
        private static CouponPutInService couponService = new CouponPutInService();

        #endregion

        #region 获取所有券规则与对应投放库存信息接口

        /// <summary>
        /// 获取所有券规则与对应投放库存信息接口 单日100
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("GetAll/")]
        public async Task<APIResponse<List<GetPutInAllModel>>> GetPutInAll([FromBody]GetPutInAllParam param)
        {
            var result = new APIResponse<List<GetPutInAllModel>>();

            #region 基础参数校验
            if (param == null || param.PageIndex < 1 || param.PageSize > 100)
            {
                result.Code = (int)ClientCode.ParamsError;
                result.Message = ClientCode.ParamsError.Description();
                return result;
            }
            #endregion

            //获取基础信息
            var BasicInfo = GetBasicInfo();
            if (BasicInfo == null)
            {
                result.Code = (int)ClientCode.BasicInfoIsNull;
                result.Message = ClientCode.BasicInfoIsNull.Description();
                return result;
            }

            #region 调用卡券系统接口
            var getPICMParam = new Mc.Coupon.API.ContractModel.DTO.V1.OpenAPI.GetPutInCouponRuleManageParam()
            {
                MallID = BasicInfo.MallID,
                PicmIDList = await couponService.GetPICMIDPageByAPPID(BasicInfo.AppID, param.PICMIDList, param.PageIndex, param.PageSize)
            };
            if (getPICMParam.PicmIDList == null || getPICMParam.PicmIDList.Count == 0)
            {
                result.Code = (int)ClientCode.DataIsNull;
                result.Message = ClientCode.DataIsNull.Description();
                return result;
            }
            var CouponResult = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetPutInCouponRuleManage_OP(getPICMParam);
            #endregion

            result.Code = CouponTools.ConvervCode((int)CouponResult.Code);
            result.Message = CouponResult.Message;

            if (CouponResult.Code == Mc.Coupon.API.ClientCode.APIClientCode.Success)
            {
                result.Data = Mc.Util.ModelConverter.ConvertObject<List<GetPutInCouponRuleManageModel>, List<GetPutInAllModel>>(CouponResult.Data);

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
            }

            return result;
        }

        #endregion
    }
}
