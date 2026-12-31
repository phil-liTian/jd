package com.jd.mallcoo.cardvoucher.entity.rule;

import com.baomidou.mybatisplus.annotation.IdType;
import com.baomidou.mybatisplus.annotation.TableField;
import com.baomidou.mybatisplus.annotation.TableId;
import com.baomidou.mybatisplus.annotation.TableName;
import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.cardvoucher.entity.typehandler.DailyPartTimeListTypeHandler;
import com.jd.mallcoo.cardvoucher.entity.typehandler.EntranceListTypeHandler;
import com.jd.mallcoo.cardvoucher.entity.typehandler.GraphicDescListTypeHandler;
import com.jd.mallcoo.cardvoucher.entity.typehandler.IntegerListTypeHandler;
import com.jd.mallcoo.cardvoucher.entity.typehandler.JoinMallListTypeHandler;
import com.jd.mallcoo.cardvoucher.entity.typehandler.JoinShopListTypeHandler;
import com.jd.mallcoo.cardvoucher.entity.typehandler.JsonTypeHandler;
import com.jd.mallcoo.cardvoucher.entity.typehandler.LongListTypeHandler;
import lombok.Data;

import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.time.LocalTime;
import java.util.ArrayList;
import java.util.List;

/**
 * 卡券模板信息实体
 */
@Data
@TableName(value = "CardVoucherRule", autoResultMap = true)
@Deprecated
public class CardVoucherRule {

    /**
     * 卡券模板ID
     */
    public static final String CVRID = "CVRID";

    /**
     * 微信减少库存失败数量
     */
    public static final String WXDEC = "WXDEC";

    /**
     * 卡券模板ID
     */
    @TableId(type = IdType.AUTO)
    @JsonProperty("ID")
    private long id;

    /**
     * 卡券模板编号
     */
    @TableField("RuleNo")
    private String ruleNo;

    /**
     * 券名称(标题)
     */
    @TableField("Name")
    private String name;

    /**
     * 副标题
     */
    @TableField("Subtitle")
    private String subtitle;

    /**
     * 卡券类型
     */
    @TableField("Type")
    private int type;

    /**
     * 单张成本[元]
     */
    @TableField("SingleCosts")
    private double singleCosts;

    /**
     * 卡券颜色
     */
    @TableField("Color")
    private String color;

    /**
     * 减免金额【代金券专用】
     */
    @TableField("ReduceMoney")
    private Double reduceMoney;

    /**
     * 抵扣条件(消费满多少元可用。如不写则默认：消费满任意金额可用)[元]【代金券专用】
     */
    @TableField("Deductible")
    private Double deductible;

    /**
     * 折扣额度【折扣券专用】
     */
    @TableField("DiscountAmount")
    private Double discountAmount;

    /**
     * 简介
     */
    @TableField("`Desc`")
    private String desc;

    /**
     * 封面图片
     */
    @TableField("CoverImage")
    private String coverImage;

    /**
     * 图文介绍
     */
    @TableField(value = "GraphicDescList", typeHandler = GraphicDescListTypeHandler.class)
    private List<GraphicDesc> graphicDescList;

    /**
     * 客服电话
     */
    @TableField("ConsumerHotline")
    private String consumerHotline;

    /**
     * 商务服务集合
     */
    @TableField(value = "BusineServiceList", typeHandler = LongListTypeHandler.class)
    private List<Long> busineServiceList;

    /**
     * 入口集合
     */
    @TableField(value = "EntranceList", typeHandler = EntranceListTypeHandler.class)
    private List<Entrance> entranceList;

    // region 券有效期

    /**
     * 有效期是否为空[true:没有有效期;false:有有效期]
     */
    @TableField("IsEmptyValidityDate")
    private boolean isEmptyValidityDate;

    /**
     * 是否固定日期
     */
    @TableField("IsFixedDate")
    private boolean isFixedDate;

    /**
     * 有效期类别
     */
    @TableField("IndateType")
    private int indateType;

    // region 固定日期【IndateType.Fixed】

    /**
     * 固定日期[开始]
     */
    @TableField("FixedDateBegin")
    private LocalDateTime fixedDateBegin;

