using MongoDB.Driver;
using ShoppingMall.Entity;
using ShoppingMall.Task.OrderService.ClientMessage;
using ShoppingMall.Task.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService
{
    /// <summary>
    /// 商品即将开售任务数据补全
    /// </summary>
    public class ProductSaleRemindForDataService
    {
        #region 仓储
        /// <summary>
        /// 商品开售提醒任务
        /// </summary>
        private static ProductSaleRemindTaskRepository productSaleRemindTaskRep => MongoDB.Repository.RepositoryContainer.Resolve<ProductSaleRemindTaskRepository>();

        #endregion

        /// <summary>
        /// 消息业务模块
        /// </summary>
        private static string BUSINESS_MODULE_ID = "shoppingmall";

        /// <summary>
        /// 消息业务节点
        /// </summary>
        private static string BUSINESS_NODE_ID = "productsaleremind";


        public static void Job()
        {
            List<ProductSaleRemindTask> tasks = GetTasks();

            if (tasks.Count == 0) { return; }
            Dictionary<long, Dictionary<string, string>> mallMessageConfigDict = new Dictionary<long, Dictionary<string, string>>();
            var msgConfigs= MessageConfigService.GetInstance.GetConfigs(tasks.Select(x=>x.MallID).ToList());
            foreach (var task in tasks)
            {
                //先查询本地消息推送配置 如无在查（老）消息中心
                bool haveLocalConfig = GetLocalConfig(task, msgConfigs);
                if (haveLocalConfig) { continue; }

                Dictionary<string, string> configDict = new Dictionary<string, string>();
                if (!mallMessageConfigDict.ContainsKey(task.MallID))
                {
                    try
                    {
                        //获取消息模板配置
                        configDict = ClientMessage.SDK.SendMessageHelper.GetMessageTemplate(tasks[0].MallID, BUSINESS_MODULE_ID, BUSINESS_NODE_ID);
                        if (configDict.Count == 0)
                        {
                            FinishTask(task, "没有找到推送配置", Mallcoo.Lib.Enum.Status.Deleted);
                            continue;
                        }
                        mallMessageConfigDict.Add(task.MallID, configDict);
                    }
                    catch (Exception e)
                    {

                        FinishTask(task, e.Message, Mallcoo.Lib.Enum.Status.Deleted);
                        continue;
                    }

                }
                else
                {
                    configDict = mallMessageConfigDict[task.MallID];
                }
                var execteTime = ClientMessage.SDK.SendMessageHelper.GetExecuteTime(configDict, task.StartSaleTime);
                if (!execteTime.HasValue)
                {
                    FinishTask(task, "获取消息模板数据有误", Mallcoo.Lib.Enum.Status.Deleted);
                    continue;

                }
                task.RemindTime = execteTime.Value;
                task.AdvanceMinutes = Convert.ToInt32((task.StartSaleTime - execteTime.Value).TotalMinutes);
                FinishTask(task, "获取消息模板配置数据");
            }

        }

        /// <summary>
        /// 获取本地消息推送配置
        /// </summary>
        /// <param name="task"></param>
        /// <param name="msgConfigs"></param>
        /// <returns></returns>
        private static bool GetLocalConfig(ProductSaleRemindTask task, List<Entity.Other.MessageConfig> msgConfigs)
        {
            var config = msgConfigs.FirstOrDefault(x=>x.MallId==task.MallID)?.Configs?.FirstOrDefault(x=>x.MessageType==Enum.ClientMessageType.ProductOnSale)??null;
            if (config == null)
            {
                return false;
            }
            var execteTime = ClientMessage.SDK.SendMessageHelper.GetExecuteTime(config, task.StartSaleTime);
            if (!execteTime.HasValue)
            {
                return false;
            }
            task.RemindTime = execteTime.Value;
            task.AdvanceMinutes = Convert.ToInt32((task.StartSaleTime - execteTime.Value).TotalMinutes);
            FinishTask(task, "获取消息模板配置数据");
            return true;
        }

        /// <summary>
        /// 获取需要没有提醒时间的任务数据
        /// </summary>
        /// <returns></returns>
        private static List<ProductSaleRemindTask> GetTasks()
        {
            return productSaleRemindTaskRep.GetTaskList();
        }

        private static void FinishTask(ProductSaleRemindTask task, string msg, Mallcoo.Lib.Enum.Status status = Mallcoo.Lib.Enum.Status.Normal)
        {
            productSaleRemindTaskRep.UpdateOne(x => x.ID == task.ID, t => t
                .Set(x => x.RemindTime, task.RemindTime)
                .Set(x => x.AdvanceMinutes, task.AdvanceMinutes)
                .Set(x => x.Status, status)
                .Set(x => x.Remark, msg)
                .Set(x => x.UpdateTime, DateTime.Now));
        }

    }
}
