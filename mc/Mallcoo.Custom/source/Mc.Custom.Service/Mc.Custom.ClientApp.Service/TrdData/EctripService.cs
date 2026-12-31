using Mc.Custom.Code;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.TrdData
{
    /// <summary>
    /// 鼎游
    /// </summary>
    public class EctripService
    {
        const string ExMallConfig_Ectrip = "Ectrip_App";

        const string TrdAnyMethod_Ectrip = "EctripInfoRequest";

        private EctripApp ectripApp { get; set; }

        public async Task<EctripApp> GetEctripApp(long mallId)
        {
            #region 本地调试
            //#if DEBUG
            //            ectripApp = new EctripApp
            //            {
            //                APICode = "",
            //                APIKey = "",
            //            };
            //#endif
            #endregion;
            if (ectripApp == null)
            {
                var res = await MallExtentionConfigService.GetMallExtentionConfigValue<EctripApp>(new ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
                {
                    MallID = mallId,
                    ConfigKey = ExMallConfig_Ectrip,
                });
                if (res.Item1)
                {
                    ectripApp = res.Item2;
                }
            }
            return ectripApp;
        }

        #region
        public class EctripApp
        {
            public string APICode { get; set; }
            public string APIKey { get; set; }
            public string Version { get; set; }
            public string MD5Key { get; set; }
        }

        interface IDateWithDate
        {
            string date { get; set; }
        }

        public class EctripRequest<T>
        {
            //public string method { get; set; }
            [JsonIgnore]
            public SignDataEntity SignData { get; set; } = new SignDataEntity();
            public string signData { get; set; }
            public T data { get; set; }
            public string sign { get; set; }
            public string securityType { get; set; }
            public class SignDataEntity
            {
                public string apiCode { get; set; }
                public string apiKey { get; set; }
                //时间戳-秒级
                public string timestamp { get; set; }
                public string version { get; set; }
            }
        }

        public class EctripResponse
        {
            /// <summary>
            /// base64编码
            /// </summary>
            public string data { get; set; }
        }
        public class EctripResponseData<T>
        {
            public string code { get; set; }
            public T data { get; set; }
            public string msg { get; set; }
        }

        public class BaseEctripRequest
        {
            /// <summary>
            /// 日期
            /// </summary>
            public string date { get; set; }
            /// <summary>
            /// 景区编码
            /// </summary>
            public string providerid { get; set; }
        }

        public class BaseResponseWithMallId
        {
            public long mall_id { get; set; }
        }

        /// <summary>
        /// 3.1 景区人数统计接口
        /// </summary>
        public class GetSaleInfoByHoursRequest : BaseEctripRequest
        {
            /// <summary>
            /// 日期
            /// </summary>
            public string date { get; set; }
            /// <summary>
            /// 小时
            /// </summary>
            public string time { get; set; } = "";
            /// <summary>
            /// 景区编码
            /// </summary>
            public string providerid { get; set; }
        }
        /// <summary>
        /// 3.1 景区人数统计接口
        /// </summary>
        public class GetSaleInfoByHoursResponse : BaseResponseWithMallId, IDateWithDate
        {
            /// <summary>
            /// 日期
            /// </summary>
            public string date { get; set; }
            /// <summary>
            /// 小时
            /// </summary>
            public string hours { get; set; }
            /// <summary>
            /// 小时内销售数量
            /// </summary>
            public decimal numb { get; set; }
            /// <summary>
            /// 景区名称
            /// </summary>
            public string szscenicname { get; set; }

        }
        /// <summary>
        /// 3.2 景区未来人数统计接口
        /// </summary>
        public class GetFutureInfoRequest
        {
            /// <summary>
            /// 日期（计算>日期）不包含日期
            /// </summary>
            public string date { get; set; }
            /// <summary>
            /// 截止日期
            /// </summary>
            public string enddate { get; set; } = "";
            /// <summary>
            /// 景区编码
            /// </summary>
            public string providerid { get; set; }
            /// <summary>
            /// 开始小时分钟(HH:mm)
            /// </summary>
            public string stime { get; set; } = "";
            /// <summary>
            /// 结束小时分钟(HH:mm)
            /// </summary>
            public string etime { get; set; } = "";
        }
        /// <summary>
        /// 3.2 景区未来人数统计接口
        /// </summary>
        public class GetFutureInfoResponse : BaseResponseWithMallId
        {
            /// <summary>
            /// 景区名称
            /// </summary>
            public string szscenicname { get; set; }
            /// <summary>
            /// 下单日期
            /// </summary>
            public string dtdate { get; set; }
            /// <summary>
            /// 小时内销售数量
            /// </summary>
            public decimal numb { get; set; }
            /// <summary>
            /// 小时
            /// </summary>
            public string hours { get; set; }
        }


        /// <summary>
        /// 3.5 景区当日检票统计接口
        /// </summary>
        public class GetSaleInfoByCheckRequest : BaseEctripRequest
        {
            /// <summary>
            /// 小时
            /// </summary>
            public string time { get; set; } = "";
        }
        /// <summary>
        /// 3.5 景区当日检票统计接口
        /// </summary>
        public class GetSaleInfoByCheckResponse : BaseResponseWithMallId, IDateWithDate
        {
            /// <summary>
            /// 日期（计算>日期）不包含日期
            /// </summary>
            public string date { get; set; }
            /// <summary>
            /// 景区名称
            /// </summary>
            public string szscenicname { get; set; }
            /// <summary>
            /// 小时
            /// </summary>
            public string hours { get; set; }
            /// <summary>
            /// 检票数量
            /// </summary>
            public decimal numb { get; set; }
        }

        /// <summary>
        /// 客单价
        /// </summary>
        public class GetConsumeInfoAndSaleInfoByCheckResponse : GetSaleInfoByCheckResponse
        {
            /// <summary>
            /// BI销售金额
            /// </summary>
            public decimal amount { get; set; }
            /// <summary>
            /// 客单价
            /// </summary>
            public decimal price { get; set; }
        }

        /// <summary>
        /// 3.15 景区当日出园人数
        /// </summary>
        public class GetOutInfoByCheckGateRequest : BaseEctripRequest
        {
            /// <summary>
            /// 小时
            /// </summary>
            public string time { get; set; } = "";
        }
        /// <summary>
        /// 3.15 景区当日出园人数
        /// </summary>
        public class GetOutInfoByCheckGateResponse : BaseResponseWithMallId
        {
            /// <summary>
            /// 景区名称
            /// </summary>
            public string szscenicname { get; set; }
            /// <summary>
            /// 园门名称
            /// </summary>
            public string szgardengatename { get; set; }
            /// <summary>
            /// 小时
            /// </summary>
            public string hours { get; set; }
            /// <summary>
            /// 出园人数
            /// </summary>
            public decimal numb { get; set; }
        }

        /// <summary>
        /// 3.17 游客来源
        /// </summary>
        public class QueryKydfenbuRequest : BaseEctripRequest
        {
            /// <summary>
            /// 格式：YYYY-MM-DD
            /// </summary>
            public string enddate { get; set; } = "";
            /// <summary>
            /// 1 根据有效期查询 空全年查询
            /// </summary>
            public string status { get; set; } = "";
        }
        /// <summary>
        /// 3.17 游客来源
        /// </summary>
        public class QueryKydfenbuResponse : BaseResponseWithMallId
        {
            /// <summary>
            /// 客源地
            /// </summary>
            public string name { get; set; }
            /// <summary>
            /// 数量
            /// </summary>
            public string numb { get; set; }
        }

        /// <summary>
        /// 3.18 游客男女比例
        /// </summary>
        public class QueryMyzjSetRequest : BaseEctripRequest
        {
            /// <summary>
            /// 格式：YYYY-MM-DD
            /// </summary>
            public string enddate { get; set; } = "";
            /// <summary>
            /// 1 根据有效期查询 空全年查询
            /// </summary>
            public string status { get; set; } = "";
        }
        /// <summary>
        /// 3.18 游客男女比例
        /// </summary>
        public class QueryMyzjSetResponse : BaseResponseWithMallId
        {
            /// <summary>
            /// 性别
            /// </summary>
            public string zset { get; set; }
            /// <summary>
            /// 数量
            /// </summary>
            public string numb { get; set; }
        }

        /// <summary>
        /// 3.19 游客年龄段统计
        /// </summary>
        public class QueryMyzjAgeRequest : BaseEctripRequest
        {
            /// <summary>
            /// 格式：YYYY-MM-DD
            /// </summary>
            public string enddate { get; set; } = "";
            /// <summary>
            /// 1 根据有效期查询 空全年查询
            /// </summary>
            public string status { get; set; } = "";
        }
        /// <summary>
        /// 3.19 游客年龄段统计
        /// </summary>
        public class QueryMyzjAgeResponse : BaseResponseWithMallId
        {
            public string name { get; set; }
            public string value { get; set; }
        }
        /// <summary>
        /// 3.12 系统运行门票销售收入
        /// </summary>
        public class GetSaleInfo12Request : BaseEctripRequest
        {
            
        }
        /// <summary>
        /// 3.12 系统运行门票销售收入
        /// </summary>
        public class GetSaleInfo12Response : BaseResponseWithMallId
        {
            /// <summary>
            /// 景区名称
            /// </summary>
            public string szscenicname { get; set; }
            /// <summary>
            /// 票种名称
            /// </summary>
            public string typename { get; set; }
            /// <summary>
            /// 金额
            /// </summary>
            public decimal amount { get; set; }
            /// <summary>
            /// 数量
            /// </summary>
            public decimal number { get; set; }
        }
        #endregion

        #region 业务接口

        /// <summary>
        /// 3.1 景区人数统计接口
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="request"></param>
        /// <param name="isMergeHours"></param>
        /// <returns></returns>
        public async Task<List<GetSaleInfoByHoursResponse>> GetSaleInfoByHours(long mallId, GetSaleInfoByHoursRequest request, bool isMergeHours = false)
        {
            //if (!date.HasValue)
            //{
            //    date = DateTime.Now.Date;
            //}
            //var request = new GetSaleInfoByHoursRequest()
            //{
            //    date = date.DateTimeToString(),
            //    time = "",
            //    providerid = pid,
            //};

            var res = await TrdAnyAsync<List<GetSaleInfoByHoursResponse>>(mallId, "getSaleInfoByHours", request);
            if (res.Item1 && res.Item2 != null)
            {
                var list = res.Item2;
                if (isMergeHours)
                {
                    return new List<GetSaleInfoByHoursResponse>()
                    {
                        new GetSaleInfoByHoursResponse()
                        {
                            numb = list.Sum(x=>x.numb),
                            szscenicname = list.FirstOrDefault()?.szscenicname,
                        }
                    };
                }
                else
                {
                    return list;
                }
            }
            return new List<GetSaleInfoByHoursResponse>();
        }
        /// <summary>
        /// 3.1 景区人数统计接口 - 多天 - 不含当日
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="date"></param>
        /// <param name="providerid"></param>
        /// <param name="days"></param>
        /// <param name="isMergeHours"></param>
        /// <returns></returns>
        public async Task<List<GetSaleInfoByHoursResponse>> GetSaleInfoByHoursManyDay(long mallId, DateTime date, string providerid = "", int days = 1, bool isMergeHours = false)
        {
            var datas = new List<GetSaleInfoByHoursResponse>();
            for (int i = 0; i < days; i += 5)
            {
                var tasks = new List<Task<(bool, List<GetSaleInfoByHoursResponse>, string, MVip.Contract.Model.ApiResult<MallCardHelper.Entity.HttpReturn>)>>();
                var taskList = new List<(string, Task<(bool, List<GetSaleInfoByHoursResponse>, string, MVip.Contract.Model.ApiResult<MallCardHelper.Entity.HttpReturn>)>)>();
                for (int j = 0; j < 5 && i + j < days; j++)
                {
                    var request = new GetSaleInfoByHoursRequest
                    {
                        //取前X天，不含date当天
                        date = date.AddDays((1 + i + j) - days).ToDateString(),
                        providerid = providerid,
                    };
                    var res = TrdAnyAsync<List<GetSaleInfoByHoursResponse>>(mallId, "getSaleInfoByHours", request);
                    tasks.Add(res);
                    taskList.Add((request.date, res));
                }
                await Task.WhenAll(tasks);
                foreach (var _res in taskList)
                {
                    if (_res.Item2.Result.Item1)
                    {
                        if (_res.Item2.Result.Item2 != null)
                        {
                            //合并小时数据
                            if (isMergeHours)
                            {
                                var dayRes = new GetSaleInfoByHoursResponse()
                                {
                                    date = _res.Item1,
                                    szscenicname = _res.Item2.Result.Item2.FirstOrDefault()?.szscenicname,
                                    numb = _res.Item2.Result.Item2.Sum(o => o.numb),
                                };
                                datas.Add(dayRes);
                            }
                            else
                            {
                                _res.Item2.Result.Item2.ForEach(item =>
                                {
                                    item.date = _res.Item1;
                                });
                                datas.AddRange(_res.Item2.Result.Item2.OrderBy(o => o.hours));
                            }
                        }
                    }
                }
            }
            return datas;
        }

        /// <summary>
        /// 3.2 景区未来人数统计接口
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="request"></param>
        /// <param name="isMergeHours"></param>
        /// <returns></returns>
        public async Task<List<GetFutureInfoResponse>> GetFutureInfo(long mallId, GetFutureInfoRequest request, bool isMergeHours = false)
        {
            var res = await TrdAnyAsync<List<GetFutureInfoResponse>>(mallId, "getFutureInfo", request);
            if (res.Item1 && res.Item2 != null)
            {
                if (isMergeHours)
                {
                    return new List<GetFutureInfoResponse>()
                    {
                        new GetFutureInfoResponse(){
                            numb = res.Item2.Sum(o=>o.numb),
                            szscenicname = res.Item2.FirstOrDefault()?.szscenicname,
                        }
                    };
                }
                return res.Item2;
            }
            return new List<GetFutureInfoResponse>();
        }

        /// <summary>
        /// 3.5 景区当日检票统计接口
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="request"></param>
        /// <param name="isMergeHours"></param>
        /// <returns></returns>
        public async Task<List<GetSaleInfoByCheckResponse>> GetSaleInfoByCheck(long mallId, GetSaleInfoByCheckRequest request, bool isMergeHours = false)
        {
            var res = await TrdAnyAsync<List<GetSaleInfoByCheckResponse>>(mallId, "getSaleInfoByCheck", request);
            if (res.Item1 && res.Item2 != null)
            {
                if (isMergeHours)
                {
                    return new List<GetSaleInfoByCheckResponse>()
                    {
                        new GetSaleInfoByCheckResponse(){
                            numb = res.Item2.Sum(o=>o.numb),
                            szscenicname = res.Item2.FirstOrDefault()?.szscenicname,
                        }
                    };
                }
                return res.Item2;
            }
            return new List<GetSaleInfoByCheckResponse>();
        }
        /// <summary>
        /// 3.5 景区当日检票统计接口 - 多天 
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="request"></param>
        /// <param name="days"></param>
        /// <param name="isMergeHours"></param>
        /// <returns></returns>
        public async Task<List<TGetSaleInfoByCheckResponse>> GetSaleInfoByCheckManyDay<TGetSaleInfoByCheckResponse>(long mallId, GetSaleInfoByCheckRequest request, int days = 1, bool isMergeHours = false)
            where TGetSaleInfoByCheckResponse : GetSaleInfoByCheckResponse, new()
        {
            DateTime date = DateTime.Parse(request.date);
            var datas = new List<TGetSaleInfoByCheckResponse>();
            for (int i = 0; i < days; i += 5)
            {
                var tasks = new List<Task<(bool, List<TGetSaleInfoByCheckResponse>, string, MVip.Contract.Model.ApiResult<MallCardHelper.Entity.HttpReturn>)>>();
                var taskList = new List<(string, Task<(bool, List<TGetSaleInfoByCheckResponse>, string, MVip.Contract.Model.ApiResult<MallCardHelper.Entity.HttpReturn>)>)>();
                for (int j = 0; j < 5 && i + j < days; j++)
                {
                    var _request = new GetSaleInfoByHoursRequest
                    {
                        //取前X天，不含date当天
                        date = date.AddDays((1 + i + j) - days).ToDateString(),
                        providerid = request.providerid,
                    };
                    var res = TrdAnyAsync<List<TGetSaleInfoByCheckResponse>>(mallId, "getSaleInfoByCheck", _request);
                    tasks.Add(res);
                    taskList.Add((_request.date, res));
                }
                await Task.WhenAll(tasks);
                foreach (var _res in taskList)
                {
                    if (_res.Item2.Result.Item1)
                    {
                        if (_res.Item2.Result.Item2 != null)
                        {
                            //合并小时数据
                            if (isMergeHours)
                            {
                                var dayRes = new TGetSaleInfoByCheckResponse()
                                {
                                    date = _res.Item1,
                                    szscenicname = _res.Item2.Result.Item2.FirstOrDefault()?.szscenicname,
                                    numb = _res.Item2.Result.Item2.Sum(o => o.numb),
                                };
                                datas.Add(dayRes);
                            }
                            else
                            {
                                _res.Item2.Result.Item2.ForEach(item =>
                                {
                                    item.date = _res.Item1;
                                });
                                datas.AddRange(_res.Item2.Result.Item2.OrderBy(o => o.hours));
                            }
                        }
                    }
                }
            }
            return datas;
        }


        /// <summary>
        /// 3.15 景区当日出园人数
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="request"></param>
        /// <param name="isMergeHours"></param>
        /// <returns></returns>
        public async Task<List<GetOutInfoByCheckGateResponse>> GetOutInfoByCheckGate(long mallId, GetOutInfoByCheckGateRequest request, bool isMergeHours = false)
        {
            var res = await TrdAnyAsync<List<GetOutInfoByCheckGateResponse>>(mallId, "getOutInfoByCheckGate", request);
            if (res.Item1 && res.Item2 != null)
            {
                if (isMergeHours)
                {
                    return new List<GetOutInfoByCheckGateResponse>()
                    {
                        new GetOutInfoByCheckGateResponse(){
                            numb = res.Item2.Sum(o=>o.numb),
                            szgardengatename = res.Item2.FirstOrDefault()?.szgardengatename,
                            szscenicname = res.Item2.FirstOrDefault()?.szscenicname,
                        }
                    };
                }
                return res.Item2;
            }
            return new List<GetOutInfoByCheckGateResponse>();
        }

        /// <summary>
        /// 3.17 游客来源
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<List<QueryKydfenbuResponse>> QueryKydfenbu(long mallId, QueryKydfenbuRequest request)
        {
            var res = await TrdAnyAsync<List<QueryKydfenbuResponse>>(mallId, "queryKydfenbu", request);
            if (res.Item1)
            {
                res.Item2.ForEach(item => item.mall_id = mallId);
                return res.Item2;
            }
            return new List<QueryKydfenbuResponse>();
        }

        /// <summary>
        /// 3.18 游客男女比例
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<List<QueryMyzjSetResponse>> QueryMyzjSet(long mallId, QueryMyzjSetRequest request)
        {
            var res = await TrdAnyAsync<List<QueryMyzjSetResponse>>(mallId, "queryMyzjSet", request);
            if (res.Item1 && res.Item2 != null)
            {
                return res.Item2;
            }
            return new List<QueryMyzjSetResponse>();
        }

        /// <summary>
        /// 3.19 游客年龄段统计
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<List<QueryMyzjAgeResponse>> QueryMyzjAge(long mallId, QueryMyzjAgeRequest request)
        {
            var res = await TrdAnyAsync<List<QueryMyzjAgeResponse>>(mallId, "queryMyzjAge", request);
            if (res.Item1 && res.Item2 != null)
            {
                return res.Item2;
            }
            return new List<QueryMyzjAgeResponse>();
        }

        /// <summary>
        /// 3.12 系统运行门票销售收入
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<List<GetSaleInfo12Response>> GetSaleInfo12(long mallId, GetSaleInfo12Request request)
        {
            var res = await TrdAnyAsync<List<GetSaleInfo12Response>>(mallId, "getSaleInfo12", request);
            if (res.Item1 && res.Item2 != null)
            {
                return res.Item2;
            }
            return new List<GetSaleInfo12Response>();
        }

        #endregion

        #region 签名及第三方接口调用
        /// <summary>
        /// 签名
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="mallId"></param>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<string> Sign<T>(long mallId, EctripRequest<T> request)
        {
            var app = await GetEctripApp(mallId);
            request.SignData.apiCode = app.APICode;
            request.SignData.apiKey = app.APIKey;
            request.SignData.version = app.Version;
            string signParam = $"apiCode={app.APICode}&apiKey={app.APIKey}&timestamp={request.SignData.timestamp}&version={request.SignData.version}";
            request.signData = signParam.Replace("&", "%26");
            signParam += app.MD5Key;
            string sign = EncryptHelper.MD5String(signParam, isLower: true);
            request.sign = sign;
            return sign;
        }

        /// <summary>
        /// 调用第三方接口
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="method"></param>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<(bool, T, string, MVip.Contract.Model.ApiResult<MallCardHelper.Entity.HttpReturn>)> TrdAnyAsync<T>(long mallId, string method, object request)
        {
            EctripRequest<object> trdRequest = new EctripRequest<object>();
            string timestamp = DateTime.Now.ToSeconds();
            trdRequest.securityType = "MD5";
            trdRequest.SignData.timestamp = timestamp;
            //trdRequest.signData = System.Net.WebUtility.UrlEncode(JsonConvert.SerializeObject(trdRequest.SignData));//.Base64Encode();
            trdRequest.data = JsonConvert.SerializeObject(request).Base64Encode();//.Replace("\"", "\\\"")
            await Sign(mallId, trdRequest);
            var anyRes = await MallCardHelper.MallCardOutSideHelper.AnyAsync(new MVip.Contract.Param.AnyParam()
            {
                MallID = mallId,
                Method = TrdAnyMethod_Ectrip,
                Args = new List<string>()
                {
                    method,
                    JsonConvert.SerializeObject(trdRequest),
                }
            });
            if (anyRes.Code == 1)
            {
                if (anyRes.Data.IsSuccess)
                {
                    var trdRes = JsonConvert.DeserializeObject<EctripResponse>(anyRes.Data.Response);
                    var trdResDataString = trdRes.data.Base64Decode();
                    var trdResData = JsonConvert.DeserializeObject<EctripResponseData<T>>(trdResDataString);
                    if (trdResData.code == "success")
                    {
                        return (true, trdResData.data, "", anyRes);
                    }
                    else
                    {
                        return (false, default(T), trdResData.msg, anyRes);

                    }
                }
                return (false, default(T), anyRes.Data.ExceptionMessage, anyRes);
            }
            return (false, default(T), anyRes.Message, anyRes);
        }

        #endregion
    }
}
