using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.TGL
{
    /// <summary>
    /// 太古里娃娃机等级规则
    /// </summary>
    public class DollMachineConfig:LBaseMPEntity
    {
        /// <summary>
        /// 娃娃机等级规则
        /// </summary>
        public List<CardDollMachineRule> Rules { get; set; }
    }
    public class CardDollMachineRule
    {
        /// <summary>
        /// 卡等级名称
        /// </summary>
        public string CardTitle { get; set; }
        /// <summary>
        /// 卡等级
        /// </summary>
        public int CardLevel { get; set; }
        /// <summary>
        /// 卡id
        /// </summary>
        public long CardTypeId { get; set; }
        /// <summary>
        /// 一次消耗的积分值
        /// </summary>
        public int Points { get; set; }
        /// <summary>
        /// 每天限制的次数
        /// </summary>
        public int LimitOfDay { get; set; }
        /// <summary>
        /// 规则状态
        /// 1:启用
        /// 0:禁用
        /// </summary>
        public int Status { get; set; }
    }
}
