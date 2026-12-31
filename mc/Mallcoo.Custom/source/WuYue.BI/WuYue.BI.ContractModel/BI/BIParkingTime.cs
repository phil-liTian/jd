using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WuYue.BI.ContractModel.BI
{
    public class BIParkingTimeRequest : BIRequest
    {
        public BIParkingTimeRequest()
        {
            APIKey = "ParkingTime";
            SelectedGroups.Add(new BISelectedGroupsModel()
            {
                Code = "duration",
                Type = "double",
                Category = 2,
                Values = new[] {
                    new BISelectedGroupConditionValuesItemModel_ParkingTime { end = "15", alias = "0~15分钟" },
                    new BISelectedGroupConditionValuesItemModel_ParkingTime { start = "15", end = "30", alias = "15~30分钟" },
                    new BISelectedGroupConditionValuesItemModel_ParkingTime { start = "30", end = "60", alias = "30~60分钟" },
                    new BISelectedGroupConditionValuesItemModel_ParkingTime { start = "60", end = "120", alias = "60~120分钟" },
                    new BISelectedGroupConditionValuesItemModel_ParkingTime { start = "120", end = "180", alias = "120~180分钟" },
                    new BISelectedGroupConditionValuesItemModel_ParkingTime { start = "180", end = "240", alias = "180~240分钟" },
                    new BISelectedGroupConditionValuesItemModel_ParkingTime { start = "240", end = "300", alias = "240~300分钟" },
                    new BISelectedGroupConditionValuesItemModel_ParkingTime { start = "300", end = "360", alias = "300~360分钟" },
                    new BISelectedGroupConditionValuesItemModel_ParkingTime { start = "360", end = "420", alias = "360~420分钟" },
                    new BISelectedGroupConditionValuesItemModel_ParkingTime { start = "420", end = "480", alias = "420~480分钟" },
                    new BISelectedGroupConditionValuesItemModel_ParkingTime { start = "480", alias = "480分钟以上" },
                },
            });
            FilterConditions[0].Conditions.Add(new BIConditionModel()
            {
                Code = "access_direction",
                Type = "string",
                Operator = "equals",
                Values = new[] { "出场" },
            });
            FilterConditions[0].Conditions.Add(new BIConditionModel()
            {

                Code = "import_source",
                Type = "string",
                Operator = "equals",
                Values = new[] { "API" },
            });
        }
    }

    public class BISelectedGroupConditionValuesItemModel_ParkingTime
    {
        public string start { get; set; }
        public string end { get; set; }
        public string alias { get; set; }
    }

    public class BIParkingTimeResponse : BIResponse<BIParkingTimeModel> { }
    public class BIParkingTimeModel : BITableModel
    {
        /// <summary>
        /// 总计
        /// </summary>
        public long total { get; set; }
        /// <summary>
        /// 类型
        /// </summary>
        public string measure { get; set; }
        /// <summary>
        /// 类型
        /// </summary>
        public string duration_dim { get; set; }
        /// <summary>
        /// 数量
        /// </summary>
        public long person_number { get; set; }
        /// <summary>
        /// 占比
        /// </summary>
        public string rate { get; set; }
        /// <summary>
        /// 总次数
        /// </summary>
        public long tc { get; set; }
        /// <summary>
        /// 次数
        /// </summary>
        public long cnt { get; set; }
        /// <summary>
        /// 次数占比
        /// </summary>
        public string crate { get; set; }
    }



    public class BIParkingTimeByMallRequest : BIRequest
    {
        public BIParkingTimeByMallRequest()
        {
            APIKey = "ParkingTimeByMall";
            SelectedGroups.Add(new BISelectedGroupsModel()
            {
                Code = "mallid",
                Type = "long"
            });
            SelectedGroups.Add(new BISelectedGroupsModel()
            {
                Code = "mallname",
                Type = "string"
            });
            SelectedGroups.Add(new BISelectedGroupsModel()
            {
                Code = "duration",
                Type = "double",
                Category = 2,
                Values = new[] {
                    new BISelectedGroupConditionValuesItemModel_ParkingTime { end = "15", alias = "0~15分钟" },
                    new BISelectedGroupConditionValuesItemModel_ParkingTime { start = "15", end = "30", alias = "15~30分钟" },
                    new BISelectedGroupConditionValuesItemModel_ParkingTime { start = "30", end = "60", alias = "30~60分钟" },
                    new BISelectedGroupConditionValuesItemModel_ParkingTime { start = "60", end = "120", alias = "60~120分钟" },
                    new BISelectedGroupConditionValuesItemModel_ParkingTime { start = "120", end = "180", alias = "120~180分钟" },
                    new BISelectedGroupConditionValuesItemModel_ParkingTime { start = "180", end = "240", alias = "180~240分钟" },
                    new BISelectedGroupConditionValuesItemModel_ParkingTime { start = "240", end = "300", alias = "240~300分钟" },
                    new BISelectedGroupConditionValuesItemModel_ParkingTime { start = "300", end = "360", alias = "300~360分钟" },
                    new BISelectedGroupConditionValuesItemModel_ParkingTime { start = "360", end = "420", alias = "360~420分钟" },
                    new BISelectedGroupConditionValuesItemModel_ParkingTime { start = "420", end = "480", alias = "420~480分钟" },
                    new BISelectedGroupConditionValuesItemModel_ParkingTime { start = "480", alias = "480分钟以上" },
                },
            });
            FilterConditions[0].Conditions.Add(new BIConditionModel()
            {
                Code = "access_direction",
                Type = "string",
                Operator = "equals",
                Values = new[] { "出场" },
            });
            FilterConditions[0].Conditions.Add(new BIConditionModel()
            {

                Code = "import_source",
                Type = "string",
                Operator = "equals",
                Values = new[] { "API" },
            });
        }
    }

    public class BIParkingTimeByMallResponse : BIResponse<BIParkingTimeByMallModel> { }
    public class BIParkingTimeByMallModel : BIParkingTimeModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long mallid_dim { get; set; } 
    }
}
