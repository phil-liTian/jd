using Mc.OpenPlatform.Entity;
using Mc.OpenPlatform.Entity.Log;
using Mc.OpenPlatform.MP.ContractModel.DTO.Basic.Model;
using Mc.OpenPlatform.MP.ESRepository;
using Mc.OpenPlatform.MP.Repository;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Management;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.MP.Service
{
    public class APILogService
    {
        private static IServiceProvider _serviceProvider;

        public APILogService(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }
        #region 初始化

        /// <summary>
        /// 应用表-异步仓储
        /// </summary>
        private APILogRepositoryAsync apiLogRepAsync
        {
            get { return RepositoryContainer.Resolve<APILogRepositoryAsync>(); }
        }


        #endregion


        #region 查询

        /// <summary>
        /// 查询
        /// </summary>
        /// <param name="Id">Id</param>
        /// <param name="publicKey">公钥</param>
        /// <param name="apiName">接口名称</param>
        /// <param name="traceId">追踪Id</param>
        /// <param name="pageIndex">第几页</param>
        /// <param name="pageSize">每页数据</param>
        /// <returns></returns>
        public async Task<Tuple<List<GetAPILogModel>, long>> GetList_Async(string Id, string publicKey, string apiName, string traceId, int pageIndex = 1, int pageSize = 10)
        {
            List<GetAPILogModel> apiLogList = new List<GetAPILogModel>();
            var trupItem = await apiLogRepAsync.GetList_Async(Id: Id, publicKey: publicKey, apiName: apiName, traceId: traceId, pageIndex: pageIndex, pageSize: pageSize);
            if (trupItem.Item2 > 0)
            {
                var list = await apiLogRepAsync.GetNormalList(list: trupItem.Item1, backList: trupItem.Item1);
                if (list != null && list.Count > 0)
                {
                    apiLogList = TransForm(list);
                }
            }

            return new Tuple<List<GetAPILogModel>, long>(apiLogList, trupItem.Item2);
        }
        /// <summary>
        /// 查询开放平台日志列表（ES查询）
        /// </summary>
        /// <param name="startTime">日志查询开始时间</param>
        /// <param name="endTime">日志查询结束时间</param>
        /// <param name="apiName">接口名</param>
        /// <param name="appID">appID</param>
        /// <param name="publicKey">公钥</param>
        /// <param name="sign">Sign</param>
        /// <param name="traceId">TraceID</param>
        /// <param name="context">响应内容</param>
        /// <param name="pageIndex">页码</param>
        /// <param name="pageSize">页大小</param>
        /// <returns></returns>
        public async Task<Tuple<List<GetAPILogModel>, long>> GetListEsAsync(string startTime, string endTime, string apiName, string appID, string publicKey, string sign, string traceId, string context, int pageIndex = 1, int pageSize = 10)
        {
            DateTime dt = DateTime.Now;
            try
            {
                if (!string.IsNullOrWhiteSpace(startTime))
                    dt = DateTime.Parse(startTime);
            }
            catch { }
            APILogPreMonthESRepository_ES apiLogPreMonthEsRepAsync = new APILogPreMonthESRepository_ES(string.Format("openapilog{0}",dt.ToString("yyyyMM")), "openapilog");
            List<GetAPILogModel> apiLogList = new List<GetAPILogModel>();
            var trupItem = await apiLogPreMonthEsRepAsync.GetList_Async(startTime, endTime, apiName, appID, publicKey, sign, traceId, context, pageIndex, pageSize);
            //if (trupItem.Item1 == 0)
            //{
            //    trupItem = await apiLogPreMonthEsRepAsync.GetList_Async(startTime, endTime, apiName, appID, publicKey, sign, traceId, context, pageIndex, pageSize);
            //}
            if (trupItem.Item1 > 0)
            {
                var list = trupItem.Item2;
                if (list != null && list.Count > 0)
                {
                    apiLogList = TransForm(list);
                }
            }

            return new Tuple<List<GetAPILogModel>, long>(apiLogList, trupItem.Item1);
        }

        #endregion

        #region 对象转换
        /// <summary>
        /// 对象转换
        /// </summary>
        /// <param name="apiLogList"></param>
        /// <returns></returns>
        private List<GetAPILogModel> TransForm(List<APILog> apiLogList)
        {
            var list = new List<GetAPILogModel>();
            GetAPILogModel apiModel;
            foreach (var item in apiLogList)
            {
                apiModel = new GetAPILogModel();
                apiModel.APIName = item.APIName;
                apiModel.AppID = item.AppID;
                apiModel.Context = item.Context;
                apiModel.ID = item.ID;
                apiModel.PublicKey = item.PublicKey;
                apiModel.RequestHost = item.RequestHost;
                apiModel.Time = item.Time;
                apiModel.TimeStamp = item.TimeStamp;
                apiModel.TraceID = item.TraceID;
                apiModel.Sign = item.Sign;
                list.Add(apiModel);
            }
            return list;
        }

        #endregion 

    }
}
