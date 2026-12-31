using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Custom.Request
{
    public class UpdateWineBlessContentTempRequest
    {
        public long MallID { get; set; }

        public string RoundNo { get; set; }

        /// <summary>
        /// 祝福语模板
        /// </summary>
        public List<string> Content { get; set; }

        /// <summary>
        /// 是否删除旧数据
        /// </summary>
        public bool IsDeleted { get; set; }
    }
}
