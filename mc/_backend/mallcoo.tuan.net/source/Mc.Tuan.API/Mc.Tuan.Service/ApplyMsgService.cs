using Mc.Tuan.API.ContractModel.Message;
using Mc.Tuan.Entity.TaskModel;
using Mc.Tuan.Enum;
using Mc.Tuan.Repository.Abstract;
using Mc.Tuan.Service.Abstract;
using Mc.Tuan.Util;
using Microsoft.Extensions.DependencyInjection;

namespace Mc.Tuan.Service
{
    [DependencyIoc(typeof(IApplyMsgService))]
    public class ApplyMsgService : IApplyMsgService
    {
        readonly ITuanQueryService _tuanService;
        readonly IGroupMsgRepository _repository;
        readonly Log _log;
        ITuanQueryService _tuanQueryService;

        public ApplyMsgService()
        {
            _tuanService = GlobalAppContext.ServiceProvider.GetRequiredService<ITuanQueryService>();
            _repository = GlobalAppContext.ServiceProvider.GetRequiredService<IGroupMsgRepository>();
            _tuanQueryService = GlobalAppContext.ServiceProvider.GetRequiredService<ITuanQueryService>();
            _log = new Log("ApplyMsgService");
        }

        public async Task<ApplyTuanMsgV2Response> Apply(long uid, long tuanid)
        {
            ApplyTuanMsgV2Response result = new ApplyTuanMsgV2Response()
            {
                RemindMinutes = 0
            };
            //这个地方使用缓存问题不大
            var tuan = await _tuanService.GetTuanAsync(tuanid, true);
            if (tuan == null)
            {
                result.ShowMessage = "未找到团购信息";
                result.ShowLabelMessage = "未找到团购信息";
                result.ApplyResult = false;
                return result;
            }
            var tuanDetail = tuan.ConvertDto();
            //todo 此逻辑并非合理逻辑，查询营销活动的数据，存在较大的没有必要，后续整理相关接口
            tuanDetail = await _tuanQueryService.GetActivityDetail(tuanDetail, tuan.MallId);
            if (Common.StampToDateTime(tuanDetail.BeginTime.ToString()) <= DateTime.Now)
            {
                result.ShowMessage = "团购已经开始";
                result.ShowLabelMessage = "团购已经开始";
                result.ApplyResult = false;
                return result;
            }
            var mins = 5;
            var userName = "";
            //var enabled = false;
            var enabled = true;
            try
            {
                var globalConfig = await _tuanService.GetGlobalConfig(tuan.MallId);
                if (globalConfig != null && globalConfig.PushMins > 0)
                {
                    enabled = true;
                    mins = globalConfig.PushMins;
                }
                else mins = 5;
            }
            catch (Exception ex)
            {
                _log.Error(ex);
            }
            if (Common.StampToDateTime(tuanDetail.BeginTime.ToString()) <= DateTime.Now.AddMinutes(mins))
            {
                result.ShowMessage = "<strong>时间快到了</strong><p style=\"margin-top:10px;\">快做好准备，开始抢购吧~</p>";
                result.ShowLabelMessage = "时间快到了，快做好准备，开始抢购吧~";
                result.ApplyResult = false;
                return result;
            }
            var task = new SendGroupMsgTask
            {
                ID = $"{tuanid}_{uid}_{tuan.Version}_{tuanDetail.BeginTime}",
                CreateTime = DateTime.Now,
                Enabled = enabled,
                MallId = tuan.MallId,
                NextExeTime = Common.StampToDateTime(tuanDetail.BeginTime.ToString()).AddMinutes(-mins),
                RetryCount = 0,
                TuanId = tuanid,
                TuanName = tuan.Name,
                UserId = uid,
                UserName = userName,
                State = TaskState.Watting,
                ErrMsg = "",
                Interval = 10,
                BeginTime = Common.StampToDateTime(tuanDetail.BeginTime.ToString()),
            };
            await _repository.CancelledSendTask(task.TuanId, task.UserId);
            await _repository.InsertMsgTask(task);
            result.ShowMessage = $"<strong>设置成功</strong><p style=\"margin-top:10px;\">将于开抢前{mins}分钟提醒您！</p>";
            result.ShowLabelMessage = $"设置成功，将于开抢前{mins}分钟提醒您！~";
            result.ApplyResult = true;
            result.RemindMinutes = mins;
            return result;
        }

        public async Task<ApplyTuanMsgV2Response> Canceled(long uid, long tuanid)
        {
            ApplyTuanMsgV2Response result = new ApplyTuanMsgV2Response()
            {
                RemindMinutes = 0
            };
            var tuan = await _tuanService.GetTuanAsync(tuanid, true);
            if (tuan == null)
            {
                result.ShowMessage = "未找到团购信息";
                result.ShowLabelMessage = "未找到团购信息";
                result.ApplyResult = false;
                return result;
            }
            var tuanDetail = tuan.ConvertDto();
            //todo 此逻辑并非合理逻辑，查询营销活动的数据，存在较大的没有必要，后续整理相关接口
            tuanDetail = await _tuanQueryService.GetActivityDetail(tuanDetail, tuan.MallId);
            if (Common.StampToDateTime(tuanDetail.BeginTime.ToString()) <= DateTime.Now) 
            {
                result.ShowMessage = "团购已经开始";
                result.ShowLabelMessage = "团购已经开始";
                result.ApplyResult = false;
                return result;
            }
            //这个逻辑不要了
            //await _repository.UpdateEnabled($"{tuanid}_{uid}_{tuan.Version}", false);
            await _repository.CancelledSendTask(tuanid, uid);
            var mins = 5;
            try
            {
                var globalConfig = await _tuanService.GetGlobalConfig(tuan.MallId);
                if (globalConfig != null && globalConfig.PushMins > 0)
                {
                    mins = globalConfig.PushMins;
                }
                else mins = 5;
            }
            catch (Exception ex)
            {
                _log.Error(ex);
            }
            if (Common.StampToDateTime(tuanDetail.BeginTime.ToString()) <= DateTime.Now.AddMinutes(mins))
            {
                result.ShowMessage = "<strong>时间快到了</strong><p style=\"margin-top:10px;\">快做好准备，开始抢购吧~</p>";
                result.ShowLabelMessage = "时间快到了，快做好准备，开始抢购吧~";
                result.ApplyResult = false;
                return result;
            }
            result.ShowMessage = "<strong>取消提醒成功</strong><p style=\"margin-top:10px;\">您可能会错失抢购机会哦~</p>";
            result.ShowLabelMessage = "取消提醒成功，您可能会错失抢购机会哦~";
            result.ApplyResult = true;
            return result;
        }

        public Task<bool> Exists(long uid, long tuanid, int version = 0, long beginTime = 0L)
        {
            return _repository.Exists($"{tuanid}_{uid}_{version}_{beginTime}");
        }
    }
}
