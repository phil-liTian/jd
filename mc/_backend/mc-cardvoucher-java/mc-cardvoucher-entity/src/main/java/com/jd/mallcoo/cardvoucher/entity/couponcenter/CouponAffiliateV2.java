package com.jd.mallcoo.cardvoucher.entity.couponcenter;

import com.baomidou.mybatisplus.annotation.IdType;
import com.baomidou.mybatisplus.annotation.TableField;
import com.baomidou.mybatisplus.annotation.TableId;
import com.baomidou.mybatisplus.annotation.TableName;
import com.jd.mallcoo.cardvoucher.entity.rule.DailyPartTime;
import com.jd.mallcoo.cardvoucher.entity.rule.JumpButton;
import com.jd.mallcoo.cardvoucher.entity.rule.MsgTime;
import com.jd.mallcoo.cardvoucher.entity.rule.UseButton;
import com.jd.mallcoo.cardvoucher.entity.typehandler.DailyPartTimeListTypeHandler;
import com.jd.mallcoo.cardvoucher.entity.typehandler.IntegerListTypeHandler;
import com.jd.mallcoo.cardvoucher.entity.typehandler.JsonTypeHandler;
import com.jd.mallcoo.cardvoucher.enums.State;
import lombok.Data;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 券附属模板表
 */
@Data
@TableName(value = "CouponAffiliate", autoResultMap = true)
public class CouponAffiliateV2 {

    /**
     * 主键
     */
    @TableId(type = IdType.AUTO)
    private long id;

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
     * 是否第三方券
     */
    @TableField("IsThirdVCode")
    private boolean isThirdVCode;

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
     * 客服电话
     */
    @TableField("ConsumerHotline")
    private String consumerHotline;

    // endregion

    /**
     * 部分时段集合(存储：1 [代表周一]，2 [代表周二]...)
     */
    @TableField(value = "PartTimeList", typeHandler = IntegerListTypeHandler.class)
    private List<Integer> partTimeList;

    /**
     * 是否开启口令验证[如果启用了微信券体系，没有此选项]
     */
    @TableField("IsPwdForVerify")
    private boolean isPwdForVerify;

    /**
     * 使用须知
     */
    @TableField("UseDesc")
    private String useDesc;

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
     * 是否全部业务都支持发放（true：全部业务都支持发放）
     */
    @TableField("IsAllSendChannel")
    private boolean isAllSendChannel;

    /**
     * 支持发放的业务渠道集合 CouponChangeChannelV2
     */
    @TableField(value = "SendChannelList", typeHandler = IntegerListTypeHandler.class)
    private List<Integer> sendChannelList;

    /**
     * 可核销业务
     */
    @TableField(value = "UseChannelList", typeHandler = IntegerListTypeHandler.class)
    private List<Integer> useChannelList;

    // endregion

    /**
     * 券平台类别
     */
    @TableField("PlatformType")
    private int platformType;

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

    /**
     * 券使用按钮
     */
    @TableField(value = "UseButton", typeHandler = JsonTypeHandler.class)
    private UseButton useButton;

    // region 三方券

    /**
     * 三方券模板编号
     */
    @TableField("TprNo")
    private String tprNo;

    /**
     * 三方名
     */
    @TableField("TprName")
    private String tprName;

    /**
     * 三方券自定义参数
     */
    @TableField("TprCustomParam")
    private String tprCustomParam;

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
    public CouponAffiliateV2() {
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

    public boolean getIsThirdVCode() {
        return isThirdVCode;
    }

    public void setIsThirdVCode(boolean thirdVCode) {
        isThirdVCode = thirdVCode;
    }

    public boolean getIsUseDist() {
        return isUseDist;
    }

    public void setIsUseDist(boolean useDist) {
        isUseDist = useDist;
    }
}