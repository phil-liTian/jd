package com.jd.mallcoo.custom.mp.contract.request.hjactivity;

import io.swagger.annotations.ApiModelProperty;

public class ChangeQueueStatusRequest extends GetQueueConfigRequest{

    @ApiModelProperty(value = "排队ID")
    private Long id;
    @ApiModelProperty(value = "排队记录编号")
    private String recordNo;
    @ApiModelProperty(value = "排队状态: 1/叫号；2/再次叫号；3/过号；4/入场；5/取消排队；")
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
