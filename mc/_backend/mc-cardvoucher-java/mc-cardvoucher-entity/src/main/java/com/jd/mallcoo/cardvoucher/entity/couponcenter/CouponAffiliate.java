package com.jd.mallcoo.cardvoucher.entity.couponcenter;

import com.baomidou.mybatisplus.annotation.IdType;
import com.baomidou.mybatisplus.annotation.TableField;
import com.baomidou.mybatisplus.annotation.TableId;
import com.baomidou.mybatisplus.annotation.TableName;
import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.cardvoucher.entity.rule.DailyPartTime;
import com.jd.mallcoo.cardvoucher.entity.rule.GraphicDesc;
import com.jd.mallcoo.cardvoucher.entity.rule.JumpButton;
import com.jd.mallcoo.cardvoucher.entity.rule.MsgTime;
import com.jd.mallcoo.cardvoucher.enums.State;
import com.jd.mallcoo.cardvoucher.enums.Basic.CardVoucherType;
import com.jd.mallcoo.cardvoucher.enums.CommonEnum;
import com.jd.mallcoo.cardvoucher.entity.typehandler.DailyPartTimeListTypeHandler;
import com.jd.mallcoo.cardvoucher.entity.typehandler.GraphicDescListTypeHandler;
import com.jd.mallcoo.cardvoucher.entity.typehandler.IntegerListTypeHandler;
import com.jd.mallcoo.cardvoucher.entity.typehandler.JsonTypeHandler;
import com.jd.mallcoo.cardvoucher.entity.typehandler.LongListTypeHandler;
import lombok.Data;

import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.time.LocalTime;
import java.util.ArrayList;
import java.util.List;

/**
 * 券附属模板表
 */
@Data
@TableName(value = "CouponAffiliate", autoResultMap = true)
@Deprecated
public class CouponAffiliate {

    /**
     * 主键
     */
    @TableId(type = IdType.ASSIGN_UUID)
    private String id;

    /**
     * 券ID（券中心CardVoucherInfo.ID）
     */
    @TableField("CouponID")
    private long couponID;

    /**
     * 券ID（券模块的券ID）
     */
    @TableField("PlatformCouponID")
    private long platformCouponID;

    /**
     * 券模块的卡券模板ID
     */
    @TableField("PlatformRuleID")
    private long platformRuleID;

    /**
     * 券模块的卡券模板编号
     */
    @TableField("PlatformRuleNo")
    private String platformRuleNo;

    /**
     * 券中心的卡券模板ID
     */
    @TableField("CouponCenterRuleID")
    private long couponCenterRuleID;

    /**
     * 券中心的卡券模板编号
     */
    @TableField("CouponCenterRuleNo")
    private String couponCenterRuleNo;

    /**
     * 券名称(标题)
     */
    @TableField("Name")
    private String name;

    /**
     * 卡券类型
     */
    @TableField("Type")
    private int type;


    /**
     * 卡券类型
     */
    @TableField(exist = false)
    @JsonProperty("TypeDesc")
    private String typeDesc;

    /**
     * 是否第三方券
     */
    @TableField("IsThirdVCode")
    private boolean isThirdVCode;

    /**
     * 商场ID
     */
    @TableField("MallID")
    private long mallID;

    /**
     * 副标题
     */
    @TableField("Subtitle")
    private String subtitle;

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

    // region 券有效期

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
     * 部分时段集合(存储：1 [代表周一]，2 [代表周二]...)
     */
    @TableField(value = "PartTimeList", typeHandler = IntegerListTypeHandler.class)
    private List<Integer> partTimeList;

    /**
     * 用户是否可以分享领券链接
     */
    @TableField("IsShareLQLink")
    private boolean isShareLQLink;

    /**
     * 核销方（1:不用核销 2：商场 3：商家）
     */
    @TableField("Verification")
    private int verification;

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
     * 商场Logo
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

    // endregion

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
     * 单张补贴
     */
    @TableField("Subsidy")
    private double subsidy;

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
     * 券平台类别
     */
    @TableField("PlatformType")
    private int platformType;

    // region 集团券相关信息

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

    // region 商户相关信息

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

    // region 备用字段

    /**
     * 备用字段1
     */
    @TableField(value = "Remark1", typeHandler = JsonTypeHandler.class)
    private RemarkNode remark1;

    /**
     * 备用字段2
     */
    @TableField(value = "Remark2", typeHandler = JsonTypeHandler.class)
    private RemarkNode remark2;

    /**
     * 备用字段3
     */
    @TableField(value = "Remark3", typeHandler = JsonTypeHandler.class)
    private RemarkNode remark3;

    /**
     * 备用字段4
     */
    @TableField(value = "Remark4", typeHandler = JsonTypeHandler.class)
    private RemarkNode remark4;

    /**
     * 备用字段5
     */
    @TableField(value = "Remark5", typeHandler = JsonTypeHandler.class)
    private RemarkNode remark5;

    /**
     * 备用字段6
     */
    @TableField(value = "Remark6", typeHandler = JsonTypeHandler.class)
    private RemarkNode remark6;

    /**
     * 备用字段7
     */
    @TableField(value = "Remark7", typeHandler = JsonTypeHandler.class)
    private RemarkNode remark7;

    /**
     * 备用字段8
     */
    @TableField(value = "Remark8", typeHandler = JsonTypeHandler.class)
    private RemarkNode remark8;

    /**
     * 备用字段9
     */
    @TableField(value = "Remark9", typeHandler = JsonTypeHandler.class)
    private RemarkNode remark9;

    /**
     * 备用字段10
     */
    @TableField(value = "Remark10", typeHandler = JsonTypeHandler.class)
    private RemarkNode remark10;

    // endregion

    // region 转赠配置

    /**
     * 可转赠次数
     */
    @TableField("DonationCount")
    private int donationCount;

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
     * 跳转按钮配置
     */
    @TableField(value = "JumpButton", typeHandler = JsonTypeHandler.class)
    private JumpButton jumpButton;

    /**
     * 券过期提醒时间设置（当开启了过期提醒时此设置有效）
     */
    @TableField(value = "ExpireMsgTime", typeHandler = JsonTypeHandler.class)
    private MsgTime expireMsgTime;

    // region 创建及修改基本信息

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
     * 构造函数
     */
    public CouponAffiliate() {
        this.state = State.Normal.getCode();
        this.createTime = LocalDateTime.now();
        this.updateTime = LocalDateTime.now();
    }

    public boolean getIsPwdForVerify() {
        return isPwdForVerify;
    }

    public void setIsPwdForVerify(boolean pwdForVerify) {
        isPwdForVerify = pwdForVerify;
    }

    public boolean getIsAllApplyBusiness() {
        return isAllApplyBusiness;
    }

    public void setIsAllApplyBusiness(boolean allApplyBusiness) {
        isAllApplyBusiness = allApplyBusiness;
    }

    public String getTypeDesc() {
        CardVoucherType voucherType = CommonEnum.getEnum(this.type, CardVoucherType.class);
        if (voucherType == null) {
            return "";
        }
        return voucherType.getDesc();
    }
}