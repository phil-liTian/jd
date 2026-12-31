using Mc.Park.Entity;
using Mc.Park.Enum;
using MongoDB.Driver.Builders;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

using Raven.Message.Kafka.Abstract;
using Mc.Park.BaseRepository;
using Mc.Park.Service.Repository;
using Mc.Park.Cache;
using Mc.CacheEntity;
using Mc.Mall.Code;
using Microsoft.Extensions.Hosting;
using Raven.Rpc.Tracing;

namespace Mc.Park.ThirdParty.Util
{
    /// <summary>
    /// 交互服务代理类
    /// </summary>
    public class ParkServiceProxy
    {
        /// <summary>
        /// 交互
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="method"></param>
        /// <param name="requestObjs"></param>
        /// <param name="type">付费|1</param>
        /// <param name="err"></param>
        /// <returns></returns>
        public static async Task<ResponseModel<ParkExternCall>> Interact(long mallID, string method, int type, List<string> requestObjs, byte[] postBuf = null, bool isProduct = false, InterfaceConfig config = null, MethodConfig methodConfig = null, string postData = null, long pid = 0)
        {
            ResponseModel<ParkExternCall> res = new ResponseModel<ParkExternCall>();

            try
            {
                res.Data = await Request(mallID, pid, method, type: type, requestObjs: requestObjs, postBuf: postBuf, isProduct: isProduct, config: config, methodConfig: methodConfig, postData: postData);
            }
            catch (Exception e)
            {
                res.Message = e.Message;
                res.Data = new ParkExternCall();
                res.Data.Exceptions = Newtonsoft.Json.JsonConvert.SerializeObject(e);
                res.Data.ExCode = Code.CodeEnum.HttpExcuteError.GetValue();
                res.Data.ExMessage = e.Message;
                res.Data.IsSuccess = false;
            }
            finally
            {
                res.Code = res.Data.ExCode == 0 ? 1 : res.Data.ExCode;
            }

            return res;
        }

        /// <summary>
        /// 交互
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="method"></param>
        /// <param name="requestObjs"></param>
        /// <param name="type">付费|1</param>
        /// <param name="err"></param>
        /// <returns></returns>
        public static async Task<ResponseModel<ParkExternCall>> Interact(long mallID, string method, string url, string body, string contentType, string httpMethod = "GET", string memo = "", byte[] postBuf = null)
        {
            ResponseModel<ParkExternCall> res = new ResponseModel<ParkExternCall>();
            try
            {
                res.Data = await Request(mallID, method, url, body, contentType, httpMethod, memo, postBuf);
            }
            catch (Exception e)
            {
                res.Message = e.Message;
                res.Data = new ParkExternCall();
                res.Data.Exceptions = Newtonsoft.Json.JsonConvert.SerializeObject(e);
                res.Data.ExCode = Code.CodeEnum.HttpExcuteError.GetValue();
                res.Data.ExMessage = e.Message;
                res.Data.IsSuccess = false;
            }
            finally
            {
                res.Code = res.Data.ExCode == 0 ? 1 : res.Data.ExCode;
            }

            return res;
        }


        /// <summary>
        /// 交互
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="method"></param>
        /// <param name="requestObjs"></param>
        /// <param name="type">付费|1</param>
        /// <param name="err"></param>
        /// <returns></returns>
        public static async Task<ResponseModel<ParkExternCall>> InteractWithTimeOut(long mallID, string method, string url, string body, string contentType, string httpMethod = "GET", int TimeOut = 6000)
        {
            ResponseModel<ParkExternCall> res = new ResponseModel<ParkExternCall>();
            try
            {
                res.Data = await Request(mallID, method, url, body, contentType, httpMethod, "", null, "", TimeOut);
            }
            catch (Exception e)
            {
                res.Message = e.Message;
                res.Data = new ParkExternCall();
                res.Data.Exceptions = Newtonsoft.Json.JsonConvert.SerializeObject(e);
                res.Data.ExCode = Code.CodeEnum.HttpExcuteError.GetValue();
                res.Data.ExMessage = e.Message;
                res.Data.IsSuccess = false;
            }
            finally
            {
                res.Code = res.Data.ExCode == 0 ? 1 : res.Data.ExCode;
            }

            return res;
        }

