using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.AllInPay
{
    public class AlllnPayHttpHandler : HttpClientHandler
    {
        protected static Log _log = new Log("AlllnPayHttpHandler");
        AllInPayAccount account;
        string needEncryptData = "";
        bool isNeedEncrypt = false;

        /// <summary>
        /// 构造函数，初始化部分元素
        /// </summary>
        /// <param name="account"></param>
        public AlllnPayHttpHandler(AllInPayAccount _account, string json = "", bool _isNeedEncrypt = false)
        {
            account = _account;
            needEncryptData = json;
            isNeedEncrypt = _isNeedEncrypt;
        }
    }
}
