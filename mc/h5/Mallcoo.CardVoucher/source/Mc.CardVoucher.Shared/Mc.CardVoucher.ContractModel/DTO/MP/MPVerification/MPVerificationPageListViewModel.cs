using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ContractModel.DTO.MP.MPVerification
{
    /// <summary>
    /// 券核销分页数据实体
    /// </summary>
    public class CouponVerfPageListViewModel : BaseParam
    {
        /// <summary>
        /// 券编号
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 集团ID
        /// </summary>
        public long GroupID { get; set; }

        /// <summary>
        /// 券种类
        /// </summary>
        public int Type { get; set; }

        /// <summary>
        /// 券种类
        /// </summary>
        public string TypeName { get; set; }

        /// <summary>
        /// 券模板ID
        /// </summary>
        public long CVRID { get; set; }

        /// <summary>
        /// 券模板编号
        /// </summary>
        public string RuleNO { get; set; }

        /// <summary>
        /// 券名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 券简介
        /// </summary>
        public string Desc { get; set; }

        /// <summary>
        /// 验证码
        /// </summary>
        public string VCode { get; set; }

        /// <summary>
        /// 昵称
        /// </summary>
        public string NickName { get; set; }

        /// <summary>
        /// 手机号码
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 核销时间
        /// </summary>
        public string OperatorTime { get; set; }

        /// <summary>
        /// 核销对象
        /// </summary>
        public string OperatorObjName { get; set; }

        /// <summary>
        /// 核销人名称
        /// </summary>
        public string OperatorName { get; set; }

        /// <summary>
        /// 核销方（1:不用核销 2：商场 3：商家）
        /// </summary>
        public VerificationType Verification { get; set; }

        /// <summary>
        /// 券平台类别
        /// </summary>
        public int PlatformType { get; set; }

        /// <summary>
        /// 券平台类别描述
        /// </summary>
        public string PlatformTypeDesc { get; set; }

        /// <summary>
        /// 券所属方
        /// </summary>
        public LevelType LevelType { get; set; }

        /// <summary>
        /// 券所属方描述
        /// </summary>
        public string LevelTypeDesc { get; set; }

        /// <summary>
        /// 集团券模板编号
        /// </summary>
        public string GroupRuleNo { get; set; }

    }
}
