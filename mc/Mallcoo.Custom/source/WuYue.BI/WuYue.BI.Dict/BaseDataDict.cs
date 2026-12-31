using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WuYue.BI.Enum;

namespace WuYue.BI.Dict
{
    public class BaseDataDict
    {
        /// <summary>
        /// 基础数据
        /// </summary>
        public static Dictionary<KvType, Type> AllDataDict = new Dictionary<KvType, Type>
        {
            {
                KvType.Supplier,
                typeof(Supplier)
            }
        };


        public static Dictionary<int, string> ParkingTypeDict = new Dictionary<int, string> {
            {0,"" },
            { 1,"临停车" },
            {2,"月租车" },
            {3,"特殊车辆" }
        };

        public static Dictionary<int, string> InOutTypeDict = new Dictionary<int, string> {
            {0,"" },
            { 1,"正常进场" },
            {2,"重复进场" },
            {3,"正常出场" },
            {4,"重复出场" }
        };

        public static Dictionary<int, string> ParkingLotPlaceDict = new Dictionary<int, string> {
            { 0,"" },
            { 1,"进口" },
            { 2,"出口" },
        };
    }
}
