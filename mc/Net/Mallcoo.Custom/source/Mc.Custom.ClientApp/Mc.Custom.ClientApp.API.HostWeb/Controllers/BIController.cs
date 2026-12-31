using Mc.Custom.BIAPIClient;
using Mc.Custom.ClientApp.Service;
using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.ClientApp.Service.ContractModel.BI;
using Mc.Custom.Entity.BI;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Custom.ClientApp.API.HostCore.Controllers
{
    /// <summary>
    /// BI数据
    /// </summary>
    public class BIController : BaseApiController
    {
        private readonly Lazy<Service.BI.BIUserTagService> BIUserTagService = new Lazy<Service.BI.BIUserTagService>();

        /// <summary>
        /// 获取BI请求配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<BIRequestConfigResponse> GetBIRequestConfig(BIRequestConfigRequest request)
        {
            return await BIService.GetBIRequestConfigAsync(request);
        }

        /// <summary>
        /// 更新邀新数
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public Mc.Custom.ClientApp.Service.ContractModel.ResponseModel UpdateInviteCount(BaseRequest request)
        {
            new Task(async () =>
            {
                await BIService.UpdateInviteCount(request);
            }).Start();
            return new ResponseModel();
        }

        [HttpPost]
        public async Task<ResponseModel<string>> DevelopBIV2(JObject request)
        {
            string res;
            string action = request.Value<string>("action");
            string json = request.Value<string>("request");
            string sign = request.Value<string>("sign");
            var header = request["header"]?.ToObject<Dictionary<string, string>>() ?? null;
            long timestamp = request.Value<long>("timestamp");
            long now_timestamp = BIAPIClient.ApiEncryptSvc.GetTimeStamp() + 300;


            if (now_timestamp > timestamp && now_timestamp - timestamp < 600)
            {
                string now_sign = BIAPIClient.Common.DevelopAPISign(new { action, request = json, header, timestamp });
                if (sign == now_sign)
                {
                    var handler = new System.Net.Http.HttpClientHandler();
                    using (var http = new System.Net.Http.HttpClient(handler))
                    {
                        var content = new System.Net.Http.StringContent(json, Encoding.UTF8, "application/json");
                        if (header != null)
                        {
                            foreach (var item in header)
                            {
                                http.DefaultRequestHeaders.Add(item.Key, item.Value);
                            }
                        }
                        var response = await http.PostAsync(action, content);
                        //确保HTTP成功状态值
                        response.EnsureSuccessStatusCode();
                        res = await response.Content.ReadAsStringAsync();
                        return new ResponseModel<string>() { Code = 1, Data = res };
                    }
                }
            }
            return new ResponseModel<string>() { Code = 0, Data = "无效请求" };
        }
        [HttpPost]
        public async Task<ResponseModel<string>> DevelopBI(dynamic request)
        {
            string res;
            string action = request.action;
            string json = request.request;
            var handler = new System.Net.Http.HttpClientHandler();
            using (var http = new System.Net.Http.HttpClient(handler))
            {
                var content = new System.Net.Http.StringContent(json, Encoding.UTF8, "application/json");
                var response = await http.PostAsync(action, content);
                //确保HTTP成功状态值
                response.EnsureSuccessStatusCode();
                res = await response.Content.ReadAsStringAsync();
            }

            return new ResponseModel<string>() { Code = 1, Data = res };
        }

        #region BI用户标签
        [HttpPost]
        public async Task<ResponseModel<int>> ImportBIUserTagGroupAndValueByFile(dynamic request)
        {
            //var result = new ResponseModel<object>();
            string data = request.Data;
            var result = new ResponseModel<int>();
            List<BIUserTagGroup> resultData = new List<BIUserTagGroup>();
            using (var reader = new System.IO.StringReader(data))
            {
                var csvReader = new CsvHelper.CsvReader(reader, new CsvHelper.Configuration.CsvConfiguration(System.Globalization.CultureInfo.InvariantCulture)
                {
                    //HasHeaderRecord = false
                    IgnoreReferences = true,

                });
                Dictionary<string, long> tagDic = new Dictionary<string, long>();
                BIUserTagGroup prevTag = new BIUserTagGroup();
                while (csvReader.Read())
                {
                    csvReader.Context.RegisterClassMap<BIUserTagGroupMap>();
                    var tag = csvReader.GetRecord<BIUserTagGroup>();
                    //转换小写
                    if (string.IsNullOrWhiteSpace(tag.MallName))
                    {
                        tag.MallName = prevTag.MallName;
                    }
                    if (string.IsNullOrWhiteSpace(tag.Name))
                    {
                        tag.Name = prevTag.Name;
                    }
                    else
                    {
                        tag.Name = tag.Name.ToLower();
                    }
                    if (string.IsNullOrWhiteSpace(tag.Name_En))
                    {
                        tag.Name_En = prevTag.Name_En;
                    }
                    else
                    {
                        tag.Name_En = tag.Name_En.ToLower();
                    }
                    if (string.IsNullOrWhiteSpace(tag.Source))
                    {
                        tag.Source = prevTag.Source;
                    }
                    else
                    {
                        tag.Source = tag.Source.ToLower();
                    }
                    prevTag = tag;
                    resultData.Add(tag);

                    if (tag != null)
                    {
                        string parent = csvReader.GetField<string>("Parent");
                        if (string.IsNullOrWhiteSpace(parent))
                        {
                            parent = tag.Name;
                        }
                        if (tagDic.ContainsKey(parent))
                        {
                            tag.PId = tagDic[parent];
                        }
                        if (string.IsNullOrWhiteSpace(tag.Value))
                        {
                            await BIUserTagService.Value.AddTagGroupAsync(tag);
                            tagDic[tag.Name] = tag.ID;
                        }
                        else
                        {
                            await BIUserTagService.Value.AddTagGroupAndValueAsync(tag);
                        }
                        result.Data++;
                    }
                }

            }
            result.Code = result.Data == 0 ? 0 : 1;
            //result.Data = resultData;
            return result;
        }
        [HttpPost]
        public async Task<ResponseModel<int>> ImportBIUserTagGroupAndValue(dynamic request)
        {
            var result = new ResponseModel<int>();
            long mallId = request.MallID;
            string data = request.Data;
            using (var reader = new System.IO.StringReader(data))
            {
                var csvReader = new CsvHelper.CsvReader(reader, new CsvHelper.Configuration.CsvConfiguration(System.Globalization.CultureInfo.InvariantCulture)
                {
                    //HasHeaderRecord = false
                    IgnoreReferences = true,

                });
                Dictionary<string, long> tagDic = new Dictionary<string, long>();
                while (csvReader.Read())
                {
                    csvReader.Context.RegisterClassMap<BIUserTagGroupMap>();
                    var tag = csvReader.GetRecord<BIUserTagGroup>();
                    tag.MallID = mallId;
                    //转换小写
                    tag.Name = tag.Name.ToLower();
                    tag.Name_En = tag.Name_En.ToLower();
                    tag.Source = tag.Source.ToLower();
                    if (tag != null)
                    {
                        string parent = csvReader.GetField<string>("Parent");
                        if (string.IsNullOrWhiteSpace(parent))
                        {
                            parent = tag.Name;
                        }
                        if (tagDic.ContainsKey(parent))
                        {
                            tag.PId = tagDic[parent];
                        }
                        if (string.IsNullOrWhiteSpace(tag.Value))
                        {
                            await BIUserTagService.Value.AddTagGroupAsync(tag);
                            tagDic[tag.Name] = tag.ID;
                        }
                        else
                        {
                            await BIUserTagService.Value.AddTagGroupAndValueAsync(tag);
                        }
                        result.Data++;
                    }
                }

            }
            result.Code = result.Data == 0 ? 0 : 1;
            return result;
        }
        [HttpGet]
        public async Task<ResponseModel<List<BIUserTagGroup>>> GetBIUserTagGroupList(long mallId)
        {
            return new ResponseModel<List<BIUserTagGroup>>() { Data = await BIUserTagService.Value.GetTagGroupListAsync(mallId) };
        }
        [HttpGet]
        public async Task<ResponseModel<List<BIUserTagGroup>>> GetBIUserTagGroupValueList(long mallId)
        {
            return new ResponseModel<List<BIUserTagGroup>>() { Data = await BIUserTagService.Value.GetTagGroupValueListAsync(mallId) };
        }

        [HttpGet]
        public async Task<ResponseModel<object>> GetBIUserTagGroupDic(long mallId)
        {
            return new ResponseModel<object>() { Data = await BIUserTagService.Value.GetTagGroupDicByGroupNameKeyAsync(mallId) };
        }
        private sealed class BIUserTagGroupMap : CsvHelper.Configuration.ClassMap<BIUserTagGroup>
        {
            public BIUserTagGroupMap()
            {
                //AutoMap(System.Globalization.CultureInfo.InvariantCulture);
                //Map(m => m.ID).Ignore();
                Map(m => m.MallID).Name("MallID");
                Map(m => m.MallName).Name("MallName");
                //Map(m => m.PId).Ignore();
                //Map(m => m.IsValue).Ignore();
                //Map(m => m.IsTagGroup).Ignore();
                Map(m => m.Name).Name("Name");
                Map(m => m.Name_En).Name("Name_En");
                Map(m => m.Value).Name("Value");
                Map(m => m.Source).Name("Source");
                //Map(m => m.Parent).Name("Parent");
            }
        }

        #endregion

        #region BI定制接口
        /// <summary>
        /// 获取周同比数据
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="key"></param>
        /// <param name="date"></param>
        /// <param name="cache"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<object> GetWeekOnWeek(long mallId, string key, DateTime? date = null, int cache = 30)
        {
            if (!date.HasValue)
            {
                date = DateTime.Now;
            }
            //使用缓存
            string redisKey = $"Custom_{mallId}_BI_{nameof(GetWeekOnWeek)}_{key}_{date.Value.ToString("yyyyMMdd")}";
            var result = await RedisServiceClient.CacheInstance.TryGetByJsonAsync(redisKey, async () =>
            {
                var biRequest = await BIService.GetBIRequest(mallId, key);
                biRequest.SetTime(date.Value);
                var biRequest2 = await BIService.GetBIRequest(mallId, key);
                biRequest2.SetTime(date.Value.AddDays(-7));
                var tasks = new List<Task>();
                var biResponse = BIService.BIAPI_New<JObject>(biRequest);
                tasks.Add(biResponse);
                var biResponse2 = BIService.BIAPI_New<JObject>(biRequest2);
                tasks.Add(biResponse2);
                await Task.WhenAll(tasks);
                var res = new List<JObject>();
                for (int i = 0; i < biResponse.Result.Count; i++)
                {
                    var item = biResponse.Result[i];
                    foreach (var property in item.Properties().ToList())
                    {
                        if (property.Value.Type == JTokenType.Integer || property.Value.Type == JTokenType.Float)
                        {
                            var wowName = property.Name + "_weekonweek";
                            var wowValue = wowName + "_value";
                            var v1 = item.Value<double>(property.Name);
                            if (biResponse2.Result.Count > i)
                            {
                                var v2 = biResponse2.Result[i].Value<double>(property.Name);
                                if (v2 != 0)
                                {
                                    item[wowName] = (v1 / v2 - 1).ToString("P2");
                                    item[wowValue] = v2;
                                    continue;
                                }
                            }
                            item[wowName] = "100%";
                            item[wowValue] = "0";
                        }
                    }
                    item["mall_id"] = mallId;
                    res.Add(item);
                }
                return res;
            }, cache);
            return result;
        }

        /// <summary>
        /// 获取月同比数据
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="key"></param>
        /// <param name="date"></param>
        /// <param name="cache"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<object> GetMTD(long mallId, string key, DateTime? date = null, int cache = 30)
        {
            if (!date.HasValue)
            {
                date = DateTime.Now;
            }
            //使用缓存
            string redisKey = $"Custom_{mallId}_BI_{nameof(GetMTD)}_{key}_{date.Value.ToString("yyyyMM01")}_{date.Value.ToString("yyyyMMdd")}";

            var result = await RedisServiceClient.CacheInstance.TryGetByJsonAsync(redisKey, async () =>
            {
                var biRequest = await BIService.GetBIRequest(mallId, key);
                biRequest.StartDate = date.Value.ToString("yyyy-MM-01");
                biRequest.EndDate = date.Value.ToString("yyyy-MM-dd");
                var biRequest2 = await BIService.GetBIRequest(mallId, key);
                biRequest2.StartDate = date.Value.AddMonths(-1).ToString("yyyy-MM-01");
                biRequest2.EndDate = date.Value.AddMonths(-1).ToString("yyyy-MM-dd");
                var tasks = new List<Task>();
                var biResponse = BIService.BIAPI_New<JObject>(biRequest);
                tasks.Add(biResponse);
                var biResponse2 = BIService.BIAPI_New<JObject>(biRequest2);
                tasks.Add(biResponse2);
                await Task.WhenAll(tasks);
                var res = new List<JObject>();
                for (int i = 0; i < biResponse.Result.Count; i++)
                {
                    var item = biResponse.Result[i];
                    foreach (var property in item.Properties().ToList())
                    {
                        if (property.Value.Type == JTokenType.Integer || property.Value.Type == JTokenType.Float)
                        {
                            var wowName = property.Name + "_mtd";
                            var wowValue = wowName + "_value";
                            var v1 = item.Value<double>(property.Name);
                            if (biResponse2.Result.Count > i)
                            {
                                var v2 = biResponse2.Result[i].Value<double>(property.Name);
                                if (v2 != 0)
                                {
                                    item[wowName] = (v1 / v2 - 1).ToString("P2");
                                    item[wowValue] = v2;
                                    continue;
                                }
                            }
                            item[wowName] = "100%";
                            item[wowValue] = "0";
                        }
                    }
                    item["mall_id"] = mallId;
                    res.Add(item);
                }
                return res;
            }, cache);
            return result;
        }

        /// <summary>
        /// 获取周同比数据
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="key"></param>
        /// <param name="date"></param>
        /// <param name="cache"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<object> GetWeekOnWeekByHour(long mallId, string key, DateTime? date = null, int cache = 10)
        {
            if (!date.HasValue)
            {
                date = DateTime.Now;
            }
            //使用缓存
            string redisKey = $"Custom_{mallId}_BI_{nameof(GetWeekOnWeekByHour)}_{key}_{date.Value.ToString("yyyyMMdd")}";
            var result = await RedisServiceClient.CacheInstance.TryGetByJsonAsync(redisKey, async () =>
            {
                var biRequest = await BIService.GetBIRequest(mallId, key);
                biRequest.SetTime(date.Value);
                var biRequest2 = await BIService.GetBIRequest(mallId, key);
                biRequest2.SetTime(date.Value.AddDays(-7));
                var tasks = new List<Task>();
                var biResponse = BIService.BIAPI_New<JObject>(biRequest);
                tasks.Add(biResponse);
                var biResponse2 = BIService.BIAPI_New<JObject>(biRequest2);
                tasks.Add(biResponse2);
                await Task.WhenAll(tasks);
                var res = new List<JObject>();
                int dateHour = date.Value.Hour;
                JObject resItem = new JObject();
                resItem["day_dim"] = date.Value.ToString("yyyy-MM-dd");
                res.Add(resItem);
                for (int i = 0; i < biResponse.Result.Count; i++)
                {
                    var item = biResponse.Result[i];
                    var itemEventDate = item.GetValue("day_dim").Value<DateTime>();
                    //dateHour = Math.Max(dateHour, itemEventDate.Hour);
                    foreach (var property in item.Properties().ToList())
                    {
                        if (property.Value.Type == JTokenType.Integer || property.Value.Type == JTokenType.Float)
                        {
                            var v1 = item.Value<double>(property.Name);
                            resItem[property.Name] = v1 + resItem.Value<double>(property.Name);
                        }
                    }
                }
                for (int i = 0; i < biResponse2.Result.Count; i++)
                {
                    var item = biResponse2.Result[i];
                    var itemEventDate = item.GetValue("day_dim").Value<DateTime>();
                    if (itemEventDate.DayOfWeek == date.Value.DayOfWeek && itemEventDate.Hour > dateHour)
                    {
                        continue;
                    }
                    foreach (var property in item.Properties().ToList())
                    {
                        if (property.Value.Type == JTokenType.Integer || property.Value.Type == JTokenType.Float)
                        {
                            var wowName = property.Name + "_weekonweek";
                            var wowValue = wowName + "_value";
                            var v2 = item.Value<double>(property.Name);
                            resItem[wowValue] = v2 + resItem.Value<double>(wowValue);
                        }
                    }
                }
                foreach (var property in resItem.Properties().ToList())
                {
                    if (!property.Name.EndsWith("_weekonweek_value"))
                    {
                        if (property.Value.Type == JTokenType.Integer || property.Value.Type == JTokenType.Float)
                        {
                            var wowName = property.Name + "_weekonweek";
                            var wowValue = wowName + "_value";
                            var v1 = resItem.Value<double>(property.Name);
                            var v2 = resItem.Value<double>(wowValue);
                            if (v2 != 0)
                            {
                                resItem[wowName] = (v1 / v2 - 1).ToString("P2");
                            }
                            else
                            {
                                resItem[wowName] = "100%";
                            }
                        }
                    }
                }
                resItem["mall_id"] = mallId;
                return res;
            }, cache);
            return result;
        }

        /// <summary>
        /// 获取月同比数据
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="key"></param>
        /// <param name="date"></param>
        /// <param name="cache"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<object> GetMTDByHour(long mallId, string key, DateTime? date = null, int cache = 10)
        {
            if (!date.HasValue)
            {
                date = DateTime.Now;
            }
            //使用缓存
            string redisKey = $"Custom_{mallId}_BI_{nameof(GetMTDByHour)}_{key}_{date.Value.ToString("yyyyMM01")}_{date.Value.ToString("yyyyMMdd")}";

            var result = await RedisServiceClient.CacheInstance.TryGetByJsonAsync(redisKey, async () =>
            {
                var biRequest = await BIService.GetBIRequest(mallId, key);
                biRequest.StartDate = date.Value.ToString("yyyy-MM-01");
                biRequest.EndDate = date.Value.ToString("yyyy-MM-dd");
                var biRequest2 = await BIService.GetBIRequest(mallId, key);
                biRequest2.StartDate = date.Value.AddMonths(-1).ToString("yyyy-MM-01");
                biRequest2.EndDate = date.Value.AddMonths(-1).ToString("yyyy-MM-dd");
                var tasks = new List<Task>();
                var biResponse = BIService.BIAPI_New<JObject>(biRequest);
                tasks.Add(biResponse);
                var biResponse2 = BIService.BIAPI_New<JObject>(biRequest2);
                tasks.Add(biResponse2);
                await Task.WhenAll(tasks);
                var res = new List<JObject>();
                int dateHour = date.Value.Hour;
                JObject resItem = new JObject();
                resItem["day_dim"] = date.Value.ToString("yyyy-MM-dd");
                res.Add(resItem);
                for (int i = 0; i < biResponse.Result.Count; i++)
                {
                    var item = biResponse.Result[i];
                    var itemEventDate = item.GetValue("day_dim").Value<DateTime>();
                    //dateHour = Math.Max(dateHour, itemEventDate.Hour);
                    foreach (var property in item.Properties().ToList())
                    {
                        if (property.Value.Type == JTokenType.Integer || property.Value.Type == JTokenType.Float)
                        {
                            var v1 = item.Value<double>(property.Name);
                            resItem[property.Name] = v1 + resItem.Value<double>(property.Name);
                        }
                    }
                }
                for (int i = 0; i < biResponse2.Result.Count; i++)
                {
                    var item = biResponse2.Result[i];
                    var itemEventDate = item.GetValue("day_dim").Value<DateTime>();
                    if (itemEventDate.Day == date.Value.Day && itemEventDate.Hour > dateHour)
                    {
                        continue;
                    }
                    foreach (var property in item.Properties().ToList())
                    {
                        if (property.Value.Type == JTokenType.Integer || property.Value.Type == JTokenType.Float)
                        {
                            var wowName = property.Name + "_mtd";
                            var wowValue = wowName + "_value";
                            var v2 = item.Value<double>(property.Name);
                            resItem[wowValue] = v2 + resItem.Value<double>(wowValue);
                        }
                    }
                }
                foreach (var property in resItem.Properties().ToList())
                {
                    if (!property.Name.EndsWith("_mtd_value"))
                    {
                        if (property.Value.Type == JTokenType.Integer || property.Value.Type == JTokenType.Float)
                        {
                            var wowName = property.Name + "_mtd";
                            var wowValue = wowName + "_value";
                            var v1 = resItem.Value<double>(property.Name);
                            var v2 = resItem.Value<double>(wowValue);
                            if (v2 != 0)
                            {
                                resItem[wowName] = (v1 / v2 - 1).ToString("P2");
                            }
                            else
                            {
                                resItem[wowName] = "100%";
                            }
                        }
                    }
                }
                resItem["mall_id"] = mallId;
                return res;
            }, cache);
            return result;
        }

        /// <summary>
        /// 按时间段获取数据
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="key"></param>
        /// <param name="startDate"></param>
        /// <param name="endDate"></param>
        /// <param name="appendNO">添加序号</param>
        /// <returns></returns>
        [HttpGet]
        public async Task<object> GetByDate(long mallId, string key, DateTime? startDate = null, DateTime? endDate = null, bool? appendNO = false)
        {
            if (!startDate.HasValue)
            {
                startDate = DateTime.Now.AddDays(-1);
            }
            if (!endDate.HasValue)
            {
                endDate = DateTime.Now;
            }
            var biRequest = await BIService.GetBIRequest(mallId, key);
            biRequest.StartDate = startDate.Value.ToString("yyyy-MM-dd");
            biRequest.EndDate = endDate.Value.ToString("yyyy-MM-dd");
            var biResponse = await BIService.BIAPI_New<JObject>(biRequest);
            for (int i = 0; i < biResponse.Count; i++)
            {
                var item = biResponse[i];
                item["mall_id"] = mallId;
                if (appendNO == true)
                {
                    item["no"] = i + 1;
                }
            }
            return biResponse;
        }

        /// <summary>
        /// 获取指定日期到昨日的数据
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="key"></param>
        /// <param name="startDate"></param>
        /// <param name="days"></param>
        /// <param name="appendNO">添加序号</param>
        /// <returns></returns>
        [HttpGet]
        public async Task<object> GetToYesterday(long mallId, string key, DateTime? startDate = null, int? days = 1, bool? appendNO = false)
        {
            if (days < 1)
            {
                days = 1;
            }
            if (!startDate.HasValue)
            {
                startDate = DateTime.Now.Date;
            }
            startDate = startDate.Value.AddDays(0 - days.Value);
            DateTime endDate = DateTime.Now.Date.AddDays(-1);
            var res = await GetByDate(mallId, key, startDate, endDate, appendNO);

            return res;
        }

        /// <summary>
        /// BI双接口组合 - 仅单数值加减乘除
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="key"></param>
        /// <param name="elements"></param>
        /// <param name="types"></param>
        /// <param name="startDate"></param>
        /// <param name="days"></param>
        /// <param name="decimals"></param>
        /// <param name="rate"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<object> GetToYesterdayMultiElementCombo(long mallId, string key, string elements, string types, DateTime? startDate = null, int days = 1, int? decimals = 0, decimal? rate = 1)
        {
            var res = new List<object>();
            if (string.IsNullOrWhiteSpace(key))
            {
                return res;
            }
            if (days < 1)
            {
                days = 1;
            }
            if (!startDate.HasValue)
            {
                startDate = DateTime.Now.Date;
            }
            startDate = startDate.Value.AddDays(0 - days);
            DateTime endDate = DateTime.Now.AddDays(-1);
            var elementArray = elements.Split(',');
            if (elementArray.Length < 2)
            {
                return res;
            }
            var typeArray = types.Split(',');
            if (typeArray.Length < 1 || typeArray.Length < (elementArray.Length - 1))
            {
                return res;
            }
            if (!decimals.HasValue)
            {
                decimals = 0;
            }
            if (!rate.HasValue)
            {
                rate = 1;
            }
            //获取BI数据
            var biRequest = await BIService.GetBIRequest(mallId, key);
            biRequest.StartDate = startDate.Value.ToString("yyyy-MM-dd");
            biRequest.EndDate = endDate.ToString("yyyy-MM-dd");
            var biResponse = await BIService.BIAPI_New<JObject>(biRequest);


            Func<string, decimal, decimal, decimal> func = (method, a, b) =>
            {
                decimal _res;
                switch (method)
                {
                    case "add":
                        _res = a + b;
                        break;
                    case "subtract":
                        _res = a - b;
                        break;
                    case "multiply":
                        _res = a * b;
                        break;
                    case "rate":
                    case "divisor":
                    case "percentage":
                        if (b == 0)
                        {
                            _res = 0;
                        }
                        else
                        {
                            _res = a / b;
                        }
                        break;
                    default:
                        _res = 0;
                        break;
                }
                return _res;
            };

            foreach (var item in biResponse)
            {
                if (item != null)
                {
                    if (item.ContainsKey(elementArray[0]))
                    {
                        decimal a = item.Value<decimal>(elementArray[0]);
                        for (int i = 1; i < elementArray.Length; i++)
                        {
                            var type = typeArray[i - 1];
                            if (item.ContainsKey(elementArray[i]))
                            {
                                decimal b = item.Value<decimal>(elementArray[i]);
                                a = func(type, a, b);
                            }
                        }
                        if (typeArray.Last() == "percentage")
                        {
                            item["comboValue"] = a.ToString($"p{decimals.Value}");
                        }
                        else
                        {
                            if (decimals.Value == 0)
                            {
                                item["comboValue"] = (long)Math.Round(a, MidpointRounding.AwayFromZero);
                            }
                            else
                            {
                                item["comboValue"] = Math.Round(a, decimals.Value, MidpointRounding.AwayFromZero);
                            }
                        }
                    }
                }
                item["mall_id"] = mallId;
                res.Add(item);
            }
            return res;
        }
        #endregion

        #region BI测试接口

#if DEBUG
        [HttpGet]
        public async Task<object> DevelopGetBITable(long mallId, string key, DateTime? date = null)
        {
            if (!date.HasValue)
            {
                date = DateTime.Now.AddDays(-1);
            }
            var res = await Custom.BIAPIClient.APIClient.GetInstance.GetBIAPITable<object>(mallId, key, date, date);

            return res;
        }
#endif
        #endregion
    }
}
