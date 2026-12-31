using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace Mc.Custom.ClientApp.Service.ContractModel.LYH
{

    public class CouponRebateRequest : RequestModel, ISearchKey
    {
        public long MallID { get; set; }

        public string GetSearchKey()
        {
            return $"mid:{MallID}";
        }
    }

    /// <summary>
    /// 
    /// </summary>
    public class CouponRebateResponse : ResponseModel<CouponRebateModel>
    {

    }
    /// <summary>
    /// 
    /// </summary>
    public class CouponRebateModel
    {
        /// <summary>
        /// 活动名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 背景图
        /// </summary>
        public string BGImage { get; set; }

        /// <summary>
        /// 头图
        /// </summary>
        public string PhotoImage { get; set; }

        /// <summary>
        /// 输入框背景色
        /// </summary>
        public string InputColor { get; set; }

        /// <summary>
        /// 按钮颜色
        /// </summary>
        public string ButtonColor { get; set; }

        /// <summary>
        /// 活动
        /// </summary>
        public string Description { get; set; }

    }



}
