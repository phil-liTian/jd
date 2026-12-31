using MongoDB.Driver;
using ShoppingMall.Entity;
using ShoppingMall.Task.Repository;
using ShoppingMall.Web.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService
{
    public class AdjustBonusRateTaskService
    {
        /// <summary>
        /// 仅对数据库操作，重试没有意义，所以该任务不支持重试，仅执行一次
        /// </summary>
        private static int ExcuteCount = 2;


        #region 仓储
        /// <summary>
        /// 积分调整任务
        /// </summary>
        private static AdjustBonusRateTaskRepository adjustBonusRep { get { return MongoDB.Repository.RepositoryContainer.Resolve<AdjustBonusRateTaskRepository>(); } }

        /// <summary>
        /// 商城基础配置
        /// </summary>
        private static MallConfigRepository mallConfigRep { get { return MongoDB.Repository.RepositoryContainer.Resolve<MallConfigRepository>(); } }

        /// <summary>
        /// 精选商品
        /// </summary>
        private static ProductChosenRepository productChosenRep { get { return MongoDB.Repository.RepositoryContainer.Resolve<ProductChosenRepository>(); } }


        /// <summary>
        /// 拼团活动
        /// </summary>
        private static GroupActivityRepository groupActivityRep => MongoDB.Repository.RepositoryContainer.Resolve<GroupActivityRepository>();
        /// <summary>
        /// 拼团明细
        /// </summary>
        private static GroupItemsRepository groupItemsRep => MongoDB.Repository.RepositoryContainer.Resolve<GroupItemsRepository>();
        /// <summary>
        /// 拼团阶梯价格
        /// </summary>
        private static GroupLadderItemsRepository groupLadderItemsRep => MongoDB.Repository.RepositoryContainer.Resolve<GroupLadderItemsRepository>();

        /// <summary>
        /// 秒杀
        /// </summary>
        private static SeckillRepository SeckillRep => MongoDB.Repository.RepositoryContainer.Resolve<SeckillRepository>();

        #endregion

        /// <summary>
        /// 调整积分
        /// </summary>
        public static void AdjustBonus()
        {
            var task = adjustBonusRep.Get(x => x.Status == Mallcoo.Lib.Enum.Status.Normal && x.AdjustTime <= DateTime.Now);
            if (task == null)
            {
                return;
            }
            task.ProductMoney = 1.00M;
            MallConfig mallConfig = mallConfigRep.Get(r => r.MallID == task.MallID);
            try
            {
                //数据校验
                CheckData(task, mallConfig);

                //调整积分
                //1.ProductSpecExpences中的积分Point值
                //2.Product中的Point值
                //3.ProductChosen精选商品的Point值
                AdjustBonusTask(task, mallConfig);

                //任务完成
                FinishTask(task.ID);
            }
            catch (Exception ex)
            {
                FinishTask(task.ID, ex.Message);
            }
        }

        /// <summary>
        /// 数据验证
        /// </summary>
        /// <param name="task"></param>
        /// <param name="mallConfig"></param>
        private static void CheckData(AdjustBonusRateTask task, MallConfig mallConfig)
        {
            int productBonusInt = (int)task.ProductBonus;
            if (task.ProductBonus <= 0 || task.ProductBonus != productBonusInt)
            {
                throw new Exception("积分金额换算比率的【积分】必须要是大于0的整数");
            }

            if (mallConfig != null && mallConfig.ProductBonus == task.ProductBonus)
            {
                throw new Exception("待更新积分比例与实际数据一致，无需重复更新");
            }
        }

        /// <summary>
        /// 调整积分
        /// </summary>
        /// <param name="task"></param>
        /// <param name="mallConfig"></param>
        private static void AdjustBonusTask(AdjustBonusRateTask task, MallConfig mallConfig)
        {
            using (UnitOfWork context = new UnitOfWork())
            {
                //仅更新正常状态下的价格体系，已经删除的不在更新
                IQueryable<ProductSpecExpenses> specExpListCursor = context.ProductSpecExpenses.GetList(x => x.MallID == task.MallID && x.Status == Mallcoo.Lib.Enum.Status.Normal).OrderByDescending(o => o.ID);
                int pageSize = 1000, pageIndex = 1;
                var specExpPageList = new List<ProductSpecExpenses>();
                do
                {
                    var productChosenDic = new Dictionary<long, decimal>();
                    if (pageIndex <= 0) { pageIndex = 1; }
                    specExpPageList = specExpListCursor.Skip(pageSize * (pageIndex - 1)).Take(pageSize).ToList();
                    pageIndex++;
                    if (specExpPageList == null || specExpPageList.Count == 0) { break; }

                    //1.修改价格规格体系表SpecExpences
                    //2.自建商品，如果当前为默认规格的价格，则需要修改商品表Product
                    //获取需要调整的精选商品
                    var noContinue = UpdateSpecExpencesAndProduct(context, task, specExpPageList, productChosenDic);
                    if (!noContinue)
                    {
                        continue;
                    }

                    //3.需要修改精选商品
                    UpdateProductChoose(productChosenDic);

                } while (specExpPageList.Count == pageSize);
               
            }
            //4.更新拼团商品积分
            UpdateGroupPrice(task);

            //5.更新秒杀商品的积分
            UpdateSeckillProduct(task);

            //6.更新mallcooConfig
            UpdateMallConfig(task, mallConfig);
        }

        /// <summary>
        /// 调整价格规格体系表SpecExpences、Product表以及获取需要调整的精选商品
        /// </summary>
        /// <param name="context"></param>
        /// <param name="task"></param>
        /// <param name="specExpPageList"></param>
        /// <param name="productChosenDic"></param>
        private static bool UpdateSpecExpencesAndProduct(UnitOfWork context, AdjustBonusRateTask task, List<ProductSpecExpenses> specExpPageList, Dictionary<long, decimal> productChosenDic)
        {

            var productSpecIDs = specExpPageList.Select(x => x.ProductSpecID).Distinct().ToList();
            var productSpecList = context.ProductSpec.GetList(x => productSpecIDs.Contains(x.ID)).ToList();
            if (productSpecList == null || productSpecList.Count == 0)
            {
                return false;//未找到对应规格的异常数据，直接跳过
            }
            var productSpecDic = productSpecList.ToDictionary(x => x.ID);

            var productIDs = specExpPageList.Select(x => x.ProductID).Distinct().ToList();
            var productList = context.ProductRep.GetList(x => productIDs.Contains(x.ID)).ToList();
            if (productList == null || productList.Count == 0)
            {
                return false;//未找到对应商品的异常数据，直接跳过
            }
            var productDic = productList.ToDictionary(x => x.ID);

            foreach (var specExp in specExpPageList)
            {
                if (productSpecDic.ContainsKey(specExp.ProductSpecID) == false)
                {
                    continue;
                }
                ProductSpec spec = productSpecDic[specExp.ProductSpecID];

                if (productDic.ContainsKey(specExp.ProductID) == false)
                {
                    continue;
                }
                Product product = productDic[specExp.ProductID];

                //1.修改价格规格体系表SpecExpences
                UpdateSpecExpences(context, task, specExp);

                if (spec.IsDefault)
                {

                    //3. 自建商品，如果当前为默认规格的价格，则需要修改商品表Product
                    UpdateProduct(context, product, specExp);

                    //获取需要修改精选商品：【需要考虑无对应精选商品的情况】
                    GetUpdateProductChosenList(task, specExp, spec, productChosenDic);
                }

            }
            context.Save();
            return true;
        }

        /// <summary>
        /// 调整ProductSpecExpenses的积分
        /// </summary>
        /// <param name="context"></param>
        /// <param name="task"></param>
        /// <param name="specExp"></param>
        private static void UpdateSpecExpences(UnitOfWork context, AdjustBonusRateTask task, ProductSpecExpenses specExp)
        {
            var points = ProductHelper.GetPointByPrice(task.ProductMoney, task.ProductBonus, specExp.SumPrice, specExp.Price);
            if (specExp.Points == points)
            {
                return;//积分值相同时不更新，直接跳过
            }
            specExp.Points = points;
            context.ProductSpecExpenses.Update(specExp);
        }

        /// <summary>
        /// 获取需要调整的ProductChosen 数据
        /// </summary>
        /// <param name="task"></param>
        /// <param name="specExp"></param>
        /// <param name="spec"></param>
        /// <param name="productChosenDic"></param>
        private static void GetUpdateProductChosenList(AdjustBonusRateTask task, ProductSpecExpenses specExp, ProductSpec spec, Dictionary<long, decimal> productChosenDic)
        {
            var productChosenList = productChosenRep.GetList(x => x.MallID == task.MallID && x.ItemID == spec.ProductID);
            if (productChosenList != null && productChosenList.Count > 0)
            {
                productChosenList.ForEach(x =>
                {
                    if (x.Point != specExp.Points && !productChosenDic.ContainsKey(x.ID))
                    {
                        productChosenDic.Add(x.ID, specExp.Points);
                    }
                });
            }
        }

        /// <summary>
        /// 调整Product积分
        /// </summary>
        /// <param name="context"></param>
        /// <param name="product"></param>
        /// <param name="specExp"></param>
        private static void UpdateProduct(UnitOfWork context, Product product, ProductSpecExpenses specExp)
        {
            if ((product.ProductSource == Enum.ProductSource.SelfCreated || product.ProductSource == Enum.ProductSource.None) && product.Bonus != specExp.Points)
            {
                product.Bonus = specExp.Points;
                context.ProductRep.Update(product);
            }
        }

        /// <summary>
        /// 调整精选商品的积分
        /// </summary>
        /// <param name="productChosenDic"></param>
        private static void UpdateProductChoose(Dictionary<long, decimal> productChosenDic)
        {
            foreach (var item in productChosenDic)
            {
                productChosenRep.UpdateOne(x => x.ID == item.Key, u => u.Set(x => x.Point, item.Value));
            }
        }

        /// <summary>
        /// 任务成功更新MallConfig积分金额换算比率
        /// </summary>
        /// <param name="task"></param>
        /// <param name="mallConfig"></param>
        private static void UpdateMallConfig(AdjustBonusRateTask task, MallConfig mallConfig)
        {
            if (mallConfig == null)
            {
                //mallConfig = new MallConfig();
                //mallConfig.ProductBonus = task.ProductBonus;
                //mallConfigRep.Insert(mallConfig);
            }
            else
            {
                // 更新结束后需要给mallconfig 更新值
                mallConfigRep.UpdateOne(o => o.MallID == task.MallID, x => x.Set(u => u.ProductBonus, task.ProductBonus));
            }
        }

        /// <summary>
        /// 完成任务
        /// </summary>
        /// <param name="ID"></param>
        private static void FinishTask(string ID, string msg = "成功")
        {
            adjustBonusRep.UpdateOne(x => x.ID == ID, u => u
            .Set(x => x.Status, Mallcoo.Lib.Enum.Status.Deleted)
            .Set(x => x.Message, msg)
            .Set(x => x.UpdateTime, DateTime.Now));
        }


        /// <summary>
        /// 更新拼团商品设置的拼团价格
        /// </summary>
        /// <param name="task"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        private static void UpdateGroupPrice(AdjustBonusRateTask task, int pageIndex = 1, int pageSize = 100)
        {
            var gActivity = groupActivityRep.GetList(task.MallID,pageIndex , pageSize);
            if (gActivity.Count == 0) {
                return;
            }
            var gAIds = gActivity.Select(x => x.ID).ToList();
            var gItemIds = groupItemsRep.GetList(gAIds)?.Select(x=>x.ID)?.ToList()??new List<long>();
            var gLadderItems = groupLadderItemsRep.GetList(gItemIds);
            foreach (var item in gLadderItems)
            {
                if (task.ProductMoney == 0) {
                    continue;
                }
                var points = ProductHelper.GetPointByPrice(task.ProductMoney, task.ProductBonus, item.GroupPrice, item.Price);
                if (item.Points == points)
                {
                    continue;//积分值相同时不更新，直接跳过
                }
                groupLadderItemsRep.UpdateOne(x=>x.ID==item.ID,t=>t.Set(o=>o.Points, (int)points));
            }

            if (gActivity.Count == pageSize) {
                UpdateGroupPrice(task,pageIndex+1,pageSize);
            }

        }

        /// <summary>
        /// 更新秒杀商品的秒杀价格
        /// </summary>
        /// <param name="task"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        private static void UpdateSeckillProduct(AdjustBonusRateTask task, int pageIndex = 1, int pageSize = 100) {
            var seckills = SeckillRep.GetList(task.MallID, pageIndex, pageSize);
            if (seckills.Count == 0)
            {
                return;
            }
         
           
            foreach (var item in seckills)
            {
                if (task.ProductMoney == 0)
                {
                    continue;
                }
                foreach (var it in item.Items)
                {
                    var points = ProductHelper.GetPointByPrice(task.ProductMoney, task.ProductBonus, it.SeckillPrice, it.Price);
                    if (it.Points == points)
                    {
                        continue;//积分值相同时不更新，直接跳过
                    }
                    it.Points = points;
                }
                SeckillRep.UpdateOne(x => x.ID == item.ID, t => t.Set(o => o.Items, item.Items));
            }

            if (seckills.Count == pageSize)
            {
                UpdateSeckillProduct(task, pageIndex + 1, pageSize);
            }
        }
    }
}
