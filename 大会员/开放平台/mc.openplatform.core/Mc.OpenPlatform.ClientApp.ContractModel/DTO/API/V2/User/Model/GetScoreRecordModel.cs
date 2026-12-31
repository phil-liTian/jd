using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V2.User.Model
{
    /// <summary>
    /// [获取会员积分明细接口]返回结果
    /// </summary>
    public class GetScoreRecordModel
    {
        /// <summary>
        /// 当前积分
        /// </summary>
        public double CurScore { get; set; }

        public List<ScoreDetailModel> ScoreDetailModel { get; set; }
        
    }
    /// <summary>
    /// 积分明细
    /// </summary>
    public class ScoreDetailModel
    {
        /// <summary>
        /// 积分记录ID
        /// </summary>
        public string ScoreRecordID { get; set; }
        /// <summary>
        /// 积分类型
        /// </summary>
        public string ScoreType { get; set; }
        /// <summary>
        /// 积分
        /// </summary>
        public double Score { get; set; }
        /// <summary>
        /// 积分时间
        /// </summary>
        public DateTime? ScoreTime { get; set; }
        /// <summary>
        /// 描述
        /// </summary>
        public string Desc { get; set; }
    }
}