        #region RequestWithHeaders海康
        public static async Task<ParkExternCall> RequestWithHeaders(long mallID, string method, string url, string body, string contentType, string httpMethod = "GET", string memo = "", byte[] postBuf = null
           , Dictionary<string, string> header = null, int TimeOut = 6000, string postData = "", string accept = "", bool logHeader = false)
        {
            var result = new ParkExternCall();
            result.MallID = mallID;
            result.Method = method;
            result.StartTime = DateTime.Now.ToString();

            try
            {
                // 构造Http头
                HttpHelper httpHelper = new HttpHelper();
                HttpItem httpItem = new HttpItem();
                httpItem.URL = url;
                httpItem.ContentType = contentType;
                httpItem.Timeout = TimeOut;
                httpItem.Encoding = Encoding.UTF8;
                httpItem.PostEncoding = httpItem.Encoding;


                if (header != null && header.Count > 0)
                {
                    try
                    {
                        foreach (var headerKey in header.Keys)
                        {
                            httpItem.Header.Add(string.Concat(headerKey, ":", header[headerKey]));
                        }
                    }
                    catch
                    {
                        throw new CustomException(Code.CodeEnum.CustomHeaderError.GetValue(), Code.CodeEnum.CustomHeaderError.GetDesc());
                    }
                }


                if (httpMethod == "GET")
                {
                    httpItem.Method = "GET";
                }
                else
                {
                    httpItem.Method = "POST";
                    httpItem.Postdata = body;
                    if (postBuf != null && postBuf.Length > 0)
                    {
                        httpItem.PostDataType = PostDataType.Byte;
                        httpItem.PostdataByte = postBuf;
                    }
                }
                /* if (!string.IsNullOrEmpty(contentType))
                 {
                     httpItem.Header.Add(string.Concat("Content-Type", ":", contentType));
                 }*/
                if (!string.IsNullOrEmpty(accept))
                {
                    httpItem.Header.Add(string.Concat("Accept", ":", accept));
                }
                Stopwatch sw = new Stopwatch();
                // http请求
                sw.Start();
                HttpResult response = httpHelper.GetHtml(httpItem);
                sw.Stop();

                // 构建返回对象
                result.Url = httpItem.URL;
                result.RequestType = httpItem.Method;
                result.InterfaceType = "车场";
                result.Request = httpItem.Postdata;
                result.Header = string.IsNullOrWhiteSpace(httpItem.UserAgent) ? httpItem.Header.ToString() : string.Concat(httpItem.Header.ToString(), httpItem.UserAgent);
                result.Response = response.IsException ? "" : response.Html;
                result.ResContentType = response.Header == null ? "" : (string.IsNullOrEmpty(response.Header["Content-Type"]) ? "" : response.Header["Content-Type"]);
                result.IsTimeout = (response.Html == "请求被中止: 操作超时。" || response.Html.IndexOf("操作超时") > -1 || response.Html.IndexOf("超时") > -1);
                result.IsSuccess = response.StatusCode == System.Net.HttpStatusCode.OK;
                result.Memo = memo;
                result.Mills = sw.ElapsedMilliseconds;
                if (logHeader)
                {
                    try
                    {
                        if (response.Header != null && response.Header.Count > 0)
                        {
                            StringBuilder sbH = new StringBuilder();
                            foreach (var headerKey in response.Header.Keys)
                            {
                                sbH.Append(string.Concat(headerKey, ":", response.Header[headerKey.ToString()], ";"));
                            }
                            postData += "|【ResHeader】" + sbH.ToString();
                        }
                    }
                    catch (Exception)
                    {
                    }
                }
            }
            catch (CustomException ex)
            {
                result.Exceptions = Newtonsoft.Json.JsonConvert.SerializeObject(ex);
                result.ExCode = ex.ErrorCode;
                result.ExMessage = ex.Message;
                result.IsSuccess = false;
            }
            catch (Exception ex)
            {
                result.Exceptions = Newtonsoft.Json.JsonConvert.SerializeObject(ex);
                result.ExCode = Code.CodeEnum.HttpExcuteError.GetValue();
                result.ExMessage = ex.Message;
                result.IsSuccess = false;
            }
            finally
            {
                if (logHeader)
                {
                    if (header != null && header.Count > 0)
                    {
                        try
                        {
                            StringBuilder sbH = new StringBuilder();
                            foreach (var headerKey in header.Keys)
                            {
                                sbH.Append(string.Concat(headerKey, ":", header[headerKey], ";"));
                            }
                            postData += "|" + sbH.ToString();
                        }
                        catch
                        {
                        }
                    }
                }
                if (!"".Equals(postData))
                    result.Request = $"{result.Request} {postData}";
                // 记下日志
                result.EndTime = DateTime.Now.ToString();
                result.CreateTime = DateTime.Now;
                if (result.Mills > 0)
                {
                    await parkExternCallRepo.InsertAsync(result);

                    //此处再增加一个写入kafka队列中的数据，以后就不用存数据库，直接走kafka到ES，直接查ES的数据
                    WriteKafka(result, Util.Config.EnvironmentType == "2" ? true : false);
                }
            }

            return result;
        }

