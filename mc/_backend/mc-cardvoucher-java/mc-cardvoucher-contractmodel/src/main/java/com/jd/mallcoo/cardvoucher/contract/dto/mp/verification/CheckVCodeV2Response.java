package com.jd.mallcoo.cardvoucher.contract.dto.mp.verification;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.rule.CardVoucherRuleOrgDTO;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

/**
 * 后台核销前校验出参（V2），对齐 UE「券核销 → 点击校验」展示
 */
@Data
@Schema(description = "后台核销前校验出参（V2）")
public class CheckVCodeV2Response {

    // ---- 券信息 ----
    @Schema(description = "券模板编号")
    private String ruleNo;

    @Schema(description = "是否三方券码")
    private Boolean isThirdVCode;

    @Schema(description = "券码来源文案：内部券/三方券")
    private String codeSource;

    @Schema(description = "券模板创建方")
    private String createNodeName;

    @Schema(description = "三方名")
    private String tprName;

    @Schema(description = "券类型")
    private Integer type;

    @Schema(description = "券类型名称")
    private String typeName;

    @Schema(description = "券名称")
    private String name;

    @Schema(description = "券码")
    @JsonProperty("VCode")
    private String vCode;

    @Schema(description = "券状态")
    private Integer state;

    @Schema(description = "券说明信息")
    private String desc;

    @Schema(description = "券码有效期-生效时间")
    private LocalDateTime enableTime;

    @Schema(description = "券码有效期-失效时间")
    private LocalDateTime overdueTime;

    @Schema(description = "可用时段")
    private String usePartTime;

    // ---- 用户信息 ----
    @Schema(description = "用户昵称")
    private String nickName;

    @Schema(description = "用户手机号")
    private String mobile;

    @Schema(description = "UID")
    private Long userID;

    // ---- 核销信息（校验态）----
    @Schema(description = "券使用状态")
    private Integer useState;

    @Schema(description = "同模板用户剩余可用张数")
    private Integer availableCount;

    @Schema(description = "可选核销主体（券可核销方 ∩ 当前账号组织）")
    private List<CardVoucherRuleOrgDTO> nodeList = new ArrayList<>();

    @Schema(description = "核销业务名称")
    private String useSourceName;

    @Schema(description = "核销人账号")
    private String operatorAccount;

    @Schema(description = "相关可用券码列表")
    private List<String> relatedVCodes = new ArrayList<>();
}
