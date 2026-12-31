using MongoDB.Driver;
using ShoppingMall.Entity;
using ShoppingMall.Task.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace ShoppingMall.Task.OrderService.Config
{
    /// <summary>
    /// 商场隐藏公共商品库商品C端展示
    /// </summary>
    public class MallHidePCLProductService
    {
        #region GetInstance
        private static Lazy<MallHidePCLProductService> _lazy = new Lazy<MallHidePCLProductService>(() => { return new MallHidePCLProductService(); });
        public static MallHidePCLProductService GetInstance => _lazy.Value;
        private MallHidePCLProductService() { }
        #endregion

        #region init
        MallHidePCLProductTaskRepository mallHidePCLProductrRep => MongoDB.Repository.RepositoryContainer.Resolve<MallHidePCLProductTaskRepository>();

        ProductCategoryMapRepository productCategoryMapRep => MongoDB.Repository.RepositoryContainer.Resolve<ProductCategoryMapRepository>();
        #endregion

        /// <summary>
        /// 商场隐藏公共商品库商品C端展示任务
        /// </summary>
        public void Job()
        {
            MallHidePCLProductTask task = GetTask();
            if (task == null) return;
            int pageIndex = 1;
            int pageSize = 1000;
            string tracId = Guid.NewGuid().ToString("N");
            Loger.GetInstance.LogInfo($"MallHidePCLProductTask 开始执行商场：{task.MallId}", tracId);
            try
            {
                List<long> productIds = new List<long>();
                do
                {
                    productIds = GetPCLProducts(pageIndex: pageIndex, pageSize: pageSize);

                    productCategoryMapRep.UpdateMany(x => x.MallID == task.MallId && productIds.Contains(x.ProductID) && x.IsDisplayOnList == task.HidePCL, t => t.Set(x => x.IsDisplayOnList, !task.HidePCL));
                    Loger.GetInstance.LogInfo($"MallHidePCLProductTask {task.MallId} 当前执行：{productIds.Count}条数据,{JsonConvert.SerializeObject(productIds)}", tracId);
                    pageIndex++;
                } while (productIds.Count == pageSize);
                updateTask(task.ID, "执行成功", true);
                Loger.GetInstance.LogInfo($"MallHidePCLProductTask 执行商场：{task.MallId}全部成功", tracId);
            }
            catch (Exception ex)
            {
                updateTask(task.ID, $"执行失败:{ex.Message}", false);
                Loger.GetInstance.LogInfo($"MallHidePCLProductTask 执行失败商场：{task.MallId}，失败原因：{ex.Message} ", tracId);
            }

        }

        private void updateTask(long id, string msg, bool isOk)
        {
            mallHidePCLProductrRep.UpdateOne(x => x.ID == id, t => t.Set(x => x.Message, msg).Set(x => x.UpdateTime, DateTime.Now).Set(x => x.Status, isOk ? Mallcoo.Lib.Enum.Status.Deleted : Mallcoo.Lib.Enum.Status.Freezed));
        }

        private List<long> GetPCLProducts(int pageIndex = 1, int pageSize = 1000)
        {
            using (UnitOfWork work = new UnitOfWork())
            {
                return work.ProductRep.GetList(x => x.MallID == 0 && x.Status == Mallcoo.Lib.Enum.Status.Normal)
                     .OrderBy(x => x.ID).Skip((pageIndex - 1) * pageSize).Take(pageSize).Select(x => x.ID).ToList();
            }
        }

        private MallHidePCLProductTask GetTask()
        {
            return mallHidePCLProductrRep.GetTask();
        }
    }
}
