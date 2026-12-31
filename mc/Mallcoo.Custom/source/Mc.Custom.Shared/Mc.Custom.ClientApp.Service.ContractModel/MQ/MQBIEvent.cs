using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.MQ
{
    public class MQBIEvent401001Request : MQBaseRequest<MQBIEvent401001Data>
    {

    }
    public class MQBIEvent401001Data : IMQMessageModel
    {
        public long MallId { get; set; }
        public DateTime time { get; set; }
        public long shop_id { get; set; }
        public string shop_code { get; set; }
        public string shop_name { get; set; }
        public double order_total_price { get; set; }
        public double payment_amount { get; set; }
        public string member_card_id { get; set; }
        /// <summary>
        /// 消费笔数
        /// </summary>
        public int sales_number { get; set; }
        public long GetMallID()
        {
            return MallId;
        }

        public long GetUID()
        {
            return 0;
        }
    }
    public class MQBIEvent504002Request : MQBaseRequest<MQBIEvent504002Data>
    {

    }
    public class MQBIEvent504002Data : IMQMessageModel
    {
        public long MallId { get; set; }
        public DateTime time { get; set; }
        public string member_card_id { get; set; }
        public string mobile { get; set; }
        public long shop_id { get; set; }
        public string shop_code { get; set; }
        public string shop_name { get; set; }
        public double order_total_price { get; set; }
        public double payment_amount { get; set; }
        public long GetMallID()
        {
            return MallId;
        }

        public long GetUID()
        {
            return 0;
        }
    }
}
