package com.jd.mallcoo.custom.mp.contract.base;

import com.fasterxml.jackson.annotation.JsonFormat;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;

/**
 * @author liuxiaoqing45
 * @date 2022-01-13
 */
public class OperateLogDto {
    /**
     * 操作人ID
     */
    @ApiModelProperty(value = "操作人ID",name = "operatorID")
    private long operatorID ;
    /**
     * 操作人名称
     */
    @ApiModelProperty(value = "操作人名称",name = "operatorName")
    private String operatorName;
    /**
     * 操作时间
     */
    @ApiModelProperty(value = "操作时间",name = "operatorTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime operatorTime;
    /**
     * 备注
     */
    @ApiModelProperty(value = "备注",name = "remarks")
    private  String remarks;

    public long getOperatorID() {
        return operatorID;
    }

    public void setOperatorID(long operatorID) {
        this.operatorID = operatorID;
    }

    public String getOperatorName() {
        return operatorName;
    }

    public void setOperatorName(String operatorName) {
        this.operatorName = operatorName;
    }

    public LocalDateTime getOperatorTime() {
        return operatorTime;
    }

    public void setOperatorTime(LocalDateTime operatorTime) {
        this.operatorTime = operatorTime;
    }

    public String getRemarks() {
        return remarks;
    }

    public void setRemarks(String remarks) {
        this.remarks = remarks;
    }
}

