using System.Collections.Generic;

namespace Mc.OpenPlatform.MP.ContractModel.DTO.Basic
{
    /// <summary>
    /// 商场层批量删除券投放关系
    /// </summary>
    public class BatchDeleteCouponRulePutInParamForMall : BaseParam
    {
        /// <summary>
        /// 开发者ID
        /// </summary>
        public long DevID { get; set; }

        /// <summary>
        /// 应用ID
        /// </summary>
        public string APPID { get; set; }

        /// <summary>
        /// 投放关系ID
        /// </summary>
        public List<long> PICMIDList { get; set; }

        /// <summary>
        /// 是否拥有投放编辑（含删除）权限。由服务端根据登录态写入，不信任请求体。
        /// </summary>
        public bool HasDeletePermission { get; set; }
    }

    /// <summary>
    /// 批量删除券投放关系结果
    /// </summary>
    public class BatchDeleteCouponRulePutInResult
    {
        /// <summary>
        /// 实际解除的投放关系数量。重复请求且关系已删除时，返回本次请求的数量。
        /// </summary>
        public int DeletedCount { get; set; }
    }
}
