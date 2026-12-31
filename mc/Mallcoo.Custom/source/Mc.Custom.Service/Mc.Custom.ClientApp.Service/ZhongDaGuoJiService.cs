using Mc.Custom.ClientApp.API.HostCore.Util;
using Mc.Custom.ClientApp.Repository.ZhongDaGuoJi;
using Mc.Custom.ClientApp.Service.ContractModel.ZhongDaGuoJi;
using Mc.Custom.Entity.ZhongDaGuoJi;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service
{
    /// <summary>
    /// 
    /// </summary>
    public class ZhongDaGuoJiService
    {
        private static ZDGJCouponExchangeRuleRepository CouponExchangeRule => RepositoryContainer.Resolve<ZDGJCouponExchangeRuleRepository>();

        private static ZDGJCouponExchangeRepository CouponExchange => RepositoryContainer.Resolve<ZDGJCouponExchangeRepository>();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ContractModel.ResponseModel<CouponExchangeRuleModel>> QueryCouponExchangeRule(ZhongDaGuoJiCouponRequest request)
        {
            ContractModel.ResponseModel<CouponExchangeRuleModel> response = new ContractModel.ResponseModel<CouponExchangeRuleModel>();
            try
            {
                var couponExchangeRule = await CouponExchangeRule.GetCouponExchangeRuleByMallID(request.MallID);
                response.Code = 1;
                response.Data = new CouponExchangeRuleModel()
                {
                    ExchangeRule = couponExchangeRule?.ExchangeRule ?? "",
                    ExchangeUpperLimit = couponExchangeRule?.ExchangeUpperLimit ?? 0,
                };
                return response;
            }
            catch (Exception)
            {

                throw;
            }
        }

        /// <summary>
        /// 查询会员券列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ContractModel.ResponseModel<List<ZhongDaGuoJiCouponModel>>> QueryCouponsList(ZhongDaGuoJiCouponRequest request)
        {
            ContractModel.ResponseModel<List<ZhongDaGuoJiCouponModel>> response = new ContractModel.ResponseModel<List<ZhongDaGuoJiCouponModel>>();
            try
            {
                var cardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest
                {
                    MallID = request.MallID,
                    UserID = request.UID
                });
                if (cardRes.Code != 1 || cardRes.Data == null)
                {
                    response.Code = cardRes.Code;
                    response.Message = cardRes.Message;
                    return response;
                }
                request.RefID = cardRes.Data.RefID;
                var result = await Task.Factory.StartNew(() => Mc.MallCardHelper.MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam()
                {
                    MallID = request.MallID,
                    Method = "QueryCouponsList",
                    Args = new List<string>() { request.RefID }
                })).ConfigureAwait(false);
                if (result.Code != 1)
                {
                    response.Code = result.Code;
                    response.Message = response.Message;
                    return response;
                }
                var couponModels = result.Data.ToJsonObject<List<ZhongDaGuoJiCouponModel>>();
                if (couponModels != null && couponModels.Count > 0)
                {
                    couponModels = couponModels.Skip((request.PageIndex - 1) * request.PageSize).Take(request.PageSize).ToList();
                }
                response.Code = 1;
                response.Data = couponModels;
                return response;
            }
            catch (Exception)
            {

                throw;
            }
        }

        /// <summary>
        /// 积分兑换券预计算
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ContractModel.ResponseModel<bool>> PreparePointExchangeCoupon(ZhongDaGuoJiCouponRequest request)
        {
            ContractModel.ResponseModel<bool> response = new ContractModel.ResponseModel<bool>();
            try
            {
                var cardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest
                {
                    MallID = request.MallID,
                    UserID = request.UID
                });
                if (cardRes.Code != 1 || cardRes.Data == null)
                {
                    response.Code = cardRes.Code;
                    response.Message = cardRes.Message;
                    return response;
                }
                request.RefID = cardRes.Data.RefID;
                var result = await Task.Factory.StartNew(() => Mc.MallCardHelper.MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam()
                {
                    MallID = request.MallID,
                    Method = "PreparePointExchangeCoupon",
                    Args = new List<string>() { request.RefID, request.Point, request.CouponType }
                })).ConfigureAwait(false);
                if (result.Code != 1)
                {
                    response.Code = result.Code;
                    response.Message = result.Message;
                    return response;
                }
                response.Code = 1;
                response.Data = true;
                return response;
            }
            catch (Exception)
            {

                throw;
            }
        }

        /// <summary>
        /// 积分兑换券
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ContractModel.ResponseModel<bool>> PointExchangeCoupon(ZhongDaGuoJiCouponRequest request)
        {
            ContractModel.ResponseModel<bool> response = new ContractModel.ResponseModel<bool>();
            try
            {
                var cardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest
                {
                    MallID = request.MallID,
                    UserID = request.UID
                });
                if (cardRes.Code != 1 || cardRes.Data == null)
                {
                    response.Code = cardRes.Code;
                    response.Message = cardRes.Message;
                    return response;
                }
                request.RefID = cardRes.Data.RefID;
                ZDGJCouponExchange couponExchange = new ZDGJCouponExchange()
                {
                    MallID = request.MallID,
                    CardNo = cardRes.Data.CardNo,
                    RefID = cardRes.Data.RefID,
                    Mobile = cardRes.Data.Mobile,
                    Bonus = request.Point.ToDouble(),
                    CouponType = request.CouponType,
                    CreateTime = DateTime.Now,
                    UpdateTime = DateTime.Now,
                };
                var result = await Task.Factory.StartNew(() => Mc.MallCardHelper.MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam()
                {
                    MallID = request.MallID,
                    Method = "PointExchangeCoupon",
                    Args = new List<string>() { request.RefID, request.Point, request.CouponType }
                })).ConfigureAwait(false);
                if (result.Code != 1)
                {
                    couponExchange.ExchangeTime = DateTime.Now;
                    couponExchange.ExchangeResult = false;
                    couponExchange.Exception = result.Message;
                    await CouponExchange.AddCouponExchange(couponExchange);
                    response.Code = result.Code;
                    response.Message = result.Message;
                    return response;
                }
                couponExchange.ExchangeTime = DateTime.Now;
                couponExchange.ExchangeResult = true;
                couponExchange.Exception = "";
                await CouponExchange.AddCouponExchange(couponExchange);
                response.Code = 1;
                response.Data = true;
                return response;
            }
            catch (Exception)
            {

                throw;
            }
        }


    }
}
