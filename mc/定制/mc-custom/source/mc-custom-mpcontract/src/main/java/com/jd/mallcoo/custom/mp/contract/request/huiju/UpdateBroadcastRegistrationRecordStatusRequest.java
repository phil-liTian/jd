package com.jd.mallcoo.custom.mp.contract.request.huiju;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.IdRequest;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * @author liuxiaoqing45
 * @date 2022-04-12
 */
@ApiModel(value = "变更广播记录的状态")
public class UpdateBroadcastRegistrationRecordStatusRequest extends IdRequest {
    /**
     * 状态
     * 1:审核通过
     * 2:审核驳回
     * 3:广播
     * 4：取消广播
     */
    @ApiModelProperty(value = "状态",name="Status")
    @JsonProperty("Status")
    private  int status;
    /**
     * 驳回原因
     */
    @ApiModelProperty(value = "备注",name="Remark")
    @JsonProperty("Remark")
    private  String remark;

    /**
     * 预置驳回原因
     */
    @ApiModelProperty(value = "备注",name="Remark1")
    @JsonProperty("Remark1")
    private  String remark1;

    public int getStatus() {
        return status;
    }

    public void setStatus(int status) {
        this.status = status;
    }

    public String getRemark() {
        return remark;
    }

    public void setRemark(String remark) {
        this.remark = remark;
    }

    public String getRemark1() {
        return remark1;
    }

    public void setRemark1(String remark1) {
        this.remark1 = remark1;
    }
}
