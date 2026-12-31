package com.jd.paas.custom.mp.contract.request.enterprise;

import com.jd.paas.custom.mp.contract.base.BaseMallIdRequest;
import com.fasterxml.jackson.annotation.JsonFormat;
import io.swagger.annotations.ApiModelProperty;
import lombok.Data;

import javax.validation.constraints.NotBlank;
import javax.validation.constraints.NotNull;
import java.time.LocalDateTime;
import java.util.List;


/**
 * @Author Liu-Peng
 * @Date 2026/7/28
 * @Desc 企业新增/编辑请求（id>0 为编辑）
 */
@Data
public class SaveEnterpriseRequest extends BaseMallIdRequest {
    /**
     * 企业ID（新增传0，编辑传实际id）
     */
    @ApiModelProperty(value = "企业ID")
    private Long id;

    /**
     * 集团ID（集团层必传）
     */
    @ApiModelProperty(value = "集团ID")
    private Long groupId;

    /**
     * 企业名称
     */
    @NotBlank(message = "企业名称不能为空")
    @ApiModelProperty(value = "企业名称", required = true)
    private String enterpriseName;

    /**
     * 统一社会信用代码（18位，集团内唯一）
     */
    @NotBlank(message = "统一社会信用代码不能为空")
    @ApiModelProperty(value = "统一社会信用代码", required = true)
    private String creditCode;

    /**
     * 行业类型
     */
    @ApiModelProperty(value = "行业类型")
    private String industryType;

    /**
     * 联系人姓名
     */
    @ApiModelProperty(value = "联系人姓名")
    private String contactName;

    /**
     * 联系电话
     */
    @ApiModelProperty(value = "联系电话")
    private String contactPhone;

    /**
     * 签约状态 1:合作中 2:待签约 3:已终止
     */
    @NotNull(message = "签约状态不能为空")
    @ApiModelProperty(value = "签约状态", required = true)
    private Integer signStatus;

    /**
     * 合同有效期-开始
     */
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
    @ApiModelProperty(value = "合同有效期-开始")
    private LocalDateTime contractStartTime;

    /**
     * 合同有效期-结束
     */
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
    @ApiModelProperty(value = "合同有效期-结束")
    private LocalDateTime contractEndTime;

    /**
     * 企业等级 1:注册企业会员 2:高级企业会员
     */
    @NotNull(message = "企业等级不能为空")
    @ApiModelProperty(value = "企业等级", required = true)
    private Integer enterpriseLevel;

    /**
     * 关联项目（仅集团层可配置）
     */
    @ApiModelProperty(value = "关联项目")
    private List<Long> relatedMallIds;

    /**
     * 企业等级变更备注（仅编辑时修改了企业等级需填写，用于等级变更记录展示）
     */
    @ApiModelProperty(value = "企业等级变更备注")
    private String levelChangeRemark;
}
