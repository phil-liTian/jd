using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.Repository.MongoDB.PointsCash;
using ShoppingMall.Entity;
using ShoppingMall.Entity.PointsCash;
using ShoppingMall.Enum;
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
    /// 积分抵现
    /// </summary>
    public class SCPointsCashService : ISCActivityItem
    {
        #region 仓储
        PointsCashActivityRepository pointsCashActivityRepo => RepositoryContainer.Resolve<PointsCashActivityRepository>();
        #endregion
        public void GetItemList(SCActivityRequest request, List<SCActivity> list, List<SCActivityModel> scActivityModels)
        {
            if (request.RefType != Enum.SCActivity.RefType.PointsCash)
            {
                return;
            }
            var actIds = list.Select(x => x.RefID).ToList();
            var pointsCashActList = pointsCashActivityRepo.GetList(o => o.MallID == request.MallID && actIds.Contains(o.ID));
            var scPointsCashModels = ModelConverter.ConvertObject<List<PointsCashActivity>, List<SCPointsCashModel>>(pointsCashActList);
            foreach (var scActivityModel in scActivityModels)
            {
                var scPointsCashModel= scPointsCashModels.FirstOrDefault(x => x.ID == scActivityModel.RefID);
                scActivityModel.SCPointsCashModel = scPointsCashModel;
            }
        }

        public void GetRefItemList(SCRefShopRequest request, Dictionary<long, SCShopRate> scShopRateDic, Dictionary<string, SCSkuRate> scSkuRateDic, List<SCRefShopMobel> scRefShopList, List<SCRefSkuModel> scRefSkuList)
        {
            if (request.RefType != Enum.SCActivity.RefType.PointsCash)
            {
                return;
            }
            var pointsCashAct= pointsCashActivityRepo.Get(request.RefID);
            if (pointsCashAct.JoinType == PointsCashJoinType.AllShop)
            {
                var allShops = MallShopBusiness.GetInstance.GetShopByMallID(request.MallID);
                foreach (var shop in allShops)
                {
                    var rate = request.DefaultRate;
                    var isNew = true;
                    if (shop.ShopID == BusinessConfig.VirtulShopID)
                    {
                        continue;//公共商品库商品不参与补差
                    }

                    if (scShopRateDic.ContainsKey(shop.ShopID))
                    {
                        rate = scShopRateDic[shop.ShopID].Rate;
                        isNew = false;
                    }

                    scRefShopList.Add(new SCRefShopMobel()
                    {
                        ID = shop.ShopID,
                        Name = shop.ShopName,
                        Rate = rate,
                        IsNew = isNew
                    });
                }
            }
            else if(pointsCashAct.ShopIDList!=null && pointsCashAct.ShopIDList.Count>0){

                var shops = MallShopBusiness.GetInstance.GetShopByMallID(request.MallID, pointsCashAct.ShopIDList);
                foreach (var shop in shops)
                {
                    var rate = request.DefaultRate;
                    var isNew = true;
                    if (shop.ShopID == BusinessConfig.VirtulShopID)
                    {
                        continue;//公共商品库商品不参与补差
                    }

                    if (scShopRateDic.ContainsKey(shop.ShopID))
                    {
                        rate = scShopRateDic[shop.ShopID].Rate;
                        isNew = false;
                    }

                    scRefShopList.Add(new SCRefShopMobel()
                    {
                        ID = shop.ShopID,
                        Name = shop.ShopName,
                        Rate = rate,
                        IsNew = isNew
                    });
                }
            }
        }

        public void GetSelectData(SCRefListRequest request, List<SCRefListModel> dataList)
        {
            if (request.RefType != Enum.SCActivity.RefType.PointsCash)
            {
                return;
            }
            var list = pointsCashActivityRepo.GetList(x => x.Status != Mc.Mall.Enum.Status.Deleted
            && x.MallID == request.MallID && x.EndTime > DateTime.Now).OrderByDescending(x => x.ID).ToList();

            foreach (var item in list)
            {
                dataList.Add(new SCRefListModel()
                {
                    RefID = item.ID,
                    RefName = (item.IsOnline ? "[上线中]" : "[未上线]") + item.Name
                });
            }
        }
    }
}
