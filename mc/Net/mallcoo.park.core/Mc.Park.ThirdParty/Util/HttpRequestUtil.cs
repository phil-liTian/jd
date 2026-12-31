
using Mc.Park.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.ThirdParty.Util
{
    /// <summary>
    /// 请求帮助类
    /// </summary>
    public class HttpRequestUtil
    {
        /// <summary>
        /// 发送请求
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="method"></param>
        /// <param name="requestObjs"></param>
        /// <param name="type">-1:自动检测 0:停车相关 1：缴费相关</param>
        /// <param name="isProduct"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        public static async Task<ResponseModel<ParkExternCall>> SendRequest(long mallID, string method, List<string> requestObjs, int type = 0, bool isProduct = false, InterfaceConfig config = null, MethodConfig methodConfig = null, byte[] postBuf = null,string postData = null, long pid =0)
        {
            return await ParkServiceProxy.Interact(mallID, method, type, requestObjs, postBuf, isProduct, config, methodConfig, postData, pid);
        }

        /// <summary>
        /// 发送请求
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="key"></param>
        /// <param name="timeFormat"></param>
        /// <param name="method"></param>
        /// <param name="param"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        public static async Task<ResponseModel<ParkExternCall>> SendRequest(long mallID, string key, string timeFormat, string method, object param, int type = 0, bool isProduct = false, InterfaceConfig config = null, MethodConfig methodConfig = null, string postData = null, long pid = 0, string encryptEncodeStr = "")
        {
            return await ParkServiceProxy.Interact(mallID, method, type, new List<string> { EncryptHelper.TripleDes(key, timeFormat, Newtonsoft.Json.JsonConvert.SerializeObject(param), encryptEncodeStr) }, null, isProduct, config, methodConfig, postData, pid);
        }

        /// <summary>
        /// 发送请求
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="sign"></param>
        /// <param name="method"></param>
        /// <param name="requestObjs"></param>
        /// <param name="err"></param>
        /// <returns></returns>
        public static async Task<ResponseModel<ParkExternCall>> SendRequest(long mallID, string sign, string method, List<string> requestObjs, int type = 0, bool isProduct = false, long pid =0)
        {
            // 时间戳签名MD5加密
            requestObjs = EncryptHelper.TimeStampSignMD5(sign, requestObjs);

            return await ParkServiceProxy.Interact(mallID, method, type, requestObjs, null, isProduct, pid: pid);
        }

        /// <summary>
        /// 发送请求
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="method"></param>
        /// <param name="url"></param>
        /// <param name="body"></param>
        /// <param name="httpMethod"></param>
        /// <param name="memo"></param>
        /// <returns></returns>
        public static Task<ResponseModel<ParkExternCall>> SendRequest(long mallID, string method, string url, string body, string contentType, string httpMethod = "GET", string memo = "", byte[] postBuf = null)
        {
            return ParkServiceProxy.Interact(mallID, method, url, body, contentType, httpMethod, memo, postBuf);
        }


        /// <summary>
        /// 发送请求
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="method"></param>
        /// <param name="url"></param>
        /// <param name="body"></param>
        /// <param name="httpMethod"></param>
        /// <param name="memo"></param>
        /// <returns></returns>
        public static Task<ResponseModel<ParkExternCall>> SendRequestNuget(long mallID, string method, string url, string body, string contentType, string httpMethod = "GET", int TimeOut = 6000)
        {
            return ParkServiceProxy.InteractWithTimeOut(mallID, method, url, body, contentType, httpMethod, TimeOut: 6000);
        }
    }
}
