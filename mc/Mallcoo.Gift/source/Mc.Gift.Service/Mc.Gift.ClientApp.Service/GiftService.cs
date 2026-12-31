using Mc.Gift.ClientApp.Service.ContractModel;
using Mc.Gift.MP.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Gift.ClientApp.Service
{
    public  class GiftService
    {
        private GiftRefundOrderRepo giftRefundOrderRepo = new GiftRefundOrderRepo();

        /// <summary>
        /// 获取待办事项
        /// </summary>
        /// <param name="request"></param>
        public async Task<TodoItemsModel> GetTodoItems(BaseMallIDRequest request)
        {
            var count =await  giftRefundOrderRepo.GetAuditingRefundOrderCount(request.MallID);
            TodoItemsModel todoItemsModel = new TodoItemsModel();
            todoItemsModel.AuditingRefundOrderCount = count;
            return todoItemsModel;
        }
    }
}
