using ShoppingMall.Entity;
using ShoppingMall.Task.OrderService.Record.ShareNotify;
using ShoppingMall.Task.Repository;
using ShoppingMall.Task.Repository.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService.Record
{
    public class ShareRecordService
    {
        #region 仓储
        /// <summary>
        /// 分享数据消息推送
        /// </summary>
        private static ShareRecordRepository shareRecordRep => MongoDB.Repository.RepositoryContainer.Resolve<ShareRecordRepository>();

        #endregion


        public static void Job()
        {
            var list = shareRecordRep.GetList(50);
            Loger.GetInstance.LogInfo($"ShareRecordService——执行{list.Count}条数据");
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
                bool isOk = ShareNotifyFactory(item, productList, productSpecList);
                shareRecordRep.UpdateRecord(item.ID, isOk);
            }

        }

        private static bool ShareNotifyFactory(ShareRecord record, List<ProductKeyFieldRepModel> productList, List<ProductSpecKeyFieldRepModel> productSpecList)
        {
            IShareNotify service = null;
            BaseShareMQBody mqBody = null;
            switch (record.ShareType)
            {
                case Enum.ShareTypeEnum.Product:
                    service = new ShareProductNotify();
                    var product = productList.FirstOrDefault(x => x.Id == record.TargetId);
                    var productSpec = productSpecList.FirstOrDefault(x => x.PropertyValueIds == record.TargetItemId);
                    mqBody = GetShareProductMQBody(record, productList, productSpecList);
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
        /// 获取商品分享 订阅消息body
        /// </summary>
        /// <param name="record"></param>
        /// <param name="productList"></param>
        /// <param name="productSpecList"></param>
        /// <returns></returns>
        private static ShareProductMQBody GetShareProductMQBody(ShareRecord record, List<ProductKeyFieldRepModel> productList, List<ProductSpecKeyFieldRepModel> productSpecList) {
            var product = productList.FirstOrDefault(x => x.Id == record.TargetId);
            var productSpec = productSpecList.FirstOrDefault(x => x.PropertyValueIds == record.TargetItemId);
            ShareProductMQBody mqBody = new ShareProductMQBody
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
            };
            return mqBody;
        }
    }
}
