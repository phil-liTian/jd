using Mc.Custom.Entity.BI;
using Mc.Custom.Entity.Report;
using Mc.Custom.Entity.TGL;
using Mc.Custom.Extensions;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.Report
{
    /// <summary>
    /// 太古里报表
    /// </summary>
    public class TaikooLiReportService
    {
        //const string MallExCofnig_QTMonthMemberReport_BIRequest = "QTMonthMemberReport_BIRequest";
        const string BIRequestConfigStartsWith = "QTMM_";
        const long QTTaikooLiMallId = 11453L;
        Repository.Taikoo.TGLConsumeMemberReportRepo consumeMemberReportRepo => MongoDB.Repository.RepositoryContainer.Resolve<Repository.Taikoo.TGLConsumeMemberReportRepo>();

        Repository.Report.TaikooLiQTMonthlyMemberReportRepo taikooLiQTMonthMemberReportRepo => MongoDB.Repository.RepositoryContainer.Resolve<Repository.Report.TaikooLiQTMonthlyMemberReportRepo>();

        #region 太古里中台报表
        /// <summary>
        /// BI数据获取任务
        /// </summary>
        /// <returns></returns>
        public async Task<bool> TaikooliSPLBIJob(long mallId, DateTime date)
        {
            var flag = await TaikooliSPLBIMemberHistory(mallId, date);
            if (flag == true)
            {
                await TaikooliSPLBICRMConsume(mallId, date);
                await TaikooliSPLBIActiveMember(mallId, date);
                await TaikooliSPLBIMonthNewMember(mallId, date);
                return true;
            }
            return false;
        }
        #region 业务处理
        /// <summary>
        /// 累计非0消费会员
        /// </summary>
        /// <param name="date">数据时间(月)</param>
        /// <returns></returns>
        private async Task<bool> TaikooliSPLBIMemberHistory(long mallId, DateTime date)
        {
            DateTime startDate = new DateTime(date.Year, date.Month, 01);
            DateTime prevMonthDate = startDate.AddMonths(-1);
            DateTime prevYearDate = new DateTime(date.Year - 1, 12, 01);
            var biRes = await BIService.BIAPI_New<SPLBINotZeroConsumeMemberTotalModel>(mallId, "NotZeroConsumeMemberTotal", startDate, date);
            if (biRes != null && biRes.Count > 0)
            {
                TGLConsumeMemberReport entity = new TGLConsumeMemberReport()
                {
                    MallID = mallId,
                    Date = startDate,
                    Datas = new Dictionary<string, TGLConsumeMemberReportCardLevelItem>(),
                };
                var lastMonth = await consumeMemberReportRepo.GetAsync(o => o.MallID == mallId && o.Date < startDate, sortExp: o => o.Date, sortType: MongoDB.Repository.SortType.Descending);
                var itemList = new List<TGLConsumeMemberReportCardLevelItem>();
                foreach (var item in biRes)
                {
                    var code = GetTGLMembers(item._membership_tier_dim);
                    itemList.Add(new TGLConsumeMemberReportCardLevelItem()
                    {
                        Code = code.Item1,
                        Level = code.Item2,
                        Title = item._membership_tier_dim,
                        Date = entity.Date,
                        ConsumeMember = item.index_count,
                    });
                }
                entity.Datas = itemList.OrderBy(o => o.Level).ToDictionary(o => o.Code);

                if (lastMonth != null)
                {
                    foreach (var item in entity.Datas)
                    {
                        if (lastMonth.Datas.ContainsKey(item.Key))
                        {
                            item.Value.Increased = item.Value.ConsumeMember - lastMonth.Datas[item.Key].ConsumeMember;
                        }
                    }
                }

                var prevYear = await consumeMemberReportRepo.GetAsync(o => o.MallID == mallId && o.Date == prevYearDate);
                if (prevYear != null)
                {
                    foreach (var item in entity.Datas)
                    {
                        if (prevYear.Datas.ContainsKey(item.Key))
                        {
                            item.Value.YearIncreased = item.Value.ConsumeMember - prevYear.Datas[item.Key].ConsumeMember;
                        }
                    }
                }
                await ImportMemberHistoryFromSPLBI(new List<TGLConsumeMemberReport>() { entity });
                return true;
            }
            return false;
        }
        /// <summary>
        /// CRM销售数据
        /// </summary>
        /// <param name="date">数据时间(月)</param>
        /// <returns></returns>
        private async Task<bool> TaikooliSPLBICRMConsume(long mallId, DateTime date)
        {
            DateTime monthStartDate = new DateTime(date.Year, date.Month, 01);
            DateTime yearStartDate = new DateTime(date.Year, 01, 01);
            var tasks = new List<Task>();
            //月
            var monthRes = BIService.BIAPI_New<SPLBICRMConsumeModel>(mallId, "CRMConsume", monthStartDate, date);
            tasks.Add(monthRes);
            //月北区
            var monthNRes = BIService.BIAPI_New<SPLBICRMConsumeModel>(mallId, "NorthCRMConsume", monthStartDate, date);
            tasks.Add(monthNRes);
            //月南区
            var monthSRes = BIService.BIAPI_New<SPLBICRMConsumeModel>(mallId, "SouthCRMConsume", monthStartDate, date);
            tasks.Add(monthSRes);
            //年
            var yearRes = BIService.BIAPI_New<SPLBICRMConsumeModel>(mallId, "CRMConsume", yearStartDate, date);
            tasks.Add(yearRes);
            //年北区
            var yearNRes = BIService.BIAPI_New<SPLBICRMConsumeModel>(mallId, "NorthCRMConsume", yearStartDate, date);
            tasks.Add(yearNRes);
            //年南区
            var yearSRes = BIService.BIAPI_New<SPLBICRMConsumeModel>(mallId, "SouthCRMConsume", yearStartDate, date);
            tasks.Add(yearSRes);
            await Task.WhenAll(tasks);
            if (yearRes.Result != null && yearRes.Result.Count > 0)
            {
                TGLConsumeMemberReport entity = new TGLConsumeMemberReport()
                {
                    MallID = mallId,
                    Date = monthStartDate,
                    Datas = new Dictionary<string, TGLConsumeMemberReportCardLevelItem>(),
                };
                #region 年数据
                foreach (var item in yearRes.Result)
                {
                    var code = GetTGLMembers(item.membership_tier_dim);
                    entity.Datas.Add(code.Item1, new TGLConsumeMemberReportCardLevelItem()
                    {
                        Code = code.Item1,
                        Level = code.Item2,
                        Title = item.membership_tier_dim,
                        Date = entity.Date,
                        YearCRMConsumeAmount = item.transaction_amount_sum_10007,
                    });
                }
                if (yearNRes.Result != null && yearNRes.Result.Count > 0)
                {
                    foreach (var item in yearNRes.Result)
                    {
                        var code = GetTGLMembers(item.membership_tier_dim);
                        if (entity.Datas.ContainsKey(code.Item1))
                        {
                            entity.Datas[code.Item1].NorthYearCRMConsumeAmount = item.transaction_amount_sum_10007;
                        }
                        else
                        {
                            entity.Datas.Add(code.Item1, new TGLConsumeMemberReportCardLevelItem()
                            {
                                Code = code.Item1,
                                Level = code.Item2,
                                Title = item.membership_tier_dim,
                                Date = entity.Date,
                                NorthYearCRMConsumeAmount = item.transaction_amount_sum_10007,
                            });
                        }
                    }
                }
                if (yearSRes.Result != null && yearSRes.Result.Count > 0)
                {
                    foreach (var item in yearSRes.Result)
                    {
                        var code = GetTGLMembers(item.membership_tier_dim);
                        if (entity.Datas.ContainsKey(code.Item1))
                        {
                            entity.Datas[code.Item1].SouthYearCRMConsumeAmount = item.transaction_amount_sum_10007;
                        }
                        else
                        {
                            entity.Datas.Add(code.Item1, new TGLConsumeMemberReportCardLevelItem()
                            {
                                Code = code.Item1,
                                Level = code.Item2,
                                Title = item.membership_tier_dim,
                                Date = entity.Date,
                                SouthYearCRMConsumeAmount = item.transaction_amount_sum_10007,
                            });
                        }
                    }
                }
                #endregion

                #region 月数据
                if (monthRes.Result != null && monthRes.Result.Count > 0)
                {
                    foreach (var item in monthRes.Result)
                    {
                        var code = GetTGLMembers(item.membership_tier_dim);
                        if (entity.Datas.ContainsKey(code.Item1))
                        {
                            entity.Datas[code.Item1].CRMConsumeAmount = item.transaction_amount_sum_10007;
                        }
                        else
                        {
                            entity.Datas.Add(code.Item1, new TGLConsumeMemberReportCardLevelItem()
                            {
                                Code = code.Item1,
                                Level = code.Item2,
                                Title = item.membership_tier_dim,
                                Date = entity.Date,
                                CRMConsumeAmount = item.transaction_amount_sum_10007,
                            });
                        }
                    }
                }
                if (monthNRes.Result != null && monthNRes.Result.Count > 0)
                {
                    foreach (var item in monthNRes.Result)
                    {
                        var code = GetTGLMembers(item.membership_tier_dim);
                        if (entity.Datas.ContainsKey(code.Item1))
                        {
                            entity.Datas[code.Item1].NorthCRMConsumeAmount = item.transaction_amount_sum_10007;
                        }
                        else
                        {
                            entity.Datas.Add(code.Item1, new TGLConsumeMemberReportCardLevelItem()
                            {
                                Code = code.Item1,
                                Level = code.Item2,
                                Title = item.membership_tier_dim,
                                Date = entity.Date,
                                NorthCRMConsumeAmount = item.transaction_amount_sum_10007,
                            });
                        }
                    }
                }
                if (monthSRes.Result != null && monthSRes.Result.Count > 0)
                {
                    foreach (var item in monthSRes.Result)
                    {
                        var code = GetTGLMembers(item.membership_tier_dim);
                        if (entity.Datas.ContainsKey(code.Item1))
                        {
                            entity.Datas[code.Item1].SouthCRMConsumeAmount = item.transaction_amount_sum_10007;
                        }
                        else
                        {
                            entity.Datas.Add(code.Item1, new TGLConsumeMemberReportCardLevelItem()
                            {
                                Code = code.Item1,
                                Level = code.Item2,
                                Title = item.membership_tier_dim,
                                Date = entity.Date,
                                SouthCRMConsumeAmount = item.transaction_amount_sum_10007,
                            });
                        }
                    }
                }
                #endregion

                await ImportCRMConsumeFromSPLBI(new List<TGLConsumeMemberReport>() { entity });
                return true;
            }
            else
            {
                return false;
            }
        }

        /// <summary>
        /// 活跃会员
        /// </summary>
        /// <param name="date">数据时间(月)</param>
        /// <returns></returns>
        private async Task<bool> TaikooliSPLBIActiveMember(long mallId, DateTime date)
        {
            DateTime monthStartDate = new DateTime(date.Year, date.Month, 01);
            DateTime yearStartDate = new DateTime(date.Year, 01, 01);
            var tasks = new List<Task>();
            //月
            var monthRes = BIService.BIAPI_New<SPLBIActiveMemberModel>(mallId, "ActiveMember", monthStartDate.ToDateString(), date.ToDateString());
            tasks.Add(monthRes);
            //年
            var yearRes = BIService.BIAPI_New<SPLBIActiveMemberModel>(mallId, "ActiveMember", yearStartDate.ToDateString(), date.ToDateString());
            tasks.Add(yearRes);
            await Task.WhenAll(tasks);
            if (yearRes.Result != null && yearRes.Result.Count > 0)
            {
                TGLConsumeMemberReport entity = new TGLConsumeMemberReport()
                {
                    MallID = mallId,
                    Date = monthStartDate,
                    Datas = new Dictionary<string, TGLConsumeMemberReportCardLevelItem>(),
                };
                #region 年数据
                foreach (var item in yearRes.Result)
                {
                    var code = GetTGLMembers(item.membership_tier_dim);
                    entity.Datas.Add(code.Item1, new TGLConsumeMemberReportCardLevelItem()
                    {
                        Code = code.Item1,
                        Level = code.Item2,
                        Title = item.membership_tier_dim,
                        Date = entity.Date,
                        YearActive = item.distinct_totalcount_10007,
                    });
                }
                #endregion

                #region 月数据
                if (monthRes.Result != null && monthRes.Result.Count > 0)
                {
                    foreach (var item in monthRes.Result)
                    {
                        var code = GetTGLMembers(item.membership_tier_dim);
                        if (entity.Datas.ContainsKey(code.Item1))
                        {
                            entity.Datas[code.Item1].Active = item.distinct_totalcount_10007;
                        }
                        else
                        {
                            entity.Datas.Add(code.Item1, new TGLConsumeMemberReportCardLevelItem()
                            {
                                Code = code.Item1,
                                Level = code.Item2,
                                Title = item.membership_tier_dim,
                                Date = entity.Date,
                                Active = item.distinct_totalcount_10007,
                            });
                        }
                    }
                }
                #endregion

                await ImportActiveMember(new List<TGLConsumeMemberReport>() { entity });
                return true;
            }
            else
            {
                return false;
            }
        }

        /// <summary>
        /// 当月新增会员
        /// </summary>
        /// <param name="date">数据时间(月)</param>
        /// <returns></returns>
        private async Task<bool> TaikooliSPLBIMonthNewMember(long mallId, DateTime date)
        {
            DateTime startDate = date.AddDays(1 - date.Day);
            DateTime prevMonthDate = date.AddMonths(-1);
            var biRes = await BIService.BIAPI_New<SPLBIMonthNewMemberModel>(mallId, "MonthNewMember", startDate.ToDateString(), date.ToDateString());
            if (biRes != null && biRes.Count > 0)
            {
                var prevMonth = await consumeMemberReportRepo.GetPrevMonthAsync(mallId, startDate);
                TGLConsumeMemberReport entity = new TGLConsumeMemberReport()
                {
                    MallID = mallId,
                    Date = startDate,
                    Datas = new Dictionary<string, TGLConsumeMemberReportCardLevelItem>(),
                };
                foreach (var item in biRes)
                {
                    var code = GetTGLMembers(item._membership_tier_dim);
                    var itemEntity = new TGLConsumeMemberReportCardLevelItem()
                    {
                        Code = code.Item1,
                        Level = code.Item2,
                        Title = item._membership_tier_dim,
                        Date = entity.Date,
                        NewMember = item.index_count,
                        YearNewMember = item.index_count,
                    };
                    if (prevMonth != null && prevMonth.Year == date.Year && prevMonth.Datas != null && prevMonth.Datas.ContainsKey(code.Item1))
                    {
                        itemEntity.YearNewMember += prevMonth.Datas[code.Item1].YearNewMember;
                    }
                    entity.Datas.Add(code.Item1, itemEntity);
                }
                await ImportNewMember(new List<TGLConsumeMemberReport>() { entity });
                return true;
            }
            else
            {
                return false;
            }
        }

        private (string, int) GetTGLMembers(string memberTitle)
        {
            switch (memberTitle)
            {
                case "银卡": return ("AA", 1);
                case "金卡": return ("GG", 2);
                case "黑卡": return ("BB", 3);
                case "黑钻卡": return ("DD", 4);
                case "邀约制会员": return ("YY", 5);
            }
            return (memberTitle, 0);
        }
        #endregion

        #region 数据访问
        public async Task ImportMemberHistoryFromSPLBI(List<TGLConsumeMemberReport> entitys)
        {
            await consumeMemberReportRepo.ImportMemberHistoryFromSPLBI(entitys);
        }
        public async Task ImportCRMConsumeFromSPLBI(List<TGLConsumeMemberReport> entitys)
        {
            await consumeMemberReportRepo.ImportCRMConsume(entitys);
        }
        public async Task ImportNewMember(List<TGLConsumeMemberReport> entitys)
        {
            await consumeMemberReportRepo.ImportNewMember(entitys);
        }
        public async Task ImportActiveMember(List<TGLConsumeMemberReport> entitys)
        {
            await consumeMemberReportRepo.ImportActiveMember(entitys);
        }
        #endregion

        #region BI数据实体
        /// <summary>
        /// 活跃会员
        /// </summary>
        public class SPLBIActiveMemberModel
        {
            /// <summary>
            /// 会员等级
            /// </summary>
            //[JsonProperty("_membercard_dim")]//测试环境
            [JsonProperty("card_type_dim")]//正式
            public string membership_tier_dim { get; set; }
            /// <summary>
            /// 会员数
            /// </summary>
            [JsonProperty("distinct_totalcount_25001")]
            public int distinct_totalcount_10007 { get; set; }
        }
        /// <summary>
        /// CRM消费信息
        /// </summary>
        public class SPLBICRMConsumeModel
        {
            /// <summary>
            /// 会员等级
            /// </summary>
            //[JsonProperty("_membercard_dim")] //测试环境
            [JsonProperty("card_type_dim")] //正式
            public string membership_tier_dim { get; set; }
            /// <summary>
            /// CRM销售
            /// </summary>
            [JsonProperty("payment_amount_sum_25001")]
            public decimal transaction_amount_sum_10007 { get; set; }
        }
        /// <summary>
        /// 当月新增会员数
        /// </summary>
        public class SPLBIMonthNewMemberModel
        {
            /// <summary>
            /// 会员等级
            /// </summary>
            [JsonProperty("_membercard_dim")]
            public string _membership_tier_dim { get; set; }
            /// <summary>
            /// 用户数
            /// </summary>
            [JsonProperty("index_count")]
            public int index_count { get; set; }
        }
        /// <summary>
        /// 累计非0消费会员
        /// </summary>
        public class SPLBINotZeroConsumeMemberTotalModel
        {
            /// <summary>
            /// 会员等级
            /// </summary>
            [JsonProperty("_membercard_dim")] 
            public string _membership_tier_dim { get; set; }
            /// <summary>
            /// 会员数
            /// </summary>
            [JsonProperty("index_count")]
            public int index_count { get; set; }
        }
        #endregion

        #endregion

        #region 前滩太古里月度会员报表
        public async Task DeleteMemberReport(long id)
        {
            await taikooLiQTMonthMemberReportRepo.DeleteOneAsync(o => o.ID == id);
            return;
        }
        public class QTMonthMemberReportBIRequestOtherData
        {
            public class QTMonthMemberReportBIRequestOtherDataElementItem
            {
                /// <summary>
                /// 匹配的BI字段名-多条结果时匹配用
                /// </summary>
                public string Dim { get; set; }
                /// <summary>
                /// 匹配的BI字段值-多条结果时匹配用
                /// </summary>
                public string DimValue { get; set; }
                /// <summary>
                /// 属性名
                /// </summary>
                public string Element { get; set; }
                /// <summary>
                /// 属性值对应的BI字段名
                /// </summary>
                public string ElementDim { get; set; }
                /// <summary>
                /// 子类型处理
                /// </summary>
                public List<QTMonthMemberReportBIRequestOtherDataElementItem> Children { get; set; }
            }
            /// <summary>
            /// 会员卡级字段
            /// </summary>
            public string MemberShipElement { get; set; }
            /// <summary>
            /// 是否跳过历史月份
            /// </summary>
            public bool IsSkipOldMonth { get; set; }
            /// <summary>
            /// 字段映射
            /// </summary>
            public List<QTMonthMemberReportBIRequestOtherDataElementItem> DataElements { get; set; }

        }
        /// <summary>
        /// 更新前滩太古里月度会员报表数据，支持传入MallId和月份
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="date"></param>
        /// <param name="isSkipAttribute">跳过属性分析</param>
        /// <returns></returns>
        public async Task UpdateQTMonthMemberReport(long mallId = 0, DateTime? date = null, bool isSkipAttribute = false)
        {
            if (mallId == 0)
            {
                mallId = QTTaikooLiMallId;
            }
            if (!date.HasValue)
            {
                date = DateTime.Now.Date.AddDays(-1);

            }
            var startTime = new DateTime(date.Value.Year, date.Value.Month, 1);
            var endTime = startTime.AddMonths(1).AddDays(-1);
            var firstTime = new DateTime(2010, 1, 1);
            var SXEndTime = startTime.AddDays(-1);
            var S3StartTime = SXEndTime.AddDays(1).AddMonths(-3);
            var S6StartTime = SXEndTime.AddDays(1).AddMonths(-6);
            //var keys = await MallExtentionConfigService.GetMallExtentionConfigValue<IEnumerable<string>>(new ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
            //{
            //    MallID = mallId,
            //    ConfigKey = MallExCofnig_QTMonthMemberReport_BIRequest,
            //});
            //if (!keys.Item1)
            //{
            //    return;
            //}
            //var biRequests = await BIService.GetBIRequestsByKeysAsync<QTMonthMemberReportBIRequestOtherData>(mallId, keys.Item2);
            var biRequests = await BIService.GetBIRequestsWithOtherDataByFilterAsync<QTMonthMemberReportBIRequestOtherData>(o => o.MallID == mallId);
            if (biRequests == null)
            {
                return;
            }
            else
            {
                biRequests = biRequests.Where(o => o.APIKey.StartsWith(BIRequestConfigStartsWith)).ToList();

                ////判断是否跳过非本月数据
                //if (date.Value.Date.Year == DateTime.Now.Year && date.Value.Date.Month == DateTime.Now.Month)
                //{
                //    biRequests = biRequests.Where(o => !o.OtherData.IsSkipOldMonth).ToList();
                //}
            }
            if (isSkipAttribute)
            {
                //.Substring(0, o.APIKey.Length - 10)
                var biRequestsReplaceDic = biRequests.Where(o => o.APIKey.EndsWith("_PrevMonth")).ToDictionary(o => o.APIKey);
                foreach (var item in biRequestsReplaceDic)
                {
                    string targetKey = item.Key.Substring(0, item.Key.Length - 10);
                    var target = biRequests.FirstOrDefault(o => o.APIKey == targetKey);

                    if (target != null)
                    {
                        if (item.Value.OtherData == null)
                        {
                            item.Value.OtherData = target.OtherData;
                        }
                        biRequests.Remove(target);
                    }
                }
                biRequests = biRequests.Where(o => !o.APIType.Contains("Attribute") || biRequestsReplaceDic.ContainsKey(o.APIKey)).ToList();
            }
            else
            {
                biRequests = biRequests.Where(o => !o.APIKey.EndsWith("_PrevMonth")).ToList();
            }
            #region 获取商场信息
            var mallRes = Mc.Mall.Client.APIClient.GetInstance.GetMallInfo(new Mall.Service.ContractModel.GetMallInfoRequest()
            {
                MallID = mallId
            });
            if (mallRes.Code != 1)
            {
                return;
            }
            #endregion
            //主报表
            var report = new TaikooLiQTMonthlyMemberReport()
            {
                MallID = mallId,
                MallName = mallRes.Data.MallName,
                Year = date.Value.Year,
                Month = date.Value.Month,
            };
            #region 获取会员卡级信息
            var memberCardConfigRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMemberCardConfigAsync(new ClientUser.Service.ContractModel.MemberCardConfigRequest
            {
                MallID = mallId,
            });
            if (memberCardConfigRes.Code != 1)
            {
                return;
            }
            #endregion
            //各卡级报表
            var reports = report.ReportDic;

            //foreach (var memberCardConfig in memberCardConfigRes.Data)
            //{
            //    reports.Add(memberCardConfig.Title, new TaikooLiQTMonthlyMemberReportItemModel()
            //    {
            //        CardTypeID = memberCardConfig.ID,
            //        CardTitle = memberCardConfig.Title,
            //        CardLevel = (int)memberCardConfig.CardLevel,
            //    });
            //}

            //获取历史数据
            if (isSkipAttribute)
            {
                var oldReport = await taikooLiQTMonthMemberReportRepo.GetAsync(o => o.MallID == mallId && o.Year == date.Value.Year && o.Month == date.Value.Month);
                if (oldReport != null)
                {
                    report = oldReport;
                    report.InitData();
                    reports = report.ReportDic;
                }
            }

            foreach (var memberCardConfig in memberCardConfigRes.Data)
            {
                if (!reports.ContainsKey(memberCardConfig.Title))
                {
                    reports.Add(memberCardConfig.Title, new TaikooLiQTMonthlyMemberReportItemModel()
                    {
                        CardTypeID = memberCardConfig.ID,
                        CardTitle = memberCardConfig.Title,
                        CardLevel = (int)memberCardConfig.CardLevel,
                    });
                }
            }

            //反射获取属性集合
            var reportElements = report.GetType().GetProperties().ToDictionary(o => o.Name);
            var reportsElements = typeof(TaikooLiQTMonthlyMemberReportItemModel).GetProperties().ToDictionary(o => o.Name);

            #region 获取BI数据并生成报表数据
            foreach (var biRequest in biRequests)
            {
                if (biRequest.OtherData is null)
                {
                    continue;
                }
                //if (isSkipAttribute && biRequest.APIType.Contains("Attribute"))
                //{
                //    continue;
                //}
                biRequest.StartDate = startTime.ToShortDateString();
                biRequest.EndDate = endTime.ToShortDateString();
                if (biRequest.APIKey.EndsWith("_All"))
                {
                    biRequest.StartDate = firstTime.ToShortDateString();
                }
                if (biRequest.APIKey.EndsWith("_S3"))
                {
                    biRequest.StartDate = S3StartTime.ToShortDateString();
                    biRequest.EndDate = SXEndTime.ToShortDateString();
                }
                if (biRequest.APIKey.EndsWith("_S6"))
                {
                    biRequest.StartDate = S6StartTime.ToShortDateString();
                    biRequest.EndDate = SXEndTime.ToShortDateString();
                }
                try
                {
                    var biResponse = await BIService.BIAPI_New<Newtonsoft.Json.Linq.JObject>(biRequest);
                    if (biResponse != null && biResponse.Count > 0)
                    {
                        if (string.IsNullOrWhiteSpace(biRequest.OtherData.MemberShipElement))
                        {
                            int i = 0;
                            //主报表
                            foreach (var biItem in biResponse)
                            {
                                var jsonProperties = biItem.Properties().ToList();
                                if (jsonProperties.Count() > 0)
                                {
                                    foreach (var dataElement in biRequest.OtherData.DataElements)
                                    {
                                        //赋值条件
                                        if (string.IsNullOrWhiteSpace(dataElement.Dim))
                                        {
                                            //无条件

                                            //是否存在对应字段
                                            if (reportElements.ContainsKey(dataElement.Element))
                                            {
                                                //反射赋值
                                                var thisElement = reportElements[dataElement.Element];
                                                var thisElementPropertyType = thisElement.PropertyType;
                                                Newtonsoft.Json.Linq.JProperty jsonProperty;
                                                //是否泛型集合赋值
                                                if (thisElementPropertyType.IsGenericType)
                                                {
                                                    //泛型字段赋值
                                                    var thisElementObj = thisElement.GetValue(report);
                                                    if (thisElementObj == null)
                                                    {
                                                        thisElementObj = Activator.CreateInstance(thisElementPropertyType);
                                                        thisElement.SetValue(report, thisElementObj);
                                                    }
                                                    if (thisElementObj is System.Collections.IList)
                                                    {
                                                        System.Collections.IList thisElementValue = thisElementObj as System.Collections.IList;
                                                        if (i == 0)
                                                        {
                                                            //List直接替换
                                                            thisElementValue.Clear();
                                                        }
                                                        //泛型字段赋值 - 仅支持单个泛型
                                                        if (thisElementPropertyType.GenericTypeArguments.Length == 1)
                                                        {
                                                            var thisGenericType = thisElementPropertyType.GenericTypeArguments[0];
                                                            var thisGenericTypeProperties = thisGenericType.GetProperties().ToList();

                                                            //实例化
                                                            var thisGenericV = Activator.CreateInstance(thisGenericType);
                                                            bool addFlag = false;
                                                            foreach (var item in dataElement.Children)
                                                            {
                                                                jsonProperty = jsonProperties.FirstOrDefault(o => o.Name == item.ElementDim);
                                                                var thisGenericTypeElement = thisGenericTypeProperties.Find(o => o.Name == item.Element);
                                                                if (jsonProperty != null && jsonProperty.Value != null && thisGenericTypeElement != null)
                                                                {
                                                                    var v = jsonProperty.Value.ToObject(thisGenericTypeElement.PropertyType);
                                                                    thisGenericTypeElement.SetValue(thisGenericV, v);
                                                                    addFlag = true;
                                                                }
                                                            }
                                                            if (addFlag)
                                                            {
                                                                thisElementValue.Add(thisGenericV);
                                                                //var addMethod = thisElement.PropertyType.GetMethod("Add", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public);
                                                                //addMethod.Invoke(thisElement.GetValue(report), new[] { thisGenericV });
                                                            }
                                                        }
                                                    }
                                                }
                                                else
                                                {
                                                    //普通字段赋值
                                                    jsonProperty = jsonProperties.FirstOrDefault(o => o.Name == dataElement.ElementDim);
                                                    if (jsonProperty != null && jsonProperty.Value != null)
                                                    {
                                                        var v = jsonProperty.Value.ToObject(thisElement.PropertyType);
                                                        thisElement.SetValue(report, v);
                                                    }
                                                }

                                            }
                                        }
                                        else
                                        {
                                            //支持多条件值合并
                                            var dimValues = dataElement.DimValue.Split(',');
                                            //检查是否满足赋值条件
                                            var filterDim = jsonProperties.FirstOrDefault(o => o.Name == dataElement.Dim);
                                            if (filterDim == null || !dimValues.Contains(filterDim.Value.ToString()))
                                            {
                                                continue;
                                            }
                                            var jsonProperty = jsonProperties.FirstOrDefault(o => o.Name == dataElement.ElementDim);
                                            //是否存在对应字段
                                            if (jsonProperty != null && jsonProperty.Value != null && reportElements.ContainsKey(dataElement.Element))
                                            {
                                                //反射赋值
                                                var thisElement = reportElements[dataElement.Element];
                                                var v = jsonProperty.Value.ToObject(thisElement.PropertyType);
                                                if (dimValues.Length > 1)
                                                {
                                                    var t = thisElement.GetValue(report);
                                                    t = SUM(t, v);
                                                    thisElement.SetValue(report, t);
                                                }
                                                else
                                                {
                                                    thisElement.SetValue(report, v);
                                                }
                                            }
                                        }
                                    }
                                }
                                i++;
                            }

                        }
                        else
                        {
                            //各卡级报表
                            foreach (var item in biResponse)
                            {
                                var jsonProperties = item.Properties().ToList();
                                if (jsonProperties.Count > 0)
                                {
                                    var membership_tier_dim_Json = jsonProperties.FirstOrDefault(o => o.Name == biRequest.OtherData.MemberShipElement);
                                    if (membership_tier_dim_Json != null && membership_tier_dim_Json.Value != null)
                                    {
                                        //会员卡级字段
                                        var membership_tier_dim = membership_tier_dim_Json.Value.ToString();
                                        //当前卡级报表
                                        TaikooLiQTMonthlyMemberReportItemModel thisMembershipReport;
                                        if (reports.ContainsKey(membership_tier_dim))
                                        {
                                            thisMembershipReport = reports[membership_tier_dim];
                                        }
                                        else
                                        {
                                            //出现未匹配卡级数据时，增加一个等级为level0的类型
                                            thisMembershipReport = new TaikooLiQTMonthlyMemberReportItemModel()
                                            {
                                                CardTitle = membership_tier_dim,
                                                CardLevel = 0,
                                                CardTypeID = 0,
                                            };
                                        }
                                        foreach (var dataElement in biRequest.OtherData.DataElements)
                                        {
                                            var jsonProperty = jsonProperties.FirstOrDefault(o => o.Name == dataElement.ElementDim);
                                            //是否存在对应字段
                                            if (jsonProperty != null && jsonProperty.Value != null && reportsElements.ContainsKey(dataElement.Element))
                                            {
                                                //反射赋值
                                                var thisElement = reportsElements[dataElement.Element];
                                                thisElement.SetValue(thisMembershipReport, jsonProperty.Value.ToObject(thisElement.PropertyType));
                                            }
                                        }

                                    }
                                }
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception($"{Newtonsoft.Json.JsonConvert.SerializeObject(biRequest)} | {ex.Message}", ex);
                }
            }
            #endregion

            //YTD数据处理
            //if (report.Month > 1)
            //{
            var reportPrevMonth = await taikooLiQTMonthMemberReportRepo.GetAsync(o => o.MallID == mallId && o.Year == report.Year && o.Month < report.Month, sortExp: o => o.Month, sortType: MongoDB.Repository.SortType.Descending);
            if (reportPrevMonth == null)
            {
                foreach (var item in report.ReportDic)
                {
                    item.Value.Total_CRM_Captured_Sales_YTD = item.Value.Total_CRM_Captured_Sales;
                    item.Value.Total_Spending_By_Tier_YTD = item.Value.Total_Spending_By_Tier;
                }
                report.Total_CRM_Captured_Sales = report.Reports.Sum(o => o.Total_CRM_Captured_Sales);
                report.Total_CRM_Captured_Sales_YTD = report.Reports.Sum(p => p.Total_CRM_Captured_Sales_YTD);
                report.Total_Mall_Sales_YTD = report.Total_Mall_Sales;
            }
            else
            {
                foreach (var item in reportPrevMonth.Reports)
                {
                    if (!report.ReportDic.ContainsKey(item.CardTitle))
                    {
                        report.ReportDic.Add(item.CardTitle, new TaikooLiQTMonthlyMemberReportItemModel()
                        {
                            CardTypeID = item.CardTypeID,
                            CardLevel = item.CardLevel,
                            CardTitle = item.CardTitle,
                        });
                    }
                    var thisReport = report.ReportDic[item.CardTitle];
                    thisReport.Total_CRM_Captured_Sales_YTD = thisReport.Total_CRM_Captured_Sales + item.Total_CRM_Captured_Sales_YTD;
                    thisReport.Total_Spending_By_Tier_YTD = thisReport.Total_Spending_By_Tier + item.Total_Spending_By_Tier_YTD;

                }
                report.Total_CRM_Captured_Sales = report.Reports.Sum(o => o.Total_CRM_Captured_Sales);
                report.Total_CRM_Captured_Sales_YTD = report.Total_CRM_Captured_Sales + reportPrevMonth.Total_CRM_Captured_Sales_YTD;
                report.Total_Mall_Sales_YTD = report.Total_Mall_Sales + reportPrevMonth.Total_Mall_Sales_YTD;
            }
            //}

            report.Reports = report.ReportDic.Values.ToList();
            await taikooLiQTMonthMemberReportRepo.Save(report);

        }


        #endregion

        #region 公共方法

        /// <summary>
        /// 相加
        /// </summary>
        /// <param name="a"></param>
        /// <param name="b"></param>
        /// <returns></returns>
        public object SUM(object a, object b)
        {
            if (a == null)
            {
                return b;
            }
            if (b == null)
            {
                return a;
            }
            var at = a.GetType();
            if (at != b.GetType())
            {
                throw new NotSupportedException("不支持异类型相加");
            }
            switch (at.Name)
            {
                case "Int16":
                    return (short)a + (short)b;
                case "Int32":
                    return (int)a + (int)b;
                case "Int64":
                    return (long)a + (long)b;
                case "Float":
                    return (float)a + (float)b;
                case "Double":
                    return (double)a + (double)b;
                case "Decimal":
                    return (decimal)a + (decimal)b;
                default:
                    throw new NotSupportedException("不支持的类型");
            }
        }
        #endregion
    }
}
