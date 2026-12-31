using ShoppingMall.Entity;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.Repository
{
    public class ProductSaleRemindTaskRepository : ShoppingMallBaseRepository_Mongo<ProductSaleRemindTask, string>
    {

       
        public List<ProductSaleRemindTask> GetTasks() {
            List<ProductSaleRemindTask> tasks = new List<ProductSaleRemindTask>();
            var filter = Filter.Where(x => x.Status == Mallcoo.Lib.Enum.Status.Normal);
            filter = Filter.And(filter,Filter.Where(x=>x.RemindTime!=default(DateTime)));
            filter = Filter.And(filter,Filter.Where(x=>x.RemindTime<=DateTime.Now.ToUniversalTime()));
            var sort = Sort.Ascending(x => x.RemindTime);
            tasks = GetList(filter,sort:sort);

            return tasks;
        }


        /// <summary>
        /// 获取没有提醒时间数据的任务
        /// </summary>
        /// <returns></returns>
        public List<ProductSaleRemindTask> GetTaskList()
        {
            List<ProductSaleRemindTask> tasks = new List<ProductSaleRemindTask>();
            var filter = Filter.Where(x => x.Status == Mallcoo.Lib.Enum.Status.Normal);
            filter = Filter.And(filter, Filter.Where(x => x.RemindTime == default(DateTime)));
            var sort = Sort.Ascending(x => x.RemindTime);
            tasks = GetList(filter, sort: sort);

            return tasks;
        }
    }
}
