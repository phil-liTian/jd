using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.MP.Business
{
    /// <summary>
    /// 开关配置
    /// </summary>
    public class SwitchBusiness
    {
        #region es/doris 切换配置
        /// <summary>
        /// es/doris切换开关名
        /// </summary>
        public const string ES_DORIS_SWITCH_NAME = "es_doris";

        /// <summary>
        /// es/doris切换到es状态
        /// </summary>
        public const string ES_DORIS_SWITCH_STATE_ES = "elasticsearch";

        /// <summary>
        /// es/doris切换到doris状态
        /// </summary>
        public const string ES_DORIS_SWITCH_STATE_Doris = "doris";
        #endregion
    }
}
