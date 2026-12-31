using EmitMapper;
using Mc.ClientUser.Service.ContractModel;
using Mc.Custom.ClientApp.Repository.GYYSFZ;
using Mc.Custom.ClientApp.Service.ContractModel.GYYSFZ;
using Mc.Custom.ClientApp.Service.ContractModel.NXYXC;
using Mc.Custom.Entity.Discount;
using Mc.MallCardHelper;
using MongoDB.Repository;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service
{
    public class GYYSFZService
    {

        DiscountConfigRepo discountRepo => RepositoryContainer.Resolve<DiscountConfigRepo>();

        /// <summary>
        /// 获取商场卡等级对应的折扣信息列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        /// 
        public async Task<DiscountConfigResponse> GetDiscountConfigByMallID(DiscountConfigRequest request)
        {
            var res = new DiscountConfigResponse();

            // 数据
            var data = await discountRepo.GetDiscountConfigByMallID(request.MallID);
            if (data == null)
            {
                res.Code = 0;
                res.Message = "服务异常,请重试";
                return res;
            }

            res.Data = ObjectMapperManager.DefaultInstance.GetMapper<DiscountConfig, DiscountConfigModel>().Map(data);
            res.Code = 1;
            res.Message = "";
            return res;
        }
        /// <summary>
        /// 根据手机号或卡号查询对应卡级和折扣率
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<DiscountInfoResponse> GetDiscountConfigByMemberInfo(DiscountConfigRequest request)
        {
            var res = new DiscountInfoResponse();

            // 数据
            var data = await discountRepo.GetDiscountConfigByMallID(request.MallID);
            if (data == null)
            {
                res.Code = 0;
                res.Message = "服务异常,请重试";
                return res;
            }

            var dataModel = ObjectMapperManager.DefaultInstance.GetMapper<DiscountConfig, DiscountConfigModel>().Map(data);

            var cardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest
            {
                MallID = request.MallID,
                UserID = request.UserID,
                Mobile = request.Mobile,
                CardNO = request.CardNO
            });
            if (cardRes.Code != 1)
            {
                return new DiscountInfoResponse
                {
                    Code = cardRes.Code,
                    Message = cardRes.Message
                };
            }
            if (cardRes.Data.CardTypeID == null)
            {
                return new DiscountInfoResponse
                {
                    Code = 0,
                    Message = "未开通会员卡"
                };
            }
            for (int i = 0; i < dataModel.CardDiscountList.Count; i++)
            {
                var type = dataModel.CardDiscountList[i].CardID;
                if (type == cardRes.Data.CardTypeID)
                {
                    res.Data = dataModel.CardDiscountList[i];
                }

            }

            res.Code = 1;
            res.Message = "";
            return res;
        }



        public async static Task<ContractModel.ResponseModel> IbdbotsQRLogin(IbdbotsQRLoginRequest request)
        {
            var result = new ContractModel.ResponseModel()
            {
                Code = 1
            };
            var httpResult = await Task.Factory.StartNew(() =>
                Mc.MallCardHelper.MallCardOutSideHelper.Any(request.MallID, "MallcooUserLogin", new List<string>()
                {
                    request.Device,
                    request.Mobile,
                    request.vipFlag
                })).ConfigureAwait(false);
            //调用成功
            if (httpResult.m == 1 && httpResult.d != null)
            {
                var response = JsonConvert.DeserializeObject<dynamic>(httpResult.d.Response);
                if (response.code != 1)
                {
                    result.Code = response.code;
                    result.Message = response.msg;
                }
            }
            else
            {
                result.Code = httpResult.m;
                result.Message = httpResult._e;
            }
            return result;
        }


        #region 南翔印象城 根据商户ID 获取 折扣信息
        /// <summary>
        /// 南翔印象城 根据商户ID 获取 折扣信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ShopDiscountInfoResponse> GetDiscountConfigByShopID(GetShopDiscountConfigRequest request)
        {
            var res = new ShopDiscountInfoResponse();

            // 数据
            var data = await discountRepo.GetDiscountConfigByMallID(request.MallID);
            if (data == null)
            {
                res.Code = 0;
                res.Message = "该商场没有配置折扣信息";
                return res;
            }

            res.Data = data.CardDiscountList.Where(x => x.ApprovalShopList.Any(f => f.ShopID == request.ShopID)).Select(o => new ShopDiscountConfigModel()
            {
                CardID = o.CardID,
                CardTitle = o.CardTitle,
                CardLevel = o.CardLevel,
                CardCode = o.CardCode,
                CardDiscount = o.CardDiscount,
                ShopList = o.ApprovalShopList.FindAll(f => f.ShopID == request.ShopID).Select(e => new ContractModel.NXYXC.ApprovalShop() { ShopID = e.ShopID, ShopName = e.ShopName }).ToList(),
            }).ToList();

            if ( res.Data == null || res.Data.Count <= 0)
            {
                res.Code = 0;
                res.Message = "该商户没有配置折扣信息";
                return res;
            }

            res.Code = 1;
            res.Message = "";
            return res;
        }
        #endregion 

    }
}
