using Mc.Mall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Shop.Model
{
    public class UpdateShopModel
    {
        /// <summary>
        /// ID
        /// </summary>
        public string ID { get; set; }

        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 别名
        /// </summary>
        public string SecondaryName { get; set; }

        /// <summary>
        /// 拼音
        /// </summary>
        public string PinYin { get; set; }

        /// <summary>
        /// 商家类型
        /// </summary>
        public ShopType ShopType { get; set; }

        /// <summary>
        /// 业态ID 一级
        /// </summary>
        public string CommercialID { get; set; }

        /// <summary>
        /// 业态ID 二级
        /// </summary>
        public string SubCommercialID { get; set; }

        /// <summary>
        /// 简介
        /// </summary>
        public string Desc { get; set; }

        /// <summary>
        /// 地址
        /// </summary>
        public string Address { get; set; }


        /// <summary>
        /// 电话列表
        /// </summary>
        public List<TelPhone> TelphoneList{ get; set; }
        

        /// <summary>
        /// 状态
        /// </summary>
        public Status Status { get; set; }

        /// <summary>
        /// 快速查询号
        /// </summary>
        public string SearchNum { get; set; }

    }


    /// <summary>
    /// TelPhone
    /// </summary>
    public class TelPhone
    {
        public string Phone { get; set; }
        public string PhoneRemark { get; set; }
    }

}
