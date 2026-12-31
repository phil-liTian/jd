using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Entity
{
    /// <summary>
    /// 新天地 车场订单 刷数据使用
    /// </summary>
    [BsonIgnoreExtraElements]
    public class pk_payment : IEntity<string>
    {
        /// <summary>
        /// 
        /// </summary>
        [BsonId]
        [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
        public string ID { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public int ppa_id { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public int generalid { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string openid { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string car_number { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string start_time { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string end_time { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public int duration { get; set; }

        /// <summary>
        /// 总金额（元）
        /// </summary>
        public double all_amount { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public double wx_amount { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public double cp_amount { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public double pt_amount { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public int pcp_id { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string order_id { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public int status { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public int del_flag { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string created_by { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string created_date { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string updated_by { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string updated_date { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public int ppp_id { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string order_number { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string coupon_ids { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public double pcc_amount { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public double pcm_amount { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string pcc_ids { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string pcm_ids { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public int? has_inv { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public int wx_pay { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string transaction_id { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string out_trade_no { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public int res_ok { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public int? member_id { get; set; }

        /// <summary>
        /// 停车场ID
        /// </summary>
        public long ParkID { get; set; }

        /// <summary>
        /// 停车场名称
        /// </summary>
        public string ParkName { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商场名称
        /// </summary>
        public string MallName { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string mc_mobile { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public long? mc_uid { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public int isUpdate { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string memo { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public int isInsert { get; set; }
    }
}