    /**
     * 固定日期[结束]
     */
    @TableField("FixedDateEnd")
    private LocalDateTime fixedDateEnd;

    // endregion

    // region 相对有效期【多少天】【IndateType.RelativeDays】

    /**
     * 延后生效天数
     */
    @TableField("DelayEffectiveDays")
    private int delayEffectiveDays;

    /**
     * 延后生效天数的时分秒
     */
    @TableField("DelayEffectiveTime")
    private LocalTime delayEffectiveTime;

    /**
     * 有效天数
     */
    @TableField("EffectiveDays")
    private int effectiveDays;

    /**
     * 有效天数的时分秒
     */
    @TableField("EffectiveTime")
    private LocalTime effectiveTime;

    // endregion

    // region 相对有效期【年、月、周】【IndateType.RelativeCycle】

    /**
     * 相对有效期周期类别
     */
    @TableField("DateCycleType")
    private int dateCycleType;

    // endregion

    // endregion

    /**
     * 是否为全部时段可用【废弃】
     */
    @TableField("IsAllTime")
    private boolean isAllTime;

    /**
     * 部分时段集合(存储：1 [代表周一]，2 [代表周二]...)
     */
    @TableField(value = "PartTimeList", typeHandler = IntegerListTypeHandler.class)
    private List<Integer> partTimeList;

    /**
     * 库存总数(大于等于0)
     */
    @TableField("StoreCount")
    private int storeCount;

    /**
     * 剩余库存
     */
    @TableField("StoreOverCount")
    private int storeOverCount;

    /**
     * 用户是否可以分享领券链接
     */
    @TableField("IsShareLQLink")
    private boolean isShareLQLink;

    /**
     * 用户领券后是否可以转赠其他好友
     */
    @TableField("IsDonationUser")
    private boolean isDonationUser;

    /**
     * 核销方（1:不用核销 2：商场 3：商家）
     */
    @TableField("Verification")
    private int verification;

    /**
     * 参与商场集合（核销商场）
     */
    @TableField(value = "JoinMallList", typeHandler = JoinMallListTypeHandler.class)
    private List<JoinMall> joinMallList;

    /**
     * 参与商家集合（核销商户）
     */
    @TableField(value = "JoinShopList", typeHandler = JoinShopListTypeHandler.class)
    private List<JoinShop> joinShopList;

    /**
     * 是否开启口令验证[如果启用了微信券体系，没有此选项]
     */
    @TableField("IsPwdForVerify")
    private boolean isPwdForVerify;

    /**
     * 操作提示
     */
    @TableField("OperationTips")
    private String operationTips;

    /**
     * 使用须知
     */
    @TableField("UseDesc")
    private String useDesc;

    /**
     * 是否第三方券
     */
    @TableField("IsThirdVCode")
    private boolean isThirdVCode;

    /**
     * 商场ID【商场券或集团分配至商场券有值】
     */
    @TableField("MallID")
    private long mallID;

    /**
     * 商场名【商场券或集团分配至商场券有值】
     */
    @TableField("MallName")
    private String mallName;

    /**
     * 商场Logo【商场券有值】
     */
    @TableField("MallLogo")
    private String mallLogo;

    // region 停车券专用字段

    /**
     * 抵用金额(元)
     */
    @TableField("InsteadMoney")
    private double insteadMoney;

    /**
     * 抵消时常(分钟)
     */
    @TableField("InsteadTime")
    private long insteadTime;

    /**
     * 适用时段[开始](选择了抵扣停车时长才有这个选项)【废弃】
     */
    @TableField("TimeBegin")
    private LocalTime timeBegin;

    /**
     * 适用时段[结束](选择了抵扣停车时长才有这个选项)【废弃】
     */
    @TableField("TimeEnd")
    private LocalTime timeEnd;

    // endregion

    // region 创建及修改基本信息

    /**
     * 创建人ID
     */
    @TableField("CreateID")
    private long createID;

    /**
     * 创建人名称
     */
    @TableField("CreateName")
    private String createName;

    /**
     * 创建时间
     */
    @TableField("CreateTime")
    private LocalDateTime createTime;

    /**
     * 最后修改人ID
     */
    @TableField("UpdateID")
    private long updateID;

