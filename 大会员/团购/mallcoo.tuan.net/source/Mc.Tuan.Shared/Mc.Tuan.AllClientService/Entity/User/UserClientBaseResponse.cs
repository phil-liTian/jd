using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.AllClientService
{
    /// <summary>
    /// 用户请求客户端返回值基类
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class UserClientBaseResponse<T>
    {
        public int Code { get; set; }
        public T Data { get; set; }
        public string Message { get; set; }
    }
}
