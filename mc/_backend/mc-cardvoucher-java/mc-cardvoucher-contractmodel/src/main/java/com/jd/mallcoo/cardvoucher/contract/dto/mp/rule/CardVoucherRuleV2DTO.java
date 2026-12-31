package com.jd.mallcoo.cardvoucher.contract.dto.mp.rule;

import com.jd.mallcoo.cardvoucher.entity.rule.DailyPartTime;
import com.jd.mallcoo.cardvoucher.entity.rule.MsgTime;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.time.LocalDateTime;
import java.time.LocalTime;
import java.util.List;

/**
 * 卡券模板 V2 创建/编辑 DTO（API 入参）
 * <p>
 * 对应实体: CardVoucherRuleV2，仅包含客户端可设置的字段
 */
@Data
@Schema(description = "卡券模板 V2 DTO")
public class CardVoucherRuleV2DTO {

    // region 基础信息

    /** 模板编号（编辑时必填，创建时由系统生成） */
    @Schema(description = "模板编号")
    private String ruleNo;

    /** 券名称(标题) */
    @Schema(description = "券名称")
    private String name;

    /** 副标题 */
    @Schema(description = "副标题")
    private String subtitle;

    /** 卡券类型 */
    @Schema(description = "卡券类型: 1代金券 2折扣券 3兑换券 4优惠券 5停车券 7入场券")
    private int type;

    /** 单张成本[元] */
    @Schema(description = "单张成本")
    private double singleCosts;

    /** 减免金额[代金券专用] */
    @Schema(description = "减免金额")
    private Double reduceMoney;

    /** 抵扣条件[元] */
    @Schema(description = "抵扣条件")
    private Double deductible;

    /** 折扣额度[折扣券专用] */
    @Schema(description = "折扣额度")
    private Double discountAmount;

    /** 简介 */
    @Schema(description = "简介")
    private String desc;

    /** 客服电话 */
    @Schema(description = "客服电话")
    private String consumerHotline;

    // endregion

    // region 三方券

    /** 三方券模板编号 */
    @Schema(description = "三方券模板编号")
    private String tprNo;

    /** 三方名 */
    @Schema(description = "三方名")
    private String tprName;

    /** 三方券自定义参数 */
    @Schema(description = "三方券自定义参数")
    private String tprCustomParam;

    // endregion

    // region 有效期

    /** 有效期类别 */
    @Schema(description = "有效期类别: 1空 2固定日期 3相对天数 4相对周期")
    private int indateType;

    /** 固定日期[开始] */
    @Schema(description = "固定日期开始")
    private LocalDateTime fixedDateBegin;

    /** 固定日期[结束] */
    @Schema(description = "固定日期结束")
    private LocalDateTime fixedDateEnd;

    /** 券模板有效期-起始（必填） */
    @Schema(description = "券模板有效期-起始")
    private LocalDateTime validStartTime;

    /** 券模板有效期-结束（必填） */
    @Schema(description = "券模板有效期-结束")
    private LocalDateTime validEndTime;

    /** 延后生效天数 */
    @Schema(description = "延后生效天数")
    private int delayEffectiveDays;

    /** 延后生效时分秒 */
    @Schema(description = "延后生效时间")
    private LocalTime delayEffectiveTime;

    /** 有效天数 */
    @Schema(description = "有效天数")
    private int effectiveDays;

    /** 有效天数的时分秒 */
    @Schema(description = "有效截止时间")
    private LocalTime effectiveTime;

    /** 相对有效期周期类别 */
    @Schema(description = "周期类别: 1本周 2本月 3本年")
    private int dateCycleType;

    // endregion

    /** 部分时段集合 */
    @Schema(description = "部分时段集合")
    private List<Integer> partTimeList;

    /** 库存总数 */
    @Schema(description = "库存总数")
    private int storeCount;

    /** 使用须知 */
    @Schema(description = "使用须知")
    private String useDesc;

    /** 是否第三方券 */
    @Schema(description = "是否第三方券")
    private boolean isThirdVCode;

    // region 停车券专用

    /** 抵用金额[元] */
    @Schema(description = "抵用金额")
    private double insteadMoney;

    /** 抵消时长[分钟] */
    @Schema(description = "抵消时长")
    private long insteadTime;

    // endregion

    /** 兑换说明 */
    @Schema(description = "兑换说明")
    private String exchangeInfo;

    /** 优惠说明 */
    @Schema(description = "优惠说明")
    private String youHuiInfo;

    /** 单张补贴 */
    @Schema(description = "单张补贴")
    private double subsidy;

    /** 展示类型 */
    @Schema(description = "展示类型")
    private int showType;

    /** 每日可用时段 */
    @Schema(description = "每日可用时段")
    private List<DailyPartTime> dptList;

    // region 券适用业务

    /** 是否全部业务都支持发放 */
    @Schema(description = "是否全部业务都支持发放")
    private boolean isAllSendChannel;

    /** 支持发放的业务渠道集合 */
    @Schema(description = "发放渠道列表")
    private List<Integer> sendChannelList;

    /** 可核销业务渠道集合 */
    @Schema(description = "核销渠道列表")
    private List<Integer> useChannelList;

    // endregion

    // region 转赠配置

    /** 是否支持转赠 */
    @Schema(description = "是否支持转赠")
    private boolean isDonation;

    /** 可转赠次数 */
    @Schema(description = "可转赠次数")
    private int donationCount;

    // endregion

    // region 使用范围

    /** 是否开启使用范围 */
    @Schema(description = "是否开启使用范围")
    private boolean isUseDist;

    /** 使用范围距离[千米] */
    @Schema(description = "使用范围距离")
    private double distKM;

    // endregion

    /** 跳转按钮配置（含系统资源创建信息） */
    @Schema(description = "跳转按钮配置")
    private JumpButtonInfo jumpButton;

    /** 是否开启券过期提醒 */
    @Schema(description = "是否开启券过期提醒")
    private boolean isExpireMsg;

    /** 券过期提醒时间设置 */
    @Schema(description = "券过期提醒时间")
    private MsgTime expireMsgTime;

    // region 创建上下文（原 CardVoucherRuleV2CreateContext 字段）

    /** 可发放方组织节点列表 */
    @Schema(description = "可发放方组织节点列表")
    private List<CardVoucherRuleOrgDTO> orgSendList;

    /** 可核销方组织节点列表 */
    @Schema(description = "可核销方组织节点列表")
    private List<CardVoucherRuleOrgDTO> orgVerifyList;

    /** 创建方节点类型（1=集团 2=商场 3=商户） */
    @Schema(description = "创建方节点类型: 1=集团 2=商场 3=商户")
    private Integer createNodeType;

    /** 创建方节点 ID */
    @Schema(description = "创建方节点ID")
    private Long createNodeId;

    /** 创建方节点名称 */
    @Schema(description = "创建方节点名称")
    private String createNodeName;

    /** 是否应用至所有已发出的券 */
    @Schema(description = "是否应用至所有已发出的券")
    private Boolean applyToAll;

    // endregion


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


    public boolean getIsThirdVCode() {
        return isThirdVCode;
    }

    public void setIsThirdVCode(boolean thirdVCode) {
        isThirdVCode = thirdVCode;
    }
}