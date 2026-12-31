using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Model.JCQ.Request
{
    public class GetMessageParameters
    {
        public string topic { get; set; }
        public string consumerGroupId { get; set; }

        /// <summary>
        /// 一次最多拉取消息条数，0 < size <=32，defaultValue = 32
        /// </summary>
        public int size { get; set; }

        public string consumerId { get; set; }

        public string consumeFromWhere { get; set; }

        public string filterExpressionType { get; set; }

        public string filterExpression { get; set; }

        public string ack { get; set; }
    }
}
