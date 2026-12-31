using Mc.Coupon.Weixin.Task.Repository;
using Mc.Settlement.Enum;
using Mc.Settlement.Service.ContractModel;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using Mc.Util;
using Mc.Coupon.Weixin.Task.Service.Redis;

namespace Mc.Coupon.Weixin.Task.Service.OccupyOrderTask
{
    /// <summary>
    /// 清结算订单服务
    /// </summary>
    public class OccupyOrderService
    {
        #region 仓储
        /// <summary>
        /// 金额占用表
        /// </summary>
        private static OccupyOrderRepoAsync occupyOrderRepo
        {
            get
            {
                return MongoDB.Repository.RepositoryContainer.Resolve<OccupyOrderRepoAsync>();
            }
        }

        /// <summary>
        /// 调用日志
        /// </summary>
        private static SettlementApiLogRepoAsync logRepo
        {
            get
            {
                return MongoDB.Repository.RepositoryContainer.Resolve<SettlementApiLogRepoAsync>();
            }
        }

        /// <summary>
        /// 券规则表
        /// </summary>
        private static CardVoucherRuleRepoAsync ruleRepo
        {
            get
            {
                return MongoDB.Repository.RepositoryContainer.Resolve<CardVoucherRuleRepoAsync>();
            }
        }
        #endregion

        private const string KEY_EXCUTEJOB_NAME = "OccupyOrderService_ExcuteJob";

        private const string KEY_EXCUTEFAILDJOB_NAME = "OccupyOrderService_ExcuteFaildJob";

        /// <summary>
        /// 处理占用单加锁
        /// </summary>
        /// <returns></returns>
        public async System.Threading.Tasks.Task ExcuteJobLock()
        {
            await TaskLockRedis.GetInstance.JobLock(KEY_EXCUTEJOB_NAME, 600, ExcuteJob);
        }

        /// <summary>
        /// 重新处理失败的占用单加锁
        /// </summary>
        /// <returns></returns>
        public async System.Threading.Tasks.Task ExcuteFaildJobLock()
        {
            await TaskLockRedis.GetInstance.JobLock(KEY_EXCUTEFAILDJOB_NAME, 600, ExcuteFaildJob);
        }


        /// <summary>
        /// 处理占用单
        /// </summary>
        /// <returns></returns>
        private async System.Threading.Tasks.Task ExcuteJob()
        {
            //没有需要处理的占用单  直接返回
            var count = await occupyOrderRepo.GetNoneCount();
            if (count <= 0)
            {
                return;
            }
            //查找需要处理的占用单
            var occupyList = await occupyOrderRepo.GetNoneList();
            //查找这些占用单对应的券规则
            var ruleIds = occupyList.Select(x => x.Rule_Id).ToList();
            var ruleList = await ruleRepo.GetRuleListByIds(ruleIds);

            foreach (var o in occupyList)
            {
                var rule = ruleList.FirstOrDefault(x => x.ID == o.Rule_Id);
                //没有对应的券规则 或则券规则没有商场  或者券规则的状态是未激活/待审核，则此占用单不必向清结算中心发起请求
                if (rule == null || rule.MallID <= 0 ||
                    rule.StockStatus == Enum.WxCoupon.WxStockStatus.unactivated || rule.StockStatus == Enum.WxCoupon.WxStockStatus.audit)
                {
                    continue;
                }
                //分组订单不在此处处理，这是后台绑定商场需要处理的单子
                if (!string.IsNullOrWhiteSpace(o.OrderGroupNo))
                {
                    continue;
                }

                //预操作
                var preResult = await PreRequest(new PreUseRequest
                {
                    MallID = o.MallID,
                    RefID = o.OrderNo,
                    Amount = o.ChangeAmount,
                    PreType = (PreType)(int)o.OccupyType,
                    CashBusinessID = 1,
                    CashPlatformID = 1,
                    OptionTime = o.CreateTime,
                    OneBusRefID = o.RuleID,
                    ISPNO = System.Configuration.ConfigurationManager.AppSettings["ServerMchid"]
                });
                //失败跳出，执行下一个
                if (preResult)
                {
                    //成功更新订单状态
                    await occupyOrderRepo.PreSuccessOne(o);
                }
                else
                {
                    //失败更新订单状态
                    await occupyOrderRepo.FailedOne(o);
                    continue;
                }
                //当前订单若为批次的最后一笔退还订单，更新批次状态为结算完成
                if (o.IsLatestOrder)
                {
                    await ruleRepo.UpdateOverDueStatus(rule.ID, Enum.WxCoupon.ExecuteStatus.SettlementSuccess);
                }
                //确认操作
                var ensureReslt = await EnsureRequest(new EnsureUseRequest
                {
                    MallID = o.MallID,
                    RefID = o.OrderNo,
                    TransactionStatus = TransactionStatus.Commit,
                    CashBusinessID = 1,
                    CashPlatformID = 1
                });
                //失败跳出不管，等待清结算中心反查
                if (!ensureReslt) continue;
                //成功更新订单状态
                await occupyOrderRepo.SuccessOne(o);
            }
        }

