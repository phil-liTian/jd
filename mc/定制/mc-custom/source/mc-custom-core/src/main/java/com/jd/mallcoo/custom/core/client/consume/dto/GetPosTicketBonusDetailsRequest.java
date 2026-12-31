package com.jd.mallcoo.custom.core.client.consume.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModelProperty;

/**
 * 获取拍照申请记录详情请求参数
 *
 * @author system
 * @date 2025-12-18
 */
public class GetPosTicketBonusDetailsRequest {
    
    /**
     * 商场ID
     */
    @ApiModelProperty(value = "商场ID", name = "mallId")
    @JsonProperty("MallID")
    private Long mallId;
    
    /**
     * 用户ID
     */
    @ApiModelProperty(value = "用户ID", name = "userId")
    @JsonProperty("UserID")
    private Long userId;
    
    /**
     * 记录ID
     */
    @ApiModelProperty(value = "记录ID", name = "id")
    @JsonProperty("ID")
    private Long id;

    public Long getMallId() {
        return mallId;
    }

    public void setMallId(Long mallId) {
        this.mallId = mallId;
    }

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }
}