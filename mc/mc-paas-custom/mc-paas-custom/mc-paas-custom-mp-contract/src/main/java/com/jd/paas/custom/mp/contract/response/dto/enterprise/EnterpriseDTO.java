package com.jd.paas.custom.mp.contract.response.dto.enterprise;

import com.jd.paas.custom.mp.contract.base.BaseDTO;
import com.fasterxml.jackson.annotation.JsonFormat;
import io.swagger.annotations.ApiModelProperty;
import lombok.Data;

import java.time.LocalDateTime;
import java.util.List;

/**
 * @Author Liu-Peng
 * @Date 2026/7/28
 * @Desc 企业详情DTO
 */
@Data
public class EnterpriseDTO extends BaseDTO {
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
     * 签约状态
     */
    @ApiModelProperty(value = "签约状态")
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
     * 企业等级
     */
    @ApiModelProperty(value = "企业等级")
    private Integer enterpriseLevel;

    /**
     * 关联项目ID集合
     */
    @ApiModelProperty(value = "关联项目ID集合")
    private List<Long> relatedMallIds;

    /**
     * 关联项目名称集合（展示用）
     */
    @ApiModelProperty(value = "关联项目名称集合")
    private List<String> relatedMallNames;

    /**
     * 档案状态
     */
    @ApiModelProperty(value = "档案状态")
    private Integer archiveStatus;

    /**
     * 是否黑名单 0:非黑名单 1:黑名单
     */
    @ApiModelProperty(value = "是否黑名单 0:非黑名单 1:黑名单")
    private Integer blackFlag;

    /**
     * 在职员工数（聚合）
     */
    @ApiModelProperty(value = "在职员工数")
    private Integer activeEmployeeCount;

    /**
     * 当前操作人是否可编辑（项目层受关联项目控制）
     */
    @ApiModelProperty(value = "是否可编辑")
    private Boolean editable;
}
