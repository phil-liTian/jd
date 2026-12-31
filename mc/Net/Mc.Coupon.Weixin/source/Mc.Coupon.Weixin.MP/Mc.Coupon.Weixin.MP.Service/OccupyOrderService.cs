using Mc.Coupon.Weixin.Entity.WX;
using Mc.Coupon.Weixin.MP.Code;
using Mc.Coupon.Weixin.MP.ContractModel;
using Mc.Coupon.Weixin.MP.Repository;
using Mc.Settlement.Service.ContractModel;
using Mc.Settlement.Enum;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Newtonsoft.Json;
using System.Linq;

namespace Mc.Coupon.Weixin.MP.Service
{
    /// <summary>
    /// 券规则管理服务
    /// </summary>
    public class OccupyOrderService
    {
        #region 仓储
        private OccupyOrderRepoAsync occupyRepo
        {
            get
            {
                return RepositoryContainer.Resolve<OccupyOrderRepoAsync>();
            }
        }
        private SettlementApiLogRepoAsync logRepo
        {
            get
            {
                return RepositoryContainer.Resolve<SettlementApiLogRepoAsync>();
            }
        }

        #endregion
        /// <summary>
        /// 相关的清结算单绑定商场
        /// </summary>
        /// <param name="id"></param>
        /// <param name="mallId"></param>
        /// <param name="userId"></param>
        /// <param name="userName"></param>
        /// <returns></returns>
        public async Task<MPResponse> BindMall(long id, long mallId, long userId, string userName)
        {
            var rtn = new MPResponse();
            var result = await occupyRepo.BindMall(id, mallId, userId, userName);
            if (result)
            {
                rtn.Code = MPCode.Success;
                return rtn;
            }
            else
            {
                rtn.Code = MPCode.Fail;
                rtn.Message = "清结算订单绑定失败";
                return rtn;
            }

        }

        /// <summary>
        /// 处理所有的清结算订单
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<MPResponse> SettlementRequest(long ruleId, long mallId, string serviceMchid, long userId, string userName)
        {
            var orders = await occupyRepo.GetOrderByRuleId(ruleId);
            //没有相关的清结算订单直接返回成功
            if (orders == null || orders.Count == 0)
            {
                return new MPResponse
                {
                    Code = MPCode.Success
                };
            }
            var ordersAmount = orders.Sum(x => x.ChangeAmount);
            #region 循环订单执行预占用
            /*
             此处资金占用逻辑为  循环所有订单执行预占用操作，不要执行确认操作，因为存在后续订单可能资金不足的情况
             发现预占用失败的订单，直接返回错误信息，已经操作的订单不做出路，等待清结算中心反查回滚
             当清结算中心反查，发现相关订单全部预占用成功，由清结算中心自己执行占用
             */
            foreach (var o in orders)
            {
                //预操作
                var preResult = await PreRequest(new PreUseRequest
                {
                    MallID = mallId,
                    RefID = o.OrderNo,
                    Amount = o.ChangeAmount,
                    PreType = (PreType)(int)o.OccupyType,
                    CashBusinessID = 1,
                    CashPlatformID = 1,
                    OneBusRefID = o.RuleID,
                    OptionTime = o.CreateTime,
                    ISPNO = serviceMchid
                });
                if (preResult != null && preResult.Code == 1)
                {
                    //成功更新订单状态
                    await occupyRepo.PreSuccessOne(o.ID, userId, userName);
                }
                else
                {
                    //失败更新订单状态
                    await occupyRepo.FailedOne(o.ID, userId, userName);
                    //失败直接返回失败
                    return new MPResponse
                    {
                        Code = MPCode.Fail,
                        Message = string.Format("商场资金扣除失败,本次绑定需占用{0}元，商场资金池余额{1}元", Math.Round((double)ordersAmount / 100, 2), Math.Round(preResult.Data.AvailableMoney / 100, 2))
                    };
                }
            }
            #endregion
            return new MPResponse
            {
                Code = MPCode.Success
            };
        }

        /// <summary>
        /// 预操作
        /// </summary>
        /// <returns></returns>
        private async Task<PreUseResponse> PreRequest(PreUseRequest request)
        {
            var preLog = await logRepo.RequestLog(request.MallID, request.RefID, "PreAsync", "POST", JsonConvert.SerializeObject(request), "资金预操作");
            try
            {
                var preResponse = await Mc.Settlement.Service.Client.APIClient.GetInstance.PreAsync(request);
                preLog.IsSuccess = preResponse.Code == 1;
                preLog.StatusCode = preResponse.Code;
                preLog.Response = JsonConvert.SerializeObject(preResponse);
                await logRepo.ResponseLog(preLog);
                return preResponse;
            }
            catch (Exception ex)
            {
                preLog.IsSuccess = false;
                preLog.ExceptionInfo = JsonConvert.SerializeObject(ex);
                await logRepo.ErrorLog(preLog);
                return null;
            }
        }
    }
}