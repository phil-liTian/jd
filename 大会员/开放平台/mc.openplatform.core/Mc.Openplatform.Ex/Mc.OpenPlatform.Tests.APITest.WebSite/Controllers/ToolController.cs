using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using Mc.OpenPlatform.Tests.APITest.WebSite.Core;
using Mc.OpenPlatform.Tests.APITest.WebSite.Models;
using Microsoft.AspNetCore.Mvc;

namespace Mc.OpenPlatform.Tests.APITest.WebSite.Controllers
{
    public class ToolController : Controller
    {
        public ActionResult Postman()
        {
            return View();
        }

        public ActionResult Signature()
        {
            return View();
        }

        #region Post提交

        /// <summary>
        /// Post提交
        /// </summary>
        /// <param name="JsonData">数据</param>
        /// <returns></returns>
        [AllowMallcooOrigin]
        public  async Task<ActionResult> PostAsync(string PostUrl, string AppID,string PublicKey,string PrivateKey,string TimeStamp, string JsonData)
        {
            var result = true;
            var mess = "";
            ResponseModel rModel = new ResponseModel();
            //待加密字符串（顺序必须一致，大小写必须相同）
            var encryptString = "{publicKey:" + PublicKey + ",timeStamp:" + TimeStamp + ",data:" + JsonData + ",privateKey:" + PrivateKey + "}";
            //生成[签名字符串](使用MD516位加密)
            var sign = WebCommon.GetMd5Str(encryptString);

            //设置HttpClientHandler的AutomaticDecompression
            var handler = new HttpClientHandler() { AutomaticDecompression = DecompressionMethods.GZip };

            using (var http = new HttpClient(handler))
            {
                http.Timeout = new TimeSpan(0, 0, 10);
                var content = new StringContent(JsonData, Encoding.UTF8, "application/json");
                http.DefaultRequestHeaders.Add("AppID", AppID);
                http.DefaultRequestHeaders.Add("TimeStamp", TimeStamp);
                http.DefaultRequestHeaders.Add("PublicKey", PublicKey);
                http.DefaultRequestHeaders.Add("Sign", sign);
                rModel.RequestHeader = http.DefaultRequestHeaders.ToString();
                try
                {
                    var response = await http.PostAsync(PostUrl, content);
                    //确保HTTP成功状态值
                    response.EnsureSuccessStatusCode();
                    //await异步读取最后的JSON（注意此时gzip已经被自动解压缩了，因为上面的AutomaticDecompression = DecompressionMethods.GZip）
                    rModel.ResponseBody = await response.Content.ReadAsStringAsync();
                    //获取返回头
                    rModel.ResponseHeader = response.Headers.ToString();
                    //获取状态码
                    rModel.StatusCodeInt = (int)response.StatusCode;
                    rModel.StatusCodeDes = response.StatusCode.ToString();
                }
                catch (Exception e) {
                    result = false;
                    mess = e.Message;
                }

                return Json(new { success= result, data= rModel ,mess= mess });
            }
        }
        #endregion

        #region 生成签名字符串

        /// <summary>
        /// 生成签名字符串
        /// </summary>
        /// <param name="PublicKey">公钥</param>
        /// <param name="PrivateKey">私钥</param>
        /// <param name="TimeStamp">时间戳</param>
        /// <param name="JsonData">数据</param>
        /// <returns></returns>
        [AllowMallcooOrigin]
        public ActionResult PostSignature(string PublicKey, string PrivateKey, string TimeStamp, string JsonData)
        {
            var result = true;
            var mess = "";
            var sign = "";
            try
            {
                
                //待加密字符串（顺序必须一致，大小写必须相同）
                var encryptString = "{publicKey:" + PublicKey + ",timeStamp:" + TimeStamp + ",data:" + JsonData + ",privateKey:" + PrivateKey + "}";
                //生成[签名字符串](使用MD516位加密)
                 sign = WebCommon.GetMd5Str(encryptString);
            }
            catch (Exception  e) {
                result = false;
                mess = e.Message;
            }

            return Json(new { success = result, sign = sign, mess = mess });
        }
        #endregion

    }

}
