using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.TGL
{
    public class DeductionPointsRequest:BaseMallIdRequest
    {
        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }
        public override string verify()
        {
            if (Mallid <= 0)
            {
                return "商场ID错误";
            }
            if (string.IsNullOrEmpty(Mobile))
            {
                return "手机号不能为空";
            }
            return base.verify();
        }
        public override string GetSearchKey()
        {
            return $"Mobile:{Mobile}" + base.GetSearchKey();
        }
    }
}
