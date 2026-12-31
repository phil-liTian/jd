package com.jd.paas.custom.mp.contract.response.dto.enterprise;

import com.jd.paas.custom.mp.contract.base.BaseDTO;
import io.swagger.annotations.ApiModelProperty;
import lombok.Data;

/**
 * @Author Liu-Peng
 * @Date 2026/7/28
 * @Desc 企业等级变更记录DTO
 */
@Data
public class EnterpriseLevelChangeLogDTO extends BaseDTO {
    /**
     * 集团ID
     */
    @ApiModelProperty(value = "集团ID")
    private Long groupId;

    /**
     * 企业ID
     */
    @ApiModelProperty(value = "企业ID")
    private Long enterpriseId;

    /**
     * 变更前等级
     */
    @ApiModelProperty(value = "变更前等级")
    private Integer fromLevel;

    /**
     * 变更后等级
     */
    @ApiModelProperty(value = "变更后等级")
    private Integer toLevel;

    /**
     * 变更来源 1:手动 2:接口
     */
    @ApiModelProperty(value = "变更来源")
    private Integer changeSource;

    /**
     * 操作人（手动=操作账号；接口="系统"）
     */
    @ApiModelProperty(value = "操作人")
    private String operator;

    /**
     * 备注
     */
    @ApiModelProperty(value = "备注")
    private String remark;
}
