package com.jd.mallcoo.custom.pojo.mongo.custom.community;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import com.jd.mallcoo.custom.pojo.mongo.base.ImageTextInfo;
import com.jd.mallcoo.custom.pojo.mongo.base.OperateLog;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.util.List;

/**
 * 和悦社群全局配置
 * @author liuxiaoqing45
 * @date 2022-09-08
 */
@Document(collection = "CommunityConfig")
public class CommunityConfig extends BaseMallIdEntity {
    //region 基础信息配置
    /**
     * 建塘提示文案
     */
    @Field(value = "ApplyCircleTip")
    private String applyCircleTip;
    /**
     * 塘热力值计算
     */
    @Field(value = "ArticleThermalValue")
    private ArticleThermalValue articleThermalValue;
    /**
     * 活动占位
     */
    @Field("ActivityPlaceholder")
    private ImageTextInfo activityPlaceholder;
    /**
     * 优惠占位
     */
    @Field("PromotionPlaceholder")
    private ImageTextInfo promotionPlaceholder;

    /**
     * 团购占位
     */
    @Field("TuanPlaceholder")
    private ImageTextInfo tuanPlaceholder;
    //endregion
    //region banner
    /**
     * Banner高度
     */
    @Field(value = "BannerHeight")
    private long bannerHeight;
    /**
     * 标签Banner
     */
    @Field(value = "TagBanners")
    @Deprecated
    private List<TagBanner> tagBanners;
    /**
     * banner
     */
    @Field(value = "Banners")
    private List<ImageTextInfo> banners;
    //endregion
    //region 老的推荐塘
    /**
     * 推荐塘
     */
    @Field(value = "RecommendCircles")
    @Deprecated
    private List<RecommendCircle> recommendCircles;

    //endregion
    /**
     * 日志
     */
    @Field(value = "Logs")
    private List<OperateLog> logs;

    //region 塘推荐
    /**
     * 推荐塘标题
     */
    @Field(value = "RecommendCircleTitle")
    private String recommendCircleTitle;
    /**
     * 推荐塘
     */
    @Field(value = "RecommendCircle")
    private List<RecommendCircle> recommendCircle;
    /**
     * 红塘榜
     */
    @Field(value = "RedCircleListTitle")
    private String redCircleListTitle;
    /**
     * 白塘榜
     */
    @Field(value = "WhiteCircleListTitle")
    private String whiteCircleListTitle;
    /**
     * 红榜和白榜是否开始人工推荐
     */
    @Field(value = "HasManualCircleList")
    private boolean hasManualCircleList;
    /**
     * 人工推荐
     */
    @Field(value = "ManualCircleList")
    private List<RecommendCircle> manualCircleList;

    public String getRecommendCircleTitle() {
        return recommendCircleTitle;
    }

    public void setRecommendCircleTitle(String recommendCircleTitle) {
        this.recommendCircleTitle = recommendCircleTitle;
    }

    public List<RecommendCircle> getRecommendCircle() {
        return recommendCircle;
    }

    public void setRecommendCircle(List<RecommendCircle> recommendCircle) {
        this.recommendCircle = recommendCircle;
    }

    public String getRedCircleListTitle() {
        return redCircleListTitle;
    }

    public void setRedCircleListTitle(String redCircleListTitle) {
        this.redCircleListTitle = redCircleListTitle;
    }

    public String getWhiteCircleListTitle() {
        return whiteCircleListTitle;
    }

    public void setWhiteCircleListTitle(String whiteCircleListTitle) {
        this.whiteCircleListTitle = whiteCircleListTitle;
    }

    public boolean isHasManualCircleList() {
        return hasManualCircleList;
    }

    public void setHasManualCircleList(boolean hasManualCircleList) {
        this.hasManualCircleList = hasManualCircleList;
    }

    public List<RecommendCircle> getManualCircleList() {
        return manualCircleList;
    }

    public void setManualCircleList(List<RecommendCircle> manualCircleList) {
        this.manualCircleList = manualCircleList;
    }
    //endregion

    //region 自动推荐帖热力值取值范围
    /**
     * 自动推荐帖热力值取值范围
     * 是几表示几天
     */
    @Field(value = "ThermalValueRange")
    private int thermalValueRange;

    public int getThermalValueRange() {
        return thermalValueRange;
    }

    public void setThermalValueRange(int thermalValueRange) {
        this.thermalValueRange = thermalValueRange;
    }
    //endregion

    /**
     * 推荐塘
     */
    public static class RecommendCircle {
        /**
         * 类型
         * 1：大标签
         * 2：小标签
         * 3：人工推荐
         * 4：红塘榜
         * 5：白塘榜
         */
        @Field(value = "Type")
        private Integer type;
        /**
         * 标签ID
         */
        @Field(value = "CircleId")
        private long circleId;
        /**
         * 标签名称
         */
        @Field(value = "CircleName")
        private String circleName;
        /**
         * 标签编号
         */
        @Field(value = "CircleNo")
        private String circleNo;

