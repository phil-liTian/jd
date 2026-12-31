package com.jd.mallcoo.custom.contract.request.community;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.contract.base.BasePageRequest;
import io.swagger.annotations.ApiModelProperty;

import java.util.List;

public class AllArticleRequest extends BasePageRequest {
    /**
     * 标签ID
     */
    @JsonProperty("TagId")
    @ApiModelProperty(name = "TagId",value = "标签ID")
    private Long tagId;
    /**
     * 塘Id
     */
    @JsonProperty(value = "CircleId")
    @ApiModelProperty(name = "CircleId",value = "塘Id")
    private Long circleId;

    @JsonProperty("Title")
    @ApiModelProperty(name = "Title",value = "标题")
    private String title;
    /**
     *发布人UserId（可空）
     */
    @JsonProperty("UserId")
    @ApiModelProperty(name = "UserId",value = "发布人UserId（可空）")
    private Long userId;
    /**
     * 忽略id
     */
    @JsonProperty("IgnoreIds")
    @ApiModelProperty(name = "IgnoreIds",value = "忽略的id")
    private List<Long> ignoreIds;


    /**
     * 频道id
     */
    @JsonProperty(value = "ChannelId")
    @ApiModelProperty(name = "ChannelId",value = "塘Id")
    private Long channelId;

    public Long getChannelId() {
        return channelId;
    }

    public void setChannelId(Long channelId) {
        this.channelId = channelId;
    }

    public List<Long> getIgnoreIds() {
        return ignoreIds;
    }

    public void setIgnoreIds(List<Long> ignoreIds) {
        this.ignoreIds = ignoreIds;
    }

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public String getTitle() {
        return title;
    }

    public void setTitle(String title) {
        this.title = title;
    }

    public Long getTagId() {
        return tagId;
    }

    public void setTagId(Long tagId) {
        this.tagId = tagId;
    }

    public Long getCircleId() {
        return circleId;
    }

    public void setCircleId(Long circleId) {
        this.circleId = circleId;
    }
}