    /**
     * 最后修改人名称
     */
    @TableField("UpdateName")
    private String updateName;

    /**
     * 最后修改时间
     */
    @TableField("UpdateTime")
    private LocalDateTime updateTime;

    /**
     * 状态
     */
    @TableField("State")
    private int state;

    // endregion

    /**
     * 微信审核状态
     */
    @TableField("WXCheckState")
    private int wxCheckState;

    /**
     * 微信减少库存失败数量
     */
    @TableField("WXDEC")
    private int wxDeleteErrorCount;

    /**
     * 兑换说明
     */
    @TableField("ExchangeInfo")
    private String exchangeInfo;

    /**
     * 优惠说明
     */
    @TableField("YouHuiInfo")
    private String youHuiInfo;

    /**
     * 微信card_id
     */
    @TableField("WXCardID")
    private String wxCardID;

    /**
     * 单张补贴【元】
     */
    @TableField("Subsidy")
    private double subsidy;

    /**
     * 是否支持优惠金额补差
     * true：支持，否则不支持
     */
    @TableField("IsCompensation")
    private boolean isCompensation;

    /**
     * 是否开启按补贴比例配置补差
     * true：开启，false：关闭
     */
    @TableField("IsCompenScale")
    private boolean isCompenScale;

    /**
     * 展示类型
     */
    @TableField("ShowType")
    private int showType;

    /**
     * 每日可用时段
     */
    @TableField(value = "DPTList", typeHandler = DailyPartTimeListTypeHandler.class)
    private List<DailyPartTime> dptList;

    // region 券适用业务

    /**
     * 是否全部业务都支持（true：全部业务都支持核销）
     */
    @TableField("IsAllApplyBusiness")
    private boolean isAllApplyBusiness;

    /**
     * 支持核销的业务渠道集合 CouponChangeChannelV2
     */
    @TableField(value = "ApplyChannelList", typeHandler = IntegerListTypeHandler.class)
    private List<Integer> applyChannelList;

    // endregion

    /**
     * 核销商户版本ID
     */
    @TableField("VerifiRuleVersionID")
    private long verifiRuleVersionID;

    // region 集团相关信息

    /**
     * 集团ID【集团券有值】
     */
    @TableField("GroupID")
    private long groupID;

    /**
     * 集团券模板ID【仅集团券模板分配到商场去的此列有值】
     */
    @TableField("GroupRuleID")
    private long groupRuleID;

    /**
     * 集团券模板编号【仅集团券模板分配到商场去的此列有值】
     */
    @TableField("GroupRuleNo")
    private String groupRuleNo;

    // endregion

    /**
     * 券所属层级
     */
    @TableField("LevelType")
    private int levelType;

    /**
     * 券层级创建类别
     */
    @TableField("CreateLevelType")
    private int createLevelType;

    // region 转赠配置

    /**
     * 是否支持转赠（true：支持，false：不支持）
     */
    @TableField("IsDonation")
    private boolean isDonation;

    /**
     * 可转赠次数
     */
    @TableField("DonationCount")
    private int donationCount;

    // endregion

    // region 商户相关信息

    /**
     * 商户ID【商家券有值】
     */
    @TableField("ShopID")
    private long shopID;

    /**
     * 商户券模板ID【仅商户赠与商场的券模板此列有值】
     */
    @TableField("ShopRuleID")
    private long shopRuleID;

    /**
     * 商户券模板编号【仅商户赠与商场的券模板此列有值】
     */
    @TableField("ShopRuleNo")
    private String shopRuleNo;

    // endregion

    // region 券使用范围设置

    /**
     * 是否开启使用范围（true：开启，false：不开启）
     */
    @TableField("IsUseDist")
    private boolean isUseDist;

    /**
     * 使用范围距离（单位：千米）
     */
    @TableField("DistKM")
    private double distKM;

    // endregion

    /**
     * 券激活状态
     */
    @TableField("ActiveStatus")
    private int activeStatus;

    /**
     * 是否开启券过期提醒（true：开启，false：不开启）
     */
    @TableField("IsExpireMsg")
    private boolean isExpireMsg;

