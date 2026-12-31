using Mc.Gift.ClientApp.API.HostCore.Controllers;
using Mc.Gift.ClientApp.Service;
using Mc.Gift.ClientApp.Service.ContractModel;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Gift.ClientApp.API.HostWeb.Controllers
{
    /// <summary>
    /// 礼品全局接口
    /// </summary>
    public class GiftController : BaseApiController
    {
        private static GiftService giftMangerService = new GiftService();

        /// <summary>
        /// 获取待办事项
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel<TodoItemsModel>>  GetTodoItemList(BaseMallIDRequest request) {
            var todoItemsRes =await  giftMangerService.GetTodoItems(request);
            todoItemsRes.RefundOrderListUrl = ConfigurationManager.AppSettings["Gift_MP_Domain"]+ "/Gift/RefundOrder/List?mallID="+ request.MallID+ "&groupID=3&refundOrderStatus=10";
            return new ResponseModel<TodoItemsModel>()
            {
                Data = todoItemsRes
            };
        }
    }
}