        #endregion

        public static async Task<ParkExternCall> Request(long mallID, string method, string url, string body, string contentType, string httpMethod = "GET", string memo = "", byte[] postBuf = null
            , string Headers = "", int TimeOut = 6000, string postData = "")
        {
            var result = new ParkExternCall();
            result.MallID = mallID;
            result.Method = method;
            result.StartTime = DateTime.Now.ToString();

            try
            {
                // 构造Http头
                HttpHelper httpHelper = new HttpHelper();
                HttpItem httpItem = new HttpItem();
                httpItem.URL = url;
                httpItem.ContentType = contentType;
                httpItem.Timeout = TimeOut;
                httpItem.Encoding = Encoding.UTF8;
                httpItem.PostEncoding = httpItem.Encoding;


                if (!string.IsNullOrWhiteSpace(Headers))
                {
                    try
                    {
                        var match = PreReg.Matches(Headers)[0];
                        var headers = match.Value.Split(',');
                        foreach (var headerItem in headers)
                        {
                            httpItem.Header.Add(headerItem);
                        }
                    }
                    catch
                    {
                        throw new CustomException(Code.CodeEnum.CustomHeaderError.GetValue(), Code.CodeEnum.CustomHeaderError.GetDesc());
                    }
                }


                if (httpMethod == "GET")
                {
                    httpItem.Method = "GET";
                }
                else
                {
                    httpItem.Method = "POST";
                    httpItem.Postdata = body;
                    if (postBuf != null && postBuf.Length > 0)
                    {
                        httpItem.PostDataType = PostDataType.Byte;
                        httpItem.PostdataByte = postBuf;
                    }
                }
                Stopwatch sw = new Stopwatch();
                // http请求
                sw.Start();
                HttpResult response = httpHelper.GetHtml(httpItem);
                sw.Stop();

                // 构建返回对象
                result.Url = httpItem.URL;
                result.RequestType = httpItem.Method;
                result.InterfaceType = "车场";
                result.Request = httpItem.Postdata;
                result.Header = string.IsNullOrWhiteSpace(httpItem.UserAgent) ? httpItem.Header.ToString() : string.Concat(httpItem.Header.ToString(), httpItem.UserAgent);
                result.Response = response.IsException ? "" : response.Html;
                result.ResContentType = response.Header == null ? "" : (string.IsNullOrEmpty(response.Header["Content-Type"]) ? "" : response.Header["Content-Type"]);
                result.IsTimeout = (response.Html == "请求被中止: 操作超时。" || response.Html.IndexOf("操作超时") > -1 || response.Html.IndexOf("超时") > -1);
                result.IsSuccess = response.StatusCode == System.Net.HttpStatusCode.OK;
                result.Memo = memo;
                result.Mills = sw.ElapsedMilliseconds;
            }
            catch (CustomException ex)
            {
                result.Exceptions = Newtonsoft.Json.JsonConvert.SerializeObject(ex);
                result.ExCode = ex.ErrorCode;
                result.ExMessage = ex.Message;
                result.IsSuccess = false;
            }
            catch (Exception ex)
            {
                result.Exceptions = Newtonsoft.Json.JsonConvert.SerializeObject(ex);
                result.ExCode = Code.CodeEnum.HttpExcuteError.GetValue();
                result.ExMessage = ex.Message;
                result.IsSuccess = false;
            }
            finally
            {
                if (!"".Equals(postData))
                    result.Request = $"{result.Request} {postData}";
                // 记下日志
                result.EndTime = DateTime.Now.ToString();
                result.CreateTime = DateTime.Now;
                if (result.Mills > 0)
                {
                    await parkExternCallRepo.InsertAsync(result);

                    //此处再增加一个写入kafka队列中的数据，以后就不用存数据库，直接走kafka到ES，直接查ES的数据
                    WriteKafka(result, Util.Config.EnvironmentType == "2" ? true : false);
                }
            }

            return result;
        }




