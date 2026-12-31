using ShoppingMall.Entity.DouDian;
using ShoppingMall.Enum.Task;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ShoppingMall.Task.Repository.DouDian
{
    /// <summary>
    /// 抖店订单解密任务表 仓储
    /// </summary>
    public class DouDianOrderDecryptTaskRepository : ShoppingMallBaseRepository_Mongo<DouDianOrderDecryptTask, string>
    {
        /// <summary>
        /// 新增一条数据
        /// </summary>
        /// <param name="task"></param>
        public void Add(DouDianOrderDecryptTask task)
        {
            Insert(task);
        }

        /// <summary>
        /// 新增一条数据
        /// </summary>
        /// <param name="msgID"></param>
        /// <param name="request"></param>
        public void Add(string msgID, string request)
        {
            DouDianOrderDecryptTask task = new DouDianOrderDecryptTask()
            {
                MsgID = msgID,
                RequestJson = request,
                TaskStatus = TaskStatus.Wait,
                PlannedTime = DateTime.Now,
                CreateTime = DateTime.Now,
                UpdateTime = DateTime.Now
            };

            Add(task);
        }

        /// <summary>
        /// 获取指定消息对应的解密任务
        /// </summary>
        /// <param name="msgID">消息ID</param>
        /// <returns></returns>
        public DouDianOrderDecryptTask GetByMsgID(string msgID)
        {
            var filter = Filter.Where(x => x.MsgID == msgID);

            return Get(filter);
        }
    }
}
