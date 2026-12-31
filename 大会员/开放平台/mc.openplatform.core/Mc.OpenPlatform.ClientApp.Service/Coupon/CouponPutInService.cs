using Mc.OpenPlatform.ClientApp.Code;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V3.Coupon;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V4.Coupon;
using Mc.OpenPlatform.ClientApp.Repository;
using OpenContractModel = Mc.OpenPlatform.ClientApp.ContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Basic;
using Mc.OpenPlatform.ClientApp.Business;
using Mc.Coupon.API.ContractModel.DTO.V2.OpenAPI;
using Mc.OpenPlatform.Entity;

namespace Mc.OpenPlatform.ClientApp.Service.Basic
{
    /// <summary>
    /// 券投放服务
    /// </summary>
    public class CouponPutInService
    {
        #region 初始化

        /// <summary>
        /// 券投放信息--异步仓储
        /// </summary>
        private CouponPutInInfoRepositoryAsync cpiRepAsync
        {
            get { return RepositoryContainer.Resolve<CouponPutInInfoRepositoryAsync>(); }
        }

        #endregion

        #region 获取投放ID

        /// <summary>
        /// 获取投放ID
        /// </summary>
        /// <param name="APPID">应用ID</param>
        /// <returns></returns>
        public async Task<List<string>> GetPICMIDByAPPID(string APPID)
        {
            return await GetPICMIDPageByAPPID(APPID, null, 1, 999);
        }

        #endregion

        #region 获取投放ID【分页】
        /// <summary>
        /// 获取投放ID
        /// </summary>
        /// <param name="appID">应用ID</param>
        /// <param name="requestPICMIDStrList">请求入参中的原始投放ID集合</param>
        /// <param name="pageIndex">当前页码</param>
        /// <param name="pageSize">每页展示条数</param>
        /// <returns></returns>
        public async Task<List<string>> GetPICMIDPageByAPPID(string appID, List<string> requestPICMIDStrList, int pageIndex, int pageSize)
        {
            #region 请求入参中的投放ID集合处理
            List<long> requestPICMIDList = new List<long>();
            if (requestPICMIDStrList != null && requestPICMIDStrList.Count > 0)
            {
                foreach (var picmIDStr in requestPICMIDStrList)
                {
                    requestPICMIDList.Add(Convert.ToInt32(Mc.Web.Util.EncryptHelper.DES3Decrypt(picmIDStr)));
                }
            }
            #endregion

            List<long> picmIDList = await cpiRepAsync.GetPICMIDPageByAPPID(appID, requestPICMIDList, pageIndex, pageSize);
            List<string> picmIDStrList = new List<string>();
            foreach (long picmID in picmIDList)
            {
                picmIDStrList.Add(Mc.Web.Util.EncryptHelper.DES3Encrypt(picmID.ToString()));
            }
            return picmIDStrList;
        }
        #endregion

        /// <summary>
        /// 分页获取投放的券模板信息
        /// </summary>
        /// <param name="param"></param>
        /// <param name="basicInfo"></param>
        /// <returns></returns>
        public async Task<OpenContractModel.APIResponse<List<GetPutInPageModel>>> GetPutInPage(GetPutInAllParam param, CheckAPIAuthority basicInfo)
        {
            OpenContractModel.APIResponse<List<GetPutInPageModel>> result = new OpenContractModel.APIResponse<List<GetPutInPageModel>>();

            #region 调用卡券系统接口
            var getPICMParam = new Mc.Coupon.API.ContractModel.DTO.V1.OpenAPI.GetPutInCouponRuleManageParam()
            {
                MallID = basicInfo.MallID,
                PicmIDList = await GetPICMIDPageByAPPID(basicInfo.AppID, param.PICMIDList, param.PageIndex, param.PageSize)
            };
            if (getPICMParam.PicmIDList == null || getPICMParam.PicmIDList.Count == 0)
            {
                result.Code = (int)ClientCode.DataIsNull;
                result.Message = ClientCode.DataIsNull.Description();
                return result;
            }
            var CouponResult = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetPutInCouponRuleManageV2_OP(getPICMParam);
            #endregion

            result.Code = CouponTools.ConvervCode((int)CouponResult.Code);
            result.Message = CouponResult.Message;

            if (CouponResult.Code == Mc.Coupon.API.ClientCode.ClientCode_OpenAPI.Success)
            {
                result.Data = Mc.Util.ModelConverter.ConvertObject<List<GetPutInCouponRuleManageModelV2>, List<GetPutInPageModel>>(CouponResult.Data);

                #region 将支持的商户Logo地址从内部转换为外部可访问的完整地址
                foreach (var putInfo in result.Data)
                {
                    #region 核销商户处理
                    if (putInfo.JoinShopList != null)
                    {
                        foreach (var joinShop in putInfo.JoinShopList)
                        {
                            joinShop.Logo = Mc.Web.Util.ImageUtility.GetPhotoByUrl(joinShop.Logo);
                        }
                    }
                    #endregion
                    #region 核销商场处理
                    if (putInfo.JoinMallList != null)
                    {
                        foreach (var joinMall in putInfo.JoinMallList)
                        {
                            joinMall.Logo = Mc.Web.Util.ImageUtility.GetPhotoByUrl(joinMall.Logo);
                        }
                    }
                    #endregion

                    putInfo.MallLogo = Mc.Web.Util.ImageUtility.GetPhotoByUrl(putInfo.MallLogo);
                }
                #endregion
            }

            return result;
        }
    }
}
