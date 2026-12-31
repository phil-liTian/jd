package com.jd.mallcoo.custom.contract.response.henglong;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;
import java.util.List;

public class GetRewardItemResponse {

    @JsonProperty("RecordCount")
    private long recordCount;
    @JsonProperty("RewardList")
    private List<RewardListItem> rewardList;

    public long getRecordCount() {
        return recordCount;
    }

    public void setRecordCount(long recordCount) {
        this.recordCount = recordCount;
    }

    public List<RewardListItem> getRewardList() {
        return rewardList;
    }

    public void setRewardList(List<RewardListItem> rewardList) {
        this.rewardList = rewardList;
    }

    public static class RewardListItem
    {
        @JsonProperty("MallcooRewardCode")
        private String mallcooRewardCode;

        public String getMallcooRewardCode() {
            return mallcooRewardCode;
        }

        public void setMallcooRewardCode(String mallcooRewardCode) {
            this.mallcooRewardCode = mallcooRewardCode;
        }

        @JsonProperty("RewardName")
        private String rewardName;
        @JsonProperty("SubjectCategoryName")
        private String subjectCategoryName;
        @JsonProperty("InventoryQuantity")
        private int inventoryQuantity;
        @JsonProperty("RequestPointsAmount")
        private int requestPointsAmount;
        @JsonProperty("LimitedRedeemTimes")
        private int limitedRedeemTimes;
        @JsonProperty("RewardType")
        private int rewardType;
        @JsonProperty("IsPromotion")
        private int isPromotion;

        @JsonProperty("RedempBeginDate")
        @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
        private LocalDateTime redempBeginDate;
        @JsonProperty("RedempEndDate")
        @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
        private LocalDateTime redempEndDate;

        @JsonProperty("RetentionPeriod")
        private int retentionPeriod;

        @JsonProperty("RedempClause")
        private String redempClause;
        @JsonProperty("RewardImages")
        private List<RewardImage> rewardImages;
        @JsonProperty("RewardTag")
        private String rewardTag;

        //HOME MALL 限定等級
        @JsonProperty("HomeMallQualifiedGradeList")
        private List<String> homeMallQualifiedGradeList;

        //跨mall限定等级
        @JsonProperty("SpanMallQualifiedGradeList")
        private List<String> spanMallQualifiedGradeList;

        public String getRewardName() {
            return rewardName;
        }

        public void setRewardName(String rewardName) {
            this.rewardName = rewardName;
        }

        public String getSubjectCategoryName() {
            return subjectCategoryName;
        }

        public void setSubjectCategoryName(String subjectCategoryName) {
            this.subjectCategoryName = subjectCategoryName;
        }

        public int getInventoryQuantity() {
            return inventoryQuantity;
        }

        public void setInventoryQuantity(int inventoryQuantity) {
            this.inventoryQuantity = inventoryQuantity;
        }

        public int getRequestPointsAmount() {
            return requestPointsAmount;
        }

        public void setRequestPointsAmount(int requestPointsAmount) {
            this.requestPointsAmount = requestPointsAmount;
        }

        public int getLimitedRedeemTimes() {
            return limitedRedeemTimes;
        }

        public void setLimitedRedeemTimes(int limitedRedeemTimes) {
            this.limitedRedeemTimes = limitedRedeemTimes;
        }

        public int getRewardType() {
            return rewardType;
        }

        public void setRewardType(int rewardType) {
            this.rewardType = rewardType;
        }

        public int getIsPromotion() {
            return isPromotion;
        }

        public void setIsPromotion(int isPromotion) {
            this.isPromotion = isPromotion;
        }

        public LocalDateTime getRedempBeginDate() {
            return redempBeginDate;
        }

        public void setRedempBeginDate(LocalDateTime redempBeginDate) {
            this.redempBeginDate = redempBeginDate;
        }

        public LocalDateTime getRedempEndDate() {
            return redempEndDate;
        }

        public void setRedempEndDate(LocalDateTime redempEndDate) {
            this.redempEndDate = redempEndDate;
        }

        public int getRetentionPeriod() {
            return retentionPeriod;
        }

        public void setRetentionPeriod(int retentionPeriod) {
            this.retentionPeriod = retentionPeriod;
        }

        public String getRedempClause() {
            return redempClause;
        }

        public void setRedempClause(String redempClause) {
            this.redempClause = redempClause;
        }

        public List<RewardImage> getRewardImages() {
            return rewardImages;
        }

        public void setRewardImages(List<RewardImage> rewardImages) {
            this.rewardImages = rewardImages;
        }

        public String getRewardTag() {
            return rewardTag;
        }

        public void setRewardTag(String rewardTag) {
            this.rewardTag = rewardTag;
        }

        public List<String> getHomeMallQualifiedGradeList() {
            return homeMallQualifiedGradeList;
        }

        public void setHomeMallQualifiedGradeList(List<String> homeMallQualifiedGradeList) {
            this.homeMallQualifiedGradeList = homeMallQualifiedGradeList;
        }

        public List<String> getSpanMallQualifiedGradeList() {
            return spanMallQualifiedGradeList;
        }

        public void setSpanMallQualifiedGradeList(List<String> spanMallQualifiedGradeList) {
            this.spanMallQualifiedGradeList = spanMallQualifiedGradeList;
        }
    }

    public static class RewardImage
    {
        @JsonProperty("ImageName")
        private String imageName;
        @JsonProperty("ImageUrl")
        private String imageUrl;
        @JsonProperty("ImageApplyto")
        private int imageApplyto;
        @JsonProperty("ImageType")
        private int imageType;

        public String getImageName() {
            return imageName;
        }

        public void setImageName(String imageName) {
            this.imageName = imageName;
        }

        public String getImageUrl() {
            return imageUrl;
        }

        public void setImageUrl(String imageUrl) {
            this.imageUrl = imageUrl;
        }

        public int getImageApplyto() {
            return imageApplyto;
        }

        public void setImageApplyto(int imageApplyto) {
            this.imageApplyto = imageApplyto;
        }

        public int getImageType() {
            return imageType;
        }

        public void setImageType(int imageType) {
            this.imageType = imageType;
        }
    }
}
