package com.jd.paas.custom.service.contract.response.enterprise;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import lombok.Data;

/**
 * @Author Liu-Peng
 * @Date 2026/8/13
 * @Desc 企业等级更新响应
 */
@ApiModel("企业等级更新响应")
@Data
public class EnterpriseLevelUpdateResponse {

    @ApiModelProperty(value = "企业ID")
    private Long enterpriseId;

    @ApiModelProperty(value = "统一社会信用代码")
    private String creditCode;

    @ApiModelProperty(value = "原企业等级")
    private Integer fromLevel;

    @ApiModelProperty(value = "目标企业等级")
    private Integer toLevel;

    @ApiModelProperty(value = "是否发生等级变更")
    private Boolean levelChanged;

    public EnterpriseLevelUpdateResponse() {
    }

    public EnterpriseLevelUpdateResponse(Long enterpriseId, String creditCode,
                                         Integer fromLevel, Integer toLevel, Boolean levelChanged) {
        this.enterpriseId = enterpriseId;
        this.creditCode = creditCode;
        this.fromLevel = fromLevel;
        this.toLevel = toLevel;
        this.levelChanged = levelChanged;
    }
}
