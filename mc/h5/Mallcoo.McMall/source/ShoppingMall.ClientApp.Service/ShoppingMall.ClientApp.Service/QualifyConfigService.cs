using ShoppingMall.ClientApp.Business;
using ShoppingMall.ClientApp.ServiceModel.Response;
using ShoppingMall.ClientApp.ServiceModel;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Service
{
    /// <summary>
    /// 资质管理
    /// </summary>
    public class QualifyConfigService
    {
        #region GetInstance

        private static Lazy<QualifyConfigService> _instance = new Lazy<QualifyConfigService>(() => new QualifyConfigService());
        public static QualifyConfigService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        private QualifyConfigService() { }
        #endregion

        /// <summary>
        /// 获取资质信息
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="shopId"></param>
        /// <param name="qualifyType"></param>
        /// <returns></returns>
        public ResponseModel<QualifyConfigDto> GetQualify(long mallId,long shopId,QualifyType qualifyType) {
            ResponseModel<QualifyConfigDto> res = new ResponseModel<QualifyConfigDto>();
            res.Data = new QualifyConfigDto();
            var data = QualifyConfigBusiness.GetInstance.GetInfo(mallId,shopId,qualifyType);
            res.Data.ShowQualify = data?.IsOpen ?? false;
            res.Data.Desc = res.Data.ShowQualify?(data?.Desc ?? ""):"";
            return res;
        }
    }
}
