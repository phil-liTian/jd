using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mallcoo.LiteApp.ClientApp.WebSite.Models
{
    /// <summary>
    /// 小程序码
    /// </summary>
    public class GetWxaCodeModel
    {
        /// <summary>
        /// 小程序图片二进制数组
        /// </summary>
        public byte[] ImageBytes { get; set; }
    }

    public class GetWxaCodeResponse : ResponseModel<GetWxaCodeModel>
    {
    }


    public class GetWxaCodeRequest : GetWxaCodeRequestBase, ISearchKey
    {
        public string MiniAppId { get; set; }

        public string GetSearchKey()
        {
            return string.Format("miniappId:{0}", MiniAppId);
        }
    }

    /// <summary>
    /// 商场所有小程序码
    /// </summary>
    public class GetMallWxaCodesModel
    {
        public GetMallWxaCodesModel()
        {
            DataList = new List<MallWxaCodesModel>();
        }
        public List<MallWxaCodesModel> DataList { get; set; }
     
    }

    public class MallWxaCodesModel
    {
        public string AppId { get; set; }
        public byte[] ImageBytes { get; set; }
        public string ErrorMsg { get; set; }
    }

    public class GetMallWxaCodesResponse : ResponseModel<GetMallWxaCodesModel>
    {
    }

    public class GetMallWxaCodesRequest : GetWxaCodeRequestBase, ISearchKey
    {
        public long MallId { get; set; }

        public string GetSearchKey()
        {
            return string.Format("mallId:{0}", MallId.ToString());
        }
    }

    public class GetWxaCodeRequestBase : RequestModel
    {
        /// <summary>
        /// 小程序码宽度
        /// </summary>
        public double CodeWidth { get; set; }

        /// <summary>
        /// 是否自动配置线条颜色，如果颜色依然是黑色，则说明不建议配置主色调
        /// </summary>
        public bool AutoColor { get; set; }

        /// <summary>
        /// 线条RGB颜色，AutoColor为false时候才生效
        /// </summary>
        public RGB LineColor { get; set; }

        /// <summary>
        /// 是否需要透明底色，为 true 时，生成透明底色的小程序码
        /// </summary>
        public bool IsHyaline { get; set; }
    }

    /// <summary>
    /// RGB三原色
    /// </summary>
    public class RGB
    {
        /// <summary>
        /// R
        /// </summary>
        public string Red { get; set; }

        /// <summary>
        /// G
        /// </summary>
        public string Green { get; set; }

        /// <summary>
        /// B
        /// </summary>
        public string Blue { get; set; }
    }
}