using Mc.Mall.SharedRepository;
using Mc.MPUserIdentity.Business.model;
using Mc.MPUserIdentity.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MPUserIdentity.Business
{
    /// <summary>
    /// 查询商家相关信息
    /// </summary>
    public class SPShopBiz
    {
        /// <summary>
        /// 商户仓储
        /// </summary>
        ShopRepo shopRep
        {
            get { return RepositoryContainer.Resolve<ShopRepo>(); }
        }
        //GetShopListByMallId

        #region 根据商场ID查询有效商家列表

        /// <summary>
        /// 获取商场业态列表与商家列表
        /// </summary>
        /// <param name="mallId">商场编号</param>
        /// <returns>商铺列表</returns>
        public ShopDataModel GetShopListByMallId(long mallId)
        {
            var shopData = new ShopDataModel();
            // 商场业态
            var resultList = new List<ShopCommercial>();
            //商场下商户数据
            var shopList = new List<ShopModel>();
            var list = shopRep.GetShopListByMallId(mallId: mallId);
            if(list!=null && list.Count>0)
            {
                ShopCommercial commercialEn;
                ShopModel shopEn;
                foreach(var item in list)
                {
                    var shopCommEntity = resultList.Find(x => x.ID == item.CommercialTypeID);
                    if(shopCommEntity == null)
                    {
                        commercialEn = new ShopCommercial();
                        commercialEn.ID = item.CommercialTypeID;
                        commercialEn.Name = item.CommercialTypeName;
                        resultList.Add(commercialEn);
                    }
                    var selShop = shopList.Find(x => x.ID == item.ID);
                    if(selShop==null)
                    {
                        shopEn = new ShopModel();
                        shopEn.ID = item.ID;
                        shopEn.Name = item.Name;
                        shopEn.Logo = item.Logo;
                        shopEn.TypeID = item.CommercialTypeID;
                        shopList.Add(shopEn);
                    }
                }
            }
            shopData.data2 = resultList;
            shopData.data = shopList;
            return shopData;
        }

        #endregion 

    }
}
