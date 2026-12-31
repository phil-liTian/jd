using Mc.Park.Entity;
using Microsoft.Extensions.Configuration;
using Raven.Rpc.HttpProtocol;
using Raven.Rpc.IContractModel;
using Raven.Rpc.Tracing;
using Raven.Rpc.Tracing.Record;
using System;
using System.Collections.Generic;
using System.Net;

namespace Mc.Park.DiscountService.WebApi.Util
{
    public class TracingUtil
    {
        private static ITracingRecord record = ServiceContainer.Resolve<ITracingRecord>();

        private static  IConfiguration configuration = RepositoryContainer.Resolve<IConfiguration>();
      
        public static RpcContext BeforeReqeust(string requestData)
        {
            RpcContext rpcContext = new RpcContext
            {
                RequestModel = requestData,
                SendStartTime = DateTime.Now
            };
            try
            {
                string empty = string.Empty;
                Header header = TracingContextData.GetRequestHeader();
                if (header == null)
                {
                    header = TracingContextData.GetDefaultRequestHeader();
                    TracingContextData.SetRequestHeader(header);
                }
                empty = Raven.Rpc.Tracing.Util.VersionIncr(TracingContextData.GetSubRpcID());
                TracingContextData.SetSubRpcID(empty);
                rpcContext.Items["TraceID"] = header.TraceID;
                rpcContext.Items["RpcID"] = empty;
            }
            catch (Exception ex)
            {
                
            }
            return rpcContext;
        }
        public static void RecordTracingLog(ParkExternCall result,string resultStr, RpcContext rpcContext,Exception exception=null)
        {
            try
            {
                TraceLogs traceLogs = new TraceLogs
                {
                    IsSuccess = true,
                    IsException = false,
                    SystemID = configuration["Tracing:SystemID"],
                    SystemName = configuration["Tracing:SystemName"],
                    Environment = configuration["Tracing:Environment"]
                };
                if (exception != null)
                {
                    traceLogs.IsException = true;
                    traceLogs.Extensions.Add("Exception", Raven.Rpc.Tracing.Util.GetFullExceptionMessage(exception));
                    rpcContext.ExceptionTime = DateTime.Now;
                }
                else
                {
                    rpcContext.ReceiveEndTime = DateTime.Now;
                    rpcContext.ResponseModel = resultStr;
                    rpcContext.ResponseSize = resultStr.Length;
                }
                BuildTracingLog(traceLogs, result, resultStr, rpcContext);
                Record(traceLogs);
            }
            catch (Exception ex)
            {

            }
        }
        private static void BuildTracingLog(TraceLogs trace, ParkExternCall result, string resultStr, RpcContext rpcContext)
        {
            trace.ContextType = ContextType.Client.ToString();
            trace.MachineAddr = Raven.Rpc.Tracing.Util.TracingContextHelper.GetServerAddress();
            trace.Extensions.Add("PathAndQuery", result.Url);
            trace.Extensions.Add("RequestModel", Raven.Rpc.Tracing.Util.SerializerObjToString(rpcContext.RequestModel));
            trace.Extensions.Add("ResponseModel", Raven.Rpc.Tracing.Util.SerializerObjToString(rpcContext.ResponseModel));
            trace.ResponseSize = rpcContext.ResponseSize;
            trace.ServerHost = "park.discount.mallcoo.cn";
            trace.InvokeID = result.Method;
            trace.Protocol = "http inner";

            //Uri requestUri = request.RequestUri;
            //trace.MachineAddr = Raven.Rpc.Tracing.Util.TracingContextHelper.GetServerAddress();
            //trace.InvokeID = requestUri.AbsolutePath;
            //trace.ServerHost = requestUri.Host;
            //trace.Extensions.Add("PathAndQuery", requestUri.PathAndQuery);
            //trace.Extensions.Add("RequestModel", Raven.Rpc.Tracing.Util.SerializerObjToString(rpcContext.RequestModel));
            //trace.Extensions.Add("ResponseModel", Raven.Rpc.Tracing.Util.SerializerObjToString(rpcContext.ResponseModel));
            //trace.ResponseSize = rpcContext.ResponseSize;
            //trace.Protocol = requestUri.Scheme;
            //trace.ProtocolHeader.Add("RequestHeaders", new Dictionary<string, string>
            //{
            //    {
            //        "Accept",
            //        request.Accept
            //    },
            //    {
            //        "Accept-Encoding",
            //        request.Headers["Accept-Encoding"]
            //    },
            //    {
            //        "Content-Type",
            //        request.ContentType
            //    }
            //});

            trace.StartTime = rpcContext.SendStartTime;
            if (rpcContext.ReceiveEndTime.HasValue)
            {
                trace.EndTime = rpcContext.ReceiveEndTime.Value;
                trace.TimeLength = (trace.EndTime - trace.StartTime).TotalMilliseconds;
            }
            else if (rpcContext.ExceptionTime.HasValue)
            {
                trace.EndTime = rpcContext.ExceptionTime.Value;
                trace.TimeLength = (trace.EndTime - trace.StartTime).TotalMilliseconds;
            }

            trace.RpcId = rpcContext.Items["RpcID"].ToString();
            trace.TraceId = rpcContext.Items["TraceID"].ToString();
            if (rpcContext.ResponseModel != null)
            {
                trace.Code = "1";
                IResponseModel responseModel = rpcContext.ResponseModel as IResponseModel;
                if (responseModel != null)
                {
                    trace.Code = responseModel.GetCode();
                }

                ISearchKey searchKey = rpcContext.ResponseModel as ISearchKey;
                if (searchKey != null)
                {
                    trace.SearchKey = searchKey.GetSearchKey();
                }
            }
        }
        private static void Record(TraceLogs trace)
        {
            record.RecordTraceLog(trace);
        }
    }

}
