package com.jd.mallcoo.custom.core.client.consume.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModelProperty;

/**
 * 获取拍照申请记录列表V2请求参数
 *
 * @author system
 * @date 2025-12-18
 */
public class GetPosTicketBonusV2Request {
    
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
     * 页码
     */
    @ApiModelProperty(value = "页码", name = "pageIndex")
    @JsonProperty("PageIndex")
    private Integer pageIndex;
    
    /**
     * 页数
     */
    @ApiModelProperty(value = "页数", name = "pageSize")
    @JsonProperty("PageSize")
    private Integer pageSize;
    
    /**
     * 创建开始时间
     */
    @ApiModelProperty(value = "创建开始时间", name = "createTimeStart")
    @JsonProperty("CreateTimeStart")
    private String createTimeStart;
    
    /**
     * 创建结束时间
     */
    @ApiModelProperty(value = "创建结束时间", name = "createTimeEnd")
    @JsonProperty("CreateTimeEnd")
    private String createTimeEnd;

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

    public Integer getPageIndex() {
        return pageIndex;
    }

    public void setPageIndex(Integer pageIndex) {
        this.pageIndex = pageIndex;
    }

    public Integer getPageSize() {
        return pageSize;
    }

    public void setPageSize(Integer pageSize) {
        this.pageSize = pageSize;
    }

    public String getCreateTimeStart() {
        return createTimeStart;
    }

    public void setCreateTimeStart(String createTimeStart) {
        this.createTimeStart = createTimeStart;
    }

    public String getCreateTimeEnd() {
        return createTimeEnd;
    }

    public void setCreateTimeEnd(String createTimeEnd) {
        this.createTimeEnd = createTimeEnd;
    }
}