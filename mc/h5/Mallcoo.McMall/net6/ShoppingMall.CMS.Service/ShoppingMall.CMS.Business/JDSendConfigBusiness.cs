//using CMS.Auth.ServiceModel;
using Mall.Entity;
using Mc.MPUserIdentity.ContractModel;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.Repository.MongoDB;
using ShoppingMall.Entity;
using ShoppingMall.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;
using ShoppingMall.CMS.Repository;
using ShoppingMall.ThirdParty.Service.Impl.TXGIS;
using ShoppingMall.ThirdParty.Service.Model.GIS;
using ShoppingMall.ThirdParty.Service.Impl.JD;
using ShoppingMall.ThirdParty.Service.Model.JD.OrderJDSend;
using ShoppingMall.ThirdParty.Service.Common;

namespace ShoppingMall.CMS.Business
{
    public class JDSendConfigBusiness
    {
        #region GetInstance

        private static Lazy<JDSendConfigBusiness> _instance = new Lazy<JDSendConfigBusiness>(() => new JDSendConfigBusiness());
        public static JDSendConfigBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion


        JDSendConfigRepository JDSendConfigRep
        {
            get { return RepositoryContainer.Resolve<JDSendConfigRepository>(); }
        }

        public Result<JDSendConfig> Get(long mallID,long shopID)
        {
            var result = new Result<JDSendConfig>() { };
            var entity = this.JDSendConfigRep.Get(r => r.MallID == mallID && r.ShopID==shopID);
            result.Data = entity;
            return result;
        }

        public Result AddUpdate(JDSendConfig model, CMSUserSModel user)
        {
            var result = new Result();
            #region 基础数据校验

            if (string.IsNullOrEmpty(model.ShopAddress))
            {
                throw new Exception("请输入商户发货地址");
            }

            else if (string.IsNullOrEmpty(model.ContactName))
            {
                throw new Exception("请输入商户联系人姓名");
            }

            else if (string.IsNullOrEmpty(model.ContactPhone))
            {
                throw new Exception("请输入商户联系人电话");
            }

            #endregion

            #region 校验地址的经纬度是否正确

            //GeoCodeResponse response = GISService.GetInstance.InvokeGeoCoder(model.ShopAddress);

            //if (response.status != 0)
            //{
            //    throw new Exception("地址解析错误，请填写正确的商户地址。错误代码："+response.message);
            //}

            //model.Latitude = response.result.location.lat.ToString();
            //model.Longitude = response.result.location.lng.ToString();
            model.CoordinateType = "T";//默认腾讯坐标系
            #endregion

            //#region 同步门店信息到京东
            //var shopCompact = MallShopBusiness.GetInstance.GetShopCompact(model.MallID,model.ShopID);

            //StoreDataSyncRequst request = new StoreDataSyncRequst()
            //{
            //    storeSync = new StoreSync()
            //    {
            //        storeType = "VA",
            //        sourceVendorCode = model.MallID.ToString(),//商家编码
            //        sourceVendorName = shopCompact.Data.MallName,//商家名称
            //        sourceStoreCode = model.ShopID.ToString(),//门店编码
            //        sourceStoreName = shopCompact.Data.MallName+"--"+shopCompact.Data.Name,//门店名称
            //        addressType = 1,
            //        storeDetailAddress = model.ShopAddress,
            //        storeContact = model.ContactName,
            //        storeMobile = model.ContactPhone,
            //        storeLatitude = model.Latitude,
            //        storeLongitude = model.Longitude,
            //        coordinateType = model.CoordinateType,
            //        storeStatus = 0,
            //    },
            //    pin="111"
            //};

            //var jdStoreDataSyncesponse = JDSendService.GetInstance.InvokeJDSendAPI<StoreDataSyncResponse>(request, JDUrlConfig.StoreDataSync,true);

            //if (jdStoreDataSyncesponse.response.content.statusCode != 0)
            //{
            //    throw new Exception("门店信息同步到JD失败，请联系管理员");
            //}

            //#endregion

            var entity = this.JDSendConfigRep.Get(r => r.MallID == model.MallID && r.ShopID == model.ShopID);

            if (entity == null)
            {
                model.Creator = user.Name;
                model.CreatorID = user.ID;
                this.JDSendConfigRep.Insert(model);
            }
            else
            {
                this.JDSendConfigRep.UpdateOne(r => r.ID == entity.ID, r => r.Set(t => t.Updater, user.Name)
                .Set(t => t.UpdaterID, user.ID)
                .Set(t => t.ShopAddress, model.ShopAddress)
                .Set(t => t.ContactName, model.ContactName)
                .Set(t => t.ContactPhone, model.ContactPhone)
                .Set(t => t.Latitude, model.Latitude)
                .Set(t => t.Longitude, model.Longitude)
                .Set(t => t.CoordinateType, model.CoordinateType)
                );
            }
            return result;
        }
    }
}
