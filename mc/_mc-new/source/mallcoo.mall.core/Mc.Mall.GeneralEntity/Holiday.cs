using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Bson;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.GeneralEntity
{
    /// <summary>
    /// 节假日
    /// </summary>
    public class Holiday : IEntity<string>
    {
        //+--------+
        //| holidayName   |
        //+--------+
        //| 除夕   |
        //| 初二   |
        //| 中秋节 |
        //| 初六   |
        //| 清明节 |
        //| 初五   |
        //| 双休日 |
        //| 初一   |
        //| 初三   |
        //| 国庆节 |
        //| 初四   |
        //| 劳动节 |
        //| 端午节 |
        //| 元旦   |
        //| 春节   |
        //| 工作日 |
        //+--------+
        //+--------------+
        //| holidayType         |
        //+--------------+
        //| 法定节假日   |
        //| 非法定节假日 |
        //| 非节假日     |
        //+--------------+
        //[BsonRepresentation(BsonType.ObjectId)]
        [BsonId]
        public string ID { get; set; }
        public bool isWeekday { get; set; }
        public bool isWeekend { get; set; }
        public string holidayName { get; set; }
        public string holidayType { get; set; }
        public string dayOfWeek { get; set; }
    }
}

