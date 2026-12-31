package com.jd.mallcoo.custom.mp.contract.response.receipt;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * 更新剩余量响应
 */
@ApiModel("更新剩余量响应")
public class UpdateRemainCountResponse {
    
    @ApiModelProperty("活动ID")
    private Long id;
    
    @ApiModelProperty("投放量")
    private Integer deliveryCount;
    
    @ApiModelProperty("剩余量")
    private Integer remainCount;
    
    public UpdateRemainCountResponse() {}
    
    public UpdateRemainCountResponse(Long id, Integer deliveryCount, Integer remainCount) {
        this.id = id;
        this.deliveryCount = deliveryCount;
        this.remainCount = remainCount;
    }
    
    public Long getId() {
        return id;
    }
    
    public void setId(Long id) {
        this.id = id;
    }
    
    public Integer getDeliveryCount() {
        return deliveryCount;
    }
    
    public void setDeliveryCount(Integer deliveryCount) {
        this.deliveryCount = deliveryCount;
    }
    
    public Integer getRemainCount() {
        return remainCount;
    }
    
    public void setRemainCount(Integer remainCount) {
        this.remainCount = remainCount;
    }
}