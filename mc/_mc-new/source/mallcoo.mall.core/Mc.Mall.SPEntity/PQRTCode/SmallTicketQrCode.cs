using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Entity
{
    /// <summary>
    /// 小票二维码
    /// </summary>
    [BsonIgnoreExtraElements]
    public class SmallTicketQrCode : IAutoIncr<long>
    {
        #region 常量

        /// <summary>
        /// 小票二维码ID
        /// </summary>
        public const string STQCID = "STQCID";

        #endregion

        /// <summary>
        /// 小票二维码ID
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 场景名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 投放点类型
        /// </summary>
        public PQRTPutInType DPType { get; set; }

        /// <summary>
        /// 失效时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime EndTime { get; set; }

        /// <summary>
        /// 回复消息类型,兼容老数据【MessageType=0时 也当作是图文消息】，默认当作图文消息使用【1、图文消息；2、小程序卡片；3、小程序文本消息；】
        /// </summary>
        public int MessageType { get; set; }

        #region 小程序时使用

        /// <summary>
        /// 跳转小程序
        /// </summary>
        public string JumpApplet { get; set; }

        /// <summary>
        /// appId【第三方小程序时使用】
        /// </summary>
        public string ThirdAppID { get; set; }

        #endregion

        #region 回复内容
        /// <summary>
        /// 回复标题
        /// </summary>
        public string ReplyTitle { get; set; }

        /// <summary>
        /// 回复摘要
        /// </summary>
        public string ReplyDesc { get; set; }

        /// <summary>
        /// 回复封面
        /// </summary>
        public string ReplyImg { get; set; }
        #endregion

        /// <summary>
        /// 跳转类型
        /// </summary>
        public JumpType JumpType { get; set; }

        /// <summary>
        /// 第三方ID(暂时券与抽奖用到)
        /// </summary>
        public string ThirdPartyID { get; set; }

        /// <summary>
        /// 第三方名称
        /// </summary>
        public string ThirdPartyName { get; set; }

        /// <summary>
        /// 游戏类型
        /// </summary>
        public int ThirdPartyTypeID { get; set; }
        /// <summary>
        /// 游戏抽奖地址
        /// </summary>
        public string ThirdPartyUrl { get; set; }

        /// <summary>
        /// 卡券类型（选择券时用到）
        /// </summary>
        public VCodeType CardType { get; set; }

        /// <summary>
        /// 跳转链接[对应跳转类型：外部链接]
        /// </summary>
        public string JumpLink { get; set; }

        /// <summary>
        /// 积分[对应跳转类型：积分领取页面]
        /// </summary>
        public int Points { get; set; }

        /// <summary>
        /// 跳转内容[对应跳转类型：优惠、活动]
        /// </summary>
        public JumpContent JumpContent { get; set; }

        /// <summary>
        /// 小票模板ID
        /// </summary>
        [BsonElement(SmallTicketTemplate.STTID)]
        public long SmallTicketTemplateID { get; set; }

        /// <summary>
        /// 纸张模板ID
        /// </summary>
        [BsonElement(PaperTemplate.PTID)]
        public long PaperTemplateID { get; set; }

        /// <summary>
        /// 模板内容
        /// </summary>
        public TemplateContent TemplateContent { get; set; }

        /// <summary>
        /// 投放ID
        /// </summary>
        //[BsonElement(PutInCouponManage.PICMID)]
        [BsonElement("PICMID")]
        public long PutInCouponManageID { get; set; }

        /// <summary>
        /// 投放库存总数(投放可用库存从投放表查询)
        /// </summary>
        public int StoreCount { get; set; }

        /// <summary>
        /// 每人最多领取OR每人抽奖次数
        /// </summary>
        public int EPCount { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public State State { get; set; }

        /// <summary>
        /// 默认构造函数
        /// </summary>
        public SmallTicketQrCode()
        {
            State = State.Normal;
            CreateTime = DateTime.Now;
            JumpContent = new JumpContent();
            TemplateContent = new TemplateContent();
        }
    }
    #region 跳转内容

    /// <summary>
    /// 跳转内容
    /// </summary>
    public class JumpContent
    {
        /// <summary>
        /// 打开类型 1：列表 2：详情
        /// </summary>
        public int Type { get; set; }

        /// <summary>
        /// 一级分类ID
        /// </summary>
        public int OneID { get; set; }

        /// <summary>
        /// 二级分类ID
        /// </summary>
        public int TowID { get; set; }
    }

    #endregion

    #region 模板内容
    /// <summary>
    /// 模板高宽
    /// </summary>
    public class TemplateWH
    {
        /// <summary>
        /// 高度
        /// </summary>
        public int Width { get; set; }

        /// <summary>
        /// 宽度
        /// </summary>
        public int Height { get; set; }
    }

    /// <summary>
    /// 模板内容
    /// </summary>
    public class TemplateContent
    {
        /// <summary>
        /// 纸张高宽
        /// </summary>
        public TemplateWH PaperWH { get; set; }

        /// <summary>
        /// QRScan 二维码 高宽
        /// </summary>
        public TemplateWH QRScanWH { get; set; }

        /// <summary>
        /// Logo高宽
        /// </summary>
        public TemplateWH LogoScaleWH { get; set; }

        /// <summary>
        /// 文本输入高宽
        /// </summary>
        public TemplateWH TextScaleWH { get; set; }

        /// <summary>
        /// 模版高宽
        /// </summary>
        public TemplateWH TempWH { get; set; }

        /// <summary>
        /// 小票背景
        /// </summary>
        public string Background { get; set; }

        /// <summary>
        /// 纸张模版选择
        /// </summary>
        public string PageSelected { get; set; }

        /// <summary>
        /// 模版选择
        /// </summary>
        public string TempSelected { get; set; }

        /// <summary>
        /// logo高度
        /// </summary>
        public int LogTop { get; set; }

        /// <summary>
        /// 二维码高度
        /// </summary>
        public decimal QRTop { get; set; }

        /// <summary>
        /// 文本高度
        /// </summary>
        public int TEXTtop { get; set; }

        /// <summary>
        /// 模板图片地址
        /// </summary>
        public string ImgList { get; set; }

        /// <summary>
        /// 描述集合
        /// </summary>
        public string DescList { get; set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        public TemplateContent()
        {
            PaperWH = new TemplateWH() { Width = 210, Height = 197 };
            QRScanWH = new TemplateWH() { Width = 28, Height = 28 };
            LogoScaleWH = new TemplateWH() { Width = 28, Height = 10 };
            TextScaleWH = new TemplateWH() { Width = 35, Height = 15 };
        }

    }

    #endregion
}
