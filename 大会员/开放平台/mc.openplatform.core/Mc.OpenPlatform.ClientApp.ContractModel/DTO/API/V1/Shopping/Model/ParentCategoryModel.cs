using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Shopping.Model
{
    /// <summary>
    /// 获取第一级分类接口出参
    /// </summary>
    public class ParentCategoryModel
    {
        /// <summary>
        /// 分类ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 商品类目名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 推荐位 图片
        /// </summary>
        public string Picture { get; set; }

        /// <summary>
        /// 是否支持跳转其他链接（true：支持）
        /// </summary>
        public bool IsSupportJumpOtherUrl { get; set; }

        /// <summary>
        /// 推荐位 打开内容Url
        /// </summary>
        public string SysfunctionResUrl { get; set; }
    }
}
