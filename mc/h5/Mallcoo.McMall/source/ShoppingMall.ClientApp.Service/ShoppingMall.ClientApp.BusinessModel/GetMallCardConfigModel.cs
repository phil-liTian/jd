using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.BusinessModel
{
    /// <summary>
    /// 获取商场卡等级配置
    /// </summary>
    public class GetMallCardConfigModel
    {
        /// <summary>
        ///  主键
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 会员卡名称
        /// </summary>
        public string Title {  get;set;}

        /// <summary>
        /// 会员卡等级 [0~10 数字越大等级越高]
        /// </summary>
        public int CardLevel  { get;set; }

        /// <summary>
        /// 第三方卡关联代码
        /// </summary>
        public string Code {get;set; }

        /// <summary>
        /// 卡样
        /// </summary>
        public string Photo  { get;set;}

        /// <summary>
        /// 设为新会员等级
        /// </summary>
        public bool IsDefault{ get; set; }
    }
}
