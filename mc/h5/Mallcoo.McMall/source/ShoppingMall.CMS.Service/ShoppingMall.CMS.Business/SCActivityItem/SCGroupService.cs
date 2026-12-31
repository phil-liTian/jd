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
    /// 补差 活动关联的 团购 活动
    /// </summary>
    public class SCGroupService : ISCActivityItem
    {

        /// <summary>
        /// 拼团 活动仓储
        /// </summary>
        GroupActivityRepository GroupActivityRep => RepositoryContainer.Resolve<GroupActivityRepository>();

        /// <summary>
        /// 拼团内容 仓储
        /// </summary>
        GroupItemsRepository GroupItemsRep => RepositoryContainer.Resolve<GroupItemsRepository>();

        /// <summary>
        /// 拼团阶梯价格 仓储
        /// </summary>
        GroupLadderItemsRepository GLadderItemsRep => RepositoryContainer.Resolve<GroupLadderItemsRepository>();


        public void GetItemList(SCActivityRequest request, List<SCActivity> list, List<SCActivityModel> scActivityModels)
        {
            if (request.RefType != Enum.SCActivity.RefType.Group)
            {
                return;
            }
            var gaIds = list.Select(x => x.RefID).ToList();

            var gaList = GroupActivityRep.GetList(o => o.MallID == request.MallID && gaIds.Contains(o.ID));

            var scGroupModels = JsonConvert.DeserializeObject<List<SCGroupModel>>(JsonConvert.SerializeObject(gaList));

            foreach (var scActivityModel in scActivityModels)
            {
                var scGroupModel = scGroupModels.FirstOrDefault(x => x.ID == scActivityModel.RefID);

                scActivityModel.SCGroupModel = scGroupModel;
            }
        }


        public void GetSelectData(SCRefListRequest request, List<SCRefListModel> dataList)
        {
            if (request.RefType != Enum.SCActivity.RefType.Group)
            {
                return;
            }
            //获取当前生效中、即将上线的拼团活动（上下线的都需要获取）
            var gaList = GroupActivityRep.GetList(x => x.Status != Mallcoo.Lib.Enum.Status.Deleted
            && x.MallID == request.MallID && x.ETime > DateTime.Now).OrderByDescending(x => x.ID);
            #region 拼接结果集

            foreach (var item in gaList)
            {
                dataList.Add(new SCRefListModel()
                {
                    RefID = item.ID,
                    RefName = (item.IsOnLine ? "[上线中]" : "[未上线]") + item.Name
                });
            }

            #endregion
        }

        public void GetRefItemList(SCRefShopRequest request, Dictionary<long, SCShopRate> scShopRateDic, Dictionary<string, SCSkuRate> scSkuRateDic, List<SCRefShopMobel> scRefShopList, List<SCRefSkuModel> scRefSkuList)
        {
            if (request.RefType != Enum.SCActivity.RefType.Group)
            {
                return;
            }

            var groupActivity = GroupActivityRep.Get(x => x.MallID == request.MallID && x.ID == request.RefID);

            var groupItemList = GroupItemsRep.GetList(x => x.GAID == request.RefID && x.Status == Mallcoo.Lib.Enum.Status.Normal);

            var groupItemIds = groupItemList.Select(x => x.ID).ToList();

            var groupLadderItemList = GLadderItemsRep.GetList(x => groupItemIds.Contains(x.GItemID));

            var propertyValueIdsList = groupItemList.Select(x => x.PropertyValueIds).ToList();
            var productIdList = groupItemList.Select(x => x.ItemID).Distinct().ToList();

            #region 获取商品规格、商户基础信息

            List<ShopInfoModel> shopList = new List<ShopInfoModel>();
            List<Product> productList = new List<Product>();
            List<ProductPropertyValue> productPropertyValues = new List<ProductPropertyValue>();
            List<ProductSpec> specList = new List<ProductSpec>();
            List<ProductSpecExpenses> specExpList = new List<ProductSpecExpenses>();
            List<Photo> photoUrls = new List<Photo>();

            using (Repository.UnitOfWork work = new Repository.UnitOfWork())
            {
                //商品
                productList = work.ProductRep.GetList(x => x.MallID == request.MallID && productIdList.Contains(x.ID)).ToList();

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

            foreach (var gItem in groupItemList)
            {
                var rate = request.DefaultRate;
                var isNew = true;
                #region 基础数据获取和校验

                var product = productList.FirstOrDefault(x => x.ID == gItem.ItemID);
                if (product == null)
                {
                    continue;
                }

                var spec = specList.FirstOrDefault(x => x.PropertyValueIds == gItem.PropertyValueIds);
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

                var groupLadderItems = groupLadderItemList.Where(x => x.GItemID == gItem.ID).ToList();
                if (groupLadderItems.Count <= 0)
                {
                    continue;
                }
                var groupPriceDesc = GetGroupPriceDesc(groupLadderItems);//拼团价格描述


                #region 图片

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

                if (scSkuRateDic.ContainsKey(gItem.PropertyValueIds))
                {
                    rate = scSkuRateDic[gItem.PropertyValueIds].Rate;
                    isNew = false;
                }

                #endregion

                #endregion

                SCRefSkuModel scRefSkuModel = new SCRefSkuModel()
                {
                    ShopID = shop.ShopID,
                    ShopName = shop.ShopName,
                    ProductName = product.Name,
                    ProductID = gItem.ItemID,
                    PropertyValueIds = gItem.PropertyValueIds,
                    PropertyValueNames = spec.PropertyValueNames,
                    Rate = rate,
                    SeckillPrice = 0,
                    GroupPriceDesc = groupPriceDesc,
                    SumPrice = specExp.SumPrice,
                    Photo = photoFullUrl,
                    IsNew = isNew,
                };

                scRefSkuList.Add(scRefSkuModel);
            }

            #endregion
        }

        /// <summary>
        /// 获取拼团价格描述
        /// </summary>
        /// <param name="gLadderItems"></param>
        /// <returns></returns>
        private string GetGroupPriceDesc(List<GroupLadderItems> gLadderItems)
        {
            string groupPriceDesc = "";//拼团价格描述
            //如果是普通拼团，且存在拼主价，则返回"拼团价10元，拼主价8元"
            //如果是阶梯拼团，则按阶梯顺序返回，如"第一阶梯：拼团价10元，拼主价8元；第二阶梯：拼团价7元，拼主价6元；第三阶梯：拼团价5元，拼主价4元"

            var gLadderItemsDic = gLadderItems.GroupBy(x => x.GLadderID).OrderBy(x => x.Key).ToList();

            if (gLadderItemsDic.Count() > 1)
            {
                int index = 1;
                foreach (var glItems in gLadderItemsDic)
                {

                    if (index != 1)
                    {
                        groupPriceDesc += "<br>";
                    }
                    groupPriceDesc += "第" + index + "阶梯：拼团价" + glItems.FirstOrDefault(x => x.GLItemType == Enum.GLItemType.GroupPrice).GroupPrice;
                    if (glItems.Any(x => x.GLItemType == Enum.GLItemType.LearderPrice))
                    {
                        groupPriceDesc += "，拼主价" + glItems.FirstOrDefault(x => x.GLItemType == Enum.GLItemType.LearderPrice).GroupPrice;
                    }
                    index++;
                }
            }
            else
            {
                var groupPrice = gLadderItemsDic.FirstOrDefault().FirstOrDefault(x => x.GLItemType == Enum.GLItemType.GroupPrice).GroupPrice;

                groupPriceDesc = "拼团价" + groupPrice;

                if (gLadderItemsDic.FirstOrDefault().Any(x => x.GLItemType == Enum.GLItemType.LearderPrice))
                {
                    groupPriceDesc += "，拼主价" + gLadderItemsDic.FirstOrDefault().FirstOrDefault(x => x.GLItemType == Enum.GLItemType.LearderPrice).GroupPrice;
                }
            }

            return groupPriceDesc;

        }

    }
}
