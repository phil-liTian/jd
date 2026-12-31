using Mc.Gift.ClientApp.API.HostCore.Controllers;
using Mc.Gift.ClientApp.ContractModel;
using Mc.Gift.ClientApp.Service;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ConfigurationManager = Mallcoo.AspNetCore.ConfigurationManager;

namespace Mc.Gift.ClientApp.API.HostWeb.Controllers
{
    public class GiftController : BaseApiController
    {
        private GiftService _giftMangerService;

        public GiftController(GiftService giftMangerService) {
            this._giftMangerService = giftMangerService;
        }
        /// <summary>
        /// 获取待办事项
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel<TodoItemsModel>> GetTodoItemList(BaseMallIDRequest request)
        {
            var todoItemsRes = await _giftMangerService.GetTodoItems(request);
            todoItemsRes.RefundOrderListUrl = ConfigurationManager.AppSettings["Gift_MP_Domain"] + "RefundOrder/list?mallId=" + request.MallID + "&groupID=3";
            return new ResponseModel<TodoItemsModel>()
            {
                Data = todoItemsRes
            };
        }
    }
}
