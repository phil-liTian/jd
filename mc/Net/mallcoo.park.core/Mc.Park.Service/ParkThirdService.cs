using Mc.Park.Entity;
using Mc.Park.ThirdService.ContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Park.ThirdParty;
using Mc.Park.ThirdParty.Util;
using Mc.Mall.Code;
using System.Diagnostics;
using Mc.Park.BaseRepository;

using System.Web;
using Microsoft.AspNetCore.Http;
using Mallcoo.AspNetCore;

namespace Mc.Park.Service
{
    public class ParkThirdService
    {
        public static string parkThirdApi = ConfigurationManager.AppSettings["ParkThirdApi"];
        protected static ParkExternCallRepo parkExternCallRepo = RepositoryContainer.Resolve<ParkExternCallRepo>();
        protected static IHttpContextAccessor _httpContextAccessor = RepositoryContainer.Resolve<IHttpContextAccessor>();

        /// <summary>
        /// 查费
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel<ParkingFeeInfo>> GetParkingPaymentInfo(GetPaymentRequest request)
        {
            ResponseModel<ParkingFeeInfo> result = new ResponseModel<ParkingFeeInfo>();

            var rpcContextTracing = TracingUtil.GetTracingInfo();
            request.Header.TraceID = rpcContextTracing?.Items["TraceID"]?.ToString();
            request.Header.RpcID = rpcContextTracing?.Items["RpcID"]?.ToString();
            //request.Header.TraceID = _httpContextAccessor.HttpContext?.Items["TraceID"]?.ToString();
            try
            {
                if (request.Timeout == 0)
                {
                    request.Timeout =  10000;
                }
                string url = $"{parkThirdApi}parkfee/GetParkingPaymentInfo";
                DiscountService.ContractModel.ResponseModel<ParkExternCall> call = await DoPost(Newtonsoft.Json.JsonConvert.SerializeObject(request), url, request.MallID, timeout: request.Timeout);

                if (call.Code == 1)
                {
                    ResponseModel<ParkingFeeInfo> response = Newtonsoft.Json.JsonConvert.DeserializeObject<ResponseModel<ParkingFeeInfo>>(call.Data.Response);
                    result = response;
                }
            }
            catch (Exception ex)
            {
                result.Message = ex.Message == "" ? "3rdpark未知错误" : ex.Message;
            }

            //对于Data=null的情况处理一下，如果不处理，前端不能正常展示
            if (result == null)
            {
                result = new ResponseModel<ParkingFeeInfo>();
                result.Code = 300;//当作特殊情况处理
                result.Data = new ParkingFeeInfo();
                result.Message = (string.IsNullOrWhiteSpace(result.Message) ? "线下车场未正常返回数据" : result.Message);
            }

            if (result.Data == null)
            {
                result.Code = 300;//当作特殊情况处理
                result.Data = new ParkingFeeInfo();
                result.Message = (string.IsNullOrWhiteSpace(result.Message) ? "线下车场未正常返回数据" : result.Message);
            }

            return result;
        }

        /// <summary>
        /// 缴费
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        public async Task<ResponseModel<bool>> PayParkingFee(GetPayParkingFeeRequest request)
        {
            ResponseModel<bool> result = new ResponseModel<bool>();

            var rpcContextTracing = TracingUtil.GetTracingInfo();
            request.Header.TraceID = rpcContextTracing?.Items["TraceID"]?.ToString();
            request.Header.RpcID = rpcContextTracing?.Items["RpcID"]?.ToString();
            //request.Header.TraceID = _httpContextAccessor.HttpContext?.Items["TraceID"]?.ToString();
            try
            {
                string url = $"{parkThirdApi}parkfee/PayParkingFee";
                DiscountService.ContractModel.ResponseModel<ParkExternCall> call = await DoPost(Newtonsoft.Json.JsonConvert.SerializeObject(request), url, request.MallID,timeout:20000);

                if (call.Code == 1)
                {
                    ResponseModel<bool> response = Newtonsoft.Json.JsonConvert.DeserializeObject<ResponseModel<bool>>(call.Data.Response);
                    result = response;
                }
            }
            catch (Exception ex)
            {
                result.Data = false;
                result.Message = ex.Message == ""? "3rdpark未知错误" : ex.Message;
            }

            //处理超时的情况
            if (result == null)
            {
                result = new ResponseModel<bool>();
                result.Code = 300;
                result.Data = false;
                result.Message = "线下车场未正常返回数据";
            }

            return result;
        }


        /// <summary>
        /// 获取车位状态
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel<List<ParkingSpaceStatus>>> GetSpaceInfo(GetSpaceInfoRequest request)
        {
            ResponseModel<List<ParkingSpaceStatus>> result = new ResponseModel<List<ParkingSpaceStatus>>();

            var rpcContextTracing = TracingUtil.GetTracingInfo();
            request.Header.TraceID = rpcContextTracing?.Items["TraceID"]?.ToString();
            request.Header.RpcID = rpcContextTracing?.Items["RpcID"]?.ToString();
            //request.Header.TraceID = _httpContextAccessor.HttpContext?.Items["TraceID"]?.ToString();
            try
            {
                string url = $"{parkThirdApi}parkfee/GetSpaceInfo";
                DiscountService.ContractModel.ResponseModel<ParkExternCall> call = await DoPost(Newtonsoft.Json.JsonConvert.SerializeObject(request), url, request.MallID);

                if (call.Code == 1)
                {
                    ResponseModel<List<ParkingSpaceStatus>> response = Newtonsoft.Json.JsonConvert.DeserializeObject<ResponseModel<List<ParkingSpaceStatus>>>(call.Data.Response);
                    result = response;
                }
            }
            catch (Exception ex)
            {
                result.Message = ex.Message == "" ? "3rdpark未知错误" : ex.Message;
            }

            return result;
        }

