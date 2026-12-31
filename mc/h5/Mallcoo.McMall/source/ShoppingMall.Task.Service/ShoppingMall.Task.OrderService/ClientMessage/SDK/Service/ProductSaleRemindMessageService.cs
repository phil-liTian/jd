using MongoDB.Driver;
using ShoppingMall.Entity;
using ShoppingMall.Repository;
using ShoppingMall.Task.OrderService.ClientMessage.SDK.Request;
using ShoppingMall.Task.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService.ClientMessage.SDK.Service
{
    public class ProductSaleRemindMessageService
    {
        #region 仓储
        /// <summary>
        /// 商品开售提醒任务
        /// </summary>
        private static ProductSaleRemindTaskRepository productSaleRemindTaskRep => MongoDB.Repository.RepositoryContainer.Resolve<ProductSaleRemindTaskRepository>();
        private static MsgAuthApplyRecordRepository msgAuthApplyRecordRep => MongoDB.Repository.RepositoryContainer.Resolve<MsgAuthApplyRecordRepository>();

        #endregion

        private ProductSaleRemindTask _task = null;
        private ProductSaleRemindMessageRequest request = null;
        //是否需要推送
        private bool needPush = true;


        /// <summary>
        /// 订阅消息授权Id
        /// </summary>
        private string authApplyId = "";
        public void GetParam(ProductSaleRemindTask task)
        {
            _task = task;
            request = new ProductSaleRemindMessageRequest();
            Product product = null;
            using (UnitOfWork work = new UnitOfWork())
            {
                product = work.ProductRep.Get(x => x.ID == task.ProductID && x.MallID == task.MallID && x.Status == Mallcoo.Lib.Enum.Status.Normal, readPreference: EntityFramework.Repository.ReadPreference.Secondary);
            }
            needPush = true;
            if (product == null)
            {
                needPush = false;
                TaskFinish("数据有误");
                return;
            }
            if (!product.PutawayStartTime.HasValue)
            {
                needPush = false;
                TaskFinish("已取消自动开售功能");
                return;
            }
            if ((product.PutawayStartTime.Value - task.StartSaleTime).TotalSeconds>0)
            {
                //重新计算推送时间
                task.StartSaleTime = product.PutawayStartTime.Value;
                task.RemindTime = task.StartSaleTime.AddMinutes(-task.AdvanceMinutes);

                //提醒时间小于开售时间 取消提醒
                if (task.RemindTime < DateTime.Now)
                {
                    needPush = false;
                    TaskFinish("开售时间已变更并且已开售");
                    return;
                }
            }
            if (task.StartSaleTime < DateTime.Now.AddMinutes(-10))
            {
                needPush = false;
                TaskFinish("商品已开售");
                return;
            }
            //还没有到提醒时间
            if (task.RemindTime > DateTime.Now) {
                needPush = false;
                return;
            }

            //组装数据
            request.mallid = request.MallId = product.MallID;
            request.productid = product.ID;
            request.productname = product.Name;
            request.UserId = task.UID;
            request.saletime = task.StartSaleTime.ToString("yyyy-MM-dd HH:mm:ss");

            authApplyId = msgAuthApplyRecordRep.GetOne(x => x.MallId == task.MallID && x.UID == task.UID && x.TargetId ==  product.ID && x.SubscribeMsgNode == Enum.SubscribeMsgNodeType.Sale_Remind && x.Status == Mallcoo.Lib.Enum.Status.Normal)?.AuthApplyId ?? "";
        }

        /// <summary>
        /// 推送消息
        /// </summary>
        public void SendClientMessage()
        {
            if (!needPush)
            {
                return;
            }
            try
            {
                var res = SendMessageHelper<ProductSaleRemindMessageRequest>.Send(request, authApplyId);
                TaskFinish(res, Mallcoo.Lib.Enum.Status.Freezed);
            }
            catch (Exception ex)
            {
                TaskFinish(ex.Message);
            }
        }

        /// <summary>
        /// 任务状态变更
        /// </summary>
        /// <param name="msg"></param>
        /// <param name="status"></param>
        public void TaskFinish(string msg, Mallcoo.Lib.Enum.Status status = Mallcoo.Lib.Enum.Status.Deleted)
        {
            productSaleRemindTaskRep.UpdateOne(x => x.ID == _task.ID, x => x.Set(t => t.Status, status).Set(t => t.Remark, msg).Set(t => t.UpdateTime, DateTime.Now).Set(t => t.StartSaleTime, _task.StartSaleTime).Set(t => t.RemindTime, _task.RemindTime));
        }


    }
}
