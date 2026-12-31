using Mc.Mall.MP.WebSite.Areas.API.Filters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;
using Mc.Mall.MP.WebSite.Areas.API.Model.DTO;
using Mc.Mall.MP.WebSite.Areas.API.Model;
using Mc.Mall.MP.Repository;
using MongoDB.Repository;
using Mc.Mall.MP.Business.QT_Customized;

namespace Mc.Mall.MP.WebSite.Areas.API.Controllers
{
    /// <summary>
    /// 定制
    /// </summary>
    [TracingLog]
    public class CustomizedController : ApiController
    {
        #region 
        private QTCustomizedService qTCustomizedSer = new QTCustomizedService();
        #endregion

        #region 退款
        /// <summary>
        /// 无条件退款--前滩定制
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<APIResponse> RefundOrder(RefundOrderRequest request)
        {
            var result = new APIResponse();
            if(request.MallID < 1 || (request.OrderID < 1 && string.IsNullOrEmpty(request.OrderNo) && (request.OrderIDList == null || request.OrderIDList.Count < 1)) || string.IsNullOrEmpty(request.UserName))
            {
                result.Code = 0;
                result.Message = "参数异常";
                return result;
            }
            if(request.UserID < 1)
            {
                result.Code = 0;
                result.Message = "操作人ID不能为空";
                return result;
            }
            var taskNoList = new List<string>();
            if(request.OrderIDList != null && request.OrderIDList.Count > 0)
            {
                for(var i = 0;i < request.OrderIDList.Count;i++)
                {
                    taskNoList.Add(Util.IdBuilder.CreateCustomizedRefundTaskNo(request.UserID));
                }
            }
            else
            {
                taskNoList.Add(Util.IdBuilder.CreateCustomizedRefundTaskNo(request.UserID));
            }

            var tupleItem = await qTCustomizedSer.RefundOrder(request.MallID, request.ActivityID, request.OrderID, request.OrderNo, request.UserID, request.UserName, taskNoList: taskNoList, orderIdList: request.OrderIDList);
            if(!tupleItem.Item1)
            {
                result.Code = 0;
                result.Message = tupleItem.Item2;
                return result;
            }
            result.Code = 1;
            return result;
        }
        #endregion

    }
}