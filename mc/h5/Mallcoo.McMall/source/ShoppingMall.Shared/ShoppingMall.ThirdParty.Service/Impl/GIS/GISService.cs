
using Newtonsoft.Json;
using ShoppingMall.ThirdParty.Service.Model.GIS;
using ShoppingMall.ThirdParty.Service.Model.JD;
using ShoppingMall.ThirdParty.Service.Model.JD.JDProduct;
using ShoppingMall.ThirdParty.Service.Model.UploadImg;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.TXGIS
{
    public class GISService
    {

        #region GetInstance

        private static Lazy<GISService> _instance = new Lazy<GISService>(() => new GISService());
        public static GISService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        
        public GISService()
        {
        }
        #endregion

        /// <summary>
        /// 腾讯解析地址API urls
        /// </summary>
        public readonly string TXGisUrl =  ConfigurationManager.AppSettings["TXGisUrl"]??"";

        public readonly string TXDistanceUrl = ConfigurationManager.AppSettings["TXDistanceUrl"]??"";

        public readonly string TXDistrictUrl = ConfigurationManager.AppSettings["TXDistrictUrl"]??"";

        public readonly string TXGEOKey = ConfigurationManager.AppSettings["TXGEOKey"]?? "";

        /// <summary>
        /// 地址解析（地址转坐标）
        /// </summary>
        /// <param name="address"></param>
        /// <returns></returns>
        public GeoCodeResponse InvokeGeoCoder(string address)
        {
            try
            {
                var client = new HttpClient();
                string requestUrl = TXGisUrl + "?address=" + address + "&key=" + TXGEOKey;
                var response = client.GetAsync(requestUrl);
                var responseData = response.Result.Content.ReadAsStringAsync().Result;
                return JsonConvert.DeserializeObject<GeoCodeResponse>(responseData);
            }
            catch (Exception ex)
            {
                throw new Exception("当前服务不可用", ex);
            }
        }

        /// <summary>
        /// 获取距离
        /// </summary>
        /// <param name="address"></param>
        /// <returns></returns>
        public DistanceResponse InvokeDistanc(string mode,string from,string to)
        {
            try
            {
                var client = new HttpClient();
                string requestUrl = TXDistanceUrl + "?mode=" + mode + "&from="+from+"&to="+to+"&key=" + TXGEOKey;
                var response = client.GetAsync(requestUrl);
                var responseData = response.Result.Content.ReadAsStringAsync().Result;
                return JsonConvert.DeserializeObject<DistanceResponse>(responseData);
            }
            catch (Exception ex)
            {
                throw new Exception("当前服务不可用", ex);
            }
        }

        /// <summary>
        /// 行政区号
        /// </summary>
        /// <param name="address"></param>
        /// <returns></returns>
        public DistrictResponse InvokeDistrict(string childId)
        {
            try
            {
                var client = new HttpClient();
                string requestUrl = TXDistrictUrl + "getchildren?id=" + childId + "&key=" + TXGEOKey;
                var response = client.GetAsync(requestUrl);
                var responseData = response.Result.Content.ReadAsStringAsync().Result;
                var res= JsonConvert.DeserializeObject<DistrictResponse>(responseData);

                if (res.status == 120)
                {
                    Thread.Sleep(1000);
                    res=InvokeDistrict(childId);
                }
                return res;

            }
            catch (Exception ex)
            {
                throw new Exception("当前服务不可用", ex);
            }
        }

        /// <summary>
        /// 逆地址解析（坐标转地址）
        /// </summary>
        /// <param name="lat"></param>
        /// <param name="ing"></param>
        /// <returns></returns>
        public GISBase<GetLocalDto> InvokeLocat(string lat,string ing)
        {
            try
            {
                var client = new HttpClient();
                string requestUrl = TXGisUrl + $"?location={lat},{ing}"  + "&key=" + TXGEOKey;
                var response = client.GetAsync(requestUrl);
                var responseData = response.Result.Content.ReadAsStringAsync().Result;
                var res = JsonConvert.DeserializeObject<GISBase<GetLocalDto>>(responseData);
                return res;
            }
            catch (Exception ex)
            {
                throw new Exception("当前服务不可用", ex);
            }

        }
    }
}
