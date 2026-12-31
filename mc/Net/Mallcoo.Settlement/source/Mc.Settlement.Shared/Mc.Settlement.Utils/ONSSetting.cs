using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Settlement.Utils
{
    public class ONSSetting
    {
        /*阿里云mq 所有组件通用*/
        public string NameSrvAddr { get; set; }
        public string AccessKey { get; set; }
        public string SecretKey { get; set; }
        /// <summary>
        /// 1:生产者组
        /// 2：消费者组
        /// </summary>
        public int Type { get; set; } = 1;

        /// <summary>
        /// 组id 生产者组id或者消费者组id
        /// </summary>
        public string GroupId { get; set; }
        /// <summary>
        /// 消费者订阅 topic和tag
        /// </summary>
        public Dictionary<string, string> ConsumeTopic { get; set; }


    }
}
