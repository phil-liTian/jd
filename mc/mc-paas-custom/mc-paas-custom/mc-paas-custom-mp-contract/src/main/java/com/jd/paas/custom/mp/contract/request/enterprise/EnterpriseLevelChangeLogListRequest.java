package com.jd.paas.custom.mp.contract.request.enterprise;

import com.jd.paas.custom.mp.contract.base.BasePageRequest;
import com.fasterxml.jackson.annotation.JsonFormat;
import io.swagger.annotations.ApiModelProperty;
import lombok.Data;
import org.springframework.format.annotation.DateTimeFormat;

import java.time.LocalDateTime;

/**
 * @Author Liu-Peng
 * @Date 2026/7/28
 * @Desc 企业等级变更记录列表请求
 */
@Data
public class EnterpriseLevelChangeLogListRequest extends BasePageRequest {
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
     * 变更来源 1:手动 2:接口 0:不限
     */
    @ApiModelProperty(value = "变更来源 1:手动 2:接口 0:不限")
    private Integer changeSource;

    /**
     * 变更时间-开始
     */
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
    @DateTimeFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    @ApiModelProperty(value = "变更时间-开始")
    private LocalDateTime changeStartTime;

    /**
     * 变更时间-结束
     */
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
    @DateTimeFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    @ApiModelProperty(value = "变更时间-结束")
    private LocalDateTime changeEndTime;
}
