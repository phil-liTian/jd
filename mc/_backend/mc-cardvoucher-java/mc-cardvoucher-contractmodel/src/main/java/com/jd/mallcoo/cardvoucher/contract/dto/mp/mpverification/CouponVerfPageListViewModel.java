package com.jd.mallcoo.cardvoucher.contract.dto.mp.mpverification;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.BaseParam;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import lombok.EqualsAndHashCode;

/**
 * 券核销分页数据实体
 */
@Data
@EqualsAndHashCode(callSuper = true)
@Schema(description = "券核销分页数据实体")
public class CouponVerfPageListViewModel extends BaseParam {

    /**
     * 券编号
     */
    @JsonProperty("ID")
    @Schema(description = "券编号")
    private Long id;

    /**
     * 集团ID
     */
    @JsonProperty("GroupID")
    @Schema(description = "集团ID")
    private Long groupID;

    /**
     * 券种类
     */
    @JsonProperty("Type")
    @Schema(description = "券种类")
    private Integer type;

    /**
     * 券种类
     */
    @JsonProperty("TypeName")
    @Schema(description = "券种类")
    private String typeName;

    /**
     * 券模板ID
     */
    @JsonProperty("CVRID")
    @Schema(description = "券模板ID")
    private Long cvrid;

    /**
     * 券模板编号
     */
    @JsonProperty("RuleNO")
    @Schema(description = "券模板编号")
    private String ruleNO;

    /**
     * 券名称
     */
    @JsonProperty("Name")
    @Schema(description = "券名称")
    private String name;

    /**
     * 券简介
     */
    @JsonProperty("Desc")
    @Schema(description = "券简介")
    private String desc;

    /**
     * 验证码
     */
    @JsonProperty("VCode")
    @Schema(description = "验证码")
    private String vCode;

    /**
     * 昵称
     */
    @JsonProperty("NickName")
    @Schema(description = "昵称")
    private String nickName;

    /**
     * 手机号码
     */
    @JsonProperty("Mobile")
    @Schema(description = "手机号码")
    private String mobile;

    /**
     * 核销时间
     */
    @JsonProperty("OperatorTime")
    @Schema(description = "核销时间")
    private String operatorTime;

    /**
     * 核销对象
     */
    @JsonProperty("OperatorObjName")
    @Schema(description = "核销对象")
    private String operatorObjName;

    /**
     * 核销人名称
     */
    @JsonProperty("OperatorName")
    @Schema(description = "核销人名称")
    private String operatorName;

    /**
     * 核销方（1:不用核销 2：商场 3：商家）
     * <p>枚举类型: VerificationType</p>
     */
    @JsonProperty("Verification")
    @Schema(description = "核销方（1:不用核销 2：商场 3：商家）")
    private Integer verification;

    /**
     * 券平台类别
     */
    @JsonProperty("PlatformType")
    @Schema(description = "券平台类别")
    private Integer platformType;

    /**
     * 券平台类别描述
     */
    @JsonProperty("PlatformTypeDesc")
    @Schema(description = "券平台类别描述")
    private String platformTypeDesc;

    /**
     * 券所属方
     * <p>枚举类型: LevelType</p>
     */
    @JsonProperty("LevelType")
    @Schema(description = "券所属方")
    private Integer levelType;

    /**
     * 券所属方描述
     */
    @JsonProperty("LevelTypeDesc")
    @Schema(description = "券所属方描述")
    private String levelTypeDesc;

    /**
     * 集团券模板编号
     */
    @JsonProperty("GroupRuleNo")
    @Schema(description = "集团券模板编号")
    private String groupRuleNo;

}