        public static InterfaceConfigRepo interfaceConfigRepo = RepositoryContainer.Resolve<InterfaceConfigRepo>();
        public static InterfaceFuseLogRepo interfaceFuseLogRepo = RepositoryContainer.Resolve<InterfaceFuseLogRepo>();
        public static ParkExternCallRepo parkExternCallRepo = RepositoryContainer.Resolve<ParkExternCallRepo>();
        public static ParkRepo parkRepo = RepositoryContainer.Resolve<ParkRepo>();
        private static readonly Regex PreReg = new Regex(@"(?<=<pre>)(.*?)(?=</pre>)", RegexOptions.IgnoreCase);
        private static readonly Regex ProReg = new Regex(@"(?<=<pro>)(.*?)(?=</pro>)", RegexOptions.IgnoreCase);


        public static async Task<ParkExternCall> Request(long mallID, long pid, string method, int type, List<string> requestObjs, byte[] postBuf, bool isProduct, InterfaceConfig config, MethodConfig methodConfig, string postData = null)
        {
            var result = new ParkExternCall();
            HttpItem httpItem = null;
            result.MallID = mallID;
            result.Method = method;
            result.RequestObjs = requestObjs;
            result.StartTime = DateTime.Now.ToString();
            string cacheKey = string.Format("{0}_{1}_{2}", mallID, method, pid);
            string warnningCacheKey = string.Format("warning_{0}_{1}_{2}", mallID, method, pid);

            if (config == null) config = await interfaceConfigRepo.GetConfig(mallID, pid: pid);
            if (methodConfig == null) methodConfig = config.MethodConfigs.Find(x => x.Method.Equals(method, StringComparison.CurrentCultureIgnoreCase));
            try
            {
                if (methodConfig != null)
                {
                    if (methodConfig.Status == Status.Freezed)
                    {
                        throw new CustomException(Code.CodeEnum.ThirPartyFreezed.GetValue(), "此服务正在维护，请您通过其他方式缴费出场");
                    }

                    httpItem = new HttpItem();

                    switch (type)
                    {
                        case -1:
                            if (methodConfig.MethodType == MethodType.ParkFee)
                            {
                                Request(string.Concat(!isProduct ? config.PreConfig.ParkFeeUrl : config.ProConfig.ParkFeeUrl, methodConfig.RelativeUrl), methodConfig, type, requestObjs, postBuf, isProduct, ref httpItem, ref result);
                            }
                            else
                            {
                                Request(string.Concat(!isProduct ? config.PreConfig.ParkUrl : config.ProConfig.ParkUrl, methodConfig.RelativeUrl), methodConfig, type, requestObjs, postBuf, isProduct, ref httpItem, ref result);
                            }
                            break;
                        case 0:
                            Request(string.Concat(!isProduct ? config.PreConfig.ParkUrl : config.ProConfig.ParkUrl, methodConfig.RelativeUrl), methodConfig, type, requestObjs, postBuf, isProduct, ref httpItem, ref result);
                            break;
                        case 1:
                            Request(string.Concat(!isProduct ? config.PreConfig.ParkFeeUrl : config.ProConfig.ParkFeeUrl, methodConfig.RelativeUrl), methodConfig, type, requestObjs, postBuf, isProduct, ref httpItem, ref result);
                            break;
                        //第三方优惠
                        case 2:
                            Request(methodConfig.RelativeUrl, methodConfig, type, requestObjs, postBuf, isProduct, ref httpItem, ref result);
                            break;
                        default:
                            throw new CustomException(Code.CodeEnum.HttpExcuteError.GetValue(), "指定接口类型未找到");
                            break;
                    }
                }
                else
                {
                    throw new CustomException(Code.CodeEnum.ThirdPartyIsNotSupport.GetValue(), Code.CodeEnum.ThirdPartyIsNotSupport.GetDesc());
                }
            }
            catch (CustomException ex)
            {
                result.Exceptions = Newtonsoft.Json.JsonConvert.SerializeObject(ex);
                result.ExCode = ex.ErrorCode;
                result.ExMessage = ex.Message;
                result.IsSuccess = false;
            }
            catch (Exception ex)
            {
                result.Exceptions = Newtonsoft.Json.JsonConvert.SerializeObject(ex);
                result.ExCode = Code.CodeEnum.HttpExcuteError.GetValue();
                result.ExMessage = ex.Message;
                result.IsSuccess = false;
            }
            finally
            {
                if (!string.IsNullOrEmpty(postData))
                    result.Request += " postData=" + postData;
                // 记下日志
                result.EndTime = DateTime.Now.ToString();
                result.CreateTime = DateTime.Now;
                if (result.Mills > 0)
                {
                    await parkExternCallRepo.InsertAsync(result);

                    //此处再增加一个写入kafka队列中的数据，以后就不用存数据库，直接走kafka到ES，直接查ES的数据
                    WriteKafka(result, isProduct);
                }

                #region 接口熔断机制
                if ((methodConfig != null) && (methodConfig.Status == Status.Normal) && (methodConfig.TimeOut - result.Mills < 50))
                {
                    var cacheObj = ParkWarningCache.Instance.Get(cacheKey);
                    var warningCacheObj = ParkWarningCache.Instance.Get(warnningCacheKey);

                    int seconds = (config.FuseConfig == null || config.FuseConfig.Seconds == 0) ? 60 : config.FuseConfig.Seconds;

                    int count = (config.FuseConfig == null || config.FuseConfig.Count == 0) ? 10 : config.FuseConfig.Count;
                    int warningCount = (config.FuseConfig == null || config.FuseConfig.WarningCount == 0) ? 5 : config.FuseConfig.WarningCount;

                    if (cacheObj == null) cacheObj = new ParkWarning_CE(mallID, cacheKey, seconds);
                    if (warningCacheObj == null) warningCacheObj = new ParkWarning_CE(mallID, warnningCacheKey, 86400);
                    if (warningCacheObj.Count < warningCount)
                    {
                        cacheObj.Count++;
                        warningCacheObj.Count++;
                        ParkWarningCache.Instance.Set(cacheObj);
                        ParkWarningCache.Instance.Set(warningCacheObj);
                    }
                    else if (cacheObj.Count < count)
                    {
                        cacheObj.Count++;
                        ParkWarningCache.Instance.Set(cacheObj);

                        if (!warningCacheObj.NotifyTime.HasValue)
                        {
                            warningCacheObj.NotifyTime = DateTime.Now;
                            ParkWarningCache.Instance.Set(warningCacheObj);

                            // 添加预警记录，需要车场名称信息需要进行一次表查询
                            var parkInfo = await parkRepo.getParkInfo(pid);
                            var index = config.MethodConfigs.IndexOf(methodConfig);
                            var fuseLog = new InterfaceFuseLog(mallID, config.ID, index, methodConfig.Method, methodConfig.Description, httpItem != null ? Newtonsoft.Json.JsonConvert.SerializeObject(httpItem) : "", cacheObj.StartTime);
                            var phoneList = (config.FuseConfig == null || string.IsNullOrWhiteSpace(config.FuseConfig.NotifyPerson)) ? new List<string>() : config.FuseConfig.NotifyPerson.Split(',').ToList();
                            fuseLog.FuseType = 1; // 预警
                            fuseLog.NotifyPersons = CommonHelper.GetNotifyPersons(phoneList);
                            fuseLog.NotifyMsg = string.Format("[预警][{0}(mid:{1})][{7}]{2}接口{3}访问超时({4}毫秒)已达到{5}次，请联系供应商咨询详情{6}"
                                                , config.MallName
                                                , config.MallID
                                                , methodConfig.Description
                                                , DateTime.Now.Date.ToString("yyyy-MM-dd")
                                                , methodConfig.TimeOut
                                                , warningCount
                                                , isProduct ? "" : "(测试环境)"
                                                , parkInfo == null ? pid.ToString() : parkInfo.ParkName
                                                );
                            await interfaceFuseLogRepo.InsertAsync(fuseLog);
                        }
                    }
                    else
                    {
                        if (!cacheObj.NotifyTime.HasValue)
                        {
                            cacheObj.NotifyTime = DateTime.Now;
                            ParkWarningCache.Instance.Set(cacheObj);

                            var index = config.MethodConfigs.IndexOf(methodConfig);
                            await interfaceConfigRepo.FindOneAndUpdateAsync(x => x.ID == config.ID, x => x.Set(m => m.MethodConfigs[index].Status, Status.Freezed), writeConcern: MongoDB.Driver.WriteConcern.Acknowledged);

                            // 添加熔断记录，需要车场名称信息需要进行一次表查询
                            var parkInfo = await parkRepo.getParkInfo(pid);
                            var fuseLog = new InterfaceFuseLog(mallID, config.ID, index, methodConfig.Method, methodConfig.Description, httpItem != null ? Newtonsoft.Json.JsonConvert.SerializeObject(httpItem) : "", cacheObj.StartTime);
                            var phoneList = (config.FuseConfig == null || string.IsNullOrWhiteSpace(config.FuseConfig.NotifyPerson)) ? new List<string>() : config.FuseConfig.NotifyPerson.Split(',').ToList();
                            fuseLog.NotifyPersons = CommonHelper.GetNotifyPersons(phoneList);
                            fuseLog.NotifyMsg = string.Format("[熔断][{0}(mid:{1})][{8}]{2}接口在近{5}秒内访问超时({3}毫秒)超过{6}次，为保证其他功能正常运行，系统已将车场{4}功能自动下线。请立即联系车场系统供应商解决此故障，故障修复后可在管理后台重新开启车场板块服务。{7}"
                                                , config.MallName
                                                , config.MallID
                                                , methodConfig.Description
                                                , methodConfig.TimeOut
                                                , methodConfig.Description
                                                , seconds
                                                , count
                                                , isProduct ? "" : "(测试环境)"
                                                , parkInfo == null ? pid.ToString() : parkInfo.ParkName
                                                );
                            await interfaceFuseLogRepo.InsertAsync(fuseLog);
                        }
                    }
                }
                #endregion
            }

            return result;
        }

