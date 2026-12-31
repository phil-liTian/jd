using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Coupon
{
    /// <summary>
    /// 券 冻结/解冻 接口返回Model
    /// </summary>
    public class FreezeAndThawModel
    {
        /// <summary>
        /// 是否成功
        /// 注：
        /// 1. 若不用知道每张券的操作状态，则直接用此列判断操作结果即可
        /// 2. 冻结/解冻操作成功，或已经处于正准备操作到的状态，都属于成功
        /// </summary>
        public bool IsSuccess { get; set; }

        /// <summary>
        /// 每张券的操作结果
        /// </summary>
        public List<FreezeAndThaw_Out> FreezeAndThawList { get; set; }
    }
}
