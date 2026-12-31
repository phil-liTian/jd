using Newtonsoft.Json;
using Org.BouncyCastle.Asn1.Ocsp;
using ShoppingMall.ClientApp.ServiceModel;
using ShoppingMall.ClientApp.ServiceModel.Request;
using ShoppingMall.ClientApp.ServiceModel.Response;
using ShoppingMall.General.GeneralRepository;
using ShoppingMall.Repository;
using ShoppingMall.ThirdParty.Service.Impl.TiktokApplet;
using ShoppingMall.ThirdParty.Service.Impl.TiktokApplet.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Business
{
    /// <summary>
    /// 抖音小程序相关
    /// </summary>
    public class TiktokBusiness
    {
        #region GetInstance
        private static Lazy<TiktokBusiness> _instance = new Lazy<TiktokBusiness>(() => new TiktokBusiness());

        public static TiktokBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }


        #endregion

        #region 仓储
        private TiktokAppletConfigRepository tiktokConfigRep => RepositoryContainer.Resolve<TiktokAppletConfigRepository>();
        #endregion

        public async Task<ResponseModel<TiktokGetPhoneNumModel>> GetPhoneNumber(TiktokGetPhoneNumRequest request)
        {
            var result = new ResponseModel<TiktokGetPhoneNumModel>();
            if (request.MallID <= 0 || string.IsNullOrWhiteSpace(request.Code) || string.IsNullOrWhiteSpace(request.IV) || string.IsNullOrWhiteSpace(request.EncryptedData))
            {
                result.Code = Code.CodeEnum.ParameterError;
                result.Message = "参数错误";
                return result;
            }
            var config = tiktokConfigRep.GetByMallID(request.MallID) ?? new Entity.TiktokAppletConfig();
            var req = new ThirdParty.Service.Impl.TiktokApplet.Request.Jscode2sessionRequest
            {
                appid = config.AppID,
                code = request.Code,
                secret = config.AppSecret
            };
            var res = await Jscode2sessionService.GetInstance.Execute(req, config.MallID, "");
            if (res.ErrNo != 0)
            {
                result.Code = Code.CodeEnum.Error;
                result.Message = "获取会话key失败";
                return result;
            }
            var jsonStr = TiktokRSAService.GetPhoneNumber(request.EncryptedData, res.Data.session_key, request.IV);
            if (string.IsNullOrWhiteSpace(jsonStr))
            {
                result.Code = Code.CodeEnum.Error;
                result.Message = "解密失败";
                return result;
            }
            result.Data = JsonConvert.DeserializeObject<TiktokGetPhoneNumModel>(jsonStr);
            return result;
        }

        /// <summary>
        /// 获取抖音号
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public ResponseModel<TiktokConfigModel> GetTiktokConfig(long mallId)
        {
             var config=tiktokConfigRep.GetByMallID(mallId);
            return ResponseModel<TiktokConfigModel>.Success(new TiktokConfigModel
            {
                TiktokNo = config?.TiktokNo??"",
                KfTiktokNo=config?.KfTiktokNo??""
            });
        }
    }
}