        /// <summary>
        /// 交互核心
        /// </summary>
        /// <param name="config"></param>
        /// <param name="requestObjs"></param>
        /// <param name="result"></param>
        private static void Request(string url, MethodConfig config, int type, List<string> requestObjs, byte[] postBuf, bool isProduct, ref HttpItem httpItem, ref ParkExternCall result)
        {
            // 构建参数
            List<string> parameters = requestObjs;

            // 构造Http头
            HttpHelper httpHelper = new HttpHelper();
            //HttpItem httpItem = new HttpItem();

            //超时时间
            if (config.TimeOut > 0)
            {
                httpItem.Timeout = config.TimeOut;
            }

            if (!string.IsNullOrWhiteSpace(config.ContentType))
            {
                httpItem.ContentType = config.ContentType;
            }

            if (!string.IsNullOrWhiteSpace(config.Headers))
            {
                try
                {
                    var match = isProduct ? ProReg.Matches(config.Headers)[0] : PreReg.Matches(config.Headers)[0];
                    var headers = match.Value.Split(',');
                    foreach (var headerItem in headers)
                    {
                        if (headerItem.Contains("##")) //因为杭州大悦城的head项的值有逗号，跟我们的冲突，所以用占位符处理
                            httpItem.Header.Add(headerItem.Replace("##", ","));
                        else
                            httpItem.Header.Add(headerItem);
                    }
                }
                catch
                {
                    throw new CustomException(Code.CodeEnum.CustomHeaderError.GetValue(), Code.CodeEnum.CustomHeaderError.GetDesc());
                }
            }

            if (!string.IsNullOrWhiteSpace(config.HttpEncoding))
            {
                try
                {
                    httpItem.Encoding = Encoding.GetEncoding(config.HttpEncoding);
                    httpItem.PostEncoding = Encoding.GetEncoding(config.HttpEncoding);
                }
                catch
                {
                    throw new CustomException(Code.CodeEnum.HttpEncodingError.GetValue(), Code.CodeEnum.HttpEncodingError.GetDesc());
                }
            }

            if (!string.IsNullOrWhiteSpace(config.UserAgent))
            {
                if (config.UserAgent == "空")
                {
                    httpItem.UserAgent = null;
                }
                else
                {
                    httpItem.UserAgent = config.UserAgent;
                }
            }

            HttpResult response = new HttpResult();
            Stopwatch sw = new Stopwatch();

            if (config.InterfaceType == InterfaceType.HttpGet)
            {
                for (int i = 0; i < parameters.Count; i++)
                {
                    url = url.Replace("{" + i.ToString() + "}", parameters[i]);
                }

                httpItem.URL = url;
                httpItem.Method = "GET";
            }
            else
            {
                var webServiceTemplate = config.PostData;
                for (int i = 0; i < parameters.Count; i++)
                {
                    url = url.Replace("{" + i.ToString() + "}", parameters[i]);
                    webServiceTemplate = webServiceTemplate.Replace("{" + i.ToString() + "}", parameters[i]);
                }

                httpItem.URL = url;
                httpItem.Method = "POST";
                httpItem.Postdata = webServiceTemplate;

                if (postBuf != null && postBuf.Length > 0)
                {
                    httpItem.PostDataType = PostDataType.Byte;
                    httpItem.PostdataByte = postBuf;
                }
            }
            if (!string.IsNullOrWhiteSpace(config.Accept))
            {
                httpItem.Accept = config.Accept;
            }
            
            if (config.Expect100Continue.HasValue)
            {
                httpItem.Expect100Continue = config.Expect100Continue.Value;
            }

            if (config.UseHttpsVersion.HasValue)
            {
                httpItem.UseHttpsVersion = config.UseHttpsVersion.Value;
            }

            if (!string.IsNullOrWhiteSpace(config.Cookie))
            {
                if (config.CookieType.HasValue && config.CookieType.Value == 1)
                {
                    httpItem.ResultCookieType = ResultCookieType.CookieCollection;
                    httpItem.CookieCollection = new System.Net.CookieCollection();
                    var cookieList = config.Cookie.Split(';');
                    for (int i = 0; i < cookieList.Length; i++)
                    {
                        var cookieNV = cookieList[i].Split(':');
                        httpItem.CookieCollection.Add(new System.Net.Cookie(cookieNV[0], cookieNV[1], "/", config.CookieDomain));
                    }
                }
                else
                {
                    httpItem.Cookie = config.Cookie;
                }
            }

            // http请求
            sw.Start();
            response = httpHelper.GetHtml(httpItem); // new ThirdParkServiceClient(httpItem).GetHtml(); //httpHelper.GetHtml(httpItem);
            sw.Stop();

            // 构建返回对象
            result.Url = httpItem.URL;
            result.RequestType = httpItem.Method;
            result.InterfaceType = config.InterfaceType.ToString();
            result.Request = httpItem.Postdata;
            result.Header = string.IsNullOrWhiteSpace(httpItem.UserAgent) ? httpItem.Header.ToString() : string.Concat(httpItem.Header.ToString(), httpItem.UserAgent);
            result.Response = response.IsException ? "" : response.Html;
            result.ResContentType = response.Header == null ? "" : (string.IsNullOrEmpty(response.Header["Content-Type"]) ? "" : response.Header["Content-Type"]);
            result.IsSuccess = response.StatusCode == System.Net.HttpStatusCode.OK;
            result.Memo = config.Description;
            if (response.IsException)
            {
                try
                {
                    result.Memo = config.Description + (response.IsException ? ":" + response.Html : "");
                }
                catch (Exception)
                {
                }
            }
            result.Mills = sw.ElapsedMilliseconds;
            result.Keyword = string.Join(",", requestObjs);

            if (response.IsException)
                throw new CustomException(Code.CodeEnum.ThirdPartyEx.GetValue(), "线下停车场缴费/查询接口异常，重试后仍有疑问，请咨询服务人员");
            if (string.IsNullOrWhiteSpace(response.Html))
                throw new CustomException(Code.CodeEnum.ThirdPartyEx.GetValue(), Code.CodeEnum.ThirdPartyEx.GetDesc());
        }


