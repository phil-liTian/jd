package com.jd.mallcoo.cardvoucher.contract.dto.mp.rule;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.time.LocalDateTime;
import java.time.LocalTime;
import java.util.List;

/**
 * 券模板详情响应 DTO（含全部字段 + 组织架构列表）
 */
@Data
@Schema(description = "券模板详情响应")
public class CardVoucherRuleV2DetailDTO {

    // region 基础信息

    @Schema(description = "模板ID")
    private long id;

    @Schema(description = "模板编号")
    private String ruleNo;

    @Schema(description = "券名称")
    private String name;

    @Schema(description = "副标题")
    private String subtitle;

    @Schema(description = "卡券类型")
    private int type;

    @Schema(description = "单张成本（元）")
    private double singleCosts;

    @Schema(description = "减免金额（代金券专用）")
    private Double reduceMoney;

    @Schema(description = "抵扣条件（代金券专用）")
    private Double deductible;

    @Schema(description = "折扣额度（折扣券专用）")
    private Double discountAmount;

    @Schema(description = "简介")
    private String desc;

    @Schema(description = "客服电话")
    private String consumerHotline;

    // endregion

    // region 三方券

    @Schema(description = "三方券模板编号")
    private String tprNo;

    @Schema(description = "三方名")
    private String tprName;

    @Schema(description = "三方券自定义参数")
    private String tprCustomParam;

    // endregion

    // region 有效期

    @Schema(description = "租户ID")
    private long tenantID;

    @Schema(description = "模板有效期-起始")
    private LocalDateTime validStartTime;

    @Schema(description = "模板有效期-结束")
    private LocalDateTime validEndTime;

    @Schema(description = "有效期类别")
    private int indateType;

    @Schema(description = "固定日期-开始")
    private LocalDateTime fixedDateBegin;

    @Schema(description = "固定日期-结束")
    private LocalDateTime fixedDateEnd;

    @Schema(description = "延后生效天数")
    private int delayEffectiveDays;

    @Schema(description = "延后生效时间")
    private LocalTime delayEffectiveTime;

    @Schema(description = "有效天数")
    private int effectiveDays;

    @Schema(description = "有效时间")
    private LocalTime effectiveTime;

    @Schema(description = "相对有效期周期类别")
    private int dateCycleType;

    // endregion

    // region 时段/库存

    @Schema(description = "部分时段集合")
    private List<Integer> partTimeList;

    @Schema(description = "库存总数")
    private int storeCount;

    @Schema(description = "剩余库存")
    private int storeOverCount;

    @Schema(description = "使用须知")
    private String useDesc;

    @Schema(description = "是否第三方券")
    private boolean isThirdVCode;

    // endregion

    // region 停车券

    @Schema(description = "抵用金额（元）")
    private double insteadMoney;

    @Schema(description = "抵消时长（分钟）")
    private long insteadTime;

    // endregion

    // region 创建/修改

    @Schema(description = "创建方节点类型")
    private int createNodeType;

    @Schema(description = "创建方节点ID")
    private long createNodeId;

    @Schema(description = "创建方节点名")
    private String createNodeName;

    @Schema(description = "创建人ID")
    private long createID;

    @Schema(description = "创建人名称")
    private String createName;

    @Schema(description = "创建时间")
    private LocalDateTime createTime;

    @Schema(description = "最后修改人ID")
    private long updateID;

    @Schema(description = "最后修改人名称")
    private String updateName;

    @Schema(description = "最后修改时间")
    private LocalDateTime updateTime;

    // endregion

    // region 兑换/优惠

    @Schema(description = "兑换说明")
    private String exchangeInfo;

    @Schema(description = "优惠说明")
    private String youHuiInfo;

    @Schema(description = "单张补贴（元）")
    private double subsidy;

    @Schema(description = "展示类型")
    private int showType;

    @Schema(description = "每日可用时段")
    private List<DailyPartTimeDTO> dptList;

    // endregion

    // region 业务渠道

    @Schema(description = "是否全部业务都支持发放")
    private boolean isAllSendChannel;

    @Schema(description = "支持发放的业务渠道")
    private List<Integer> sendChannelList;

    @Schema(description = "可核销业务")
    private List<Integer> useChannelList;

    // endregion

    // region 核销/组织

    @Schema(description = "核销商户版本ID")
    private long verifiRuleVersionID;

    @Schema(description = "可发放方组织MD5")
    private String orgSendMd5;

    @Schema(description = "可核销方组织MD5")
    private String orgVerifyMd5;

    // endregion

    // region 转赠

    @Schema(description = "是否支持转赠")
    private boolean isDonation;

    @Schema(description = "可转赠次数")
    private int donationCount;

    // endregion

    // region 使用范围

    @Schema(description = "是否开启使用范围")
    private boolean isUseDist;

    @Schema(description = "使用范围距离（千米）")
    private double distKM;

    // endregion

    // region 按钮/提醒

    @Schema(description = "跳转按钮配置")
    private JumpButtonInfo jumpButton;

    @Schema(description = "是否开启券过期提醒")
    private boolean isExpireMsg;

    @Schema(description = "券过期提醒时间")
    private MsgTimeDTO expireMsgTime;

    // endregion

    // region 状态

    @Schema(description = "模板状态")
    private int ruleStatus;

    @Schema(description = "审核状态")
    private int auditStatus;

    // endregion

    // region 编辑能力

    /** 模板为激活状态时可勾选应用至全部（applyToAll） */
    @Schema(description = "是否可勾选应用至全部（仅 ruleStatus=Active 时为 true）")
    private Boolean canApplyAll;

    /** 是否应用至所有已发出的券 */
    @Schema(description = "是否应用至所有已发出的券")
    private Boolean applyToAll;

    // endregion

    // region 组织架构

    @Schema(description = "可发放方组织架构列表")
    private List<CardVoucherRuleOrgDTO> orgSendList;

    @Schema(description = "可核销方组织架构列表")
    private List<CardVoucherRuleOrgDTO> orgVerifyList;

    // endregion

    public boolean getIsThirdVCode() {
        return isThirdVCode;
    }

    public void setIsThirdVCode(boolean thirdVCode) {
        isThirdVCode = thirdVCode;
    }

    public boolean getIsAllSendChannel() {
        return isAllSendChannel;
    }

    public void setIsAllSendChannel(boolean allSendChannel) {
        isAllSendChannel = allSendChannel;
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

    public void setIsExpireMsg(boolean expireMsg) {
        isExpireMsg = expireMsg;
    }
}