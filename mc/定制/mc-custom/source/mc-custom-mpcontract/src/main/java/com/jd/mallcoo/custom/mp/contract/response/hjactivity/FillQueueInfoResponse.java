package com.jd.mallcoo.custom.mp.contract.response.hjactivity;

import io.swagger.annotations.ApiModelProperty;

public class FillQueueInfoResponse {
    /**
     * ID
     */
    @ApiModelProperty(value = "ID")
    private Long id;

    @ApiModelProperty(value = "排队记录编号")
    private String recordNo;

    @ApiModelProperty(value = "排队状态")
    private Integer status;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public String getRecordNo() {
        return recordNo;
    }

    public void setRecordNo(String recordNo) {
        this.recordNo = recordNo;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }
}
