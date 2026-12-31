using Mc.Mall.Enum;
using Mc.Mall.Service.ContractModel;
using ShoppingMall.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ShoppingMall.CMS.WebSite
{
    /// <summary>
    /// 商品分类模型
    /// </summary>
    public class CustomerCategoryModel
    {
        /// <summary>
        /// CustomerCategoryID
        /// </summary>
        public long ID { get; set; }


        /// <summary>
        /// 商场ID
        /// </summary>
        public long GroupID { get; set; }


        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public long ShopID { get; set; }


        /// <summary>
        /// 排序
        /// </summary>
        public int Rank { get; set; }

        /// <summary>
        /// 照片
        /// </summary>
        public string PhotoForTop { get; set; }

        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 描述
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// 是否为父级节点
        /// </summary>
        public bool IsParent { get; set; }

        /// <summary>
        /// 父级商品类目ID 第一级 ParentID=0
        /// </summary>
        public long ParentID { get; set; }

        /// <summary>
        /// 商品分类来源
        /// </summary>
        public Enum.ProductSource ProductSource { get; set; }

        /// <summary>
        /// 链接的商品分类ID（有值时，表示是从公共商品库自动创建过来的）
        /// </summary>
        public long LinkedID { get; set; }

        /// <summary>
        /// 是否支持跳转其他链接（true：支持）
        /// </summary>
        public bool IsSupportJumpOtherUrl { get; set; }

        /// <summary>
        /// 推荐位 打开内容ID
        /// </summary>
        public long SysfunctionResID { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public int Status { get; set; }

        /// <summary>
        /// 是否开启销售渠道
        /// </summary>
        public bool OpenDeliveryChannel { get; set; }

        /// <summary>
        /// 销售渠道
        /// </summary>
        public List<int> DeliveryChannels { get; set; }

        /// <summary>
        /// 验证
        /// </summary>
        public void Valid()
        {
            if (string.IsNullOrWhiteSpace(this.Name))
            {
                throw new Exception("商品分类名称不能为空");
            }
            if (!this.IsParent && string.IsNullOrWhiteSpace(this.PhotoForTop))
            {
                throw new Exception("二级分类的“图片”不能为空，请上传图片!");
            }
            if (this.OpenDeliveryChannel && (this.DeliveryChannels == null || this.DeliveryChannels.Count == 0))
            {
                throw new Exception("请选择销售渠道");
            }
        }

        /// <summary>
        /// 视图模型转成实体模型 用于创建
        /// </summary>
        /// <returns></returns>
        public CustomerCategory ToEntity()
        {
            this.Valid();
            return new CustomerCategory()
            {
                ID = this.ID,
                ShopID = this.ShopID,
                MallID = this.MallID,
                GroupID = this.GroupID,
                Name = this.Name,
                Rank = this.Rank,
                Status = (Status)this.Status,
                Description = this.Description,
                Picture = this.PhotoForTop,
                IsParent = this.IsParent,
                ParentID = this.ParentID,
                IsSupportJumpOtherUrl = this.IsSupportJumpOtherUrl,
                ProductSource = this.ProductSource,
                LinkedID = this.LinkedID,
                SysfunctionResID = this.SysfunctionResID,
                OpenDeliveryChannel = this.OpenDeliveryChannel,
                DeliveryChannels = this.OpenDeliveryChannel ? this.DeliveryChannels : new List<int>(),
            };
        }
    }
}