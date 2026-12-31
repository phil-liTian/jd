using ShoppingMall.ClientApp.BusinessModel.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Custom.Response
{
    /// <summary>
    /// 获取订单 预览信息
    /// </summary>
    public class GetOrderPreDataModel
    {

        /// <summary>
        /// 酒标
        /// </summary>
        public WineLabelAndBackSModel WineLabel { get; set; }

        /// <summary>
        /// 酒标背景
        /// </summary>
        public WineLabelAndBackSModel WinLabelBack { get; set; }

        /// <summary>
        /// 寄语配置
        /// </summary>
        public WishesSModel Wishes { get; set; }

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
        public long TitleID { get; set; }

        /// <summary>
        /// 主题模板ID
        /// </summary>
        public long TitleTemplateID { get; set; }


        /// <summary>
        /// 瓶型  liquor 标准瓶型  liquor_gold 金标瓶型
        /// </summary>
        public string BottleType { get; set; }
    }
}
