using Mc.CardVoucher.TaskService.Export;
//using Mc.CardVoucher.TaskService.Temporary;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.ServiceProcess;
using System.Text;
using System.Threading.Tasks;
using Mc.CardVoucher.TaskService.ExpiredNotice;
using Mc.CardVoucher.TaskService.HistoryDataKeep;
using Mc.CardVoucher.TaskService.CouponUseState;
using Mc.CardVoucher.TaskService.UpdateJoin;

namespace Mc.CardVoucher.TaskService.HostWins
{
    public partial class Service1 : ServiceBase
    {
        public Service1()
        {
            InitializeComponent();
        }

        protected override void OnStart(string[] args)
        {
            if (ConfigHelper.EnvironmentType == 1)
            {
                return;
            }

            ////定时过期券任务
            //CouponExpiredHandle.GetInstance.Run();
            //券过期前推送过期消息任务
            //CouponExpiredPushHandle.GetInstance.Run();
            //ExportHandle.GetInstance.Run();
            //UpdateCheckStateHandle.GetInstance.Run();
            //UpdateShopSearchKeyHandle.GetInstance.Run();
            //UpdateVcodeHandle.GetInstance.Run();
            //DeleteExpFileHandle.GetInstance.Run();
            //GenerateQrCodeHandle.GetInstance.Run();//生成二维码
            //CallBackQrCodeHandle.GetInstance.Run();//回调生成二维码
            //TestHandle.GetInstance.Run();
            //填充券操作记录服务
            //FillCouponOperatingHandle.GetInstance.Run();
            #region export task

            //迁入Mc.CardVoucher.ExportTask.HostWins
            //ExportUnificationHandle.GetInstance.Run();

            //MPPutInCouponListHandle.GetInstance.Run();
            //CardVoucherInfoListHandle.GetInstance.Run();
            //DeliveryPointListHandle.GetInstance.Run();
            //OfflineCouponListHandle.GetInstance.Run();
            //OfflineDeliveryListHandle.GetInstance.Run();
            //ThirdPartyVCodeHandle.GetInstance.Run();
            //VoucherChannelListHandle.GetInstance.Run();
            //CatSendVoucherListHandle.GetInstance.Run();
            //RecordListHandle.GetInstance.Run();
            //OpRecordListHandle.GetInstance.Run();
            ////CancelListHandle.GetInstance.Run();

            ////券库存投放渠道
            //CardVoucherPutInChannelHandle.GetInstance.Run();
            #endregion
            //UpdateCouponInfoHandle.GetInstance.Run();

            //UnFreezeHandle.GetInstance.Run();

            ////卡券用户信息补全（全部）（TODO：暂不做定时的全量数据补全，因为数据量太大了，得想其它办法）
            //AllCouponUserComplementHandle.GetInstance.Run();
            ////卡券用户信息补全（快速补全最新数据）（注：券中心定时任务中也有，但只对新发券做补全，此处是对核销之类的动作做补全）【挪到券中心】
            //QuickCouponUserComplementHandle.GetInstance.Run();

            ////补偿卡券用户信息不完整
            //MakeUpCoupleHandle.GetInstance.Run();
            ////补偿卡券用户信息不完整【快速】
            //MakeCouponUserTaskHandle.GetInstance.Run();
            ////补偿卡券用户信息【发券后】【快速】【临时TODO】
            //MakeUpSendCoupleHandle.GetInstance.Run();

            ////批量发券任务（拆到Mc.CardVoucher.MPSendTask.HostWins种）
            //MPSendCouponHandle.GetInstance.Run();
            ////BI 用户拉取服务（拆到Mc.CardVoucher.MPSendTask.HostWins种）
            //ImportBIMPPutInCouponUserInfoHandle.GetInstance.Run();

            ////领券成功 通知任务
            //SendCouponNotice.SendSuccessHandle.GetInstance.Run();

            ////券过期后通知指定业务系统 任务
            //CouponExpiredNoticeHandle.GetInstance.Run();

            ////大数据表切割留存任务
            //DataKeepHandle.GetInstance.Run();

            //MallNewsMessageSendHandle.GetInstance.Run();

            ////券状态变更推送任务
            //UseStateNotifyHandle.GetInstance.Run();
            //UseStateNotifyQuickHandle.GetInstance.Run();

            ////券模板变更适用商场任务
            //RuleEditJoinPartHandle.GetInstance.Run();
        }

