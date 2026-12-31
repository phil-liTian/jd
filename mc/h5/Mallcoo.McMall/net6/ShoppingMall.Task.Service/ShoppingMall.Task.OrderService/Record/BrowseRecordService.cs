using ShoppingMall.Entity;
using ShoppingMall.Repository;
using ShoppingMall.Task.OrderService.Record.BrowseNotify;
using ShoppingMall.Task.Repository;
using ShoppingMall.Task.Repository.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService.Record
{
    public class BrowseRecordService
    {
        #region 仓储
        /// <summary>
        /// 分享数据消息推送
        /// </summary>
        private static BrowseRecordRepository browseRecordRep => RepositoryContainer.Resolve<BrowseRecordRepository>();

        #endregion
        public static void Job()
        {
            var list = browseRecordRep.GetList(100);
            //Loger.GetInstance.LogInfo($"BrowseRecordService——执行{list.Count}条数据");
            var productIds = list.Select(x => x.TargetId).ToList();
            var skuIds = list.Select(x => x.TargetItemId).ToList();
            List<ProductKeyFieldRepModel> productList = new List<ProductKeyFieldRepModel>();
            List<ProductSpecKeyFieldRepModel> productSpecList = new List<ProductSpecKeyFieldRepModel>();
            using (UnitOfWork work = new UnitOfWork())
            {
                productList = work.ProductRep.GetProduct(x => productIds.Contains(x.ID));
                productSpecList = work.ProductSpec.GetProductSpec(x => productIds.Contains(x.ProductID) && skuIds.Contains(x.PropertyValueIds));
            }
            foreach (var item in list)
            {
                bool isOk = BrowseNotifyFactory(item, productList,productSpecList);
                browseRecordRep.UpdateRecord(item.ID, isOk);
            }

        }

        private static bool BrowseNotifyFactory(BrowseRecord record, List<ProductKeyFieldRepModel> productList, List<ProductSpecKeyFieldRepModel> productSpecList)
        {
            IBrowseNotify service = null;
            BaseBrowseMQBody mqBody = null;
            switch (record.BrowseType)
            {
                case Enum.BrowseTypeEnum.Product:
                    service = new BrowseProductNotify();
                    var product = productList.FirstOrDefault(x => x.Id == record.TargetId);
                    var productSpec = productSpecList.FirstOrDefault(x => x.PropertyValueIds == record.TargetItemId);
                    mqBody = GetBrowseProductMQBody(record, productList, productSpecList);
                    break;
                default:
                    break;
            }

            if (service != null)
            {
                return service.Notify(mqBody);
            }

            return false;
        }

        /// <summary>
        /// 获取商品分享被浏览 订阅消息body
        /// </summary>
        /// <param name="record"></param>
        /// <param name="productList"></param>
        /// <param name="productSpecList"></param>
        /// <returns></returns>
        private static BaseBrowseMQBody GetBrowseProductMQBody(BrowseRecord record, List<ProductKeyFieldRepModel> productList, List<ProductSpecKeyFieldRepModel> productSpecList)
        {
            var product = productList.FirstOrDefault(x => x.Id == record.TargetId);
            var productSpec = productSpecList.FirstOrDefault(x => x.PropertyValueIds == record.TargetItemId);
            BrowseProductMQBody mqBody = new BrowseProductMQBody
            {
                MallId = record.MallId,
                ShopId = record.TargetId,
                ProductId = record.TargetId,
                PropertyValueIds = record.TargetItemId,
                ShareSource = record.ShareSource,
                UID = record.UID,
                OccurTime = record.CreateTime,
                ProductCode = product?.Code,
                ProductName = product?.Name,
                PropertyValueNames = productSpec?.PropertyValueNames,
                ShareUID=record.ShareUID
            };
                
            return mqBody;
        }
    }
}
