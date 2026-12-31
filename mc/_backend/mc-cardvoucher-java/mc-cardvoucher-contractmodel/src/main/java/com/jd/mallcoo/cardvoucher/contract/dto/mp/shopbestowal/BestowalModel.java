package com.jd.mallcoo.cardvoucher.contract.dto.mp.shopbestowal;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 确认赠与（支持批量赠与） 接口返回Model
 */
@Data
@Schema(description = "确认赠与（支持批量赠与） 接口返回Model")
public class BestowalModel {

    /**
     * 赠与的券模板ID
     */
    @JsonProperty("RuleID")
    @Schema(description = "赠与的券模板ID")
    private Long ruleID;

    /**
     * 券模板名称
     */
    @JsonProperty("RuleName")
    @Schema(description = "券模板名称")
    private String ruleName;

    /**
     * 接收赠与的券模板ID
     */
    @JsonProperty("ReRuleID")
    @Schema(description = "接收赠与的券模板ID")
    private Long reRuleID;

    /**
     * 赠与结果（1：成功，其它值：失败）
     *
     * <p>枚举类型: Code</p>
     */
    @JsonProperty("Code")
    @Schema(description = "赠与结果（1：成功，其它值：失败）")
    private Integer code;

    /**
     * 赠与结果的说明
     */
    @JsonProperty("Msg")
    @Schema(description = "赠与结果的说明")
    private String msg;

    public BestowalModel() {

    }

    public BestowalModel(Long ruleID, String ruleName, Integer code, String msg) {
        this.ruleID = ruleID;
        this.ruleName = ruleName;
        this.code = code;
        this.msg = msg;
    }

    public BestowalModel(Long ruleID,Long reRuleID, String ruleName,  Integer code, String msg) {
        this.ruleID = ruleID;
        this.ruleName = ruleName;
        this.reRuleID = reRuleID;
        this.code = code;
        this.msg = msg;
    }
}