        protected override void OnStop()
        {
            if (ConfigHelper.EnvironmentType == 1)
            {
                return;
            }

            ////定时过期券任务
            //CouponExpiredHandle.GetInstance.Stop();
            //CouponExpiredPushHandle.GetInstance.Stop();
            //ExportHandle.GetInstance.Stop();
            //UpdateCheckStateHandle.GetInstance.Stop();
            //UpdateShopSearchKeyHandle.GetInstance.Run();
            //UpdateVcodeHandle.GetInstance.Stop();
            //DeleteExpFileHandle.GetInstance.Stop();
            //GenerateQrCodeHandle.GetInstance.Stop();//生成二维码
            //CallBackQrCodeHandle.GetInstance.Stop();//回调生成二维码

            //填充券操作记录服务
            //FillCouponOperatingHandle.GetInstance.Stop();
            #region export task

            //迁入Mc.CardVoucher.ExportTask.HostWins
            //ExportUnificationHandle.GetInstance.Stop();


            //MPPutInCouponListHandle.GetInstance.Stop();
            //CardVoucherInfoListHandle.GetInstance.Stop();
            //DeliveryPointListHandle.GetInstance.Stop();
            //OfflineCouponListHandle.GetInstance.Stop();
            //OfflineDeliveryListHandle.GetInstance.Stop();
            //ThirdPartyVCodeHandle.GetInstance.Stop();
            //VoucherChannelListHandle.GetInstance.Stop();
            //CatSendVoucherListHandle.GetInstance.Stop();
            //RecordListHandle.GetInstance.Stop();
            //OpRecordListHandle.GetInstance.Stop();
            ////CancelListHandle.GetInstance.Stop();

            ////券库存投放渠道
            //CardVoucherPutInChannelHandle.GetInstance.Stop();
            #endregion
            //UpdateCouponInfoHandle.GetInstance.Stop();

            //UnFreezeHandle.GetInstance.Stop();

            ////卡券用户信息补全（全部）
            //AllCouponUserComplementHandle.GetInstance.Stop();
            ////卡券用户信息补全（快速补全最新数据）（注：券中心定时任务中也有，但只对新发券做补全，此处是对核销之类的动作做补全）
            //QuickCouponUserComplementHandle.GetInstance.Stop();

            ////补偿卡券用户信息不完整
            //MakeUpCoupleHandle.GetInstance.Stop();
            ////补偿卡券用户信息不完整【快速】
            //MakeCouponUserTaskHandle.GetInstance.Stop();
            ////补偿卡券用户信息【发券后】【快速】【临时TODO】
            //MakeUpSendCoupleHandle.GetInstance.Stop();

            ////批量发券任务（拆到Mc.CardVoucher.MPSendTask.HostWins种）
            //MPSendCouponHandle.GetInstance.Stop();
            ////BI 用户拉取服务（拆到Mc.CardVoucher.MPSendTask.HostWins种）
            //ImportBIMPPutInCouponUserInfoHandle.GetInstance.Stop();

            ////领券成功 通知任务
            //SendCouponNotice.SendSuccessHandle.GetInstance.Stop();

            ////券过期后通知指定业务系统 任务
            //CouponExpiredNoticeHandle.GetInstance.Stop();

            ////大数据表切割留存任务
            //DataKeepHandle.GetInstance.Stop();

            //MallNewsMessageSendHandle.GetInstance.Stop();

            ////券状态变更推送任务
            //UseStateNotifyHandle.GetInstance.Stop();
            //UseStateNotifyQuickHandle.GetInstance.Stop();

            ////券模板变更适用商场任务
            //RuleEditJoinPartHandle.GetInstance.Stop();
        }


        public void Start(string[] args)
        {
            this.OnStart(args);
        }

        public void Stop()
        {
            this.OnStop();
        }
    }
}
