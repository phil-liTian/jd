using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Mc.ClientUser.Entity.AliPay;
using Mc.ClientUser.Enum;
using Mc.ClientUser.Repository;
using Mc.ClientUser.Repository.AliPay;
using Mc.ClientUser.Service.ContractModel;
using Mc.Mall.Enum;
using MongoDB.Driver;
using MongoDB.Repository;
using Newtonsoft.Json;
using NLog;

namespace Mc.ClientUser.Service.TaskService
{
    /// <summary>
    /// 支付宝积分清零消息发送任务
    /// </summary>
    public class AliPayBonusClearSendMeassgeTaskService
    {
        private readonly Logger _logger = LogManager.GetCurrentClassLogger();
        private readonly IAliPayCardUpgradeStore _store;
        private readonly AliPayCRMConfigRepo _aliPayCRMConfigRepo;
        private readonly MallCardRepo _mallCardRepo;
        private readonly MallCardSNSRepo _mallCardSNSRepo;

        public AliPayBonusClearSendMeassgeTaskService()
            : this(new AliPayCardUpgradeStore(),
                RepositoryContainer.Resolve<AliPayCRMConfigRepo>(),
                RepositoryContainer.Resolve<MallCardRepo>(),
                RepositoryContainer.Resolve<MallCardSNSRepo>())
        {
        }

        public AliPayBonusClearSendMeassgeTaskService(
            IAliPayCardUpgradeStore store,
            AliPayCRMConfigRepo aliPayCRMConfigRepo,
            MallCardRepo mallCardRepo,
            MallCardSNSRepo mallCardSNSRepo)
        {
            _store = store;
            _aliPayCRMConfigRepo = aliPayCRMConfigRepo;
            _mallCardRepo = mallCardRepo;
            _mallCardSNSRepo = mallCardSNSRepo;
        }

        /// <summary>
        /// 执行发送任务
        /// </summary>
        public async Task<ResponseModel> ExecuteAsync(int limit = 1000)
        {
            var response = new ResponseModel();
            try
            {
                if (limit < 1)
                {
                    limit = 1;
                }
                if (limit > 1000)
                {
                    limit = 1000;
                }

                var list = await _store.AliPayBonusClearSendMeassgeTaskListAsync(limit);
                if (list == null || list.Count == 0)
                {
                    return response;
                }

                var configCache = new Dictionary<long, AliPayCRMConfig>();
                var success = 0;
                var skip = 0;
                var fail = 0;

                foreach (var item in list)
                {
                    try
                    {
                        var handled = await ProcessOneAsync(item, configCache);
                        if (handled)
                        {
                            success++;
                        }
                        else
                        {
                            skip++;
                        }
                    }
                    catch (Exception ex)
                    {
                        fail++;
                        _logger.Error(ex, $"支付宝积分清零消息发送失败 TaskID={item?.ID}, MallID={item?.MallID}");
                    }
                    finally
                    {
                        if (item != null && item.ID > 0)
                        {
                            await _store.DeleteAliPayBonusClearSendMeassgeTaskAsync(item.ID);
                        }
                    }
                }

                response.Message = $"处理完成，成功:{success}，跳过:{skip}，失败:{fail}";
            }
            catch (Exception ex)
            {
                response.Code = -1;
                response.Message = $"系统异常：{ex.Message}";
                _logger.Error(ex, response.Message);
            }

            return response;
        }

        private async Task<bool> ProcessOneAsync(AliPayBonusClearSendMeassgeTask item, Dictionary<long, AliPayCRMConfig> configCache)
        {
            if (item == null || item.MallID <= 0)
            {
                return false;
            }

            if (!configCache.TryGetValue(item.MallID, out var config))
            {
                config = await _aliPayCRMConfigRepo.GetAsync(
                    t => t.MallID == item.MallID
                        && t.CardVersion == (int)AliPayCardVersion.V3_1
                        && t.EnableAliPayPointExpireNotify == true,
                    readPreference: ReadPreference.PrimaryPreferred);
                configCache[item.MallID] = config;
            }

            if (config == null)
            {
                return false;
            }

            var uid = item.UID;
            if (uid <= 0)
            {
                if (string.IsNullOrWhiteSpace(item.UserRefId))
                {
                    return false;
                }

                var mallCard = await _mallCardRepo.GetAsync(
                    t => t.MallID == item.MallID && t.RefID == item.UserRefId,
                    readPreference: ReadPreference.PrimaryPreferred);
                if (mallCard == null || mallCard.UID <= 0)
                {
                    return false;
                }

                uid = mallCard.UID;
            }

            var mallCardSns = await _mallCardSNSRepo.GetAsync(
                t => t.MallID == item.MallID
                    && t.UserID == uid
                    && t.SNSType == SNSType.AliPay
                    && t.Status == Status.Normal,
                readPreference: ReadPreference.PrimaryPreferred);
            if (mallCardSns == null || string.IsNullOrWhiteSpace(mallCardSns.RefID))
            {
                return false;
            }

            var notifyInfo = JsonConvert.SerializeObject(new Dictionary<string, string>
            {
                ["expired_point"] = Convert.ToString(Math.Abs(item.ChangeBonus)),
                ["expired_time"] = item.ChangeTime ?? string.Empty
            });

            var bizContent = JsonConvert.SerializeObject(new Dictionary<string, string>
            {
                ["target_card_no_type"] = "BIZ_CARD",
                ["target_card_no"] = mallCardSns.RefID,
                ["occur_time"] = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                ["notify_no"] = item.ID.ToString(),
                ["notify_type"] = "POINT_REMIND",
                ["notify_info"] = notifyInfo
            });

            var notifyRes = await Mc.OPService.Client.APIClient.GetInstance.CardMessageNotifyAsync(
                new Mc.OPService.ContractModel.CardMessageNotifyRequest
                {
                    mallId = item.MallID,
                    bizContent = bizContent
                });

            if (notifyRes == null || notifyRes.Code != Mc.OPService.Code.CodeEnum.Success)
            {
                _logger.Warn($"支付宝积分清零消息通知失败 TaskID={item.ID}, MallID={item.MallID}, code={notifyRes?.Code}, msg={notifyRes?.Message}, aliCode={notifyRes?.AliCode}");
                return false;
            }

            return true;
        }
    }
}
