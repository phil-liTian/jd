namespace Mc.Gift.MP.API.HostWeb.Util
{
    /// <summary>
    /// 权限点
    /// </summary>
    public enum PermissionList
    {
        #region 内容管理
        /// <summary>
        /// 内容分类列表
        /// </summary>
        ArticleCateogryList,
        /// <summary>
        /// 内容分类编辑
        /// </summary>
        ArticleCateogryEdit,
        /// <summary>
        /// 内容列表
        /// </summary>
        ArticleList,
        /// <summary>
        /// 内容编辑
        /// </summary>
        ArticleEdit,
        /// <summary>
        /// 评论/回复列表
        /// </summary>
        ArticleCommentList,
        #endregion

        #region 礼品管理
        /// <summary>
        /// 礼品基础配置
        /// </summary>
        GiftConfig,
        /// <summary>
        /// 礼品分类列表
        /// </summary>
        GiftCateogryList,
        /// <summary>
        /// 礼品分类编辑
        /// </summary>
        GiftCateogryEdit,
        /// <summary>
        /// 礼品列表
        /// </summary>
        GiftList,
        /// <summary>
        /// 礼品编辑
        /// </summary>
        GiftEdit,
        /// <summary>
        /// 礼品券列表
        /// </summary>
        GiftCouponList,
        /// <summary>
        /// 礼品券核销
        /// </summary>
        GiftVerify,
        /// <summary>
        /// 礼品兑换记录
        /// </summary>
        GiftExchangeRecordList,

        /// <summary>
        /// 礼品兑换记录下载列表
        /// </summary>
        RecordDownLoadList,

        /// <summary>
        /// 下载
        /// </summary>
        RecordDownLoad,

        /// <summary>
        /// 客服台礼品列表
        /// </summary>
        MpExchangeGiftList,

        /// <summary>
        /// 客服台兑礼
        /// </summary>
        MpExchangeGift,

        /// <summary>
        /// 推荐位列表
        /// </summary>
        FocusPhotoList,
        /// <summary>
        /// 推荐位
        /// </summary>
        FocusPhotoEdit,
        /// <summary>
        /// 推荐位删除
        /// </summary>
        FocusPhotoDelete,
        /// <summary>
        /// 礼品折扣价
        /// </summary>
        GiftDiscountPrice,
        #endregion

        #region 口碑券
        KouBeiGiftList,

        GiftKouBeiOrderList,
        #endregion

        #region 兑换码
        /// <summary>
        /// 兑换码信息列表
        /// </summary>
        RedeemCodeList,
        /// <summary>
        /// 兑换码信息新增或编辑
        /// </summary>
        RedeemCodeEdit,
        /// <summary>
        /// 兑换码信息查看
        /// </summary>
        RedeemCodeView,

        /// <summary>
        /// 兑换码导出
        /// </summary>
        RedeemCodeExport,

        /// <summary>
        /// 兑换记录列表
        /// </summary>
        RedeemRecordList,
        /// <summary>
        /// 兑换码全局配置
        /// </summary>
        RedeemCodeConfig,
        #endregion

        #region 优惠核心
        PreferentialConfig,
        #endregion

        #region 退款单
        RefundOrderList,
        #endregion

        #region 定制图片
        CustomPageSize,
        #endregion

        #region AI帮写
        AIHelpWrite,
        #endregion
        /// <summary>风控规则管理</summary>
        GiftRiskRuleManage,
        /// <summary>风控记录查询</summary>
        GiftRiskRecordList,
    }
}
