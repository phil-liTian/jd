using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.MP.HostApi.Models
{
    /// <summary>
    /// 接口调用类
    /// </summary>
    [Serializable]
    public class PosBoxInterfaceCall
    {
        public string _id { get; set; }
        /// <summary>
        /// Web名称
        /// </summary>
        public int SystemID { get; set; }

        /// <summary>
        /// Web名称
        /// </summary>
        public string SystemName { get; set; }

        /// <summary>
        /// 请求方式
        /// </summary>
        public string HttpMethod { get; set; }

        /// <summary>
        /// 接口类型
        /// </summary>
        public string InterfaceType { get; set; }

        /// <summary>
        /// 接口Url
        /// </summary>
        public string InterfaceUrl { get; set; }

        /// <summary>
        /// 接口数据表单
        /// </summary>
        public string InterfaceForm { get; set; }

        /// <summary>
        /// 接口字符串
        /// </summary>
        public string InterfaceQueryString { get; set; }


        /// <summary>
        /// 接口状态返回值
        /// </summary>
        public int InterfaceReturnCode { get; set; }

        /// <summary>
        /// 接口所有返回值
        /// </summary>
        public string InterfaceReturn { get; set; }

        /// <summary>
        /// 是否运行成功,true|成功,false|失败
        /// </summary>
        public bool IsSuccess { get; set; }

        /// <summary>
        /// 是否运行异常,true|异常,false|未异常
        /// </summary>
        public bool IsException { get; set; }

        /// <summary>
        /// ip地址
        /// </summary>
        public string Ip { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 创建时间的微秒(用于统计)
        /// </summary>
        public long MillisecondsTime { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public PosBoxInterfaceCall()
        {
            SystemID = 1;
            InterfaceReturnCode = 0;
            IsException = false;
            IsSuccess = false;
            CreateTime = DateTime.Now;
            DateTime minValue = new DateTime(1970, 1, 1);
            MillisecondsTime = Convert.ToInt64(Math.Floor((CreateTime.Date - minValue).TotalMilliseconds));
        }
    }
}
