using Mc.OpenPlatform.ClientApp.Code;
using Mc.OpenPlatform.ClientApp.ContractModel;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Basic;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Incentive;
using Mc.OpenPlatform.ClientApp.Service.Shared;
using Mc.OpenPlatform.ClientApp.Service.ThirdParty;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.Service.Incentive
{
    /// <summary>
    /// 满赠-消费数据相关
    /// </summary>
    public class ConsumeService
    {
        #region Init
        /// <summary>
        /// 商户服务
        /// </summary>
        private static ShopService shopService = new ShopService();

        /// <summary>
        /// 第三方开发者商户编号相关操作服务
        /// </summary>
        private static ThirdPartyShopCodeService tpscService = new ThirdPartyShopCodeService();
        #endregion

        #region GetInstance
        private static readonly Lazy<ConsumeService> _lazy = new Lazy<ConsumeService>(() => { return new ConsumeService(); });
        public static ConsumeService GetInstance
        {
            get
            {
                return _lazy.Value;
            }
        }
        private ConsumeService() { }
        #endregion

        #region 上传不可参与线上满赠的消费数据 1年没访问量
        /// <summary>
        /// 上传不可参与线上满赠的消费数据 1年没访问量
        /// </summary>
        /// <param name="request"></param>
        /// <param name="basicInfo">基础信息</param>
        /// <returns></returns>
        public async Task<APIResponse> UploadConsume(UploadConsumeParam request, CheckAPIAuthority basicInfo)
        {
            APIResponse response = new APIResponse() { Code = (int)ClientCode.Success };

            #region 获取商户数据
            Mc.Mall.Entity.Shop shop = null;
            if (request.McShopID > 0)
            {
                shop = await shopService.Get(basicInfo.MallID, request.McShopID);
                if (shop == null)
                {
                    response.Code = (int)ClientCode.McShopIDError;
                    response.Message = ClientCode.McShopIDError.Description();
                    return response;
                }
            }
            if (shop == null && !string.IsNullOrWhiteSpace(request.CrmShopID))
            {
                shop = await shopService.Get(basicInfo.MallID, request.CrmShopID);
                if (shop == null)
                {
                    response.Code = (int)ClientCode.CrmShopIDError;
                    response.Message = ClientCode.CrmShopIDError.Description();
                    return response;
                }
            }
            if (shop == null && !string.IsNullOrWhiteSpace(request.DevShopID))
            {
                var tpsc = await tpscService.Get(basicInfo.MallID, basicInfo.DevID, request.DevShopID);
                if (tpsc == null)
                {
                    response.Code = (int)ClientCode.DevShopIDError;
                    response.Message = ClientCode.DevShopIDError.Description();
                    return response;
                }
                shop = new Mc.Mall.Entity.Shop();
                shop.ID = tpsc.ShopID;
            }
            if (shop == null)
            {
                response.Code = (int)Code.ClientCode.ParamsError;
                response.Message = Code.ClientCode.ParamsError.Description();
                return response;
            }
            #endregion

            #region 调用满赠客户端保存相关数据
            var incentiveRequest = new Mc.Incentive.Service.ContractModel.DTO.V1.Consume.SaveForRelationParam()
            {
                MallID = basicInfo.MallID,
                PosID = request.PosID,
                ShopID = shop.ID,
                TradeAmount = request.TradeAmount,
                TradeNo = request.TransID,
                TradeSerialNo = request.TradeSerialNo,
                TradeTime = request.TradeTime
            };
            var incentiveResponse = await Mc.Incentive.Service.Client.APIClient.GetInstance.SaveForRelationAsync(incentiveRequest);
            response.Code = (int)incentiveResponse.Code;
            response.Message = incentiveResponse.Message;
            #endregion

            return response;
        }
        #endregion

        #region 查询消费数据是否参与过满赠（线上+线下） 1年没访问量
        /// <summary>
        /// 查询消费数据是否参与过满赠（线上+线下）
        /// </summary>
        /// <param name="request"></param>
        /// <param name="basicInfo">基础信息</param>
        /// <returns></returns>
        public async Task<APIResponse<bool>> GetForJoin(GetForJoinParam request, CheckAPIAuthority basicInfo)
        {
            APIResponse<bool> response = new APIResponse<bool> { Code = (int)ClientCode.Success };

            #region 获取商户数据
            Mc.Mall.Entity.Shop shop = null;
            if (request.McShopID > 0)
            {
                shop = await shopService.Get(basicInfo.MallID, request.McShopID);
                if (shop == null)
                {
                    response.Code = (int)ClientCode.McShopIDError;
                    response.Message = ClientCode.McShopIDError.Description();
                    return response;
                }
            }
            if (shop == null && !string.IsNullOrWhiteSpace(request.CrmShopID))
            {
                shop = await shopService.Get(basicInfo.MallID, request.CrmShopID);
                if (shop == null)
                {
                    response.Code = (int)ClientCode.CrmShopIDError;
                    response.Message = ClientCode.CrmShopIDError.Description();
                    return response;
                }
            }
            if (shop == null && !string.IsNullOrWhiteSpace(request.DevShopID))
            {
                var tpsc = await tpscService.Get(basicInfo.MallID, basicInfo.DevID, request.DevShopID);
                if (tpsc == null)
                {
                    response.Code = (int)ClientCode.DevShopIDError;
                    response.Message = ClientCode.DevShopIDError.Description();
                    return response;
                }
                shop = new Mc.Mall.Entity.Shop();
                shop.ID = tpsc.ShopID;
            }
            if (shop == null)
            {
                response.Code = (int)Code.ClientCode.ParamsError;
                response.Message = Code.ClientCode.ParamsError.Description();
                return response;
            }
            #endregion

            #region 调用满赠客户端保存相关数据
            var incentiveRequest = new Mc.Incentive.Service.ContractModel.DTO.V1.Consume.GetForRelationParam()
            {
                MallID = basicInfo.MallID,
                PosID = request.PosID,
                ShopID = shop.ID,
                TradeAmount = request.TradeAmount,
                TradeSerialNo = request.TradeSerialNo,
                TradeTime = request.TradeTime
            };
            var incentiveResponse = await Mc.Incentive.Service.Client.APIClient.GetInstance.GetForRelationAsync(incentiveRequest);
            response.Code = (int)incentiveResponse.Code;
            response.Message = incentiveResponse.Message;
            response.Data = incentiveResponse.Data;
            #endregion

            return response;
        }
        #endregion

    }
}
