using Mc.Custom.ClientApp.API.HostCore.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.HeJing
{
    /// <summary>
    /// 
    /// </summary>
    public class HJDataSyncService : BaseBusiness
    {
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public async Task MemberDataSync()
        {
            await doService(task: Task.Run(async () =>
            {
                var mallExtention = await MallExtentionConfigService.GetMallExtentionConfig(new ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
                {
                    MallID = 10000,
                    ConfigKey = "HJDataSync_Extention"
                });
                if (mallExtention.Code == 1)
                {
                    var memberDataSyncs = mallExtention.Data.ConfigValue.ToJsonObject<List<MemberDataSyncModel>>();
                    if (memberDataSyncs != null && memberDataSyncs.Any())
                    {
                        foreach (var item in memberDataSyncs)
                        {
                            List<MemberDataInfo> memberDatas = new List<MemberDataInfo>();
                            var lastTime = DateTime.Now.AddDays(-1);
                            var time = new DateTime(lastTime.Year, lastTime.Month, lastTime.Day).ToTimestampMs();
                            int pageIndex = 1, pageSize = 20; bool getMore = true;
                            int retryCount = 0;
                            do
                            {
                                var result = await Mc.MallCardHelper.MallCardOutSideHelper.AnyMallCardAsync(new MVip.Contract.Param.AnyParam()
                                {
                                    MallID = item.MallID,
                                    Method = "GetMallCooMemberInfo",
                                    Args = new List<string>() { time, pageIndex.ToString(), pageSize.ToString() }
                                });
                                pageIndex++;
                                if (result.Code == 1)
                                {
                                    var list = result.Data.ToJsonObject<MemberDataInfoModel>();
                                    if (list == null || list.records == null || !list.records.Any())
                                    {
                                        getMore = false;
                                    }
                                    else
                                    {
                                        memberDatas.AddRange(list.records);
                                        if (list.records.Count < pageSize)
                                        {
                                            getMore = false;
                                        }
                                    }
                                }
                                else if (result.Code == -1)
                                {
                                    pageIndex--;
                                    if (retryCount >= item.RetryCount)
                                    {
                                        break;
                                    }
                                    retryCount++;
                                }
                                else
                                {
                                    getMore = false;
                                }

                            } while (getMore);
                            List<string> mobiles = new List<string>();
                            foreach (var member in memberDatas)
                            {
                                if (mobiles.Contains(member.mobile))
                                {
                                    continue;
                                }
                                mobiles.Add(member.mobile);
                                await CommonService.GetInstance.ClientUser_GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest()
                                {
                                    MallID = item.MallID,
                                    CardNO = member.card_no,
                                    Mobile = member.mobile,
                                    ISRealBonus = true
                                });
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
    public class MemberDataSyncModel
    {
        /// <summary>
        /// 
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public int RetryCount { get; set; }
    }

    /// <summary>
    /// 
    /// </summary>
    public class MemberDataInfoModel
    {
        /// <summary>
        /// 
        /// </summary>
        public MemberDataInfoModel()
        {
            records = new List<MemberDataInfo>();
        }
        /// <summary>
        /// 
        /// </summary>
        public List<MemberDataInfo> records { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public int total_count { get; set; }

    }

    /// <summary>
    /// 
    /// </summary>
    public class MemberDataInfo
    {
        /// <summary>
        /// 会员卡号
        /// </summary>
        public string card_no { get; set; }
        /// <summary>
        /// 会员卡等级ID
        /// </summary>
        public string card_type { get; set; }
        /// <summary>
        /// 会员卡等级名称
        /// </summary>
        public string card_type_name { get; set; }
        /// <summary>
        /// 卡ID
        /// </summary>
        public string cart_id { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        public string create_time { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public decimal cur_bonus { get; set; }
        /// <summary>
        /// 主键
        /// </summary>
        public string id { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string mobile { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string modified_time { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string reg_time { get; set; }
    }

}