        /// <summary>
        /// 写入Kafka队列中
        /// </summary>
        public static async void WriteKafka(ParkExternCall val, bool isProduct)
        {
            try
            {
                ParkExternCall_ES call = new ParkExternCall_ES();
                call.CreateTime = val.CreateTime;
                call.EndTime = DateTime.Parse(val.EndTime);
                call.StartTime = DateTime.Parse(val.StartTime);
                call.Exceptions = val.Exceptions;
                call.ExCode = val.ExCode;
                call.ExMessage = val.ExMessage;
                call.Header = val.Header;
                call.ID = val.ID;
                call.InterfaceType = val.InterfaceType;
                call.IsSuccess = val.IsSuccess;
                call.Keyword = val.Keyword;
                call.MallID = val.MallID;
                call.Memo = val.Memo;
                call.Method = val.Method;
                call.Mills = val.Mills;
                call.Request = val.Request;
                call.RequestObjs = val.RequestObjs;
                call.RequestType = val.RequestType;
                call.ResContentType = val.ResContentType;
                call.Response = val.Response;
                call.Url = val.Url;
                call.Environment = isProduct ? 2 : 0;

                var connection = Raven.Message.Kafka.Client.GetConnection("ParkKafka");
                if (connection != null)
                {
                    //产生消息并不接收回应消息
                    connection.Producer.ProduceAndForget("ParkExternCall", Newtonsoft.Json.JsonConvert.SerializeObject(call));
                }


                //connection.Dispose();
                //Raven.Message.Kafka.Client.Release();

            }
            catch (Exception ex)
            {

            }

        }
    }

    public class KafkaLog : ILog
    {
        public void Debug(string format, params object[] pars)
        {
            string log = string.Format(format, pars);
            //Console.WriteLine("debug:" + log);
        }

        public void Error(Exception ex)
        {
            //Console.WriteLine(ex.ToString());
        }

        public void Error(string format, params object[] pars)
        {
            string log = string.Format(format, pars);
            //Console.WriteLine("error:" + log);
        }

        public void Info(string format, params object[] pars)
        {
            string log = string.Format(format, pars);
            //Console.WriteLine("info:" + log);
        }
    }
}
