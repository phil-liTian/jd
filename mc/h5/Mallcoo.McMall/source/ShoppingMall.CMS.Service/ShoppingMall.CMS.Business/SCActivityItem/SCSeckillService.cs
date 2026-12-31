using Mc.Mall.Service.ContractModel;
using Newtonsoft.Json;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.Repository.MongoDB;
using ShoppingMall.Entity;
using ShoppingMall.Repository;
using ShoppingMall.Web.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Business.SCActivityItem
{
    /// <summary>
    /// 补差 活动关联的 秒杀 活动
    /// </summary>
    public class SCSeckillService : ISCActivityItem
    {

        /// <summary>
        /// 秒杀 活动仓储
        /// </summary>
        SeckillRepository SeckillRep => RepositoryContainer.Resolve<SeckillRepository>();

        public  void GetItemList(SCActivityRequest request, List<SCActivity> list, List<SCActivityModel> scActivityModels)
        {
            if (request.RefType != Enum.SCActivity.RefType.SecKill)
            {
                return;
            }
            var secKillIds = list.Select(x => x.RefID).ToList();

            var secKillList = SeckillRep.GetList(o => o.MallID == request.MallID && secKillIds.Contains(o.ID));

            var scSecKillModels = JsonConvert.DeserializeObject<List<SCSecKillModel>>(JsonConvert.SerializeObject(secKillList));

            foreach (var scActivityModel in scActivityModels)
            {
                var scSecKillModel = scSecKillModels.FirstOrDefault(x => x.ID == scActivityModel.RefID);

                scActivityModel.SCSecKillModel = scSecKillModel;
            }
        }

        public void GetSelectData(SCRefListRequest request, List<SCRefListModel> dataList)
        {
            if (request.RefType != Enum.SCActivity.RefType.SecKill)
            {
                return;
            }
            //获取当前生效中、即将上线的秒杀活动（上下线的都需要获取）
            var seckills = SeckillRep.GetList(x => x.Status != Mallcoo.Lib.Enum.Status.Deleted
            && x.MallID == request.MallID && x.EndTime > DateTime.Now).OrderByDescending(x => x.ID);
            #region 拼接结果集

            foreach (var item in seckills)
            {
                dataList.Add(new SCRefListModel()
                {
                    RefID = item.ID,
                    RefName = (item.IsOnline ? "[上线中]" : "[未上线]") + item.Name
                });
            }

            #endregion
        }

        public void GetRefItemList(SCRefShopRequest request, Dictionary<long, SCShopRate> scShopRateDic, Dictionary<string, SCSkuRate> scSkuRateDic, List<SCRefShopMobel> scRefShopList, List<SCRefSkuModel> scRefSkuList)
        {
            if (request.RefType != Enum.SCActivity.RefType.SecKill)
            {
                return;
            }
            var secKill = SeckillRep.Get(x => x.MallID == request.MallID && x.ID == request.RefID);

            var propertyValueIdsList = secKill.Items.Select(x => x.PropertyValueIds).ToList();

            #region 获取商品规格、商户基础信息

            List<ShopInfoModel> shopList = new List<ShopInfoModel>();
            List<ProductPropertyValue> productPropertyValues = new List<ProductPropertyValue>();
            List<ProductSpec> specList = new List<ProductSpec>();
            List<ProductSpecExpenses> specExpList = new List<ProductSpecExpenses>();
            List<Photo> photoUrls = new List<Photo>();

            using (Repository.UnitOfWork work = new Repository.UnitOfWork())
            {
                //规格
                specList = work.ProductSpec.GetList(x => x.MallID == request.MallID
                && propertyValueIdsList.Contains(x.PropertyValueIds) && x.Status == Mallcoo.Lib.Enum.Status.Normal).ToList();

                //规格价格
                var specIds = specList.Select(x => x.ID).Distinct().ToList();
                specExpList = work.ProductSpecExpenses.GetListBySpecIDs(request.MallID,specIds).ToList();

                //商品属性
                var productIds = specList.Select(x => x.ProductID).Distinct().ToList();
                productPropertyValues = work.PropertyValueRep.GetList(x => productIds.Contains(x.ProductID) && x.Status == Mallcoo.Lib.Enum.Status.Normal).ToList();

                //商户信息
                var shopIds = specList.Select(x => x.ShopID).Distinct().ToList();
                Dictionary<long, List<long>> mallShopIdDic = new Dictionary<long, List<long>>();
                mallShopIdDic.Add(request.MallID, shopIds);
                shopList = MallShopBusiness.GetInstance.GetShopByIDsFromLocal(mallShopIdDic);

                // 获取商品图片
                photoUrls = ProductBusiness.GetInstance.GetPhotoByPIDList(productIds, true, ShoppingMall.Enum.PhotoType.ProductPhoto);
            }

            #endregion

            #region 拼接结果集

            foreach (var item in secKill.Items)
            {
                var rate = request.DefaultRate;
                var isNew = true;
                #region 基础数据获取和校验

                var spec = specList.FirstOrDefault(x => x.PropertyValueIds == item.PropertyValueIds);
                if (spec == null)
                {
                    continue;
                }

                var specExp = specExpList.FirstOrDefault(x => x.ProductID == spec.ProductID && x.ProductSpecID == spec.ID);
                if (specExp == null)
                {
                    continue;
                }

                var shop = shopList.FirstOrDefault(x => x.ShopID == spec.ShopID);
                if (shop == null || shop.ShopID == BusinessConfig.VirtulShopID)
                {
                    continue;//公共商品库商品不参与补差
                }

                //图片
                string photoUrl = "";
                var firstPropertyId = Convert.ToInt64(spec.PropertyValueIds.Split(',').FirstOrDefault());
                var mappedPropertyValue = productPropertyValues.FirstOrDefault(x => x.ID == firstPropertyId);
                if (mappedPropertyValue != null && string.IsNullOrEmpty(mappedPropertyValue.ImgUrl) == false)
                {
                    photoUrl = mappedPropertyValue.ImgUrl;
                }
                else
                {
                    var photo = photoUrls.FirstOrDefault(t => t.RID == spec.ProductID);
                    photoUrl = photo?.Url;
                }
                string photoFullUrl = string.IsNullOrEmpty(photoUrl) ? "" : ImageUtility.GetPhotoByUrl(photoUrl, 0, 0, PhotoResizeTypeEnum.Scaling);

                if (scSkuRateDic.ContainsKey(item.PropertyValueIds))
                {
                    rate = scSkuRateDic[item.PropertyValueIds].Rate;
                    isNew = false;
                }

                #endregion

                SCRefSkuModel scRefSkuModel = new SCRefSkuModel()
                {
                    ShopID = shop.ShopID,
                    ShopName = shop.ShopName,
                    ProductName = item.ProductName,
                    ProductID = item.ProductID,
                    PropertyValueIds = item.PropertyValueIds,
                    PropertyValueNames = spec.PropertyValueNames,
                    Rate = rate,
                    SeckillPrice = item.SeckillPrice,
                    SumPrice = specExp.SumPrice,
                    Photo = photoFullUrl,
                    IsNew = isNew,
                };

                scRefSkuList.Add(scRefSkuModel);
            }

            #endregion

        }

    }
}
