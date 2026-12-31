package com.jd.paas.custom.mp.contract.response.dto.enterprise;

import com.jd.paas.custom.mp.contract.base.BaseDTO;
import io.swagger.annotations.ApiModelProperty;
import lombok.Data;

/**
 * @Author Liu-Peng
 * @Date 2026/7/28
 * @Desc 企业列表DTO
 */
@Data
public class EnterpriseListDTO extends BaseDTO {
    /**
     * 集团ID
     */
    @ApiModelProperty(value = "集团ID")
    private Long groupId;

    /**
     * 企业名称
     */
    @ApiModelProperty(value = "企业名称")
    private String enterpriseName;

    /**
     * 统一社会信用代码
     */
    @ApiModelProperty(value = "统一社会信用代码")
    private String creditCode;

    /**
     * 行业类型
     */
    @ApiModelProperty(value = "行业类型")
    private String industryType;

    /**
     * 企业等级 1:注册企业会员 2:高级企业会员
     */
    @ApiModelProperty(value = "企业等级")
    private Integer enterpriseLevel;

    /**
     * 签约状态 1:合作中 2:待签约 3:已终止
     */
    @ApiModelProperty(value = "签约状态")
    private Integer signStatus;

    /**
     * 在职员工数（聚合）
     */
    @ApiModelProperty(value = "在职员工数")
    private Integer activeEmployeeCount;

    /**
     * 档案状态 1:有效 2:失效
     */
    @ApiModelProperty(value = "档案状态")
    private Integer archiveStatus;

    /**
     * 是否黑名单 0:非黑名单 1:黑名单
     */
    @ApiModelProperty(value = "是否黑名单 0:非黑名单 1:黑名单")
    private Integer blackFlag;

    /**
     * 当前操作人是否可编辑（集团层恒为 true；项目层按关联项目判定）
     */
    @ApiModelProperty(value = "是否可编辑")
    private Boolean editable;
}
