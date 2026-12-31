using Mc.Custom.BIAPIClient.ContractModel;
using Mc.Custom.ClientApp.Repository.Logs;
using Mc.Mall.Code;
using MongoDB.Repository;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.Report
{
    /// <summary>
    /// 兴业太古汇报表服务
    /// </summary>
    public class XYTGHReportService
    {
        Lazy<Repository.XYTGH.XYTGHMemberEliteRepo> XYTGHMemberEliteRepo => new Lazy<Repository.XYTGH.XYTGHMemberEliteRepo>(() => { return RepositoryContainer.Resolve<Repository.XYTGH.XYTGHMemberEliteRepo>(); });

        Lazy<ExceptionLogRepo> ExceptionLogRepo => new Lazy<ExceptionLogRepo>(() => { return RepositoryContainer.Resolve<ExceptionLogRepo>(); });

        const long XYTGH_MallID = 11131L;
        const string RedisKey_XYTGH_SPLBI_Elite = "XYTGH_SPLBI_Elite_11131";

        public async Task DayJob()
        {
            try
            {
                //SPLBI2.0不支持，需订阅队列重新实现。
                //await ReflushEliteUserJob(XYTGH_MallID);
            }
            catch (Exception)
            {
                //暂不处理
            }
        }

        /// <summary>
        /// 刷新菁英汇会员信息表
        /// </summary>
        /// <returns></returns>
        public async Task ReflushEliteUserJob(long mallId)
        {
            //try
            //{
            //    var biConfig = await BIService.GetBIRequestConfigAsync(mallId, "MemberEliteTagUser");
            //    var otherDic = JsonConvert.DeserializeObject<Dictionary<string, object>>(biConfig.OtherData);
            //    //string redisKey = $"{RedisKey_SPLBI_Elite}_{XYTHG_MallID}";
            //    var code = await RedisServiceClient.CacheInstance.GetAsync<string>(RedisKey_XYTGH_SPLBI_Elite);
            //    if (string.IsNullOrWhiteSpace(code))
            //    {
            //        //获取临时标签Code
            //        var tempCodeRes = await Mc.Custom.BIAPIClient.APIClient.GetInstance.SPLBIProjectTempCodeQuerySql(new SPLBIProjectTempCodeQuerySql()
            //        {
            //            Url = biConfig.APIUrl,
            //            projectId = biConfig.ProjectId,
            //            Secret = otherDic["Secret"].ToString(),
            //            tags = otherDic["Tags"] as IEnumerable<object>,
            //        });
            //        if (tempCodeRes != null && tempCodeRes.e == "成功")
            //        {
            //            code = tempCodeRes.d.tempCode;
            //        }
            //        if (!string.IsNullOrWhiteSpace(code))
            //        {
            //            await RedisServiceClient.CacheInstance.SetAsync(RedisKey_XYTGH_SPLBI_Elite, code, new DateTimeOffset(DateTime.Now.Date.AddDays(1)));
            //        }
            //    }
            //    //根据临时标签Code获取用户列表
            //    var userListRes = await Mc.Custom.BIAPIClient.APIClient.GetInstance.SPLBIProjectNewTagGetUserListByUniqID(new SPLBIProjectNewTagGetUserListByUniqIDRequest()
            //    {
            //        Url = biConfig.APIUrl,
            //        projectId = biConfig.ProjectId,
            //        Secret = otherDic["Secret"].ToString(),
            //        uniqueid = code,
            //    });
            //    if (userListRes != null && userListRes.e == "成功")
            //    {
            //        var entityDic = new Dictionary<string, Entity.XYTGH.XYTGHMemberElite>();
            //        foreach (var item in userListRes.d)
            //        {
            //            if (item._uid.HasValue && item._uid.Value > 0)
            //            {
            //                if (entityDic.ContainsKey(item._mobile))
            //                {
            //                    if (item._card_time > entityDic[item._mobile].CardTime)
            //                    {
            //                        entityDic[item._mobile] = new Entity.XYTGH.XYTGHMemberElite()
            //                        {
            //                            CardNo = item._membercard_id,
            //                            CardTitle = item._membercard,
            //                            UID = item._uid ?? 0,
            //                            //Name = o._name,
            //                            Mobile = item._mobile,
            //                            Status = 1,
            //                            IsDelete = false,
            //                            CardTime = item._card_time ?? new DateTime(),
            //                        };
            //                    }
            //                }
            //                else
            //                {
            //                    entityDic.Add(item._mobile, new Entity.XYTGH.XYTGHMemberElite()
            //                    {
            //                        CardNo = item._membercard_id,
            //                        CardTitle = item._membercard,
            //                        UID = item._uid ?? 0,
            //                        //Name = o._name,
            //                        Mobile = item._mobile,
            //                        Status = 1,
            //                        IsDelete = false,
            //                        CardTime = item._card_time ?? new DateTime(),
            //                    });
            //                }
            //            }
            //        }
            //        if (entityDic.Count > 0)
            //        {
            //            //先将全部记录置为无效
            //            await XYTGHMemberEliteRepo.Value.UpdateAllStatus(0);
            //            //更新获取的记录
            //            await XYTGHMemberEliteRepo.Value.InsertOrUpdateAsync(entityDic.Values);
            //        }
            //    }
            //}
            //catch (Exception ex)
            //{
            //    await ExceptionLogRepo.Value.InsertAsync(new Entity.Logs.ExceptionLog()
            //    {
            //        MallID = mallId,
            //        Type = Enum.Logs.BusinessLogType.XYTGHParkingReport,
            //        TypeName = Enum.Logs.BusinessLogType.XYTGHParkingReport.GetDesc(),
            //        Exception = $"更新菁英汇会员失败",
            //        StackTrace = ex.StackTrace,
            //        CreateTime = DateTime.Now,
            //    });
            //}
        }
    }
}
