package com.jd.mallcoo.cardvoucher.entity.rule;

import com.baomidou.mybatisplus.annotation.IdType;
import com.baomidou.mybatisplus.annotation.TableField;
import com.baomidou.mybatisplus.annotation.TableId;
import com.baomidou.mybatisplus.annotation.TableName;
import com.jd.mallcoo.cardvoucher.entity.typehandler.DailyPartTimeListTypeHandler;
import com.jd.mallcoo.cardvoucher.entity.typehandler.IntegerListTypeHandler;
import com.jd.mallcoo.cardvoucher.entity.typehandler.JsonTypeHandler;
import lombok.Data;

import java.time.LocalDateTime;
import java.time.LocalTime;
import java.util.ArrayList;
import java.util.List;

/**
 * 卡券模板信息实体 V2
 */
@Data
@TableName(value = "CardVoucherRule", autoResultMap = true)
public class CardVoucherRuleV2 {

    /**
     * 卡券模板ID
     */
    public static final String CVRID = "CVRID";

    /**
     * 卡券模板ID
     */
    @TableId(type = IdType.AUTO)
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

//    /**
//     * 简介
//     */
//    @TableField("Desc")
//    private String desc;

    /**
     * 客服电话
     */
    @TableField("ConsumerHotline")
    private String consumerHotline;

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

    /**
     * 租户ID
     */
    @TableField("TenantID")
    private long tenantID;

    /**
     * 券模板有效期-起始
     */
    @TableField("ValidStartTime")
    private LocalDateTime validStartTime;

    /**
     * 券模板有效期-结束
     */
    @TableField("ValidEndTime")
    private LocalDateTime validEndTime;

    // region 券码有效期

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
     * 使用须知
     */
    @TableField("UseDesc")
    private String useDesc;

    /**
     * 是否第三方券
     */
    @TableField("IsThirdVCode")
    private boolean isThirdVCode;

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
     * 创建方节点类型（OrgNodeType：1集团 2项目组 3项目 4项目子节点）
     */
    @TableField("CreateNodeType")
    private int createNodeType;

    /**
     * 创建方节点ID
     */
    @TableField("CreateNodeID")
    private long createNodeId;

    /**
     * 创建方节点名
     */
    @TableField("CreateNodeName")
    private String createNodeName;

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
     * 单张补贴【元】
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
     * 核销商户版本ID
     */
    @TableField("VerifiRuleVersionID")
    private long verifiRuleVersionID;

    /**
     * 可发放方组织架构数据MD5（用于判断是否需要更新CardVoucherRuleOrg）
     */
    @TableField("OrgSendMd5")
    private String orgSendMd5;

    /**
     * 可核销方组织架构数据MD5（用于判断是否需要更新CardVoucherRuleOrg）
     */
    @TableField("OrgVerifyMd5")
    private String orgVerifyMd5;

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
     * 是否开启券过期提醒（true：开启，false：不开启）
     */
    @TableField("IsExpireMsg")
    private boolean isExpireMsg;

    /**
     * 券过期提醒时间设置（当开启了过期提醒时此设置有效）
     */
    @TableField(value = "ExpireMsgTime", typeHandler = JsonTypeHandler.class)
    private MsgTime expireMsgTime;


    // region 券模板状态与审核

    /**
     * 券模板状态（线上生命周期状态）
     * 仅控制未发出的券是否还能发放，不控制已发出的券是否还能使用
     * 1:待激活 2:已激活 3:过期停用 4:手动停用 5:已删除
     */
    @TableField("RuleStatus")
    private int ruleStatus;

    /**
     * 是否存在草稿（同一张券模板同一时刻仅允许存在 1 份当前草稿）
     */
    @TableField("HasDraft")
    private boolean hasDraft;

    /**
     * 审核状态
     * 有草稿时或无草稿时都看当前线上版本最近一次审核结果；
     * 撤销审核或新建时为待提交审核
     * 1:待提交审核 2:审核中 3:审核驳回 4:审核通过
     */
    @TableField("AuditStatus")
    private int auditStatus;

    // endregion

    /**
     * 默认构造函数
     */
    public CardVoucherRuleV2() {
        partTimeList = new ArrayList<>();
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

    public boolean getIsExpireMsg() {
        return isExpireMsg;
    }

    public boolean isExpireMsg() {
        return isExpireMsg;
    }

    public  void  setIsExpireMsg(boolean expireMsg){
        isExpireMsg=expireMsg;
    }

    public boolean getIsAllSendChannel() {
        return isAllSendChannel;
    }
    public boolean isAllSendChannel() {
        return isAllSendChannel;
    }

    public void setIsAllSendChannel(boolean allApplyBusiness) {
        isAllSendChannel = allApplyBusiness;
    }

    public void setFixedDateBegin(LocalDateTime fixedDateBegin) {
        this.fixedDateBegin = (fixedDateBegin == null) ? LocalDateTime.of(1, 1, 1, 0, 0, 0) : fixedDateBegin;
    }

    public void setFixedDateEnd(LocalDateTime fixedDateEnd) {
        this.fixedDateEnd = (fixedDateEnd == null) ? LocalDateTime.of(1, 1, 1, 0, 0, 0) : fixedDateEnd;
    }
}
