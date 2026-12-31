using Mc.Content.Entity;
using Mc.Content.Enum;
using Mc.Mall.Enum;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Content.ClientApp.Service.ContractModel
{
    public class RecommendModel
    {
        /// <summary>
        /// 主键
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商场名
        /// </summary>
        public string MallName { get; set; }
        
        /// <summary>
        /// 标题
        /// </summary>
        public string Title { get; set; }
        /// <summary>
        /// 图片
        /// </summary>
        public string Photo { get; set; }
        /// <summary>
        /// 描述1
        /// </summary>
        public string Desc1 { get; set; }
        /// <summary>
        /// 描述2
        /// </summary>
        public string Desc2 { get; set; }
        /// <summary>
        /// 描述3
        /// </summary>
        public string Desc3 { get; set; }
        /// <summary>
        /// 跳转链接id
        /// </summary>
        public long? SysfunctionResID { get; set; }
        /// <summary>
        /// 跳转链接描述
        /// </summary>
        public string ResDesc { get; set; }
        /// <summary>
        /// 跳转链接
        /// </summary>
        public string ResUrl { get; set; }
        /// <summary>
        /// js事件，无Url时可以检查此字段是否有值
        /// </summary>
        public MJsEvent? JsEvent { get; set; }

        /// <summary>
        /// 0单图展示 1多图滑动展示
        /// </summary>
        public int ShowType { get; set; }

        /// <summary>
        /// 支持多图文配置
        /// </summary>
        public List<RecommendPic> ScrollPictureList { get; set; }
        /// <summary>
        /// 跳转链接集合
        /// </summary>
        public List<RecommendResUrlModel> ResUrlModelList { get; set; }
        /// <summary>
        /// 是否开启微信广告
        /// </summary>
        public bool IsEnableWechatAd { get; set; }
        /// <summary>
        /// 广告渠道【0、小程序渠道；1、插件渠道】
        /// </summary>
        public int AdvertisingChannel { get; set; } = 0;
        /// <summary>
        /// 微信广告ID
        /// </summary>
        public string WechatAdID { get; set; }
        /// <summary>
        /// 广告类型[0、原生模板广告；1、banner广告]
        /// </summary>
        public int WechatAdType { get; set; } = 0;
        /// <summary>
        /// 描述
        /// </summary>
        public string Desc {  get; set; }
    }

    /// <summary>
    /// 跳转链接
    /// </summary>
    public class RecommendResUrlModel
    {
        /// <summary>
        /// 标题
        /// </summary>
        public string Title { get; set; }
        /// <summary>
        /// 图片
        /// </summary>
        public string Photo { get; set; }
        /// <summary>
        /// 描述1
        /// </summary>
        public string Desc1 { get; set; }
        /// <summary>
        /// 描述2
        /// </summary>
        public string Desc2 { get; set; }
        /// <summary>
        /// 描述3
        /// </summary>
        public string Desc3 { get; set; }
        /// <summary>
        /// 跳转链接id
        /// </summary>
        public long? SysfunctionResID { get; set; }
        /// <summary>
        /// 跳转链接描述
        /// </summary>
        public string ResDesc { get; set; }

        /// <summary>
        /// 跳转链接
        /// </summary>
        public string ResUrl { get; set; }
        /// <summary>
        /// js事件，无Url时可以检查此字段是否有值
        /// </summary>
        public MJsEvent? JsEvent { get; set; }
        /// <summary>
        /// 排序
        /// </summary>
        public int Sort { get; set; }
    }

    /// <summary>
    /// 获取推荐位信息时的传入参数，可按照实际情况传入
    /// </summary>
    public class RecommendRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 推荐位ID
        /// </summary>
        public string RefID { get; set; }

        /// <summary>
        /// 一级模块id
        /// </summary>
        public ModuleType ModuleID { get; set; }

        /// <summary>
        /// 二级模块id
        /// </summary>
        public ModuleType SubModuleID { get; set; }
        /// <summary>
        /// 小程序AppID
        /// </summary>
        public string AppID { get; set; }
    }

    public class RecommendResponse : ResponseModel<RecommendModel>
    {

    }
}
