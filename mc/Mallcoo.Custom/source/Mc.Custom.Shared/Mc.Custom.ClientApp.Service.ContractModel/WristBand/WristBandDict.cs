using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.WristBand
{
    /// <summary>
    /// 手环数据
    /// </summary>
    public class WristBandDict
    {
        /// <summary>
        /// 游戏
        /// </summary>
        public static readonly Dictionary<string, string> GameTypeNameDict = new Dictionary<string, string> {
            {"rock_climbing","攀岩" },
            {"table_tennis","VR乒乓球" },
            {"3dski","交互式3D模拟滑雪仪" },
            {"trackand_field","田径全能赛" },
            {"bicycle","疯狂自行车" },
            {"robot_goalkeeper","机器人守门员" },
            {"shooting_machine","投篮机" },
            {"biological","生物能游戏" },
            {"water","水能游戏" },
            {"geothermal","地热能游戏" },
            {"wind","风能游戏" },
            {"hydrogen","氢气游戏" },
            {"solar","太阳能游戏" },
            {"nuclear","核能游戏" },
            {"smartlink","智能汇游戏" },
            {"smarthome","智能住宅游戏" },
            {"green_travel","环保出行游戏" }
        };
    }
}
