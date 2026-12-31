
using ShoppingMall.ThirdParty.Service.Model.JD;
using ShoppingMall.ThirdParty.Service.Model.JD.JDProduct;
using ShoppingMall.ThirdParty.Service.Model.UploadImg;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.UploadImg
{
    public class UploadImgService: BaseService
    {

        #region GetInstance

        private static Lazy<UploadImgService> _instance = new Lazy<UploadImgService>(() => new UploadImgService());
        public static UploadImgService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        
        public UploadImgService()
        {
        }
        #endregion

        /// <summary>
        /// Upload2 文件服务器地址
        /// </summary>
        public readonly string Upload2URL = ConfigurationManager.AppSettings["img_Upload2"].ToString();

        /// <summary>
        /// 调用JD接口同步
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="request"></param>
        /// <param name="JDAPIMethodUrl"></param>
        /// <returns></returns>
        public UploadImgResponse InvokeUploadImgAPI<T>(UploadImgResquest request) where T : class, new()
        {
            UploadImgResponse response = new UploadImgResponse();

            string result = string.Empty;

            string reqeustUrl = string.Format(Upload2URL+"/Upload/UploadFile?type={0}&pid={1}&folder={2}&fileType{3}", request.type, request.pid,request.folder,request.fileType);

            response = Common.CommonUtil.PostRequestWithHeader<UploadImgResponse>(reqeustUrl, new Dictionary<string, string>(), "", out result);
            
            return response;

        }
       
    }
}
