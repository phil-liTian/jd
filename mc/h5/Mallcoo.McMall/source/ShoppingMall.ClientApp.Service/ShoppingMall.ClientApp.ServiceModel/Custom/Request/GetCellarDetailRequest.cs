using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Custom.Request
{
    /// <summary>
    /// 获取酒窖详情接口
    /// </summary>
    public class GetCellarDetailRequest : RequestModel
    {
        /// <summary>
        /// 酒窖ID
        /// </summary>
        public long ID { get; set; }

    }

    /// <summary>
    /// 获取酒窖详情接口
    /// </summary>
    public class GetCellarRequest : RequestModel {
        /// <summary>
        /// 酒窖ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 选择地址Id
        /// </summary>
        public long? AddrID { get; set; }

        /// <summary>
        /// 是否寄送
        /// </summary>
        public bool IsSend { get; set; }

        /// <summary>
        /// 定制相关信息
        /// </summary>
        public CustomizeModel Customize { get; set; }



    }

    /// <summary>
    /// 定制相关信息
    /// </summary>
    public class CustomizeModel {

        /// <summary>
        /// 寄语主标题
        /// </summary>
        public string WishTitle { get; set; }

        /// <summary>
        /// 寄语副标题
        /// </summary>
        public string WishSubTitle { get; set; }

        /// <summary>
        /// 酒标Id
        /// </summary>
        public long WineLabelId { get; set; }

        /// <summary>
        /// 酒标背景Id
        /// </summary>
        public long WineLabelBackId { get; set; }

        /// <summary>
        /// 寄语配置Id
        /// </summary>
        public long WineWishId { get; set; }


        /// <summary>
        /// 定制文字标题 字体
        /// </summary>
        public string WTFont { get; set; }

        /// <summary>
        /// 定制文字寄语文案字体
        /// </summary>
        public string WCFont { get; set; }

        /// <summary>
        /// 定制文字寄语文案字体大小
        /// </summary>
        public string WCFontSize { get; set; }

        /// <summary>
        /// 寄语主题 合成图
        /// </summary>
        public string TitleImg { get; set; }

        /// <summary>
        /// 寄语内容 合成图
        /// </summary>
        public string ContentImg { get; set; }

        /// <summary>
        /// 主题ID
        /// </summary>
        public long TitleConfigID { get; set; }

        /// <summary>
        /// 模板信息ID
        /// </summary>
        public long TemplateConfigID { get; set; }
    }
}
