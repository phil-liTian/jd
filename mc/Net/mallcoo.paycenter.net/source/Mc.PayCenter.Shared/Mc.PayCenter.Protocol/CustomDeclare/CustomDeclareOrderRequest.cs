using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Protocol.CustomDeclare
{
    /// <summary>
    /// 报关信息补充
    /// </summary>
    public class CustomDeclareOrderRequest : PayOrderBase, IRequestValidate
    {
        /// <summary>
        /// 业务报关单号
        /// </summary>
        public string CustomDeclareOrderNo { get; set; }

        /// <summary>
        /// 应用类型（交易中心）
        /// </summary>
        public int PayTarget { get; set; }
        /// <summary>
        /// 海关
        /// </summary>
        public string Customs { get; set; }

        /// <summary>
        /// 商户海关备案号
        /// </summary>
        public string MchCustomsNo { get; set; }

        /// <summary>
        /// 关税
        /// </summary>
        public int Duty { get; set; }

        /// <summary>
        /// 应付金额
        /// </summary>
        public int OrderFee { get; set; }

        /// <summary>
        /// 物流费用
        /// </summary>
        public int TransportFee { get; set; }

        /// <summary>
        /// 商品费用
        /// </summary>
        public int ProductFee { get; set; }

        /// <summary>
        /// 请传固定值IDCARD,暂只支持大陆身份证。
        /// </summary>
        public string CertType { get; set; }

        /// <summary>
        /// 用户大陆身份证号，尾号为字母X的身份证号，请大写字母X
        /// </summary>
        public string CertId { get; set; }

        /// <summary>
        /// 用户姓名
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 校验参数
        /// </summary>
        /// <returns></returns>
        public bool Validate()
        {
            if (string.IsNullOrEmpty(OrderNo) || MallId <= 0 || string.IsNullOrEmpty(CustomDeclareOrderNo))
            {
                return false;
            }

            if (string.IsNullOrEmpty(MchCustomsNo) || string.IsNullOrEmpty(Customs))
            {
                return false;
            }
            if (string.IsNullOrEmpty(Name) || string.IsNullOrEmpty(CertId))
            {
                return false;
            }
            return true;
        }

    }
}
