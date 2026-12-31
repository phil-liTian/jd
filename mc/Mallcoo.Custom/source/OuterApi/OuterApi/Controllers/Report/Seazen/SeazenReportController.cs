using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;
using Newtonsoft.Json;
using OuterApi.Common;
using OuterApi.Filters;
using OuterApi.Models;
using OuterApi.Models.Report.Seazen;

namespace OuterApi.Controllers.Report.Seazen
{
    /// <summary>
    /// 新城报表
    /// </summary>
    [RoutePrefix("Report/Seazen")]
    public class SeazenReportController : BaseOuterAPIController
    {
        class UpdateTaskParamModel
        {
            /// <summary>
            /// 商场ID
            /// </summary>
            public long MallID { get; set; }
            /// <summary>
            /// 新城商场ID
            /// </summary>
            public string SeazenMallID { get; set; }
            /// <summary>
            /// 开始时间
            /// </summary>
            public string StartDate { get; set; }
            /// <summary>
            /// 结束时间
            /// </summary>
            public string EndDate { get; set; }
            /// <summary>
            /// 新城报表Id
            /// </summary>
            public string ReportId { get; set; }
        }
        private const long ExConfigMallID = 10653L;
        private const string ExConfig_GroupIDAndMainConfigMallID = "GroupIDAndMainConfigMallID";
        private const string CustomReportJobName = "SeazenMallMemberConsumeReport";

        internal override string GetAppSecret(string appId)
        {
            //临时配置
            switch (appId)
            {
                case "hozguisy35t6q9kw":
                    return "ek5m6ds9xinf7ol3b0q4t2yu8azgrwc1";
            }

            #region 测试环境
            //测试环境
            if (Util.Config.EnvironmentType == "0")
            {
                switch (appId)
                {
                    case "testn8z9lbghk4er21j6":
                        return "p2it8q4smbaunwvhod93gxj07fer56ck";
                }
            }
            #endregion

            return "";
        }

        /// <summary>
        /// 使用新城项目ID获取猫酷MallID
        /// </summary>
        /// <param name="seazenMainId"></param>
        /// <returns></returns>
        private async Task<long> GetMallIdBySeazenMainId(string seazenMainId)
        {
            long mallId = 0;
            var groupConfigRes = await Mc.Custom.Client.APIClient.GetInstance.GetMallExtentionConfigAsync(new Mc.Custom.ClientApp.Service.ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
            {
                MallID = ExConfigMallID,
                ConfigKey = ExConfig_GroupIDAndMainConfigMallID,
            });
            if (groupConfigRes.Code == 1 && !string.IsNullOrEmpty(groupConfigRes.Data.ConfigValue))
            {
                var groupIds = JsonConvert.DeserializeObject<Dictionary<long, long>>(groupConfigRes.Data.ConfigValue);
                foreach (var groupId in groupIds)
                {
                    var mallInfoListRes = await Mc.Mall.Client.APIClient.GetInstance.GetMallInfoList(new Mc.Mall.Service.ContractModel.GetMallInfoListRequest()
                    {
                        GroupID = groupId.Key,
                        MainID = seazenMainId,
                    });
                    if (mallInfoListRes.Code == 1 && mallInfoListRes.Data != null && mallInfoListRes.Data.Count > 0)
                    {
                        mallId = mallInfoListRes.Data.First().MallID;
                        return mallId;
                    }
                }
            }

            return mallId;
        }

        /// <summary>
        /// 更新会员封存表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("UpdateMemberConsume/ByMallAndDateRange")]
        [OuterAPISignAuth(false)]
        public async Task<OuterAPIResponseModel<string>> UpdateMemberConsumeByMallAndDateRange(UpdateMemberConsumeByMallAndDateRangeRequest request)
        {
            //mallid转换
            long mallId = await GetMallIdBySeazenMainId(request.MallID);
            if (mallId == 0)
            {
                return new OuterAPIResponseModel<string>() { Code = 0, Message = "未找到此项目ID" };
            }
            await Mc.Custom.Client.APIClient.GetInstance.ReportNewDayJob(new Mc.Custom.ClientApp.Service.ContractModel.Report.NewDayJobRequest()
            {
                MallId = mallId,
                Type = CustomReportJobName,
                ReportParam = new UpdateTaskParamModel { MallID = mallId, SeazenMallID = request.MallID, StartDate = request.StartDate, EndDate = request.EndDate, ReportId = request.ReportId },
            });
            //return new OuterAPIResponseModel<string>() { Code = 1, Data = $"{request.MallID}-{request.StartDate.StrToDateTime("yyyy-MM-dd").ToDateStringCompact()}-{request.EndDate.StrToDateTime("yyyy-MM-dd").ToDateStringCompact()}" };
            return new OuterAPIResponseModel<string>() { Code = 1, Data = request.ReportId };
        }
    }
}
