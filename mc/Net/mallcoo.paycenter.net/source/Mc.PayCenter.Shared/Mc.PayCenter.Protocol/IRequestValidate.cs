using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Protocol
{
    /// <summary>
    /// 验证类型
    /// 这个方法未来会放到全局进行验证，目前暂时需要手动调用代码进行验证
    /// </summary>
    public interface IRequestValidate
    {
        /// <summary>
        /// 验证
        /// </summary>
        /// <returns></returns>
        bool Validate();
    }
}
