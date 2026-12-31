using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Entity.TaskModel
{
    [BsonIgnoreExtraElements]
    public class PayAccountConfigExtTask:TaskBase,IAutoIncr<long>
    {
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 重试间隔
        /// </summary>
        public int Interval { get; set; }
        /// <summary>
        /// 下次执行时间
        /// </summary>
        public DateTime NextExeTime { get; set; }


        ///// <summary>
        ///// 分行号
        ///// </summary>
        //public string BranchNo { get; set; }

        ///// <summary>
        ///// 商户号
        ///// </summary>
        //public string MerchantNo { get; set; }

        /// <summary>
        /// 账号Id
        /// </summary>
        public string AccountId { get; set; }

        public override string GetSerchKey()
        {
            return ID.ToString();
        }
    }
}
