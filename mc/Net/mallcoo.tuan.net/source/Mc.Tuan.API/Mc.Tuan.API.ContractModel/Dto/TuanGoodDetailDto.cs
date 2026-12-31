using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.API.ContractModel.Dto
{
    public class TuanGoodDetailDto:TuanGoodsDto
    {
        /// <summary>
        /// 副标题
        /// </summary>
        public string Subtitle { get; set; }
        /// <summary>
        /// 商家电话
        /// </summary>
        public string ConsumerHotline { get; set; }
        /// <summary>
        /// 有效天数
        /// </summary>
        public int EffectiveDays { get; set; }
        /// <summary>
        /// 内容描述
        /// </summary>
        public string Desc { get; set; }
        /// <summary>
        /// 使用时段
        /// </summary>
        public string PartTime { get; set; }
        /// <summary>
        /// 适用商户
        /// </summary>
        public List<string> shoplistdic { get; set; }
        /// <summary>
        /// 使用须知
        /// </summary>
        public string UseDesc { get; set; }

    }
}
