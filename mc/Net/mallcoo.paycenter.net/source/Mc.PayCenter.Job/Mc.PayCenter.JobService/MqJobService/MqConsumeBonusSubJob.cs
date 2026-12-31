using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.Enum;
using Mc.PayCenter.IProvider;
using Mc.PayCenter.JobService.core;
using Mc.PayCenter.ProviderEntity;
using Mc.PayCenter.Util;
using MongoDB.Bson.Serialization;
using Newtonsoft.Json;

namespace Mc.PayCenter.JobService
{

    [DependencyIoc(typeof(MqConsumeBonusSubJob))]
    public class MqConsumeBonusSubJob
    {
        const string AppName = "WXBUSINESS";
        private  Microsoft.Extensions.DependencyInjection.IServiceCollection services;
        public MqConsumeBonusSubJob(Microsoft.Extensions.DependencyInjection.IServiceCollection _services)
        {
            _serviceAccountRepository = ObjectFactory.GetInstance<IServiceAccountRepository>(_services);
            _wxRepository = ObjectFactory.GetInstance<IOffLineConsumeOrderRepository>(_services);
            services = _services;
        }
        private  IServiceAccountRepository _serviceAccountRepository;
        private  IOffLineConsumeOrderRepository _wxRepository;
        private  string QUNEUE_NAME = "user.consumebonus.paycenter";
        private  string RouteKey = "user.consumebonus";
        private  string Exchange = "user";

        private  Log _log = new Log(nameof(MqConsumeBonusSubJob));
        private  bool isRunning;
         FixThreadPoolUtil fixThreadPoolUtil = new FixThreadPoolUtil(10, 1000);

        /// <summary>
        /// 启动订阅
        /// </summary>
        public  void Run()
        {
            isRunning = true;
            _log.Info("订阅用户中心消费积分开启");
            try
            {
                //订阅
                MQClient.Instance.MqClient.Subscribe(QUNEUE_NAME, Exchange, RouteKey, (mqconsume) =>
                {
                    fixThreadPoolUtil.AddQueue(() =>
                    {
                        WxPointsSyncNotify(mqconsume);
                    });
                    return true;
                });
            }
            catch (Exception ex)
            {
                _log.Error("订阅用户中心消费积分异常{0}:", ex);
            }

            _log.Info("订阅用户中心消费积分开启正常");
        }

        /// <summary>
        /// 停止订阅
        /// </summary>
        public  void Stop()
        {
            _log.Info("订阅用户中心消费积分停止");
            if (MQClient.Instance.MqClient.Available)
            {
                _log.Info("订阅用户中心消费积分关闭Available");
                MQClient.Instance.MqClient.Dispose();
                isRunning = false;
            }
        }

        //微信同步积分
        private  bool WxPointsSyncNotify(string mqconsume)
        {
            try
            {
                if (!isRunning)
                {
                    return false;
                }

                var consumeData = JsonConvert.DeserializeObject<UserCenterConsumeBonus>(mqconsume);
                //微信商圈退货退积分
                if (consumeData != null && consumeData.ConsBonusOrigin == UserCenterConsBonusOrigin.WeiXinMall)
                {
                    _log.Info("微信通知积分:{0}", mqconsume);
                    return RenewalWxPointsAsync(consumeData).Result;
                }
            }
            catch (Exception ex)
            {
                _log.Error("微信通知积分异常消费数据:{0}", mqconsume);
                _log.Error(ex);
                return true;
            }
            return true;
        }

        /// <summary>
        /// 更新微信积分
        /// </summary>
        /// <param name="mqconsume"></param>
        /// <returns></returns>
        private  async Task<bool> RenewalWxPointsAsync(UserCenterConsumeBonus mqconsume)
        {
            //log mqconsume.TradeSerialNo
            IPointsProvider provider = ObjectFactory.GetInstance<IPointsProvider>(services, AppName);
            _log.Info("微信通知积分交易流水号:{0}", mqconsume.TradeSerialNo);
            try
            {
                //获取线下订单
                var wxOrder = await _wxRepository.GetOrderByTradeNoAndChannel(mqconsume.TradeSerialNo, OffLinePayChannel.WeiXinMall);

                if (wxOrder != null)
                {
                    //获取平台账号
                    var serviceAccounts = await _serviceAccountRepository.GetListAsync(null);

                    if (serviceAccounts != null && serviceAccounts.Count() > 0)
                    {
                        if (mqconsume.CreateTime == DateTime.MinValue)
                        {
                            mqconsume.CreateTime = DateTime.Now;
                        }

                        ServiceAccount account = serviceAccounts.FirstOrDefault();

                        //获取微信扩展信息
                        var wxExtendInfoAccount = BsonSerializer.Deserialize<Entity.OffLineModels.OffLineWxExtendInfo>(wxOrder.OffLineChannelExt);

                        PointsSyncRequest request = new PointsSyncRequest
                        {
                            TransactionId = mqconsume.TradeSerialNo,
                            MchId = wxExtendInfoAccount?.MchId,
                            appId = wxExtendInfoAccount?.AppId,
                            EarnPoints = mqconsume.Bonus > 0,
                            IncreasedPoints = mqconsume.Bonus > 0 ? Convert.ToInt32(mqconsume.Bonus) : 0,
                            PointsUpdateTime = mqconsume.CreateTime.ToString("yyyy-MM-ddTHH:mm:sszzz"),
                            OpenId = wxExtendInfoAccount.OpenId,
                            NoPointsRemarks = mqconsume.Bonus > 0 ? null : "根据当前商场消费积分规则，该订单无法积分"
                        };
                        //调用微信接口，同步微信积分
                        var result = await provider.DoSyncPoints(account, request);
                        if (result != null && string.IsNullOrEmpty(result.code))
                        {
                            return true;
                        }
                        else
                        {
                            _log.Error("同步积分异常:微信订单号，" + mqconsume.TradeSerialNo + "，异常原因:" + result.message);
                            return true;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _log.Error(ex);
                return true;
            }
            return true;
        }
    }
}
