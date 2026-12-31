using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ContractModel.ShoppingService.Kuaidi100
{
    /// <summary>
    ///快递100订阅请求参数
    /// </summary>
    public class Kuaidi100SubscribeRequest
    {
        /// <summary>
        /// 返回的数据格式 如：json
        /// </summary>
        public string schema { get; set; }

        /// <summary>
        /// 由其他字段拼接
        /// </summary>
        public string param { get; set; }
    }
    /// <summary>
    /// SubscribeRequest 中param 参数
    /// </summary>
    public class ParamsRequest
    {
        /// <summary>
        /// 快递公司代码
        /// </summary>
        public string company { get; set; }
        /// <summary>
        /// 快递单号
        /// </summary>
        public string number { get; set; }
        /// <summary>
        /// 快递起始地
        /// </summary>
        public string from { get; set; }
        /// <summary>
        /// 快递目的地
        /// </summary>
        public string to { get; set; }

        /// <summary>
        /// 100提供的发起方的身份识别标志 注意大小写
        /// </summary>
        public string key { get; set; }

        /// <summary>
        /// 参数信息
        /// </summary>
        public Parameter parameters { get; set; }
    }
    /// <summary>
    /// Parameter 
    /// </summary>
    public class Parameter
    {
        /// <summary>
        /// 回调地址
        /// </summary>
        public string callbackurl { get; set; }

        /// <summary>
        /// 收寄件人的移动电话号码（只能填写一个，顺丰单号必填，其他快递公司选填）
        /// </summary>
        public string mobiletelephone { get; set; }

        public Parameter()
        {
            this.callbackurl = "";
        }
    }
    /// <summary>
    /// 快递100订阅接口返回结果
    /// </summary>
    public class SubscribeReceive {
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

        /// <summary>
        /// 返回结果
        /// </summary>
        public void IsOk()
        {
            if (this.result == false)
            {
                if (this.returnCode == "500")
                {
                    throw new Exception("500服务器错误（即快递100的服务器出理间隙或临时性异常，有时如果因为不按规范提交请求，比如快递公司参数写错等，也会报此错误）");
                }
                if (this.returnCode == "600")
                {
                    throw new Exception("600您不是合法的订阅者（即授权Key出错）");
                }
                if (this.returnCode == "700")
                {
                    throw new Exception("700订阅方的订阅数据存在错误");
                }
                if (this.returnCode == "701")
                {
                    throw new Exception("701拒绝订阅的快递公司");
                }
                if (this.returnCode != "200" && this.returnCode != "501")
                {
                    throw new Exception("异常结果编号:" + returnCode);
                }
            }
        }

    }
}
