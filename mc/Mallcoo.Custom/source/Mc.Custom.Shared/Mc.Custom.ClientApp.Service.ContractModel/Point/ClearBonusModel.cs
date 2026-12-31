using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.Point
{
    public class ClearBonusModelResponse : ResponseModel<ClearBonusModel>
    {

    }
    public class ClearBonusModel
    {
        /// <summary>
        /// 总积分
        /// </summary>
        public double TotalUsableBonus { get; set; }

        public List<MallClearBonusModel> ClearBonusList { get; set; }

    }
    public class MallClearBonusModel
    {
        //
        // 摘要:
        //     商场ID
        public long MallID { get; set; }
        //
        // 摘要:
        //     商场名称
        public string MallName { get; set; }

        //
        // 摘要:
        //    Mall 清零积分
        public double MallClearBonus { get; set; }

        public List<MallClearBonusDetailModel> DetailList { get; set; }

    }

    public class MallClearBonusDetailModel
    {
        //
        // 摘要:
        //     清零积分
        public double ClearBonus { get; set; }
        //
        // 摘要:
        //     清零时间
        public DateTime? ClearTime { get; set; }

    }

    public class GroupMallClearBonusModelResponse : ResponseModel<List<GroupMallClearBonusModel>>
    {

    }

    public class GroupMallClearBonusModel
    {
        //
        // 摘要:
        //     清零时间
        public DateTime? ClearTime { get; set; }

        //
        // 摘要:
        //     清零积分
        public double ClearBonus { get; set; }

    }


}
