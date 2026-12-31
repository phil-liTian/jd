package com.jd.mallcoo.custom.contract.request.hj;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * @author liuxiaoqing45
 * @date 2022-04-13
 */
@ApiModel("广播登记")
public class BroadcastRegistrationRequest extends BaseMallIDRequest {
    /**
     * 类别ID
     */
    @ApiModelProperty(value = "类别ID",name = "CategoryId")
    @JsonProperty("CategoryId")
    private String categoryId;
    /**
     * 广播次数
     */
    @ApiModelProperty(value = "广播次数",name = "BroadcastsNumber")
    @JsonProperty("BroadcastsNumber")
    private long broadcastsNumber;
    /**
     * 广播内容
     */
    @ApiModelProperty(value = "广播内容",name = "BroadcastContent")
    @JsonProperty("BroadcastContent")
    private String broadcastContent;

    /**
     *广播备注
     */
    @ApiModelProperty(value = "广播备注",name = "Desc")
    @JsonProperty("Desc")
    private String broadcastsRemarks;
    /**
     * 失物名称
     */
    @ApiModelProperty(value = "失物名称",name = "LostArticleName")
    @JsonProperty(value = "LostArticleName")
    private String lostArticleName;

    public String getLostArticleName() {
        return lostArticleName;
    }

    public void setLostArticleName(String lostArticleName) {
        this.lostArticleName = lostArticleName;
    }

    public String getBroadcastsRemarks() {
        return broadcastsRemarks;
    }

    public void setBroadcastsRemarks(String broadcastsRemarks) {
        this.broadcastsRemarks = broadcastsRemarks;
    }

    public String getCategoryId() {
        return categoryId;
    }

    public void setCategoryId(String categoryId) {
        this.categoryId = categoryId;
    }

    public long getBroadcastsNumber() {
        return broadcastsNumber;
    }

    public void setBroadcastsNumber(long broadcastsNumber) {
        this.broadcastsNumber = broadcastsNumber;
    }

    public String getBroadcastContent() {
        return broadcastContent;
    }

    public void setBroadcastContent(String broadcastContent) {
        this.broadcastContent = broadcastContent;
    }
}