    /**
     * 跳转按钮配置
     */
    @TableField(value = "JumpButton", typeHandler = JsonTypeHandler.class)
    private JumpButton jumpButton;

    /**
     * 券过期提醒时间设置（当开启了过期提醒时此设置有效）
     */
    @TableField(value = "ExpireMsgTime", typeHandler = JsonTypeHandler.class)
    private MsgTime expireMsgTime;

    /**
     * 默认构造函数
     */
    public CardVoucherRule() {
        graphicDescList = new ArrayList<>();
        busineServiceList = new ArrayList<>();
        entranceList = new ArrayList<>();
        partTimeList = new ArrayList<>();
        joinShopList = new ArrayList<>();
        joinMallList = new ArrayList<>();
        dptList = new ArrayList<>();
        fixedDateBegin = LocalDateTime.of(1, 1, 1, 0, 0, 0);
        fixedDateEnd = LocalDateTime.of(1, 1, 1, 0, 0, 0);
    }

    public boolean getIsThirdVCode() {
        return isThirdVCode;
    }

    public void setIsThirdVCode(boolean thirdVCode) {
        isThirdVCode = thirdVCode;
    }

    public boolean getIsDonation() {
        return isDonation;
    }

    public void setIsDonation(boolean donation) {
        isDonation = donation;
    }

    public boolean getIsUseDist() {
        return isUseDist;
    }

    public void setIsUseDist(boolean useDist) {
        isUseDist = useDist;
    }

    public boolean getIsEmptyValidityDate() {
        return isEmptyValidityDate;
    }

    public void setIsEmptyValidityDate(boolean emptyValidityDate) {
        isEmptyValidityDate = emptyValidityDate;
    }

    public boolean getIsFixedDate() {
        return isFixedDate;
    }

    public void setIsFixedDate(boolean fixedDate) {
        isFixedDate = fixedDate;
    }

    public boolean getIsAllTime() {
        return isAllTime;
    }

    public void setIsAllTime(boolean allTime) {
        isAllTime = allTime;
    }

    public boolean isShareLQLink() {
        return isShareLQLink;
    }


    public boolean getIsShareLQLink() {
        return isShareLQLink;
    }

    public void setIsShareLQLink(boolean shareLQLink) {
        isShareLQLink = shareLQLink;
    }

    public boolean isDonationUser() {
        return isDonationUser;
    }

    public boolean getIsDonationUser() {
        return isDonationUser;
    }

    public void setIsDonationUser(boolean donationUser) {
        isDonationUser = donationUser;
    }

    public boolean getIsPwdForVerify() {
        return isPwdForVerify;
    }

    public boolean isPwdForVerify() {
        return isPwdForVerify;
    }

    public void setIsPwdForVerify(boolean pwdForVerify) {
        isPwdForVerify = pwdForVerify;
    }




    public boolean getIsExpireMsg() {
        return isExpireMsg;
    }

    public boolean isExpireMsg() {
        return isExpireMsg;
    }


    public boolean getIsAllApplyBusiness() {
        return isAllApplyBusiness;
    }
    public boolean isAllApplyBusiness() {
        return isAllApplyBusiness;
    }

    public void setIsAllApplyBusiness(boolean allApplyBusiness) {
        isAllApplyBusiness = allApplyBusiness;
    }

    public boolean getIsCompenScale() {
        return isCompenScale;
    }

    public boolean isCompenScale() {
        return isCompenScale;
    }

    public void setIsCompenScale(boolean compenScale) {
        isCompenScale = compenScale;
    }

    public boolean getIsCompensation() {
        return isCompensation;
    }

    public boolean isCompensation() {
        return isCompensation;
    }

    public void setIsCompensation(boolean compensation) {
        isCompensation = compensation;
    }

    public void setFixedDateBegin(LocalDateTime fixedDateBegin) {
        this.fixedDateBegin = (fixedDateBegin == null) ? LocalDateTime.of(1, 1, 1, 0, 0, 0) : fixedDateBegin;
    }

    public void setFixedDateEnd(LocalDateTime fixedDateEnd) {
        this.fixedDateEnd = (fixedDateEnd == null) ? LocalDateTime.of(1, 1, 1, 0, 0, 0) : fixedDateEnd;
    }
}
