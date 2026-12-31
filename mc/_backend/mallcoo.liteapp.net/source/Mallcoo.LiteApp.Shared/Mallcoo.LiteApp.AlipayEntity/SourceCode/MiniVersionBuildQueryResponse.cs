using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.AlipayEntity.SourceCode
{
    /// <summary>
    /// 小程序查询版本构建状态
    /// </summary>
    public class MiniVersionBuildQueryResponse : BaseAlipayMiniResponse
    {
        /// <summary>
        /// 是否需要轮询
        /// </summary>
        public string need_rotation { get; set; }
        /// <summary>
        /// 创建版本的状态，状态说明如下：0：构建排队中；1：正在构建；2：构建成功；3：构建失败；5：构建超时；6：版本创建成功。
        /// </summary>
        public string create_status { get; set; }
    }
}
