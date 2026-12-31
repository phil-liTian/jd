package com.jd.paas.custom.service.contract.response.enterprise;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import lombok.Data;

import java.time.LocalDate;
import java.util.List;

/**
 * @Author Liu-Peng
 * @Date 2026/9/1
 * @Desc 企业档案查询响应（按统一社会信用代码查询）
 */
@ApiModel("企业档案查询响应")
@Data
public class EnterpriseQueryResponse {

    @ApiModelProperty(value = "企业ID")
    private Long enterpriseId;

    @ApiModelProperty(value = "统一社会信用代码")
    private String creditCode;

    @ApiModelProperty(value = "企业名称")
    private String enterpriseName;

    @ApiModelProperty(value = "行业类型")
    private String industryType;

    @ApiModelProperty(value = "联系人姓名")
    private String contactName;

    @ApiModelProperty(value = "联系电话（手机号）")
    private String contactPhone;

    @ApiModelProperty(value = "签约状态 1:合作中 2:待签约 3:已终止")
    private Integer signStatus;

    @ApiModelProperty(value = "合同有效期-开始（yyyy-MM-dd）")
    private LocalDate contractStartTime;

    @ApiModelProperty(value = "合同有效期-结束（yyyy-MM-dd）")
    private LocalDate contractEndTime;

    @ApiModelProperty(value = "企业等级 1:注册企业会员 2:高级企业会员")
    private Integer enterpriseLevel;

    @ApiModelProperty(value = "关联项目（集团下项目ID集合；为空表示全项目只读）")
    private List<Long> relatedMallIds;

    @ApiModelProperty(value = "档案状态 1:有效 2:失效")
    private Integer archiveStatus;

    @ApiModelProperty(value = "是否黑名单 0:非黑名单 1:黑名单")
    private Integer blackFlag;
}
