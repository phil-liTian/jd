using ASP.NetWebAPIClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UniqueCode.ServiceModel;

namespace UniqueCode.Client
{
    /// <summary>
    /// 唯一码客户端
    /// </summary>
    public class UniqueCodeAPIClient : APIClient<ResponseModel>
    {
        #region GetInstance

        private static Lazy<UniqueCodeAPIClient> _instance = new Lazy<UniqueCodeAPIClient>(() => new UniqueCodeAPIClient(WebConfig.SiteDomain_UniqueCodeService));
        /// <summary>
        /// 获取实例
        /// </summary>
        public static UniqueCodeAPIClient GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        private UniqueCodeAPIClient(string baseUrl)
            : base(baseUrl)
        { }

        #endregion

        
        /// <summary>
        /// 默认参数
        /// </summary>
        protected override IDictionary<string, string> DefaultParameters
        {
            get { return null; }
        }

        /// <summary>
        /// 异常信息处理
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="result"></param>
        /// <param name="message"></param>
        protected override void ErrorResult<T>(ref T result, string message)
        {
            (result as ResponseModel).Message = message;
            (result as ResponseModel).Code = UniqueCode.Code.CodeEnum.Error;
        }

        /// <summary>
        /// 根据ID获取10位唯一码
        /// </summary>
        /// <param name="ucType">类型</param>
        /// <param name="id">自增id</param>
        /// <returns></returns>
        public ResponseModel<string> GetNum10ByID(TableType ucType, long id)
        {
            var data = new Dictionary<string, string>();
            data["ucType"] = ((int)ucType).ToString();
            data["id"] = id.ToString();
            var result = Get<ResponseModel<string>>(UniqueCodeAPIUrlConfig.UniqueCode_GetNum10ByID, data);
            return result;
        }

        /// <summary>
        /// 根据ID获取8位唯一码
        /// </summary>
        /// <param name="ucType">类型</param>
        /// <param name="id">自增id</param>
        /// <returns></returns>
        public ResponseModel<string> GetNum8ByID(TableType ucType, long id)
        {
            var data = new Dictionary<string, string>();
            data["ucType"] = ((int)ucType).ToString();
            data["id"] = id.ToString();
            var result = Get<ResponseModel<string>>(UniqueCodeAPIUrlConfig.UniqueCode_GetNum8ByID, data);
            return result;
        }

    }
}
