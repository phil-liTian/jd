using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CRM3OpenApi.Model.CRM3.DTO
{
    public class AiPhotoBonusRequest : BaseRequest
    {
        /// <summary>
        /// mp登录用户ID
        /// </summary>
        public long userId { get; set; }
        /// <summary>
        /// mp登录用户名
        /// </summary>
        public string userName { get; set; }

    }
    public class AiPhotoBonusDTO
    {
        /// <summary>
        /// 登录用户，初审识别完成的数量(识别通过、识别驳回)
        /// </summary>
        public int identifyCompleteCount { get; set; }
        /// <summary>
        /// 登录用户，待识别初审单数量
        /// </summary>
        public int identifyCount { get; set; }
        /// <summary>
        /// 登录用户，待识别复审单数量
        /// </summary>
        public int reIdentifyCount { get; set; }
    }
}
