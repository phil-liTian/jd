using Mc.Gift.ClientApp.ContractModel;
using Mc.Gift.Repository;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Gift.ClientApp.Service
{
    public class GiftService
    {
        private GiftRefundOrderRepo _giftRefundOrderRepo;

        public GiftService(GiftRefundOrderRepo giftRefundOrderRepo) {
            _giftRefundOrderRepo=giftRefundOrderRepo;
        }

        /// <summary>
        /// 获取待办事项
        /// </summary>
        /// <param name="request"></param>
        public async Task<TodoItemsModel> GetTodoItems(BaseMallIDRequest request)
        {
            var count = await _giftRefundOrderRepo.GetAuditingRefundOrderCount(request.MallID);
            TodoItemsModel todoItemsModel = new TodoItemsModel();
            todoItemsModel.AuditingRefundOrderCount = count;
            return todoItemsModel;
        }
    }
}
