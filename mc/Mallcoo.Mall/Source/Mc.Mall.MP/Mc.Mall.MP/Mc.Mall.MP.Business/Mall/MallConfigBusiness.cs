using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Mall.Entity;
using Mc.Mall.Enum;
using Mc.Mall.MP.Repository;
using MongoDB.Repository;

namespace Mc.Mall.MP.Business
{
    public class MallConfigBusiness
    {
        private  MallConfigRepo mallConfigRepo = new MallConfigRepo();

        public async Task ModifyMallConfig(long ID, List<ShopCollate> datalist, bool IsBranWallEnable, List<long> RecommendShopList, string BranWallPhoto, ShopListDisplayType ShopListDisplayType,long CMSUserID,string CMSUserName)
        {
            MallConfig entity = new MallConfig() {
                ID = ID,
                ShopCollateList = datalist,
                IsBranWallEnable= IsBranWallEnable,
                RecommendShopList= IsBranWallEnable == true ? RecommendShopList:new List<long>(),
                BranWallPhoto= IsBranWallEnable == true ? BranWallPhoto:"",
                ShopListDisplayType= ShopListDisplayType,
                UpdatorID = CMSUserID,
                Updator = CMSUserName
            };
            
            await mallConfigRepo.ModifyMallConfig(entity);

        }
    }
}