        /// <summary>
        /// 重新处理失败的占用单
        /// </summary>
        /// <returns></returns>
        private async System.Threading.Tasks.Task ExcuteFaildJob()
        {
            //没有需要处理的占用单  直接返回
            var count = await occupyOrderRepo.GetFaildCount();
            if (count <= 0)
            {
                return;
            }
            //查找需要处理的占用单
            var occupyList = await occupyOrderRepo.GetFaildList();
            //查找这些占用单对应的券规则
            var ruleIds = occupyList.Select(x => x.Rule_Id).ToList();
            var ruleList = await ruleRepo.GetRuleListByIds(ruleIds);
            foreach (var o in occupyList)
            {
                var rule = ruleList.FirstOrDefault(x => x.ID == o.Rule_Id);
                //没有对应的券规则 或则券规则没有商场  或者券规则的状态是未激活/待审核，则此占用单不必向清结算中心发起请求
                if (rule == null || rule.MallID <= 0 ||
                    rule.StockStatus == Enum.WxCoupon.WxStockStatus.unactivated || rule.StockStatus == Enum.WxCoupon.WxStockStatus.audit)
                {
                    continue;
                }
                //分组订单不在此处处理，这是后台绑定商场需要处理的单子
                if (!string.IsNullOrWhiteSpace(o.OrderGroupNo))
                {
                    continue;
                }

                //预操作
                var preResult = await PreRequest(new PreUseRequest
                {
                    MallID = o.MallID,
                    RefID = o.OrderNo,
                    Amount = o.ChangeAmount,
                    PreType = (PreType)(int)o.OccupyType,
                    CashBusinessID = 1,
                    CashPlatformID = 1,
                    OptionTime = o.CreateTime,
                    OneBusRefID = o.RuleID
                });
                //失败跳出，执行下一个
                if (preResult)
                {
                    //成功更新订单状态
                    await occupyOrderRepo.PreSuccessOne(o);
                }
                else
                {
                    //失败更新订单状态
                    await occupyOrderRepo.FailedOne(o);
                    continue;
                }

                //当前订单若为批次的最后一笔退还订单，更新批次状态为结算完成
                if (o.IsLatestOrder)
                {
                    await ruleRepo.UpdateOverDueStatus(rule.ID, Enum.WxCoupon.ExecuteStatus.SettlementSuccess);
                }

                //确认操作
                var ensureReslt = await EnsureRequest(new EnsureUseRequest
                {
                    MallID = o.MallID,
                    RefID = o.OrderNo,
                    TransactionStatus = TransactionStatus.Commit,
                    CashBusinessID = 1,
                    CashPlatformID = 1,
                });
                //失败跳出不管，等待清结算中心反查
                if (!ensureReslt) continue;
                //成功更新订单状态
                await occupyOrderRepo.SuccessOne(o);
            }
        }
        /// <summary>
        /// 预操作
        /// </summary>
        /// <returns></returns>
        private static async System.Threading.Tasks.Task<bool> PreRequest(PreUseRequest request)
        {
            var preLog = await logRepo.RequestLog(request.MallID, request.RefID, "PreAsync", "POST", JsonConvert.SerializeObject(request), "资金预操作");
            try
            {
                var preResponse = await Mc.Settlement.Service.Client.APIClient.GetInstance.PreAsync(request);
                preLog.IsSuccess = preResponse.Code == 1;
                preLog.StatusCode = preResponse.Code;
                preLog.Response = JsonConvert.SerializeObject(preResponse);
                await logRepo.ResponseLog(preLog);
                return preLog.IsSuccess;
            }
            catch (Exception ex)
            {
                preLog.IsSuccess = false;
                preLog.ExceptionInfo = JsonConvert.SerializeObject(ex);
                await logRepo.ErrorLog(preLog);
                return false;
            }
        }
        /// <summary>
        /// 确认操作
        /// </summary>
        /// <returns></returns>
        private static async System.Threading.Tasks.Task<bool> EnsureRequest(EnsureUseRequest request)
        {
            var ensureLog = await logRepo.RequestLog(request.MallID, request.RefID, "EnsureAsync", "POST", JsonConvert.SerializeObject(request), "资金确认操作");
            try
            {
                var ensureResponse = await Mc.Settlement.Service.Client.APIClient.GetInstance.EnsureAsync(request);
                ensureLog.IsSuccess = ensureResponse.Code == 1;
                ensureLog.StatusCode = ensureResponse.Code;
                ensureLog.Response = JsonConvert.SerializeObject(ensureResponse);
                await logRepo.ResponseLog(ensureLog);
                return ensureLog.IsSuccess;
            }
            catch (Exception ex)
            {
                ensureLog.IsSuccess = false;
                ensureLog.ExceptionInfo = JsonConvert.SerializeObject(ex.Message);
                await logRepo.ErrorLog(ensureLog);
                return false;
            }
        }
    }
}