        /// <summary>
        /// 获取空余车位数
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel<List<FreeSpaceNumInfo>>> GetFreeSpaceNum(GetFreeSpaceNumRequest request)
        {
            ResponseModel<List<FreeSpaceNumInfo>> result = new ResponseModel<List<FreeSpaceNumInfo>>();

            var rpcContextTracing = TracingUtil.GetTracingInfo();
            request.Header.TraceID = rpcContextTracing?.Items["TraceID"]?.ToString();
            request.Header.RpcID = rpcContextTracing?.Items["RpcID"]?.ToString();
            //request.Header.TraceID = _httpContextAccessor.HttpContext?.Items["TraceID"]?.ToString();
            try
            {
                string url = $"{parkThirdApi}parkfee/GetFreeSpaceNum";
                DiscountService.ContractModel.ResponseModel<ParkExternCall> call = await DoPost(Newtonsoft.Json.JsonConvert.SerializeObject(request), url, request.MallID);

                if (call.Code == 1)
                {
                    ResponseModel<List<FreeSpaceNumInfo>> response = Newtonsoft.Json.JsonConvert.DeserializeObject<ResponseModel<List<FreeSpaceNumInfo>>>(call.Data.Response);
                    result = response;
                }
            }
            catch (Exception ex)
            {
                result.Message = ex.Message == "" ? "3rdpark未知错误" : ex.Message;
            }

            return result;
        }

        /// <summary>
        /// 模糊找车
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel<List<CarLocInfo>>> GetCarLocInfoList(GetCarLocInfoRequest request)
        {
            ResponseModel<List<CarLocInfo>> result = new ResponseModel<List<CarLocInfo>>();

            var rpcContextTracing = TracingUtil.GetTracingInfo();
            request.Header.TraceID = rpcContextTracing?.Items["TraceID"]?.ToString();
            request.Header.RpcID = rpcContextTracing?.Items["RpcID"]?.ToString();
            //request.Header.TraceID = _httpContextAccessor.HttpContext?.Items["TraceID"]?.ToString();
            try
            {
                string url = $"{parkThirdApi}parkfee/GetCarLocInfoList";
                DiscountService.ContractModel.ResponseModel<ParkExternCall> call = await DoPost(Newtonsoft.Json.JsonConvert.SerializeObject(request), url, request.MallID);

                if (call.Code == 1)
                {
                    ResponseModel<List<CarLocInfo>> response = Newtonsoft.Json.JsonConvert.DeserializeObject<ResponseModel<List<CarLocInfo>>>(call.Data.Response);
                    result = response;
                }
            }
            catch (Exception ex)
            {
                result.Message = ex.Message == "" ? "3rdpark未知错误" : ex.Message;
            }

            return result;
        }

        #region 请求封装
        /// <summary>
        /// 执行HTTP POST请求。
        /// </summary>
        /// <returns>HTTP响应</returns>
        private async Task<DiscountService.ContractModel.ResponseModel<ParkExternCall>> DoPost(string data, string url, long mallID,int timeout = 10000)
        {
            DiscountService.ContractModel.ResponseModel<ParkExternCall> res = new DiscountService.ContractModel.ResponseModel<ParkExternCall>();

            try
            {
                var method = url;
                if (url.Contains(parkThirdApi))
                    method = url.Replace(parkThirdApi, "");
                res.Data = await Request(mallID, method, url, data, "application/json;charset=utf-8", "POST", "第三方车场接口查询", null, timeout: timeout);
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


        public static async Task<ParkExternCall> Request(long mallID, string method, string url, string body, string contentType, string httpMethod = "GET", string memo = "", byte[] postBuf = null, int timeout = 10000)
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
                httpItem.Timeout = timeout;//目前来看最多就是10秒 查费10秒，缴费20秒
                httpItem.Encoding = Encoding.UTF8;
                httpItem.PostEncoding = httpItem.Encoding;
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
                // 记下日志
                result.EndTime = DateTime.Now.ToString();
                result.CreateTime = DateTime.Now;
                if (result.Mills > 0)
                {
                    await parkExternCallRepo.InsertAsync(result);

                    //此处再增加一个写入kafka队列中的数据，以后就不用存数据库，直接走kafka到ES，直接查ES的数据
                    WriteKafka(result, ConfigUtil.EnvironmentType == 2 ? true : false);
                }
            }

            return result;
        }

        #endregion



        /// <summary>
        /// 写入Kafka队列中
        /// </summary>
        private static async void WriteKafka(ParkExternCall val, bool isProduct)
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

                //产生消息并不接收回应消息
                connection.Producer.ProduceAndForget("ParkExternCall", Newtonsoft.Json.JsonConvert.SerializeObject(call));

                //connection.Dispose();
                //Raven.Message.Kafka.Client.Release();

            }
            catch (Exception ex)
            {

            }

        }
    }
}