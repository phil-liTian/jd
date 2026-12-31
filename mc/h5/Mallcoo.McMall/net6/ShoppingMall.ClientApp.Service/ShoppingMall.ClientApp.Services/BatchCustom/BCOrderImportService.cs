using ShoppingMall.ClientApp.Business.BatchCustom;
using ShoppingMall.ClientApp.Code;
using ShoppingMall.ClientApp.ServiceModel;
using ShoppingMall.ClientApp.ServiceModel.BatchCustom.Request;
using ShoppingMall.ClientApp.ServiceModel.Custom.Response;
using System;

namespace ShoppingMall.ClientApp.Service.BatchCustom
{
    /// <summary>
    /// 批量下单导入记录
    /// </summary>
    public class BCOrderImportService
    {
        #region GetInstance

        private static Lazy<BCOrderImportService> _instance = new Lazy<BCOrderImportService>(() => new BCOrderImportService());
        public static BCOrderImportService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion

        /// <summary>
        /// 获取3D预览数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel<GetOrderPreDataModel> GetPreData(GetImportPreDataRequest request)
        {
            var result = new ResponseModel();
            if (string.IsNullOrWhiteSpace(request.UniqueCode) || request.MallID <= 1000)
            {
                result.Code = CodeEnum.ParameterError;
                result.Message = "参数错误";
            }
            return BCOrderImportBussiness.GetInstance.GetPreData(request);
        }
    }
}
