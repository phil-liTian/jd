using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Service.ContractModel
{
    public class BindCarSettingModel
    {
        /// <summary>
        /// 绑车数量
        /// </summary>
        public int BindCarNumber { get; set; }

        /// <summary>
        /// 每月车牌添加次数限制,0为不限制
        /// </summary>
        public int NumberLimited { get; set; }

        /// <summary>
        /// 已绑数量
        /// </summary>
        public int BindCarCount { get; set; }

        /// <summary>
        /// 当月剩余绑定次数
        /// </summary>
        /// <returns></returns>
        public int SurplusTimesOfMonth { get; set; }
    }

    public class GetBindCarSettingRequest : RequestModel, ISearchKey
    {
        public long MallID { get; set; }

        public string GetSearchKey()
        {
            return $"{MallID}";
        }
    }

    public class GetBindCarSettingResponse : ResponseModel<BindCarSettingModel>
    {

    }
}
