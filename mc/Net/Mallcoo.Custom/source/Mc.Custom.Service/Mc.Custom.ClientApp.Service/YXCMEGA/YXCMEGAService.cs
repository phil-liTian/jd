using Mc.Custom.ClientApp.API.HostCore.Util;
using Mc.Custom.ClientApp.Repository.YXCMEGA;
using Mc.Custom.Entity.YXCMEGA;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.YXCMEGA
{
    /// <summary>
    /// 
    /// </summary>
    public class YXCMEGAService : BaseBusiness
    {
        private GradeChangeDataSyncRepostory GradeChangeData => RepositoryContainer.Resolve<GradeChangeDataSyncRepostory>();
        private static long MallID => 11363;
        /// <summary>
        /// 
        /// </summary>
        public async Task MemberGradeChangeDataSync()
        {
            await doService(Task.Run(async () =>
            {
                var mallExtention = await MallExtentionConfigService.GetMallExtentionConfig(new ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
                {
                    MallID = MallID,
                    ConfigKey = "GradeChangeDataSync"
                });
                if (mallExtention.Code == 1)
                {
                    var mallIDs = mallExtention.Data.ConfigValue.ToJsonObject<List<long>>();
                    if (mallIDs != null)
                    {
                        foreach (var mallid in mallIDs)
                        {
                            var result = await Mc.MallCardHelper.MallCardOutSideHelper.AnyMallCardAsync(new MVip.Contract.Param.AnyParam()
                            {
                                MallID = mallid,
                                Method = "MemberGradeChangeRecord",
                                Args = new List<string>() { DateTime.Now.AddDays(-1).ToString("yyyy-MM-dd") }
                            });
                            if (result.Code == 1)
                            {
                                var details = result.Data.ToJsonObject<List<GradeChangeDetail>>();
                                List<string> mobiles = new List<string>();
                                foreach (var item in details)
                                {
                                    if (mobiles.Contains(item.mobileNo))
                                    {
                                        continue;
                                    }
                                    mobiles.Add(item.mobileNo);
                                    var response = await Mc.ClientUser.Service.Client.APIClient.GetInstance.MallCardUpGradeMQAsync(new ClientUser.Service.ContractModel.LocalCRM.MallCardUpGradeMQRequest()
                                    {
                                        MallID = mallid,
                                        RefID_get = item.memberId,
                                        AfterGradeID = item.targetLevelId,
                                        BeforeGradeID = item.originLevelId,
                                        Desc = item.remark,
                                        GradeChangeTime = item.changeDatetime.StrToDateTime("yyyy-MM-dd HH:mm:ss"),
                                        GradeChangeType = ClientUser.Enum.GradeChangeType.AutoGrade,
                                        GradeType = ClientUser.Enum.GradeType.Upgrade
                                    });
                                    var mallCard = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest()
                                    {
                                        MallID = mallid,
                                        Mobile = item.mobileNo,
                                        ISRealBonus = true
                                    });
                                    GradeChangeDataSync gradeChange = new GradeChangeDataSync()
                                    {
                                        MallID = mallid,
                                        MallName = "",
                                        BeforeGradeID = item.originLevelId,
                                        BeforeGradeName = item.originLevelName,
                                        AfterGradeID = item.targetLevelId,
                                        AfterGradeName = item.targetLevelName,
                                        ChangeDatetime = item.changeDatetime.StrToDateTime("yyyy-MM-dd HH:mm:ss"),
                                        Desc = item.remark,
                                        MemberId = item.memberId,
                                        SyncDatetime = DateTime.Now,
                                        Mobile = item.mobileNo,
                                        SyncStatus = response.Code == 1 ? Enum.DataSync.DataSyncStatus.Success : Enum.DataSync.DataSyncStatus.Fail,
                                        SyncException = response.Message + mallCard.Message
                                    };
                                    await GradeChangeData.CreateSyncLog(gradeChange);
                                }
                            }
                        }
                    }
                }
            }));
        }
    }

    /// <summary>
    /// 
    /// </summary>
    public class GradeChangeDetail
    {
        /// <summary>
        /// 会员ID
        /// </summary>
        public string memberId { get; set; }
        /// <summary>
        /// 手机号
        /// </summary>
        public string mobileNo { get; set; }
        /// <summary>
        /// 原始等级ID
        /// </summary>
        public string originLevelId { get; set; }
        /// <summary>
        /// 原始等级名称
        /// </summary>
        public string originLevelName { get; set; }
        /// <summary>
        /// 目标等级ID
        /// </summary>
        public string targetLevelId { get; set; }
        /// <summary>
        /// 目标等级名称
        /// </summary>
        public string targetLevelName { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        public string remark { get; set; }
        /// <summary>
        /// 变更时间
        /// </summary>
        public string changeDatetime { get; set; }
    }

}
