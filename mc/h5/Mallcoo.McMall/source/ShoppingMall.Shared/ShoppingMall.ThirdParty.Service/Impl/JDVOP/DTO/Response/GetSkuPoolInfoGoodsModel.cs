using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.JDVOP.DTO.Response
{
    public class GetSkuPoolInfoGoodsModel
    {
        /// <summary>
        /// 售卖单位
        /// </summary>
        public string SaleUnit { get; set; }
        /// <summary>
        /// 重量
        /// </summary>
        public string Weight { get; set; }
        /// <summary>
        /// 产地
        /// </summary>
        public string ProductArea { get; set; }
        /// <summary>
        /// 包装清单
        /// </summary>
        public string WareInfo { get; set; }
        /// <summary>
        /// 主图
        /// </summary>
        public string ImagePath { get; set; }
        /// <summary>
        /// 规格参数
        /// </summary>
        public string SpecificParam { get; set; }
        /// <summary>
        /// 主站上下架状态 (1上架 0下架)
        /// </summary>
        public int SkuState { get; set; }
        /// <summary>
        /// 商品编号
        /// </summary>
        public long SkuId { get; set; }
        /// <summary>
        /// 品牌名称
        /// </summary>
        public string BrandName { get; set; }
        /// <summary>
        /// 三个分类ID，英文分号分割
        /// </summary>
        public string Category { get; set; }
        /// <summary>
        /// 商品名称
        /// </summary>
        public string SkuName { get; set; }
        /// <summary>
        /// 商品详情
        /// </summary>
        public string Introduce { get; set; }
        /// <summary>
        /// PC商品详情
        /// </summary>
        public string IntroducePc { get; set; }
        /// <summary>
        /// 移动端商品详情
        /// </summary>
        public string IntroduceApp { get; set; }
        /// <summary>
        /// 微信商品详情
        /// </summary>
        public string IntroduceWechat { get; set; }
        /// <summary>
        /// 商品类型：1通用，2图书，3音像
        /// </summary>
        public int SkuType { get; set; }
        /// <summary>
        /// 是否自营，1自营，0其他
        /// </summary>
        public int SelfSellType { get; set; }
        /// <summary>
        /// 规格参数
        /// </summary>
        public string SeoModel { get; set; }
        /// <summary>
        /// 京东侧税收分类编码
        /// </summary>
        public string TaxCode { get; set; }
        /// <summary>
        /// 容量
        /// </summary>
        public string Capacity { get; set; }
        /// <summary>
        /// 最低起购量
        /// </summary>
        public int LowestBuy { get; set; }
        /// <summary>
        /// 质保说明
        /// </summary>
        public string WarrantDesc { get; set; }
        /// <summary>
        /// 主商品名称
        /// </summary>
        public string SpuName { get; set; }
        /// <summary>
        /// 主商品ID
        /// </summary>
        public long SpuId { get; set; }
        /// <summary>
        /// 配送类型，0：未知，1：京东配送，2：厂直配送
        /// </summary>
        public int LogisticsType { get; set; }
        /// <summary>
        /// 节能商品类型，0非节能标识，1节能
        /// </summary>
        public int SaveEnergyType { get; set; }
        /// <summary>
        /// 税率
        /// </summary>
        public string TaxRatePercentage { get; set; }
        ///// <summary>
        ///// 类目属性列表
        ///// </summary>
        //public List<string> CategoryAttrList { get; set; }
        ///// <summary>
        ///// 规格参数列表
        ///// </summary>
        //public List<string> ParamGroupAttrList { get; set; }
        ///// <summary>
        ///// 商品池扩展信息列表
        ///// </summary>
        //public List<string> SkuPoolExtInfoList { get; set; }
        /// <summary>
        /// 图书扩展信息（内部字段注意判空）
        /// </summary>
        public BookSkuExtInfoGoodsModel BookExtInfo { get; set; }
        /// <summary>
        /// 音像扩展信息（内部字段注意判空）
        /// </summary>
        public SoundSkuExtInfoGoodsModel SoundExtInfo { get; set; }
        /// <summary>
        /// 商品颜色
        /// </summary>
        public string Color { get; set; }
        /// <summary>
        /// 商品尺寸
        /// </summary>
        public string Size { get; set; }
        /// <summary>
        /// 商品-宽
        /// </summary>
        public string Width { get; set; }
        /// <summary>
        /// 商品-长
        /// </summary>
        public string Length { get; set; }
        /// <summary>
        /// 商品-高
        /// </summary>
        public string Height { get; set; }
        /// <summary>
        /// 货期
        /// </summary>
        public int DeliveryTime { get; set; }
        ///// <summary>
        ///// 商品附件查询资料下载【注】目前仅支持工业品类目商品，并当查询为空则返回该字段为空
        ///// </summary>
        //public List<string> AttachmentList { get; set; }
        ///// <summary>
        ///// 商品池内商品扩展属性
        ///// </summary>
        //public Dictionary<string, object> ContractSkuExtMap { get; set; }
        ///// <summary>
        ///// 工业品商品扩展属性（入参枚举 7）
        ///// </summary>
        //public Dictionary<string, object> JdiProductExtMap { get; set; }
    }

    public class BookSkuExtInfoGoodsModel
    {

        public string BookBrand { get; set; }
        public string BookSheet { get; set; }
        public string RelatedProducts { get; set; }
        public string Isbn { get; set; }
        public string Editor { get; set; }
        public string EditorDesc { get; set; }
        public string Proofreader { get; set; }
        public string Author { get; set; }
        public string AuthorDesc { get; set; }
        public string Transfer { get; set; }
        public string Drawer { get; set; }
        public string PackNum { get; set; }
        public string ContentDesc { get; set; }
        public string PrintTime { get; set; }
        public string Papers { get; set; }
        public string BookPackage { get; set; }
        public string BookAbstract { get; set; }
        public string BookCatalogue { get; set; }
        public string PublishTime { get; set; }
        public string PagesNumber { get; set; }
        public string BookImage { get; set; }
        public string AppIntroduce { get; set; }
        public string Language { get; set; }
        public string PrintNo { get; set; }
        public string BatchNo { get; set; }
        public string Comments { get; set; }
        public string ProductFeatures { get; set; }
        public string Publishers { get; set; }
        public string PublishNo { get; set; }
    }

    public class SoundSkuExtInfoGoodsModel
    {
        public string Press { get; set; }
        public string ForeignName { get; set; }
        public string SoundBrand { get; set; }
        public string Format { get; set; }
        public string Performer { get; set; }
        public string SoundTrack { get; set; }
        public string DiscNumber { get; set; }
        public string Actor { get; set; }
        public string Region { get; set; }
        public string Voiceover { get; set; }
        public string Director { get; set; }
        public string BoxContents { get; set; }
        public string LanguageSubtitled { get; set; }
        public string Media { get; set; }
        public string ScreenRatio { get; set; }
        public string SoundImage { get; set; }
        public string Episode { get; set; }
        public string MvdWxjz { get; set; }
        public string PublishCompany { get; set; }
        public string Isrc { get; set; }
        public string Singer { get; set; }
        public string LanguagePronunciation { get; set; }
        public string ProductionCompany { get; set; }
        public string AudioEncodingChinese { get; set; }
        public string Authors { get; set; }
        public string ContentDesc { get; set; }
        public string Aka { get; set; }
        public string RegionCode { get; set; }
        public string Copyright { get; set; }
        public string SoundPackage { get; set; }
        public string EditorDesc { get; set; }
        public string Compose { get; set; }
        public string Screenwriter { get; set; }
        public string SoundCatalogue { get; set; }
        public string LanguageDubbed { get; set; }
        public string Manual { get; set; }
        public string SoundLength { get; set; }
        public string MaterialDescription { get; set; }
        public string ReleaseDate { get; set; }
        public string Comments { get; set; }
        public string ProductFeatures { get; set; }
        public string Publishers { get; set; }
        public string PublishNo { get; set; }
    }
}
