package com.jd.paas.custom.mp.contract.response.dto.enterprise;

import com.jd.paas.custom.mp.contract.base.BaseDTO;
import com.fasterxml.jackson.annotation.JsonFormat;
import io.swagger.annotations.ApiModelProperty;
import lombok.Data;

import java.time.LocalDateTime;

/**
 * @Author Liu-Peng
 * @Date 2026/8/7
 * @Desc 企业批量导入记录DTO
 */
@Data
public class EnterpriseBatchImportRecordDTO extends BaseDTO {
    /**
     * 集团ID
     */
    @ApiModelProperty(value = "集团ID")
    private Long groupId;

    /**
     * 业务类型 1:企业档案 2:企业员工关系
     */
    @ApiModelProperty(value = "业务类型")
    private Integer bizType;

    /**
     * 业务类型描述
     */
    @ApiModelProperty(value = "业务类型描述")
    private String bizTypeDesc;

    /**
     * 企业ID（bizType=2 时填）
     */
    @ApiModelProperty(value = "企业ID")
    private Long enterpriseId;

    /**
     * 操作类型 1:新增 2:解绑
     */
    @ApiModelProperty(value = "操作类型")
    private Integer operateType;

    /**
     * 操作类型描述
     */
    @ApiModelProperty(value = "操作类型描述")
    private String operateTypeDesc;

    /**
     * 文件名称
     */
    @ApiModelProperty(value = "文件名称")
    private String fileName;

    /**
     * 上传文件URL
     */
    @ApiModelProperty(value = "上传文件URL")
    private String fileUrl;

    /**
     * 处理状态 1:未开始 2:排队中 3:处理中 4:处理完成 5:处理失败 6:已取消
     */
    @ApiModelProperty(value = "处理状态")
    private Integer status;

    /**
     * 处理状态描述
     */
    @ApiModelProperty(value = "处理状态描述")
    private String statusDesc;

    /**
     * 总条数
     */
    @ApiModelProperty(value = "总条数")
    private Integer totalCount;

    /**
     * 已执行条数
     */
    @ApiModelProperty(value = "已执行条数")
    private Integer executedCount;

    /**
     * 成功条数
     */
    @ApiModelProperty(value = "成功条数")
    private Integer successCount;

    /**
     * 失败条数
     */
    @ApiModelProperty(value = "失败条数")
    private Integer failCount;

    /**
     * 异常说明
     */
    @ApiModelProperty(value = "异常说明")
    private String errorMsg;

    /**
     * 异常数据文件URL
     */
    @ApiModelProperty(value = "异常数据文件URL")
    private String failFileUrl;

    /**
     * 异常数据文件名称
     */
    @ApiModelProperty(value = "异常数据文件名称")
    private String failFileName;

    /**
     * 创建时间
     */
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
    @ApiModelProperty(value = "创建时间")
    private LocalDateTime createTime;

    /**
     * 最后更新时间
     */
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
    @ApiModelProperty(value = "最后更新时间")
    private LocalDateTime updateTime;
}
