package com.jd.mallcoo.custom.contract.request.community;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.contract.base.BasePageRequest;
import io.swagger.annotations.ApiModelProperty;

import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2022-09-20
 */
public class ArticlePageRequest extends BasePageRequest {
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
     * 用户Id
     */
    @JsonProperty("UserId")
    @ApiModelProperty(name = "UserId",value = "用户Id")
    private Long userId;

    /**
     * 帖子Ids
     */
    @JsonProperty("ArticleIds")
    @ApiModelProperty(name = "ArticleIds",value = "帖子Ids")
    private List<Long> articleIds;

    /**
     * 忽略id
     */
    @JsonProperty("IgnoreIds")
    @ApiModelProperty(name = "IgnoreIds",value = "忽略的id")
    private List<Long> ignoreIds;

    /**
     * 塘Id
     */
    @JsonProperty(value = "CircleId")
    @ApiModelProperty(name = "CircleId",value = "塘Id")
    private List<Long> circleIds;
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

    public List<Long> getArticleIds() {
        return articleIds;
    }

    public void setArticleIds(List<Long> articleIds) {
        this.articleIds = articleIds;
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

    public List<Long> getCircleIds() {
        return circleIds;
    }

    public void setCircleIds(List<Long> circleIds) {
        this.circleIds = circleIds;
    }
}