        public Integer getType() {
            return type;
        }

        public void setType(Integer type) {
            this.type = type;
        }

        public String getCircleNo() {
            return circleNo;
        }

        public void setCircleNo(String circleNo) {
            this.circleNo = circleNo;
        }

        public long getCircleId() {
            return circleId;
        }

        public void setCircleId(long circleId) {
            this.circleId = circleId;
        }

        public String getCircleName() {
            return circleName;
        }

        public void setCircleName(String circleName) {
            this.circleName = circleName;
        }
    }

    /**
     * 关联标签的Banner
     */
    public static class TagBanner extends ImageTextInfo {
        /**
         * 标签ID
         */
        @Field(value = "TagId")
        private long tagId;
        /**
         * 标签名称
         */
        @Field(value = "TagName")
        private String tagName;
        /**
         * 标签编号
         */
        @Field(value = "TagNo")
        private String tagNo;

        public String getTagNo() {
            return tagNo;
        }

        public void setTagNo(String tagNo) {
            this.tagNo = tagNo;
        }

        public long getTagId() {
            return tagId;
        }

        public void setTagId(long tagId) {
            this.tagId = tagId;
        }

        public String getTagName() {
            return tagName;
        }

        public void setTagName(String tagName) {
            this.tagName = tagName;
        }
    }

    /**
     * 帖子热力值公式
     */
    public static class ArticleThermalValue {
        /**
         * 帖子的评论数
         */
        @Field(value = "CommentCount")
        private long commentCount;
        /**
         * 帖子的点赞量
         */
        @Field(value = "LikeCount")
        private long likeCount;

        /**
         * 帖子的阅读量
         */
        @Field(value = "ReadCount")
        private long readCount;
        /**
         * 帖子的收藏量
         */
        @Field(value = "CollectionCount")
        private long collectionCount;

        /**
         * 分享数量
         */
        @Field(value = "ShareCount")
        private long shareCount;

        public long getShareCount() {
            return shareCount;
        }

        public void setShareCount(long shareCount) {
            this.shareCount = shareCount;
        }

        public long getCommentCount() {
            return commentCount;
        }

        public void setCommentCount(long commentCount) {
            this.commentCount = commentCount;
        }

        public long getLikeCount() {
            return likeCount;
        }

        public void setLikeCount(long likeCount) {
            this.likeCount = likeCount;
        }

        public long getReadCount() {
            return readCount;
        }

        public void setReadCount(long readCount) {
            this.readCount = readCount;
        }

        public long getCollectionCount() {
            return collectionCount;
        }

        public void setCollectionCount(long collectionCount) {
            this.collectionCount = collectionCount;
        }
    }

    public ImageTextInfo getActivityPlaceholder() {
        return activityPlaceholder;
    }

    public void setActivityPlaceholder(ImageTextInfo activityPlaceholder) {
        this.activityPlaceholder = activityPlaceholder;
    }

    public ImageTextInfo getPromotionPlaceholder() {
        return promotionPlaceholder;
    }

    public void setPromotionPlaceholder(ImageTextInfo promotionPlaceholder) {
        this.promotionPlaceholder = promotionPlaceholder;
    }

    public ImageTextInfo getTuanPlaceholder() {
        return tuanPlaceholder;
    }

    public void setTuanPlaceholder(ImageTextInfo tuanPlaceholder) {
        this.tuanPlaceholder = tuanPlaceholder;
    }

    public String getApplyCircleTip() {
        return applyCircleTip;
    }

    public void setApplyCircleTip(String applyCircleTip) {
        this.applyCircleTip = applyCircleTip;
    }

    public List<TagBanner> getTagBanners() {
        return tagBanners;
    }

    public void setTagBanners(List<TagBanner> tagBanners) {
        this.tagBanners = tagBanners;
    }

    public List<ImageTextInfo> getBanners() {
        return banners;
    }

    public void setBanners(List<ImageTextInfo> banners) {
        this.banners = banners;
    }

    public ArticleThermalValue getArticleThermalValue() {
        return articleThermalValue;
    }

    public void setArticleThermalValue(ArticleThermalValue articleThermalValue) {
        this.articleThermalValue = articleThermalValue;
    }

    public List<RecommendCircle> getRecommendCircles() {
        return recommendCircles;
    }

    public void setRecommendCircles(List<RecommendCircle> recommendCircles) {
        this.recommendCircles = recommendCircles;
    }

    public List<OperateLog> getLogs() {
        return logs;
    }

    public void setLogs(List<OperateLog> logs) {
        this.logs = logs;
    }

    public long getBannerHeight() {
        return bannerHeight;
    }

    public void setBannerHeight(long bannerHeight) {
        this.bannerHeight = bannerHeight;
    }
}
