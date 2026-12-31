using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Custom.Response
{
    /// <summary>
    /// 获取寄存方式 model
    /// </summary>
    public class GetDepositConfigModel
    {
        /// <summary>
        /// 寄存配置Id
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 寄存规则说明
        /// </summary>
        public string RuleDesc { get; set; }

        /// <summary>
        /// 寄存方式列表
        /// </summary>
        public List<DepositModel> Items { get; set; }

        public GetDepositConfigModel()
        {
            Items = new List<DepositModel>();
        }
    }

    public class DepositModel
    {
        /// <summary>
        /// 唯一标识 GUID
        /// </summary>
        public string UniqueID { get; set; }

        /// <summary>
        /// 寄存方式
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 简介
        /// </summary>
        public string Intro { get; set; }

        /// <summary>
        /// 寄存说明
        /// </summary>
        public string Desc { get; set; }

        /// <summary>
        /// 图片
        /// </summary>
        public string Photo { get; set; }

        /// <summary>
        /// 寄存费用
        /// </summary>
        public decimal UnitFee { get; set; }

        /// <summary>
        /// 存储类型 2 厂长推荐 
        /// </summary>
        public int Type { get; set; }


        /// <summary>
        /// 是否有免费时长
        /// </summary>
        public bool HaveFree { get; set; }

        /// <summary>
        /// 免费时长(单位月)
        /// </summary>
        public decimal FreeDuration { get; set; }
    }
}
