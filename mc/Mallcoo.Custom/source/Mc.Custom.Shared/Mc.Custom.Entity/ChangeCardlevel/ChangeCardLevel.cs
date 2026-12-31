using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.ChangeCardlevel
{
    /// <summary>
    /// 更新会员卡等级日志
    /// </summary>
    public class ChangeCardLevel: GBaseMPEntity
    {
        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }
        /// <summary>
        /// 卡名称
        /// </summary>
        public string CardName { get; set; }
        /// <summary>
        /// 处理结果
        /// </summary>
        public string Result { get; set; }
        /// <summary>
        /// 原先卡等级名称
        /// </summary>
        public string afterCardName { get; set; }
        /// <summary>
        /// 修改人真实姓名
        /// </summary>
        public string ChangeUserName { get; set; }
        /// <summary>
        /// 当前行
        /// </summary>
        public int Index { get; set; }
    }
}
