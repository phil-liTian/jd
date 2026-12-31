using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Return.Model
{
    /// <summary>
    /// 消费数据是否参与消费积分或满赠
    /// </summary>
    public class ConsumeOrderCheckModel
    {
        /// <summary>
        /// 是否进行消费积分
        /// </summary>
        public bool HasScore;

        /// <summary>
        /// 消费积分信息
        /// </summary>
        public ConsumeScoreModel ConsumeScore;


        /// <summary>
        /// 是否领取赠品
        /// </summary>
        public bool HasGift;

    }
}
