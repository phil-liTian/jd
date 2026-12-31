package com.jd.paas.custom.service.contract.request.enterprise;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.jd.paas.custom.service.contract.base.BaseEnterpriseSyncRequest;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import lombok.Data;
import lombok.EqualsAndHashCode;

import javax.validation.constraints.NotBlank;
import javax.validation.constraints.Pattern;
import java.time.LocalDate;
import java.util.List;

/**
 * @Author Liu-Peng
 * @Date 2026/8/13
 * @Desc 企业档案同步请求（唯一键：统一社会信用代码，集团内唯一）
 */
@ApiModel("企业档案同步请求")
@Data
@EqualsAndHashCode(callSuper = true)
public class EnterpriseArchiveSyncRequest extends BaseEnterpriseSyncRequest {

    @ApiModelProperty(value = "企业名称", required = true)
    @NotBlank(message = "企业名称不可为空")
    private String enterpriseName;

    @ApiModelProperty(value = "统一社会信用代码（18位，集团内唯一）", required = true)
    @NotBlank(message = "统一社会信用代码不可为空")
    @Pattern(regexp = "^[0-9A-HJ-NPQRTUWXY]{18}$", message = "统一社会信用代码格式非法")
    private String creditCode;

    @ApiModelProperty(value = "行业类型")
    private String industryType;

    @ApiModelProperty(value = "联系人姓名")
    private String contactName;

    @ApiModelProperty(value = "联系电话")
    private String contactPhone;

    @ApiModelProperty(value = "签约状态：1-合作中 2-待签约 3-已终止")
    private Integer signStatus;

    @ApiModelProperty(value = "合同开始时间")
    @JsonFormat(pattern = "yyyy-MM-dd")
    private LocalDate contractStartTime;

    @ApiModelProperty(value = "合同结束时间")
    @JsonFormat(pattern = "yyyy-MM-dd")
    private LocalDate contractEndTime;

    @ApiModelProperty(value = "企业等级：1-注册企业会员 2-高级企业会员（档案同步接口忽略该字段，等级仅由等级更新接口变更）")
    private Integer enterpriseLevel;

    @ApiModelProperty(value = "关联项目ID集合（集团层生效）")
    private List<Long> relatedMallIds;
}
