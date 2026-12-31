using ShoppingMall.ClientApp.Repository.Mongo;
using ShoppingMall.ClientApp.ServiceModel;
using ShoppingMall.ClientApp.ServiceModel.Response;
using ShoppingMall.Enum;
using ShoppingMall.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Service
{
    /// <summary>
    /// 第三方协议
    /// </summary>
    public class ThirdAgreementService
    {
        #region GetInstance
        private static Lazy<ThirdAgreementService> _instance = new Lazy<ThirdAgreementService>(() => new ThirdAgreementService());

        public static ThirdAgreementService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion

        #region 仓储
        ThirdAgreementRepository thirdAgreementRep => RepositoryContainer.Resolve<ThirdAgreementRepository>();
        #endregion

        /// <summary>
        /// 获取第三方协议
        /// </summary>
        /// <param name="thirdApiType"></param>
        /// <returns></returns>
        public ResponseModel<ThirdAgreementDto> GetAgreement(ThirdApiType thirdApiType)
        {
            var data = thirdAgreementRep.GetInfoByType(thirdApiType);
            var result = new ResponseModel<ThirdAgreementDto>();
            result.Data = new ThirdAgreementDto
            {
                Content = data?.Content ?? ""
            };
            return result;
        }
    }
}
