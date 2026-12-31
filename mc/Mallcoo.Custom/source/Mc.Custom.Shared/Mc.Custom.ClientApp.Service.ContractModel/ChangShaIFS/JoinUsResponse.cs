using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.ChangShaIFS
{
    /// <summary>
    /// 长沙IFS会员权益页面渲染配置
    /// </summary>
    public class ChangShaIFSResponse
    {
        /// <summary>
        /// 长沙IFS会员权益页面渲染配置
        /// </summary>
        public List<ChangShaIFSConig> changShaIFSConigs { get; set; } = new List<ChangShaIFSConig>();
    }
    /// <summary>
    /// 长沙IFS配置模型
    /// </summary>
    public class ChangShaIFSConig
    {
        /// <summary>
        /// 内容类型
        /// 0列表信息
        /// 1内容信息
        /// </summary>
        public int type { get; set; }
        /// <summary>
        /// 文章id或根据该值获取二级分类
        /// </summary>
        public string id { get; set; }
        /// <summary>
        /// 展示二级分类的id，选择列表信息时使用
        /// </summary>
        public string showId { get; set; }
        /// <summary>
        /// 展示二级分类的id，选择列表信息时使用
        /// </summary>
        public List<string> showContentIds { get; set; }
    }



    /// <summary>
    /// 长沙IFS配置模型对应会员卡
    /// </summary>
    public class ChangShaIFSConigCardLevel: ChangShaIFSConig
    {
        /// <summary>
        /// 会员卡等级
        /// </summary>
        public string CardLevel { get; set; }
    }
}
