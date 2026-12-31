using System;

namespace Mc.Incentive.Service.ContractModel.DTO.V1.Rule
{
    /// <summary>
    /// 满赠活动列表视图实体
    /// </summary>
    public sealed class GetIncentiveBaseListModel
    {
        /// <summary>
        /// 主键ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 满赠规则名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 列表图片（大图）
        /// </summary>
        public string PictureOne { get; set; }

        /// <summary>
        /// 列表图片（小图）
        /// </summary>
        public string PictureTow { get; set; }

        /// <summary>
        /// 启用时间【开始】
        /// </summary>
        public DateTime EnableBeginTime { get; set; }

        /// <summary>
        /// 启用时间【结束】
        /// </summary>
        public DateTime EnableEndTime { get; set; }

        /// <summary>
        /// 当前活动是否已结束（ture：已结束，false：在活动时间内（正常））
        /// </summary>
        public bool IsOver { get; set; }
    }
}