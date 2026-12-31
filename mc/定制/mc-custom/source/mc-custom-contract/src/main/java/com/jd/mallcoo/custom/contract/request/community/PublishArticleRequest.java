package com.jd.mallcoo.custom.contract.request.community;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.contract.dto.community.TopicInfoDto;
import io.swagger.annotations.ApiModelProperty;

import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2022-09-17
 */
public class PublishArticleRequest extends BaseMallIDRequest {
    /**
     * 文章ID
     */
    @JsonProperty(value = "Id")
    @ApiModelProperty(name = "Id",value = "文章ID")
    private long id;
    /**
     * 标题
     */
    @JsonProperty(value = "Title")
    @ApiModelProperty(name = "Title",value = "标题")
    private String title;
    /**
     * 内容
     */
    @JsonProperty(value = "Content")
    @ApiModelProperty(name = "Content",value = "内容")
    private String content;
    /**
     * 图片
     */
    @JsonProperty(value = "Pictures")
    @ApiModelProperty(name = "Pictures",value = "图片")
    private List<String> pictures;
    /**
     * 关联链接
     */
    @JsonProperty(value = "ExternalLinks")
    @ApiModelProperty(name = "ExternalLinks",value = "关联链接")
    private List<ExternalLinkInfo>  externalLinks;

    /**
     * 塘Id
     */
    @JsonProperty(value = "CircleId")
    @ApiModelProperty(name = "CircleId",value = "塘Id")
    private long circleId;
    /**
     * 是否是草稿
     */

    @JsonProperty(value = "IsDraft")
    @ApiModelProperty(name = "IsDraft",value = "是否草稿")
    private boolean isDraft;

    /**
     * 频道id
     */
    @JsonProperty(value = "ChannelId")
    @ApiModelProperty(name = "ChannelId",value = "塘Id")
    private long channelId;

    //region 话题
    /**
     *关联话题
     */
    @JsonProperty(value = "Topics")
    @ApiModelProperty(name = "Topics",value = "关联话题")
    private List<TopicInfoDto> topics;
    //endregion

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public long getChannelId() {
        return channelId;
    }

    public void setChannelId(long channelId) {
        this.channelId = channelId;
    }

    public List<TopicInfoDto> getTopics() {
        return topics;
    }

    public void setTopics(List<TopicInfoDto> topics) {
        this.topics = topics;
    }

    public boolean isDraft() {
        return isDraft;
    }

    public void setDraft(boolean draft) {
        isDraft = draft;
    }

    public static class ExternalLinkInfo{
        /**
         * 0.第三方链接
         * 1.电商
         * 2.活动
         * 3.优惠
         * 4.团购
         */
        @JsonProperty(value = "Type")
        @ApiModelProperty(name = "Type",value = "类型（0.第三方链接；1.电商；2.活动；3.优惠；4.团购）")
        private int type;
        /**
         * 关联ID
         * 例如：活动ID,
         * 电商ID，
         * 优惠ID,
         * 团购ID,
         */
        @JsonProperty(value = "Id")
        @ApiModelProperty(name = "Id",value = "关联ID 例如：活动ID等")
        private String id;

        public int getType() {
            return type;
        }

        public void setType(int type) {
            this.type = type;
        }

        public String getId() {
            return id;
        }

        public void setId(String id) {
            this.id = id;
        }
    }

    public String getTitle() {
        return title;
    }

    public void setTitle(String title) {
        this.title = title;
    }

    public String getContent() {
        return content;
    }

    public void setContent(String content) {
        this.content = content;
    }

    public List<String> getPictures() {
        return pictures;
    }

    public void setPictures(List<String> pictures) {
        this.pictures = pictures;
    }

    public List<ExternalLinkInfo> getExternalLinks() {
        return externalLinks;
    }

    public void setExternalLinks(List<ExternalLinkInfo> externalLinks) {
        this.externalLinks = externalLinks;
    }

    public long getCircleId() {
        return circleId;
    }

    public void setCircleId(long circleId) {
        this.circleId = circleId;
    }
}
