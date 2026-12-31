using ShoppingMall.Entity;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.BusinessModel
{
    /// <summary>
    /// 运费模板
    /// </summary>
    public class DeliverTemplateBModel
    {
        /// <summary>
        /// 运费模板
        /// </summary>
        public DeliverTemplate DeliverTemplate { get; set; }

        /// <summary>
        /// 运费明细
        /// </summary>
        public List<DeliverTemplateDetailBModel> DeliverTemplateDetailBModelList { get; set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        public DeliverTemplateBModel()
        {
            DeliverTemplateDetailBModelList = new List<DeliverTemplateDetailBModel>();
        }
    }

    /// <summary>
    /// 运费模板详情
    /// </summary>
    public class DeliverTemplateDetailBModel
    {
        /// <summary>
        /// 
        /// </summary>
        public DeliverTemplateDetail DeliverTemplateDetail { get; set; }

        /// <summary>
        /// 是否包邮
        /// </summary>
        public ShoulderFreightType ShoulderFreightType { get; set; }
        
        /// <summary>
        /// 构造函数
        /// </summary>
        public DeliverTemplateDetailBModel()
        {

        }
    }
}
