
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.ThirdPartAgent.Model
{
    public class BaseModel
    {
        /// <summary>
        /// 调用状态（0:失败，1：成功）
        /// </summary>
        public int DStatus;
        /// <summary>
        /// 返回说明
        /// </summary>
        public string Message;

        public BaseModel()
        {
            DStatus = 1;
            Message = "success";
        }
    }
}
