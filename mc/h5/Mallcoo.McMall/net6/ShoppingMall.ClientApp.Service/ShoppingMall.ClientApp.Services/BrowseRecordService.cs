using Mc.Mall.Entity;
using ShoppingMall.ClientApp.Business;
using ShoppingMall.ClientApp.ServiceModel;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Service
{
    public class BrowseRecordService
    {
        #region GetInstance

        private static Lazy<BrowseRecordService> _instance = new Lazy<BrowseRecordService>(() => new BrowseRecordService());
        public static BrowseRecordService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        private BrowseRecordService() { }
        #endregion

        /// <summary>
        /// 添加浏览记录
        /// </summary>
        /// <param name="request"></param>
        /// <param name="browseType"></param>
        /// <returns></returns>
        public ResponseModel Browse(ProductBrowseRequest request, long uid, BrowseTypeEnum browseType)
        {
            var result = new ResponseModel();
            BrowseRecord record = new BrowseRecord();
            long shareUid = UserInfoBusiness.GetInstance.GetUserNo(request.ShareUserNo);
            //自己浏览自己分销不做记录
            if (shareUid == uid && shareUid!=0) {
                return result;
            }
            //BrowseRecordBusiness.GetInstance.GetRecord(request.MallId,uid,shareUid,request.ProductId,request.PropertyValueIds,browseType);
            record.MallId = request.MallId;
            record.ShopId = request.ShopId;
            record.BrowseType = browseType;
            record.UID = uid;
            record.ShareSource = request.ShareSource;
            record.TargetId = request.ProductId;
            record.TargetItemId = request.PropertyValueIds;
            record.ShareUID = shareUid;
            record.Pushed = false;
            record.CreateTime = DateTime.Now;
            record.UpdateTime = DateTime.Now;
            BrowseRecordBusiness.GetInstance.InsertRecord(record);
            return result;
        }
    }
}
