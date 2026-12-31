package com.jd.mallcoo.custom.contract.dto.community;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModelProperty;

import java.util.List;

public class ArticleDto extends BaseArticleDto{
    /**
     * 关联链接
     */
    @JsonProperty(value = "ExternalLinks")
    @ApiModelProperty(name = "externalLinks",value = "关联链接")
    private List<ExternalLinkInfoDto> externalLinks;

    //region 2022年12月新增 频道，大标签
    /**
     * 频道id
     */
    @JsonProperty(value = "ChannelId")
    @ApiModelProperty(name = "ChannelId",value = "频道id")
    private long channelId;
    /**
     * 频道名称
     */
    @JsonProperty(value = "ChannelName")
    @ApiModelProperty(name = "ChannelName",value = "频道名称")
    private String channelName;
    //endregion

    //region 话题
    /**
     *关联话题
     */
    @JsonProperty(value = "Topics")
    @ApiModelProperty(name = "Topics",value = "关联话题")
    private List<TopicInfoDto> topics;

    /**
     * 是否支持管理评论
     */
    @JsonProperty("HasManageComment")
    @ApiModelProperty(name = "HasManageComment",value = "是否可以操作怕评论置顶")
    private boolean hasManageComment;
    //endregion

    public static class ExternalLinkInfoDto{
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
        /**
         * 第三方链接
         */
        @JsonProperty(value = "Url")
        @ApiModelProperty(name = "Url",value = "第三方链接的时候有值\n" +
                "其他猫酷内部页面，只有id,前端自行拼接链接")
        private String url;

        /**
         * 标题，
         *例如：
         * 类型是活动的时候，为活动名称
         * 其他优惠，团购类似活动
         */
        @JsonProperty(value = "Title")
        @ApiModelProperty(name = "Title",value = "标题（类型是活动的时候，为活动名称；" +
                "其他优惠，团购类似活动）")
        private String title;

        /**
         *销售价
         */
        @JsonProperty(value = "Price")
        @ApiModelProperty(name = "Price",value = "电商等的价格，没有则为空")
        private Double price;
        /**
         *所需积分
         */
        @JsonProperty(value = "Bonus")
        @ApiModelProperty(name = "Bonus",value = "电商等的价格，没有则为空")
        private long bonus;
        /**
         * 备注字段
         * 例如：活动名额
         */
        @JsonProperty(value = "Remarks")
        @ApiModelProperty(name = "Remarks",value = "备注字段:例如：活动名额")
        private  String remarks;
        /**
         * 图片
         */
        @JsonProperty(value = "Photo")
        @ApiModelProperty(name = "Photo",value = "图片")
        private String photo;

        public String getUrl() {
            return url;
        }

        public void setUrl(String url) {
            this.url = url;
        }

        public String getTitle() {
            return title;
        }

        public void setTitle(String title) {
            this.title = title;
        }

        public Double getPrice() {
            return price;
        }

        public void setPrice(Double price) {
            this.price = price;
        }

        public long getBonus() {
            return bonus;
        }

        public void setBonus(long bonus) {
            this.bonus = bonus;
        }

        public String getRemarks() {
            return remarks;
        }

        public void setRemarks(String remarks) {
            this.remarks = remarks;
        }

        public String getPhoto() {
            return photo;
        }

        public void setPhoto(String photo) {
            this.photo = photo;
        }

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

    public boolean isHasManageComment() {
        return hasManageComment;
    }

    public void setHasManageComment(boolean hasManageComment) {
        this.hasManageComment = hasManageComment;
    }

    public long getChannelId() {
        return channelId;
    }

    public void setChannelId(long channelId) {
        this.channelId = channelId;
    }

    public String getChannelName() {
        return channelName;
    }

    public void setChannelName(String channelName) {
        this.channelName = channelName;
    }

    public List<TopicInfoDto> getTopics() {
        return topics;
    }

    public void setTopics(List<TopicInfoDto> topics) {
        this.topics = topics;
    }

    public List<ExternalLinkInfoDto> getExternalLinks() {
        return externalLinks;
    }

    public void setExternalLinks(List<ExternalLinkInfoDto> externalLinks) {
        this.externalLinks = externalLinks;
    }
}
