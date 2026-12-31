using Mc.Park.Entity;
using Microsoft.Extensions.Configuration;
using Raven.Rpc.HttpProtocol;
using Raven.Rpc.IContractModel;
using Raven.Rpc.Tracing;
using Raven.Rpc.Tracing.Record;
using System;
using System.Collections.Generic;
using System.Net;
namespace Mc.Park.Service
{
    public class TracingUtil
    {
        private static ITracingRecord record = ServiceContainer.Resolve<ITracingRecord>();

        private static IConfiguration configuration = RepositoryContainer.Resolve<IConfiguration>();

        public static RpcContext GetTracingInfo()
        {
            RpcContext rpcContext = new RpcContext();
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
    }

}
