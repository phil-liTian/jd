package com.jd.mallcoo.cardvoucher.contract.dto.mp.rule;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 券模板列表项响应 DTO
 */
@Data
@Schema(description = "券模板列表项")
public class CardVoucherRuleV2ListItemDTO {

    @Schema(description = "模板ID")
    private long id;

    @Schema(description = "券模板编号")
    private String ruleNo;

    @Schema(description = "券类型")
    private int type;

    @Schema(description = "券名称")
    private String name;

    @Schema(description = "券模板状态")
    private int ruleStatus;

    @Schema(description = "是否存在草稿")
    private boolean hasDraft;

    @Schema(description = "券审批状态")
    private int auditStatus;

    @Schema(description = "券模板有效期-起始")
    private LocalDateTime validStartTime;

    @Schema(description = "券模板有效期-结束")
    private LocalDateTime validEndTime;

    @Schema(description = "券码来源（是否第三方券码）")
    private boolean isThirdVCode;

    @Schema(description = "三方券模板编号")
    private String tprNo;

    @Schema(description = "三方名")
    private String tprName;

    @Schema(description = "优惠内容")
    private String exchangeInfo;

    @Schema(description = "优惠说明")
    private String youHuiInfo;

    @Schema(description = "抵扣条件")
    private Double deductible;

    @Schema(description = "单张成本（元）")
    private double singleCosts;

    @Schema(description = "单张补贴（元）")
    private double subsidy;

    @Schema(description = "券码有效期类别")
    private int indateType;

    @Schema(description = "券码有效期描述")
    private String indateDesc;

    @Schema(description = "固定日期-开始")
    private LocalDateTime fixedDateBegin;

    @Schema(description = "固定日期-结束")
    private LocalDateTime fixedDateEnd;

    @Schema(description = "有效天数")
    private int effectiveDays;

    @Schema(description = "总库存")
    private int storeCount;

    @Schema(description = "可用库存")
    private int storeOverCount;

    @Schema(description = "组织架构节点ID")
    private Long createNodeId;

    @Schema(description = "创建主体类型")
    private int createNodeType;

    @Schema(description = "券创建方")
    private String createNodeName;

    @Schema(description = "当前用户是否有操作权限")
    private boolean canOperate;

    @Schema(description = "是否展示券码导出按钮")
    private boolean showCouponCodeExportButton;

    @Schema(description = "券可发放方")
    private List<CardVoucherRuleOrgDTO> orgSendList;

    @Schema(description = "券可核销方")
    private List<CardVoucherRuleOrgDTO> orgVerifyList;

    @Schema(description = "减免金额（代金券专用）")
    private Double reduceMoney;

    @Schema(description = "折扣额度（折扣券专用）")
    private Double discountAmount;

    @Schema(description = "抵用金额（元）")
    private double insteadMoney;

    @Schema(description = "抵消时长（分钟）")
    private long insteadTime;

    @Schema(description = "转赠功能状态")
    private boolean isDonation;

    @Schema(description = "创建时间")
    private LocalDateTime createTime;

    @Schema(description = "最后修改")
    private LocalDateTime updateTime;

    @Schema(description = "最后修改人")
    private String updateName;

    public boolean getCanOperate() {
        return canOperate;
    }

    public void setCanOperate(boolean canOperate) {
        this.canOperate = canOperate;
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
}