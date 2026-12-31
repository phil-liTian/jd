package com.jd.mallcoo.custom.contract.request.hj;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * @author liuxiaoqing45
 * @date 2022-04-13
 */
@ApiModel(value = "变更失物订单的状态")
public class UpdateLostArticleStatusRequest extends HuiJuServiceIDRequest {

    /**
     * 状态
     */
    @JsonProperty("Status")
    @ApiModelProperty(value = "状态（1；取消订单，2：已找到）",name = "Status")
    private int status;

    /**
     * 招领订单编号
     */
    @JsonProperty("RecruitmentOrderNo")
    @ApiModelProperty(value = "招领订单编号",name = "RecruitmentOrderNo")
    private String recruitmentOrderNo;

    public int getStatus() {
        return status;
    }

    public void setStatus(int status) {
        this.status = status;
    }

    public String getRecruitmentOrderNo() {
        return recruitmentOrderNo;
    }

    public void setRecruitmentOrderNo(String recruitmentOrderNo) {
        this.recruitmentOrderNo = recruitmentOrderNo;
    }
}
