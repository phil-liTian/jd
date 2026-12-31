using Mc.Custom.BIAPIClient.ContractModel.Seazen;
using Mc.Custom.ClientApp.Repository.Report;
using Mc.Custom.Entity.Report.Seazen;
using Mc.Custom.Entity.XC;
using Mc.Custom.Extensions;
using MongoDB.Repository;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.Report
{
    /// <summary>
    /// 新城报表服务
    /// </summary>
    public class SeazenReportService
    {
        /// <summary>
        /// 主配置MallID
        /// </summary>
        const long ExConfigMallID_SeazenMallID = 10653L;
        /// <summary>
        /// 集团ID与主配置MallID
        /// </summary>
        const string ExConfig_GroupIDAndMainConfigMallID = "GroupIDAndMainConfigMallID";
        #region repo
        readonly Lazy<SeazenMallMemberConsumeReportRepo> reportRepo = new Lazy<SeazenMallMemberConsumeReportRepo>(() => { return RepositoryContainer.Resolve<SeazenMallMemberConsumeReportRepo>(); });

        readonly Lazy<BI.BIUserTagService> BIUserTagService = new Lazy<BI.BIUserTagService>();
        readonly Lazy<SeazenBIUserTagRepo<SeazenBIUserTagInfo>> SeazenBIUserTagInfoRepo = new Lazy<SeazenBIUserTagRepo<SeazenBIUserTagInfo>>();
        readonly Lazy<SeazenBIUserTagRepo<SeazenBIUserTagValue>> SeazenBIUserTagValueRepo = new Lazy<SeazenBIUserTagRepo<SeazenBIUserTagValue>>();
        readonly Lazy<SeazenBIUserTagRepo<SeazenBIUserTagType>> SeazenBIUserTagTypeRepo = new Lazy<SeazenBIUserTagRepo<SeazenBIUserTagType>>();
        readonly Lazy<SeazenBIUserTagRepo<SeazenBIUserTagTypeRelation>> SeazenBIUserTagTypeRelationRepo = new Lazy<SeazenBIUserTagRepo<SeazenBIUserTagTypeRelation>>();
        readonly Lazy<SeazenBIUserTagReportRepo> SeazenBIUserTagReportRepo = new Lazy<SeazenBIUserTagReportRepo>();
        readonly Lazy<SeazenWuyueReportRepo> seazenWuyueReportRepo = new Lazy<SeazenWuyueReportRepo>();
        #endregion

        readonly Lazy<CustomReportTaskLogService> CustomReportTaskLogService = new Lazy<CustomReportTaskLogService>();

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
            public DateTime StartDate { get; set; }
            /// <summary>
            /// 结束时间
            /// </summary>
            public DateTime EndDate { get; set; }
            /// <summary>
            /// 新城报表Id
            /// </summary>
            public string ReportId { get; set; }
        }

        #region

        /// <summary>
        /// 获取集团商场Id和对应的主配置MallID
        /// </summary>
        /// <returns></returns>
        public async Task<Dictionary<long, long>> GetGroupIdAndMainConfigMallID()
        {
            var configRes = await MallExtentionConfigService.GetMallExtentionConfigValue<Dictionary<long, long>>(new ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
            {
                MallID = ExConfigMallID_SeazenMallID,
                ConfigKey = ExConfig_GroupIDAndMainConfigMallID,
            });
            if (configRes.Item1)
            {
                return configRes.Item2;
            }
            return new Dictionary<long, long>();
        }

        /// <summary>
        /// 获取主配置MallID
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="groupConfigs"></param>
        /// <returns></returns>
        public async Task<long> GetMainConfigMallIDByMallID(long mallId, Dictionary<long, long> groupConfigs = null)
        {
            var mallInfo = Mall.Client.APIClient.GetInstance.GetMallInfo(new Mall.Service.ContractModel.GetMallInfoRequest()
            {
                MallID = mallId,
            });
            if (mallInfo.Code == 1)
            {
                if (groupConfigs == null)
                {
                    groupConfigs = await GetGroupIdAndMainConfigMallID();
                }
                if (groupConfigs.ContainsKey(mallInfo.Data.GroupID.Value))
                {
                    return groupConfigs[mallInfo.Data.GroupID.Value];
                }
            }
            return ExConfigMallID_SeazenMallID;
        }

        #endregion

        /// <summary>
        /// 更新报表
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<string> UpdateMemberConsumeReport(string param)
        {
            var taskParam = JsonConvert.DeserializeObject<UpdateTaskParamModel>(param);
            //string reportId = $"{taskParam.SeazenMallID}-{taskParam.StartDate.ToDateStringCompact()}-{taskParam.EndDate.ToDateStringCompact()}";
            string reportId = taskParam.ReportId;
            var flag = await reportRepo.Value.ExistAsync(o => o.ReportID == reportId);
            if (flag == false)
            {

                var report = await BuildMemberConsumeReport(taskParam.MallID, taskParam.SeazenMallID, taskParam.StartDate, taskParam.EndDate, reportId);
                if (report != null)
                {
                    //保存报表
                    await reportRepo.Value.InsertAsync(report, true);
                    return report.ReportID;
                }
                else
                {
                    return "生成报表失败";
                }
            }
            return reportId;
        }

        /// <summary>
        /// 构建报表
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="seazenMallID"></param>
        /// <param name="startDate"></param>
        /// <param name="endDate"></param>
        /// <param name="reportId"></param>
        /// <returns></returns>
        public async Task<SeazenMallMemberConsumeReport> BuildMemberConsumeReport(long mallId, string seazenMallID, DateTime startDate, DateTime endDate, string reportId)
        {
            //获取主配置MallID
            var exConfigMallID = await GetMainConfigMallIDByMallID(mallId);
            //BI有查询缓存，无需分MallID查询，直接对结果筛选即可。
            var tasks = new List<Task>();
            var newMemberRes = BIService.BIAPI_New<MallNewMemberResponseItemModel>(exConfigMallID, "MallNewMember", startDate, endDate);
            tasks.Add(newMemberRes);
            //查询累积会员需将开始时间替换为2010年
            var totalMemberRes = BIService.BIAPI_New<MallTotalMemberResponseItemModel>(exConfigMallID, "MallTotalMember", new DateTime(2010, 1, 1), endDate);
            tasks.Add(totalMemberRes);
            var consumeAmountRes = BIService.BIAPI_New<MallConsumeAmountResponseItemModel>(exConfigMallID, "MallConsumeAmount", startDate, endDate);
            tasks.Add(consumeAmountRes);
            var consumeAmountNotSuperMarketRes = BIService.BIAPI_New<MallConsumeAmountNotSuperMarketResponseItemModel>(exConfigMallID, "MallConsumeAmountNotSuperMarket", startDate, endDate);
            tasks.Add(consumeAmountNotSuperMarketRes);
            var activeMemberRes = BIService.BIAPI_New<BIAPIClient.ContractModel.BISegmentResponseItemModel>(exConfigMallID, "MallActiveMember", startDate, endDate);
            tasks.Add(activeMemberRes);
            await Task.WhenAll(tasks);

            if (totalMemberRes.Result != null)
            {
                var totalMember = totalMemberRes.Result.FirstOrDefault(o => o.mallid_dim == mallId);
                if (totalMember != null)
                {
                    var entity = new SeazenMallMemberConsumeReport()
                    {
                        MallID = mallId,
                        SeazenMallID = seazenMallID,
                        MallName = totalMember.mallname_dim,
                        //ReportID = $"{seazenMallID}-{startDate.ToDateStringCompact()}-{endDate.ToDateStringCompact()}",
                        ReportID = reportId,
                        StartDate = startDate,
                        EndDate = endDate,
                        MemberAcc = totalMember.distinct_totalcount_25013,
                    };

                    if (newMemberRes.Result != null)
                    {
                        var newMember = newMemberRes.Result.FirstOrDefault(o => o.mallid_dim == mallId);
                        if (newMember != null)
                        {
                            entity.Member = newMember.distinct_totalcount_25013;
                        }
                    }
                    if (consumeAmountRes.Result != null)
                    {
                        var consumeAmount = consumeAmountRes.Result.FirstOrDefault(o => o.mallid_dim == mallId);
                        if (consumeAmount != null)
                        {
                            entity.AmountAll = consumeAmount.payment_amount_sum_25001;
                        }
                    }
                    if (consumeAmountNotSuperMarketRes.Result != null)
                    {
                        var consumeAmountNotSuperMarket = consumeAmountNotSuperMarketRes.Result.FirstOrDefault(o => o.mallid_dim == mallId);
                        if (consumeAmountNotSuperMarket != null)
                        {
                            entity.Amount = consumeAmountNotSuperMarket.payment_amount_sum_25001;
                        }
                    }
                    if (activeMemberRes.Result != null && activeMemberRes.Result.Count > 0)
                    {
                        entity.ActiveMember = (int)activeMemberRes.Result.First().count;
                    }
                    entity.CreateTime = DateTime.Now;
                    return entity;
                }
            }
            return null;
        }

        /// <summary>
        /// 查询报表
        /// </summary>
        /// <param name="reportId"></param>
        /// <returns></returns>
        public async Task<SeazenMallMemberConsumeReport> QueryReport(string reportId)
        {
            return await reportRepo.Value.FindAsync(o => o.ReportID == reportId);
        }

        #region 新城BI用户标签

        #region 标签组信息同步
        public class SeazenBIUserTagTypeTree
        {
            public long Id { get; set; }
            public long SeazenId { get; set; }
            public string Name { get; set; }
            public List<string> PathName { get; set; } = new List<string>();
            public int Level { get; set; }
            public Dictionary<string, SeazenBIUserTagTypeTree> ChildrenDic { get; set; } = new Dictionary<string, SeazenBIUserTagTypeTree>();
        }

        /// <summary>
        /// 同步标签组
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public async Task SyncBIUserTagInfoAsync(long mallId)
        {
            var tagGroupAndTypeList = await BIUserTagService.Value.GetTagGroupAndTypeListAsync(mallId);
            var tagValues = await BIUserTagService.Value.GetTagGroupValueListAsync(mallId);
            Dictionary<long, long> biTagIdToSeazenTagIdDic = new Dictionary<long, long>();
            Dictionary<string, SeazenBIUserTagTypeTree> seazenTagTypeTree = new Dictionary<string, SeazenBIUserTagTypeTree>();
            Dictionary<long, long> biTagTypeToSeazenTagTypeDic = new Dictionary<long, long>();
            await BuildSeazenTagType(seazenTagTypeTree, tagGroupAndTypeList.Where(o => !o.IsTagGroup).OrderBy(o => o.PId), biTagTypeToSeazenTagTypeDic);

            await SeazenBIUserTagTypeRelationRepo.Value.DeleteAsync(o => o.Id > 0, false);

            foreach (var item in tagGroupAndTypeList)
            {
                if (item.IsTagGroup)
                {
                    //TagInfo
                    var tagGroup = await SeazenBIUserTagInfoRepo.Value.FindAsync(o => o.cn_name == item.Name);
                    var entity = new SeazenBIUserTagInfo()
                    {
                        cn_name = item.Name,
                        english_name = item.Name_En,
                        tag_value_type = 0,
                        source = item.Source,
                    };
                    if (tagGroup is null)
                    {
                        await SeazenBIUserTagInfoRepo.Value.InsertAsync(entity, true);
                    }
                    else
                    {
                        entity.Id = tagGroup.Id;
                        await SeazenBIUserTagInfoRepo.Value.UpdateAsync(entity);
                    }
                    biTagIdToSeazenTagIdDic.Add(item.ID, entity.Id);
                    //写入TagTypeRelation
                    if (biTagTypeToSeazenTagTypeDic.ContainsKey(item.PId))
                    {
                        await SeazenBIUserTagTypeRelationRepo.Value.InsertAsync(new SeazenBIUserTagTypeRelation()
                        {
                            tag_id = entity.Id,
                            tag_type_id = biTagTypeToSeazenTagTypeDic[item.PId],
                            source = item.Source,
                        });
                    }
                }
            }
            foreach (var item in tagValues)
            {
                //转换pid
                item.PId = biTagIdToSeazenTagIdDic[item.PId];
                var seazenTagValue = await SeazenBIUserTagValueRepo.Value.FindAsync(o => o.source == item.Source && o.tag_id == item.PId && o.tag_value_code == item.Value);
                if (seazenTagValue is null)
                {
                    seazenTagValue = new SeazenBIUserTagValue()
                    {
                        tag_id = item.PId,
                        source = item.Source,
                        tag_value_code = item.Value,
                        tag_value_name = item.Value,
                        description = item.Name,
                    };
                    await SeazenBIUserTagValueRepo.Value.InsertAsync(seazenTagValue);
                }
            }
        }

        private async Task BuildSeazenTagType(Dictionary<string, SeazenBIUserTagTypeTree> seazenTagTypeTree, IEnumerable<Entity.BI.BIUserTagGroup> bIUserTagGroups, Dictionary<long, long> biTagTypeToSeazenTagTypeDic, SeazenBIUserTagTypeTree thisNode = null)
        {
            if (thisNode is null)
            {
                thisNode = new SeazenBIUserTagTypeTree() { Level = 0 };
            }
            foreach (var item in bIUserTagGroups.Where(o => o.PId == thisNode.Id))
            {
                var newNode = new SeazenBIUserTagTypeTree()
                {
                    Id = item.ID,
                    Name = item.Name,
                    PathName = thisNode.PathName.ToList(),
                    Level = thisNode.Level + 1,
                    ChildrenDic = new Dictionary<string, SeazenBIUserTagTypeTree>()
                };
                newNode.PathName.Add(item.Name);
                seazenTagTypeTree.Add(item.Name, newNode);
                //入库
                var _seazenTagType = await SeazenBIUserTagTypeRepo.Value.FindAsync(o => o.source == item.Source && o.name == newNode.Name && o.pid == thisNode.SeazenId);
                if (_seazenTagType is null)
                {
                    _seazenTagType = new SeazenBIUserTagType()
                    {
                        name = newNode.Name,
                        pid = thisNode.SeazenId,
                        level = newNode.Level,
                        parent_path_name = string.Join("/", newNode.PathName),
                        source = item.Source,
                    };
                    await SeazenBIUserTagTypeRepo.Value.InsertAsync(_seazenTagType, true);
                }
                else
                {
                    _seazenTagType.level = newNode.Level;
                    _seazenTagType.parent_path_name = string.Join("/", newNode.PathName);
                    _seazenTagType.source = item.Source;
                    await SeazenBIUserTagTypeRepo.Value.UpdateAsync(_seazenTagType);
                }
                newNode.SeazenId = _seazenTagType.Id;
                biTagTypeToSeazenTagTypeDic.Add(newNode.Id, newNode.SeazenId);
                await BuildSeazenTagType(seazenTagTypeTree, bIUserTagGroups, biTagTypeToSeazenTagTypeDic, newNode);
            }
        }
        #endregion

        #region 用户标签数据报表同步
        /// <summary>
        /// 清除所有用户报表数据 - 填充空白
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public async Task ClearBIUserTagReport(long mallId)
        {
            var tags = await BIUserTagService.Value.GetTagGroupListAsync(mallId);
            //清除旧报表数据
            await SeazenBIUserTagReportRepo.Value.ClearAllAsync(new SeazenBIUserTagReport()
            {
                projectid = mallId,
                Propertys = tags.Select(o => o.Name_En).Distinct().Select(o => new KeyValuePair<string, string>(o, "")).ToList(),
            });
            //await SeazenBIUserTagReportRepo.Value.ClearAllAsync(new SeazenBIUserTagReport
            //{
            //    projectid = mallId,
            //    Propertys = tagValueDic.Select(o => new KeyValuePair<string, string>(o.Value.Name_En, "")).ToList()
            //});
        }

        /// <summary>
        /// 生成并同步BI标签报表数据到MySQL - 使用osscsv
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="csvOssUrl"></param>
        /// <returns></returns>
        public async Task SyncBIUserTagReport(long mallId, string csvOssUrl)
        {
            //获取TagValue对应字典
            var tagValueDic = await BIUserTagService.Value.GetTagGroupValueDicByValueKeyAsync(mallId);

            string business = "BI会员标签报表";

            var zipBytes = Mc.MultiMedia.OSS.Client.FW.PubUtil.Download(csvOssUrl);
            var ossFileName = csvOssUrl.Substring(csvOssUrl.LastIndexOf("/") + 1);
            var tempZipFilePath = System.IO.Path.Combine(Environment.GetEnvironmentVariable("TMP"), "OSS");
            if (!System.IO.Directory.Exists(tempZipFilePath))
            {
                System.IO.Directory.CreateDirectory(tempZipFilePath);
            }
            var tempZipFileName = System.IO.Path.Combine(Environment.GetEnvironmentVariable("TMP"), "OSS", ossFileName);
            using (var fs = new System.IO.FileStream(tempZipFileName, FileMode.Create))
            {
                fs.Write(zipBytes, 0, zipBytes.Length);
                fs.Flush();
            }
            var csvFileDir = tempZipFileName.Substring(0, tempZipFileName.LastIndexOf("."));
            Mc.Web.Util.Zip.UnZipFile(tempZipFileName, csvFileDir, out string err);
            if (!string.IsNullOrWhiteSpace(err))
            {
                await CustomReportTaskLogService.Value.LogError(mallId, "", business, $"同步失败,zip文件解压失败，{err}:{csvOssUrl}");
            }
            var csvFilePath = System.IO.Directory.GetFiles(csvFileDir);
            if (csvFilePath.Length == 0)
            {
                await CustomReportTaskLogService.Value.LogError(mallId, "", business, $"同步失败,未解压出文件:{csvOssUrl}");
            }

            try
            {

                ////oss下载
                //var csvBytes = Mc.MultiMedia.OSS.Client.FW.PubUtil.Download(csvOssUrl);
                using (var fs = new System.IO.FileStream(csvFilePath[0], FileMode.Open))
                {
                    using (var sr = new System.IO.StreamReader(fs))
                    {
                        var csvReader = new CsvHelper.CsvReader(sr, new CsvHelper.Configuration.CsvConfiguration(System.Globalization.CultureInfo.InvariantCulture)
                        {
                            HasHeaderRecord = false,
                        });
                        var dataDic = new Dictionary<string, SeazenBIUserTagReport>();
                        while (csvReader.Read())
                        {
                            string mobile = csvReader.GetField<string>(1);
                            string cardNo = csvReader.GetField<string>(2);
                            string tagValue = csvReader.GetField<string>(4).Replace("【标签同步】", "");
                            if (tagValueDic.ContainsKey(tagValue))
                            {
                                var tag = tagValueDic[tagValue];
                                if (!string.IsNullOrWhiteSpace(tag.Name_En))
                                {
                                    string _key = $"{mobile}_{cardNo}";
                                    if (!dataDic.ContainsKey(_key))
                                    {
                                        dataDic.Add(_key, new SeazenBIUserTagReport()
                                        {
                                            projectid = mallId,
                                            mobile = mobile,
                                            cardid = cardNo,
                                            source = tag.Source,
                                        });
                                    }
                                    if (!dataDic[_key].Propertys.Exists(o => o.Key == tag.Name_En))
                                    {
                                        dataDic[_key].Propertys.Add(new KeyValuePair<string, string>(tag.Name_En, tagValue));
                                    }
                                }
                            }
                        }
                        //删除旧数据
                        await ClearBIUserTagReport(mallId);
                        //入库
                        foreach (var item in dataDic)
                        {
                            await SeazenBIUserTagReportRepo.Value.InsertOrUpdateAsync(item.Value);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                await CustomReportTaskLogService.Value.LogException(mallId, "", business, ex, "生成报表异常");
            }

            //删除csv
            foreach (var item in csvFilePath)
            {
                System.IO.File.Delete(item);
            }
            //删除csv目录
            System.IO.Directory.Delete(csvFileDir);
            //删除zip
            System.IO.File.Delete(tempZipFileName);
        }

        /// <summary>xian
        /// 生成BI标签报表 - 文件流
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="stream"></param>
        /// <param name="excludeTitle"></param>
        /// <param name="saveStream"></param>
        /// <returns></returns>
        public async Task BuildBIUserTagReportToCsv(long mallId, Stream stream, string excludeTitle, Stream saveStream)
        {
            //获取TagValue对应字典
            var tagValueDic = await BIUserTagService.Value.GetTagGroupValueDicByValueKeyAsync(mallId);


            var dataDic = new Dictionary<string, SeazenBIUserTagReport>();
            var headers = tagValueDic.Select(o => o.Value.Name).Distinct().OrderBy(o => o).ToList();

            using (var sr = new System.IO.StreamReader(stream))
            {
                var csvReader = new CsvHelper.CsvReader(sr, new CsvHelper.Configuration.CsvConfiguration(System.Globalization.CultureInfo.InvariantCulture)
                {
                    HasHeaderRecord = false,
                });

                while (csvReader.Read())
                {
                    string mobile = csvReader.GetField<string>(1);
                    string cardNo = csvReader.GetField<string>(2);
                    string tagValue;
                    if (string.IsNullOrWhiteSpace(excludeTitle))
                    {
                        tagValue = csvReader.GetField<string>(4);
                    }
                    else
                    {
                        tagValue = csvReader.GetField<string>(4).Replace(excludeTitle, "");
                    }

                    if (tagValueDic.ContainsKey(tagValue))
                    {
                        var tag = tagValueDic[tagValue];
                        if (!string.IsNullOrWhiteSpace(tag.Name))
                        {
                            string _key = $"{mobile}_{cardNo}";
                            if (!dataDic.ContainsKey(_key))
                            {
                                dataDic.Add(_key, new SeazenBIUserTagReport()
                                {
                                    projectid = mallId,
                                    mobile = mobile,
                                    cardid = cardNo,
                                    source = tag.Source,
                                });
                            }
                            if (!dataDic[_key].Propertys.Exists(o => o.Key == tag.Name))
                            {
                                dataDic[_key].Propertys.Add(new KeyValuePair<string, string>(tag.Name, tagValue));
                            }
                        }
                    }
                }

            }

            using (var sw = new StreamWriter(saveStream))
            {
                var csvWriter = new CsvHelper.CsvWriter(sw, System.Globalization.CultureInfo.InvariantCulture);
                csvWriter.WriteField("商场ID");
                csvWriter.WriteField("会员卡号");
                foreach (var item in headers)
                {
                    csvWriter.WriteField(item);
                }
                //生成报表数据
                foreach (var item in dataDic)
                {
                    csvWriter.NextRecord();


                    csvWriter.WriteField(item.Value.projectid);
                    csvWriter.WriteField(item.Value.cardid);
                    foreach (var filed in headers)
                    {
                        var property = item.Value.Propertys.Find(o => o.Key == filed);
                        if (string.IsNullOrWhiteSpace(property.Key))
                        {
                            csvWriter.WriteField("");
                        }
                        else
                        {
                            csvWriter.WriteField(property.Value);
                        }
                    }
                }
            }
        }
        #endregion

        #endregion

        #region 会员封存表
        /// <summary>
        /// 转换新城MallID
        /// </summary>
        /// <returns></returns>
        public async Task WuyueReportMallIDConvert()
        {
            var groupConfigs = await GetGroupIdAndMainConfigMallID();
            foreach (var item in groupConfigs)
            {
                var mallList = await Mc.Mall.Client.APIClient.GetInstance.GetGroupMallList(new Mall.Service.ContractModel.GetGroupMallRequest()
                {
                    GroupID = item.Key
                });
                if (mallList.Code == 1 && mallList.Data != null)
                {
                    List<SeazenWuyueReport> wuyueReports = new List<SeazenWuyueReport>();
                    foreach (var mall in mallList.Data.List)
                    {
                        var mallInfo = Mc.Mall.Client.APIClient.GetInstance.GetMallInfo(new Mall.Service.ContractModel.GetMallInfoRequest()
                        {
                            MallID = mall.MallID,
                        });
                        if (mallInfo.Code == 1 && mallInfo.Data != null && !string.IsNullOrWhiteSpace(mallInfo.Data.MainID))
                        {
                            wuyueReports.Add(new SeazenWuyueReport()
                            {
                                MallID = mallInfo.Data.MallID,
                                Mall_Id = mallInfo.Data.MainID,
                            });
                        }
                    }
                    await seazenWuyueReportRepo.Value.ConvertMallId(wuyueReports);
                }
            }
        }
        #endregion
    }
}
