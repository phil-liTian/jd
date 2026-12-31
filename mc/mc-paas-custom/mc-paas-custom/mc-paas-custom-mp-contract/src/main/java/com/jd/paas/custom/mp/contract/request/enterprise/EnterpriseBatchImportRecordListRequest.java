package com.jd.paas.custom.mp.contract.request.enterprise;

import com.jd.paas.custom.mp.contract.base.BasePageRequest;
import io.swagger.annotations.ApiModelProperty;
import lombok.Data;
import org.springframework.format.annotation.DateTimeFormat;

import java.time.LocalDateTime;

/**
 * @Author Liu-Peng
 * @Date 2026/8/7
 * @Desc 企业批量导入记录列表查询请求
 */
@Data
public class EnterpriseBatchImportRecordListRequest extends BasePageRequest {
    /**
     * 集团ID（集团层必传；项目层可不传，由 mallId 反查）
     */
    @ApiModelProperty(value = "集团ID")
    private Long groupId;

    /**
     * 业务类型 1:企业档案 2:企业员工关系 0:不限
     */
    @ApiModelProperty(value = "业务类型 1:企业档案 2:企业员工关系 0:不限")
    private Integer bizType;

    /**
     * 企业ID（bizType=2 员工导入时填）
     */
    @ApiModelProperty(value = "企业ID")
    private Long enterpriseId;

    /**
     * 操作类型 1:新增 2:解绑 0:不限
     */
    @ApiModelProperty(value = "操作类型 1:新增 2:解绑 0:不限")
    private Integer operateType;

    /**
     * 处理状态 1:未开始 2:排队中 3:处理中 4:处理完成 5:处理失败 6:已取消 0:不限
     */
    @ApiModelProperty(value = "处理状态")
    private Integer status;

    /**
     * 创建时间-开始（yyyy-MM-dd HH:mm:ss）
     */
    @ApiModelProperty(value = "创建时间-开始")
    @DateTimeFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime createStartTime;

    /**
     * 创建时间-结束（yyyy-MM-dd HH:mm:ss）
     */
    @ApiModelProperty(value = "创建时间-结束")
    @DateTimeFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime createEndTime;
}
