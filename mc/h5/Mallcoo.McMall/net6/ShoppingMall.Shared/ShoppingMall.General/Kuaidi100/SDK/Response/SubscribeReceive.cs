using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.General.Kuaidi100.SDK.Response
{
    public class SubscribeReceive
    {
        /// <summary>
        /// 返回结果true或是false，表示成功，false表示失败
        /// </summary>
        public bool result { get; set; }

        /// <summary>
        /// 返回结果编码
        /// 200: 提交成功
        //  701: 拒绝订阅的快递公司
        //  700: 订阅方的订阅数据存在错误（如不支持的快递公司、单号为空、单号超长等）
        //  600: 您不是合法的订阅者（即授权Key出错）
        //  500: 服务器错误（即快递100的服务器出理间隙或临时性异常，有时如果因为不按规范提交请求，比如快递公司参数写错等，也会报此错误）
        //  501: 重复订阅
        /// </summary>
        public string returnCode { get; set; }

        /// <summary>
        /// 返回信息
        /// </summary>
        public string message { get; set; }

        public void IsOk()
        {
            if (result == false)
            {
                if (returnCode == "500")
                {
                    throw new Exception("500服务器错误（即快递100的服务器出理间隙或临时性异常，有时如果因为不按规范提交请求，比如快递公司参数写错等，也会报此错误）");
                }
                if (returnCode == "600")
                {
                    throw new Exception("600您不是合法的订阅者（即授权Key出错）");
                }
                if (returnCode == "700")
                {
                    throw new Exception("700订阅方的订阅数据存在错误");
                }
                if (returnCode == "701")
                {
                    throw new Exception("701拒绝订阅的快递公司");
                }
                if (returnCode != "200" && returnCode != "501")
                {
                    throw new Exception("异常结果编号:" + returnCode);
                }
            }
        }
    }
}
