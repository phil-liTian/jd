using Mc.Custom.Code;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.Report
{
    /// <summary>
    /// 宜家荟聚
    /// </summary>
    public class IKEAReportService
    {
        readonly long ExConfigMallID = 10229L;
        readonly string ExMainMallName = "荟聚集团";
        const string ExConfig_BIUserTagReport_AliyunOSSPath = "BIUserTagReport_AliyunOSSPath";
        const string ExConfig_BIUserTagReportSuccess_AliyunOSSPath = "BIUserTagReportSuccess_AliyunOSSPath";
        const string ExConfig_ShopSaleToBI_AliyunOSSPath = "ShopSaleToBI_AliyunOSSPath";
        const string ExConfig_ShopSaleToBI_McOpen10App = "ShopSaleToBI_McOpen10App";

        readonly Lazy<BI.BIUserTagService> BIUserTagService = new Lazy<BI.BIUserTagService>();
        readonly Lazy<OSS.AliyunOSSService> AliyunOSSService = new Lazy<OSS.AliyunOSSService>();
        readonly Lazy<CustomReportTaskLogService> CustomReportTaskLogService = new Lazy<CustomReportTaskLogService>();

        readonly Lazy<Logs.BIEventImportLogService> BIEventImportLogService = new Lazy<Logs.BIEventImportLogService>();

        public class IKEABIUserTagReport
        {
            /// <summary>
            /// 项目id
            /// </summary>
            public string projectid { get; set; }
            /// <summary>
            /// 手机号
            /// </summary>
            public string mobile { get; set; }
            /// <summary>
            /// 会员卡号
            /// </summary>
            public string cardid { get; set; }
            /// <summary>
            /// 标签属性列表
            /// </summary>
            public List<KeyValuePair<string, string>> Propertys { get; set; } = new List<KeyValuePair<string, string>>();
        }

        /// <summary>xian
        /// 生成BI标签报表 - 文件流
        /// </summary>
        /// <param name="mallIds"></param>
        /// <param name="stream"></param>
        /// <param name="excludeTitle"></param>
        /// <param name="saveStream"></param>
        /// <returns></returns>
        public async Task BuildBIUserTagReportToCsv(IEnumerable<long> mallIds, Stream stream, string excludeTitle, Stream saveStream)
        {
            List<string> headers = new List<string>();
            List<Entity.BI.BIUserTagGroup> headerDatas = new List<Entity.BI.BIUserTagGroup>();
            var mallTagValueDic = new Dictionary<string, Dictionary<string, Entity.BI.BIUserTagGroup>>();
            foreach (var mallId in mallIds)
            {
                //获取TagValue对应字典
                var tagValueDic = await BIUserTagService.Value.GetTagGroupValueDicByValueKeyAsync(mallId);
                mallTagValueDic.Add(tagValueDic.Values.First().Source, tagValueDic);
                headerDatas = headerDatas.Union(tagValueDic.Values).ToList();
            }
            headers = headerDatas.OrderBy(o => o.MallID).ThenBy(o => o.ID).Select(o => o.Name).Distinct().ToList();

            var dataDic = new Dictionary<string, IKEABIUserTagReport>();


            using (var sr = new System.IO.StreamReader(stream))
            {
                var csvReader = new CsvHelper.CsvReader(sr, new CsvHelper.Configuration.CsvConfiguration(System.Globalization.CultureInfo.InvariantCulture)
                {
                    HasHeaderRecord = false,
                });

                ////跳过头
                //csvReader.Read();
                while (csvReader.Read())
                {
                    string projetcId = csvReader.GetField<string>(0);
                    string mobile = csvReader.GetField<string>(1);
                    string cardNo = csvReader.GetField<string>(2);
                    string tagValue;
                    if (string.IsNullOrWhiteSpace(cardNo))
                    {
                        continue;
                    }
                    if (string.IsNullOrWhiteSpace(excludeTitle))
                    {
                        tagValue = csvReader.GetField<string>(3);
                    }
                    else
                    {
                        tagValue = csvReader.GetField<string>(3).Replace(excludeTitle, "");
                    }

                    if (mallTagValueDic.ContainsKey(projetcId))
                    {
                        var tagValueDic = mallTagValueDic[projetcId];
                        if (tagValueDic.ContainsKey(tagValue))
                        {
                            var tag = tagValueDic[tagValue];
                            if (!string.IsNullOrWhiteSpace(tag.Name))
                            {
                                string _key = $"{projetcId}_{mobile}_{cardNo}";
                                if (!dataDic.ContainsKey(_key))
                                {
                                    dataDic.Add(_key, new IKEABIUserTagReport()
                                    {
                                        projectid = projetcId,
                                        mobile = mobile,
                                        cardid = cardNo,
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

            }

            //不能对using StreamWriter ，会导致saveStream关闭
            var sw = new StreamWriter(saveStream);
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
            await csvWriter.FlushAsync();
        }

        /// <summary>
        /// 生成并推送BI标签报表到阿里云OSS
        /// </summary>
        /// <param name="mallIds"></param>
        /// <param name="excludeTitle"></param>
        /// <param name="ossUrl"></param>
        /// <returns></returns>
        public async Task<Service.ContractModel.ResponseModel> SendBIUserTagReportToAliyunOSSAsync(IEnumerable<long> mallIds, string excludeTitle, string ossUrl)
        {
            string business = "BI会员标签同步到OSS";
            //报表时间为T-1
            DateTime now = DateTime.Now.AddDays(-1);
            var ossPathConfig = await MallExtentionConfigService.GetMallExtentionConfigValue<string>(new ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
            {
                MallID = ExConfigMallID,
                ConfigKey = ExConfig_BIUserTagReport_AliyunOSSPath,
            });
            var ossSuccessPathConfig = await MallExtentionConfigService.GetMallExtentionConfigValue<string>(new ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
            {
                MallID = ExConfigMallID,
                ConfigKey = ExConfig_BIUserTagReportSuccess_AliyunOSSPath,
            });
            if (ossPathConfig.Item1 && ossSuccessPathConfig.Item1)
            {
                var _ = Task.Run(async () =>
                {
                    try
                    {
                        //切换使用zip
                        //先下载到本地
                        var zipBytes = Mc.MultiMedia.OSS.Client.FW.PubUtil.Download(ossUrl);
                        var ossFileName = ossUrl.Substring(ossUrl.LastIndexOf("/") + 1);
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
                            await CustomReportTaskLogService.Value.LogError(ExConfigMallID, ExMainMallName, business, $"同步失败,zip文件解压失败，{err}:{ossUrl}");
                        }
                        var csvFilePath = System.IO.Directory.GetFiles(csvFileDir);
                        if (csvFilePath.Length == 0)
                        {
                            await CustomReportTaskLogService.Value.LogError(ExConfigMallID, ExMainMallName, business, $"同步失败,未解压出文件:{ossUrl}");
                        }
                        //提取oss文件
                        using (var msOut = new System.IO.MemoryStream())
                        {
                            using (var fs = new System.IO.FileStream(csvFilePath[0], FileMode.Open))
                            {
                                await BuildBIUserTagReportToCsv(mallIds, fs, excludeTitle, msOut);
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


                            string ossPath = ossPathConfig.Item2.Replace("{yyyyMMdd}", now.ToString("yyyyMMdd"));
                            string ossSuccessPath = ossSuccessPathConfig.Item2.Replace("{yyyyMMdd}", now.ToString("yyyyMMdd"));
                            var res = await AliyunOSSService.Value.UploadFile(ExConfigMallID, msOut, ossPath, "text/plain");
                            if (res)
                            {
                                //上传完成，记录ossurl
                                await CustomReportTaskLogService.Value.LogInfo(ExConfigMallID, ExMainMallName, business: business, message: ossUrl);

                                //2022-03-30 新增需求
                                //写入完成标识
                                using (var ms = new System.IO.MemoryStream())
                                {
                                    //更改完成标识为固定字符串
                                    var testData = Encoding.UTF8.GetBytes("complete");
                                    ms.Write(testData, 0, testData.Length);
                                    ms.Flush();
                                    var successRes = await AliyunOSSService.Value.UploadFile(ExConfigMallID, ms, ossSuccessPath, "text/plain");
                                    if (successRes)
                                    {
                                        await CustomReportTaskLogService.Value.LogInfo(ExConfigMallID, ExMainMallName, business: business, message: "完成标识已写入");
                                    }
                                    else
                                    {
                                        await CustomReportTaskLogService.Value.LogError(ExConfigMallID, ExMainMallName, business: business, message: "完成标识写入失败");
                                    }
                                }

                            }
                            else
                            {
                                await CustomReportTaskLogService.Value.LogError(ExConfigMallID, ExMainMallName, business, $"同步失败,csv文件:{ossUrl}");
                            }
                        }


                        #region old
                        //var csvBytes = Mc.MultiMedia.OSS.Client.FW.PubUtil.Download(ossUrl);
                        //using (var msOut = new System.IO.MemoryStream())
                        //{
                        //    using (var ms = new System.IO.MemoryStream(csvBytes))
                        //    {
                        //        await BuildBIUserTagReportToCsv(mallIds, ms, excludeTitle, msOut);
                        //    }
                        //    string ossPath = ossPathConfig.Item2.Replace("{yyyyMMdd}", now.ToString("yyyyMMdd"));
                        //    string ossSuccessPath = ossSuccessPathConfig.Item2.Replace("{yyyyMMdd}", now.ToString("yyyyMMdd"));
                        //    var res = await AliyunOSSService.Value.UploadFile(ExConfigMallID, msOut, ossPath, "text/plain");
                        //    if (res)
                        //    {
                        //        //上传完成，记录ossurl
                        //        await CustomReportTaskLogService.Value.LogInfo(ExConfigMallID, ExMainMallName, business: business, message: ossUrl);

                        //        //2022-03-30 新增需求
                        //        //写入完成标识
                        //        using (var ms = new System.IO.MemoryStream())
                        //        {
                        //            //更改完成标识为固定字符串
                        //            var testData = Encoding.UTF8.GetBytes("complete");
                        //            ms.Write(testData, 0, testData.Length);
                        //            ms.Flush();
                        //            var successRes = await AliyunOSSService.Value.UploadFile(ExConfigMallID, ms, ossSuccessPath, "text/plain");
                        //            if (successRes)
                        //            {
                        //                await CustomReportTaskLogService.Value.LogInfo(ExConfigMallID, ExMainMallName, business: business, message: "完成标识已写入");
                        //            }
                        //            else
                        //            {
                        //                await CustomReportTaskLogService.Value.LogError(ExConfigMallID, ExMainMallName, business: business, message: "完成标识写入失败");
                        //            }
                        //        }

                        //    }
                        //    else
                        //    {
                        //        await CustomReportTaskLogService.Value.LogError(ExConfigMallID, ExMainMallName, business, $"同步失败,csv文件:{ossUrl}");
                        //    }
                        //}
                        #endregion
                    }
                    catch (Exception ex)
                    {
                        await CustomReportTaskLogService.Value.LogException(ExConfigMallID, ExMainMallName, business, ex, ossUrl);
                    }
                });
            }
            else
            {
                return new ContractModel.ResponseModel() { Code = 0, Message = $"【{business}】功能未配置" };
            }
            return new ContractModel.ResponseModel() { Code = 1 };
        }

        /// <summary>
        /// 销售数据进BI
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public async Task<Service.ContractModel.ResponseModel> SendShopSaleToBIAsync(long mallId = 0)
        {
            if (mallId == 0)
            {
                mallId = ExConfigMallID;
            }
            string business = "OSS销售数据进BI";

            var ossPathConfig = await MallExtentionConfigService.GetMallExtentionConfigValue<string>(new ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
            {
                MallID = ExConfigMallID,
                ConfigKey = ExConfig_ShopSaleToBI_AliyunOSSPath,
            });
            if (ossPathConfig.Item1)
            {
                var _ = Task.Run(async () =>
                {
                    //开放平台应用
                    Dictionary<long, Entity.OpenPlatform.AppSetting> appSettingDic = new Dictionary<long, Entity.OpenPlatform.AppSetting>();
                    Dictionary<long, Mall.Service.ContractModel.GetShopInfoByIDModel> shopDic = new Dictionary<long, Mall.Service.ContractModel.GetShopInfoByIDModel>();
                    DateTime now = DateTime.Now;
                    string ossPath = ossPathConfig.Item2.Replace("{yyyyMMdd}", now.ToString("yyyyMMdd"));
                    //string ossKey = $"joint_member/livat_label/ds={now.ToString("yyyyMMdd")}/{now.ToString("yyyyMMdd")}_joint_member_livat_label.csv";
                    using (MemoryStream ms = new MemoryStream())
                    {
                        var ossRes = await AliyunOSSService.Value.DownloadFile(mallId, ms, ossPath);
                        if (ossRes.Item1)
                        {
                            await CustomReportTaskLogService.Value.LogInfo(mallId, ExMainMallName, business: business);
                        }
                        else
                        {
                            await CustomReportTaskLogService.Value.LogError(mallId, ExMainMallName, business, $"OSS文件下载失败。");
                            return;
                        }
                        try
                        {
                            using (StreamReader sr = new StreamReader(ms))
                            {

                                var csvReader = new CsvHelper.CsvReader(sr, new CsvHelper.Configuration.CsvConfiguration(System.Globalization.CultureInfo.InvariantCulture)
                                {
                                    HasHeaderRecord = true,
                                });
                                //csvReader.Context.RegisterClassMap<OssBIEvent504002Map>();
                                csvReader.Read();
                                csvReader.ReadHeader();
                                while (csvReader.Read())
                                {
                                    //var biEvent = csvReader.GetRecord<McOpenAPI.McOpenAPI10ContractModel.BIEvent504002>();
                                    long shopId = 0;
                                    if (csvReader.TryGetField<long>("shop_id", out shopId) && shopId > 0)
                                    {
                                        if (!shopDic.ContainsKey(shopId))
                                        {
                                            var shopRes = await Mc.Mall.Client.APIClient.GetInstance.GetShopInfoByIDAsync(new Mall.Service.ContractModel.GetShopInfoByIDRequest()
                                            {
                                                ShopID = shopId
                                            });
                                            if (shopRes.Code == 1 && shopRes.Data != null)
                                            {
                                                shopDic.Add(shopId, shopRes.Data);
                                                if (!appSettingDic.ContainsKey(shopRes.Data.MallID))
                                                {
                                                    //获取猫酷开放平台McOpen10App配置
                                                    var appConfigRes = await MallExtentionConfigService.GetMallExtentionConfigMcOpen10AppSetting(new ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
                                                    {
                                                        MallID = shopRes.Data.MallID,
                                                        ConfigKey = ExConfig_ShopSaleToBI_McOpen10App,
                                                    });
                                                    if (appConfigRes.Item1)
                                                    {
                                                        appSettingDic.Add(shopRes.Data.MallID, appConfigRes.Item2);
                                                    }
                                                    else
                                                    {
                                                        await CustomReportTaskLogService.Value.LogError(mallId, ExMainMallName, business, $"未配置开放平台应用，MallID：{shopRes.Data.MallID}。");
                                                        break;
                                                    }
                                                }
                                            }
                                            else
                                            {
                                                await CustomReportTaskLogService.Value.LogError(mallId, ExMainMallName, business, $"无匹配店铺，ShopID：{shopId}。");
                                                continue;
                                            }
                                        }
                                        var shop = shopDic[shopId];
                                        string memberCardId = csvReader.GetField<string>("member_card_id");
                                        if (string.IsNullOrWhiteSpace(memberCardId))
                                        {
                                            await CustomReportTaskLogService.Value.LogError(mallId, ExMainMallName, business, $"会员卡号为空，Row【{csvReader.Parser.Row}】，Raw【{csvReader.Parser.RawRecord}】。");
                                            continue;
                                        }
                                        DateTime time = csvReader.GetField<DateTime>("time");
                                        string payment_amount_string = csvReader.GetField<string>("payment_amount");
                                        double? payment_amount;
                                        if (payment_amount_string.ToLower() == "null")
                                        {
                                            payment_amount = null;
                                        }
                                        else
                                        {
                                            if (double.TryParse(payment_amount_string, out double _payment_amount))
                                            {
                                                payment_amount = _payment_amount;
                                            }
                                            else
                                            {
                                                await CustomReportTaskLogService.Value.LogError(mallId, ExMainMallName, business, $"" +
                                                    $"支付金额异常，Row【{csvReader.Parser.Row}】，Raw【{csvReader.Parser.RawRecord}】。");
                                                continue;
                                            }
                                        }

                                        //转换店铺销售信息
                                        var biEvent = new McOpenAPI.McOpenAPI10ContractModel.BIEvent504002()
                                        {
                                            member_card_id = memberCardId,
                                            shop_id = shopId,
                                            payment_amount = payment_amount,
                                            time = time,
                                            event_source = "IKEA",
                                        };
                                        biEvent.unique_id = Newtonsoft.Json.JsonConvert.SerializeObject(biEvent).MD5String();
                                        //推送到BI
                                        var res = await McOpenAPI.McOpenAPI10Client.GetInstance.BIEventDataImport(biEvent, appSettingDic[shop.MallID]);
                                        await BIEventImportLogService.Value.LogAsync(shop.MallID, biEvent, res);
                                    }
                                    else
                                    {
                                        await CustomReportTaskLogService.Value.LogError(mallId, ExMainMallName, business, $"ShopID异常，Row【{csvReader.Parser.Row}】，Raw【{csvReader.Parser.RawRecord}】。");
                                        continue;
                                    }

                                };
                            }
                        }
                        catch (Exception ex)
                        {
                            await CustomReportTaskLogService.Value.LogException(mallId, ExMainMallName, business, ex, $"销售数据处理失败");
                        }
                    }
                });
            }
            else
            {
                return new ContractModel.ResponseModel() { Code = 0, Message = $"【{business}】功能未配置" };
            }
            return new ContractModel.ResponseModel() { Code = 1 };
        }

        private sealed class OssBIEvent504002Map : CsvHelper.Configuration.ClassMap<McOpenAPI.McOpenAPI10ContractModel.BIEvent504002>
        {
            public OssBIEvent504002Map()
            {
                //AutoMap(System.Globalization.CultureInfo.InvariantCulture);
                Map(m => m.member_card_id).Name("member_card_id");
                Map(m => m.shop_id).Name("shop_id");
                Map(m => m.payment_amount).Convert(args =>
                {
                    string field = args.Row.GetField("payment_amount");
                    if (field.ToLower() == "null")
                    {
                        return null;
                    }
                    double.TryParse(field, out double value);
                    return value;
                });
                Map(m => m.time).Name("time");
            }

        }

        public async Task<Tuple<bool, string>> TestOSSDownload(long mallId, string path, Stream stream)
        {
            if (mallId == 0)
            {
                mallId = ExConfigMallID;
            }
            if (string.IsNullOrWhiteSpace(path))
            {
                DateTime now = DateTime.Now;
                path = $"joint_member/livat_label/ds={now.ToString("yyyyMMdd")}/{now.ToString("yyyyMMdd")}_test.txt";
            }
            var res = await AliyunOSSService.Value.DownloadFile(mallId, stream, path);
            return res;
        }
        public async Task<object> TestOSSUpload(long mallId)
        {
            if (mallId == 0)
            {
                mallId = ExConfigMallID;
            }
            DateTime now = DateTime.Now;
            using (var ms = new System.IO.MemoryStream())
            {
                var testData = Encoding.UTF8.GetBytes((now.ToString("yyyy-MM-dd HH:mm:ss.FFF")));
                ms.Write(testData, 0, testData.Length);
                var res = await AliyunOSSService.Value.UploadFile(mallId, ms, $"joint_member/livat_label/ds={now.ToString("yyyyMMdd")}/{now.ToString("yyyyMMdd")}_test.txt", "text/plain");
                return res;
            }
        }
    }
}
