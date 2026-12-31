using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Mc.Mall.Enum
{
    /// <summary>
    /// 个人中心页面组件
    /// </summary>
    public enum UCPageItemType
    {
        /// <summary>
        /// 会员信息
        /// </summary>
        UserInfo = 1,
        /// <summary>
        /// 会员卡
        /// </summary>
        UserCard = 2,
        /// <summary>
        /// 功能模块
        /// </summary>
        FunctionModel = 3,

        /// <summary>
        /// 通用行组件
        /// </summary>
        Row = 9,

        /// <summary>
        /// 富文本
        /// </summary>
        Article = 12,
        /// <summary>
        /// 自定义组件
        /// </summary>
        Custom = 13,
    }
}
