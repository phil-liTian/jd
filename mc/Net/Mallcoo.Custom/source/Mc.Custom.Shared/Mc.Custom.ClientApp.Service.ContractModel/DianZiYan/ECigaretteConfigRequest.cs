using Mc.Custom.Enum.Deposit;
using Mc.Mall.Enum;
using Newtonsoft.Json;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Mc.Custom.ClientApp.Service.ContractModel.DianZiYan
{
    /// <summary>
    /// 电子烟配置 请求
    /// </summary>
    public class ECigaretteConfigRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// mallid
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 商户名称
        /// </summary>
        public string ShopName { get; set; }

        /// <summary>
        /// 商户微信客服图片
        /// </summary>
        public string Photo { get; set; }

        /// <summary>
        /// 创建人ID
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        /// 创建人
        /// </summary>
        public string Creator { get; set; }


        public string GetSearchKey()
        {
            return $"mid:{MallID}";
        }
    }


    public class SendCustomNewsRequest : RequestModel
    {
        /// <summary>
        /// mallid
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// OpenID
        /// </summary>
        public string OpenID { get; set; }

        /// <summary>
        /// Sign
        /// </summary>
        //public string Sign { get; set; }

        public string GetSearchKey()
        {
            return $"mid:{MallID},openid:{OpenID}";
        }
    }

    /// <summary>
    /// 电子烟商户客服
    /// </summary>
    public class ECShopListResponse : ResponseModel<List<ECShopModel>>
    {
    }

    /// <summary>
    /// 电子烟商户客服
    /// </summary>
    public class ECShopModel
    {

        /// <summary>
        /// 商场ID
        /// </summary>
        //public long MallID { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 商户名称
        /// </summary>
        public string ShopName { get; set; }

        /// <summary>
        /// 商户微信客服图片
        /// </summary>
        public string Photo { get; set; }

        /// <summary>
        /// 商户微信客服图片 MediaID 
        /// </summary>
        public string MediaID { get; set; }


    }


    /// <summary>
    /// 电子烟商户列表 请求
    /// </summary>
    public class ECigaretteShopListRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// mallid
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商户名称
        /// </summary>
        public string Key { get; set; }

        //
        // 摘要:
        //     页数
        public int PageIndex;
        //
        // 摘要:
        //     页大小
        public int PageSize;


        public string GetSearchKey()
        {
            return $"mid:{MallID}";
        }
    }



}
