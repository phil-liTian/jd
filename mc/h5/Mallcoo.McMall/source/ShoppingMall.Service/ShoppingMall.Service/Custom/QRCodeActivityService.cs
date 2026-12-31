using ShoppingMall.ContractModel;
using ShoppingMall.ContractModel.Custom;
using ShoppingMall.Entity.Custom;
using ShoppingMallService.Business.Custom;
using System;

namespace ShoppingMall.Service.Custom
{
    /// <summary>
    /// 私定二维码活动
    /// </summary>
    public class QRCodeActivityService
    {
        #region GetInstance
        private static Lazy<QRCodeActivityService> _lazy = new Lazy<QRCodeActivityService>(() => { return new QRCodeActivityService(); });
        public static QRCodeActivityService GetInstance
        {
            get { return _lazy.Value; }
        }
        private QRCodeActivityService() { }


        #endregion

        /// <summary>
        /// 获取私定二维码 code
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="corderID"></param>
        /// <param name="corderDetailID"></param>
        /// <param name="barCode"></param>
        /// <param name="type"></param>
        /// <param name="operatorName"></param>
        /// <param name="operatorID"></param>
        /// <returns></returns>
        public ResponseModel<GetProductQRCodeDTO> GetQRCode(long mallId, long corderID, long corderDetailID, string barCode, int type, string operatorName, long operatorID)
        {
            var result = new ResponseModel<GetProductQRCodeDTO>();
            result.Data = new GetProductQRCodeDTO();
            if (string.IsNullOrWhiteSpace(barCode))
            {
                result.Code = -1;
                result.Message = "参数有误";
                return result;
            }
            var act = QRCodeActivityBusiness.GetInstance.GetQRCodeActivity(mallId);
            QRCodeActivityItem actItem = null;
            if (act != null)
            {
                actItem = QRCodeActivityBusiness.GetInstance.GetQRCodeActivityItem(mallId, act.ID);
            }
            var res = QRRecordBussiness.GetInstance.SaveQRRecord(mallId, corderID, corderDetailID, barCode, actItem, type, operatorName, operatorID);
            if (res.Code != 1)
            {
                result.Code = -1;
                result.Message = res.Message;
                return result;
            }
            result.Data = res.Data;
            return result;
        }
    }
}
