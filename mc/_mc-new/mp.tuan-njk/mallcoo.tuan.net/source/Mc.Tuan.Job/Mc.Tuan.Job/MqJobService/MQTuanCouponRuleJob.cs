using Mc.Tuan.AllClientService;
using Mc.Tuan.AllClientService.Entity;
using Mc.Tuan.Entity;
using Mc.Tuan.Job.core;
using Mc.Tuan.Repository.Abstract;
using Mc.Tuan.Util;
using Mc.Tuan.Util.MQ;
using Microsoft.Extensions.DependencyInjection;
using Newtonsoft.Json;
using NPOI.SS.Formula.Functions;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.Job.MqJobService
{
    [DependencyIoc(typeof(MQTuanCouponRuleJob))]
    public class MQTuanCouponRuleJob
    {
        private static string QUNEUE_NAME = "CouponCenter.RuleChange.TuanCouponRuleChange";
        private static string RouteKey = "CouponCenter.RuleChange";
        private static string Exchange = "CouponCenter";
        private static Util.Log _log = new Util.Log(nameof(MQTuanCouponRuleJob));

        static FixThreadPoolUtil fixThreadPoolUtil = new FixThreadPoolUtil(10, 1000);

        #region 构造
        private static ITuanRepository _tuanRep;
        private static IGoodsInfoRepository _goodInfoRep;
        public MQTuanCouponRuleJob()
        {
            _tuanRep = GlobalAppContext.ServiceProvider.GetRequiredService<ITuanRepository>();
            _goodInfoRep = GlobalAppContext.ServiceProvider.GetRequiredService<IGoodsInfoRepository>();
        }
        #endregion

        private bool isRunning;

        #region 启动
        private Func<string, bool> onRecived = json => {
            ExecuteCouponRuleChange(json);
            return true;
        };
        /// <summary>
        /// 启动订阅
        /// </summary>
        public void Run()
        {
            isRunning = true;
            _log.Info("开始订阅券规则变更队列");
            try
            {
                //订阅
                RabbitMQClient.GetInstance.Subscribe(QUNEUE_NAME, Exchange, RouteKey, onRecived);
            }
            catch (Exception ex)
            {
                _log.Error("订阅券规则变更队列异常{0}:", ex);
            }

            _log.Info("订阅券规则变更队列结果开启正常");
        }
        #endregion

        #region 停止
        /// <summary>
        /// 停止订阅
        /// </summary>
        public void Stop()
        {
            _log.Info("订阅券规则变更任务停止");
            if (PayMQClient.Instance.MqClient.Available)
            {
                _log.Info("订阅券规则变更任务关闭Available");
                PayMQClient.Instance.MqClient.Dispose();
                isRunning = false;
            }
        }
        #endregion

        #region 订阅券规则变更
        private static void ExecuteCouponRuleChange(string json)
        {
            try
            {
                if(!string.IsNullOrEmpty(json))
                {
                    RuleChangeNotifyMqModel model = JsonConvert.DeserializeObject<RuleChangeNotifyMqModel>(json);
                    // 投放渠道  4:团购
                    if (model != null && model.PICIDList!= null && model.PICIDList.Contains(4))
                    {
                        _log.Info($"进入团购,开始查询商场{model.MallID}团购包含了规则{model.RuleNo}的数据");
                        var tuanList = _tuanRep.GetListByCouponRuleID(mallID: model.MallID, ruleID: model.RuleID);
                        ExecuteChangeRuleList(tuanList);
                    }
                }
            }
            catch
            {

            }
        }

        #endregion

        #region 团购集合数据处理
        private static void ExecuteChangeRuleList(List<TuanOffer> tuanList)
        {
            if (tuanList != null && tuanList.Count > 0)
            {
                foreach(var item in tuanList)
                {
                    if (item.IsUseScope.HasValue && item.IsUseScope.Value && item.IsOpenScope.HasValue && item.IsOpenScope.Value)
                        ExecuteTuan(tuanOffer: item);
                }
            }
        }
        #endregion

        #region 处理单独团购
        private static void ExecuteTuan(TuanOffer tuanOffer)
        {
            try
            {
                // 获取团购配置的券数据集合
                var goodsInfoList = _goodInfoRep.GetGoodsInfosSync(tuanId:tuanOffer.ID);
                if(goodsInfoList != null  && goodsInfoList.Count > 0)
                {
                    var ruleIdList = goodsInfoList.Select(o => o.CVRID).ToList();
                    var couponIdGroup = GetCouponRuleIDListGroup(couponIdList: ruleIdList, maxLength: 20);
                    var couponTuple = ExecuteTuanCouponRule(mallID:tuanOffer.MallId,couponRulesGroup:couponIdGroup);
                    if (couponTuple.Item1.Count < 1)
                    {
                        _log.Info($"未查询到团购{tuanOffer.ID}存在规则数据");
                        return;
                    }
                    tuanOffer.CouponRuleIdList = ruleIdList;
                    tuanOffer.ScopeType = couponTuple.Item2.Count > 0 ? 2 : 1;
                    tuanOffer.TuanCoupons = couponTuple.Item1;
                    tuanOffer.ShopIDList = GetDistinctShopIDList(couponTuple.Item2);
                    // 修改
                    _tuanRep.ModifyTuanCoupon(tuanOffer);
                }
            }
            catch
            {

            }
        }
        #endregion

        #region 团购配置券规则查询
        private static Tuple<List<TuanCoupon>,List<long>> ExecuteTuanCouponRule(long mallID,List<List<long>> couponRulesGroup)
        {
            var tuanCouponList = new List<TuanCoupon>();
            var shopList = new List<long>();
            try
            {
                if (couponRulesGroup == null || couponRulesGroup.Count < 1)
                {
                    return new Tuple<List<TuanCoupon>, List<long>>(tuanCouponList, shopList);
                }
                foreach(var couponIds in couponRulesGroup)
                {
                    var couponResult = Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetJoinShopByRules(new Coupon.API.ContractModel.DTO.V1.Rule.GetJoinShopByRulesRequest()
                    {
                        MallID = mallID,
                        RuleIDList = couponIds
                    });
                    if (couponResult != null && couponResult.Code == Coupon.API.ClientCode.APIClientCode.Success && couponResult.Data != null && couponResult.Data.Count > 0)
                    {
                        foreach (var item in couponResult.Data)
                        {
                            tuanCouponList.Add(new TuanCoupon()
                            {
                                IsMallCoupon = item.Verification == CouponCenter.Enum.VerificationType.ShopVerification ? false : true,
                                CouponRuleID = item.RuleID,
                                ShopIDList = item.Verification == CouponCenter.Enum.VerificationType.ShopVerification ? item.JoinShopList.Select(o => o.ID).ToList() : new List<long>()
                            });
                            if (item.Verification == CouponCenter.Enum.VerificationType.ShopVerification)
                            {
                                shopList.AddRange(item.JoinShopList.Select(o => o.ID).ToList());
                            }
                        }
                    }
                }
            }
            catch
            {

            }
            return new Tuple<List<TuanCoupon>, List<long>>(tuanCouponList, shopList);
        }
        #endregion

        #region 由于券规则查询一次最多20条记录，所以需要分组计算
        private static List<List<long>> GetCouponRuleIDListGroup(List<long> couponIdList,int maxLength)
        {
            List<List<long>> list = new List<List<long>>();
            if (couponIdList.Count > maxLength)
            {
                var promotionCouponIDList = new List<long>();
                foreach (var couponId in couponIdList)
                {
                    if (promotionCouponIDList.Count == maxLength)
                    {
                        list.Add(promotionCouponIDList);
                        promotionCouponIDList = new List<long>();
                    }
                    promotionCouponIDList.Add(couponId);
                }
                if (promotionCouponIDList.Count > 0)
                {
                    list.Add(promotionCouponIDList);
                }
            }
            else
            {
                list.Add(couponIdList);
            }
            return list;
        }
        #endregion

        #region 去重
        /// <summary>
        /// 去重
        /// </summary>
        /// <param name="shops"></param>
        /// <returns></returns>
        private static List<long> GetDistinctShopIDList(List<long> shops)
        {
            HashSet<long> uniqueNumbers = new HashSet<long>(shops);
            // 将去重后的结果转回List
            List<long> distinctNumbers = new List<long>(uniqueNumbers);

            return distinctNumbers;
        }
        #endregion

    }
}
