using ShoppingMall.ClientApp.Business;
using ShoppingMall.ClientApp.ServiceModel.Request;
using ShoppingMall.ClientApp.ServiceModel;
using ShoppingMall.Entity;
using ShoppingMall.Web.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ShoppingMall.Enum;
using Mc.Mall.Entity;

namespace ShoppingMall.ClientApp.Service
{
    public class ShareRecordService
    {
        #region GetInstance

        private static Lazy<ShareRecordService> _instance = new Lazy<ShareRecordService>(() => new ShareRecordService());
        public static ShareRecordService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        private ShareRecordService() { }
        #endregion

        /// <summary>
        /// 添加分享记录
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel Share(ProductShareRequest request, long uid, ShareTypeEnum shareType)
        {
            var result = new ResponseModel();
            ShareRecord record = new ShareRecord();
            record.MallId = request.MallId;
            record.ShopId = request.ShopId;
            record.ShareType = shareType;
            record.UID = uid;
            record.ShareSource = request.ShareSource;
            record.TargetId = request.ProductId;
            record.TargetItemId = request.PropertyValueIds;
            record.Pushed = false;
            record.CreateTime = DateTime.Now;
            record.UpdateTime = DateTime.Now;
            ShareRecordBusiness.GetInstance.InsertRecord(record);
            return result;
        }
    }
}
