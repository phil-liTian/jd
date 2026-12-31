using Mc.HF.ContractModels;
using MongoDB.Driver;
using ShoppingMall.ContractModel;
using ShoppingMall.ContractModel.PutInProduct;
using ShoppingMall.Entity;
using ShoppingMall.Enum.PutInProduct;
using ShoppingMall.Repository;
using ShoppingMall.Task.OrderService.Service;
using ShoppingMall.Task.Repository;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService
{
    /// <summary>
    /// 秒杀相关
    /// </summary>
    public class SeckillService
    {
        #region GetInstance

        private static Lazy<SeckillService> _instance = new Lazy<SeckillService>(() => new SeckillService());
        public static SeckillService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion

        #region 仓储
        private SeckillRepository seckillRep => RepositoryContainer.Resolve<SeckillRepository>();
        #endregion


        /// <summary>
        /// 库存释放
        /// </summary>
        /// <param name="limit"></param>
        /// <returns></returns>
        public JobResponse<string> ExpireHandle(int limit = 3)
        {
            List<Seckill> list = seckillRep.GetExpireAct(limit);
            if (list.Count == 0)
            {
                return JobResponse<string>.Ok("暂无可执行任务");
            }
            string str = "";
            foreach (var seckill in list)
            {
                try
                {
                    ReturnSeckillStock(seckill);
                    seckillRep.UpdateOne(x => x.ID == seckill.ID, x => x.Set(t => t.IsRelease, true)
                    .Set(t=>t.IsOnline,false)
                    .Set(t => t.UpdateTime, DateTime.Now)
                    .Set(t => t.Updator, "库存自动释放"));
                }
                catch (Exception ex)
                {
                    str += $"{seckill.ID}:{ex.Message}";
                }
            }
            if (!string.IsNullOrWhiteSpace(str))
            {
                return JobResponse<string>.Ok("执行失败：" + str);
            }
            return JobResponse<string>.Ok("执行成功");

        }


        /// <summary>
        /// 活动还库存
        /// </summary>
        /// <param name="seckill"></param>
        private void ReturnSeckillStock(Seckill seckill)
        {
            var items = seckill?.Items.Where(t => t.PutInId != 0).Select(o => o.PutInId).ToList();
            if (items.Count > 0)
            {
                var response = ShoppingMall.Service.Client.APIClient.GetInstance.GetPutInProduct(new GetPutInProductRequest
                {
                    MallId = seckill.MallID,
                    PutType = (int)PutTypeEnum.Seckill,
                    PutInIds = items
                });
                if (response.Code != 1)
                {
                    throw new Exception(response.Message);
                }
                var updItems = new List<UpdateItem>();

                foreach (var item in response.Data.PutInProducts)
                {
                    updItems.Add(new UpdateItem
                    {
                        ProductID = item.ProductID,
                        ShopID = item.ShopID,
                        Stock = -item.StoreOverCount,
                        SkuID = item.SkuID,
                        ChildItemId = item.ChildItemId
                    });
                }
                var res = PutInProducts(new PutInProductRequest
                {
                    MallID = seckill.MallID,
                    PutType = (int)PutTypeEnum.Seckill,
                    ThirdID = seckill.ID + "",
                    ThirdName = seckill.Name,
                    OperateTime = seckill.UpdateTime,
                    Operater = seckill.Updator,
                    OperaterID = seckill.CreatorID,
                    AddCollection = null,
                    UpdCollection = updItems,
                    DelCollection = null
                });
                // 库存投放失败
                if (res.Code != 1)
                {
                    using (var work = new UnitOfWork())
                    {
                        PutInProductError(work, res.Data?.ErrorList);
                    }
                }
            }
        }

        /// <summary>
        /// 库存投放
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public JobResponse<PutInProductResponse> PutInProducts(PutInProductRequest request)
        {
            var result = new JobResponse<PutInProductResponse>();
            try
            {
                var response = ShoppingMall.Service.Client.APIClient.GetInstance.PutInProduct(request);
                result.Code = response.Code == 1 ? 1 : -1;
                result.Data = response.Data;
            }
            catch (Exception e)
            {

                throw new Exception(e.Message);
            }
            return result;

        }

        /// <summary>
        /// 组装错误信息
        /// </summary>
        /// <param name="work"></param>
        /// <param name="errors"></param>
        /// <exception cref="Exception"></exception>
        public void PutInProductError(UnitOfWork work, IEnumerable<ErrorInfo> errors)
        {
            if (errors == null)
            {
                return;
            }
            //输出没有库存的商品
            var productids = errors.Select(o => o.ProductId).ToList();
            var specIds = errors.Select(o => o.SpecId).ToList();
            var products = work.ProductRep.GetList(o => productids.Contains(o.ID)).ToDictionary(o => o.ID, t => t.Name);
            var productSpecs = work.ProductSpec.GetList(o => specIds.Contains(o.ID) && productids.Contains(o.ProductID)).ToDictionary(o => o.ID + "_" + o.ProductID, t => t.PropertyValueNames);
            StringBuilder str = new StringBuilder();
            str.Append("商品库存不够：");
            foreach (var item in errors)
            {
                str.Append($"{products[item.ProductId]}({productSpecs[item.SpecId + "_" + item.ProductId]})");
            }
            throw new Exception(str.ToString());
        }
    }
}
