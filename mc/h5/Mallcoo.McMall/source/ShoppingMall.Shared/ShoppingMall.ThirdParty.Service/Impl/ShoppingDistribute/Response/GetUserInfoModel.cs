using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.ShoppingDistribute.Response
{
    /// <summary>
    /// 获取用户基础信息
    /// </summary>
    public class GetUserInfoModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long ProjectID { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 用户类型: 1-普通注册用户 | 2-分销员用户 | 3-经销商用户 | 4-厂商用户 | 5-平台用户 6|服务商 7|员工 8|私定官
        /// </summary>
        public int Type { get; set; }

        /// <summary>
        /// 服务模式: 1-平台 | 2-大区经理
        /// </summary>
        public int ServiceMode { get; set; }

        /// <summary>
        /// 真实姓名  经销商联系人姓名
        /// </summary>
        public string RealName { get; set; }

        /// <summary>
        /// 父级ID: 0-无（用户ID）
        /// </summary>
        public long PID { get; set; }

        /// <summary>
        /// 用户昵称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 用户等级：0-无 | 1-一级 | 2-二级
        /// </summary>
        public int Level { get; set; }

        /// <summary>
        /// 邀请人ID （用户ID）
        /// </summary>
        public int InviteId { get; set; }

        /// <summary>
        /// 身份证号码
        /// </summary>
        public string IdNbr { get; set; }

        /// <summary>
        /// 自定义姓名
        /// </summary>
        public string CusName { get; set; }

        /// <summary>
        /// 公司名 经销商名称
        /// </summary>
        public string Company { get; set;}
    }
}
