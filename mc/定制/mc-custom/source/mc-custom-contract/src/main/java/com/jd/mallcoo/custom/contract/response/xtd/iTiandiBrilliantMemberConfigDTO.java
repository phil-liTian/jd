package com.jd.mallcoo.custom.contract.response.xtd;

import com.fasterxml.jackson.annotation.JsonIgnoreProperties;
import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModelProperty;
import java.util.List;

@JsonIgnoreProperties(ignoreUnknown = true)  // 忽略未知字段
public class iTiandiBrilliantMemberConfigDTO {

    @JsonProperty("ActivityId")
    private String activityId;

    @ApiModelProperty(value = "开放平台APPID")
    @JsonProperty("APPID")
    private String APPID;

    @ApiModelProperty(value = "开放平台公钥")
    @JsonProperty("PublicKey")
    private String PublicKey;

    @ApiModelProperty(value = "小程序APPID")
    @JsonProperty("ltAppId")
    private String ltAppId;

    @ApiModelProperty(value = "小程序路径")
    @JsonProperty("ltPath")
    private String ltPath;

    @ApiModelProperty(value = "卡片映射列表")
    @JsonProperty("CardMapping")
    private List<CardMappingItem> CardMapping;

    public String getActivityId() {
        return activityId;
    }

    public void setActivityId(String activityId) {
        this.activityId = activityId;
    }

    public String getAPPID() {
        return APPID;
    }

    public void setAPPID(String APPID) {
        this.APPID = APPID;
    }

    public String getPublicKey() {
        return PublicKey;
    }

    public void setPublicKey(String PublicKey) {
        this.PublicKey = PublicKey;
    }

    public List<CardMappingItem> getCardMapping() {
        return CardMapping;
    }

    public void setCardMapping(List<CardMappingItem> CardMapping) {
        this.CardMapping = CardMapping;
    }

    public String getLtAppId() {
        return ltAppId;
    }

    public void setLtAppId(String ltAppId) {
        this.ltAppId = ltAppId;
    }

    public String getLtPath() {
        return ltPath;
    }

    public void setLtPath(String ltPath) {
        this.ltPath = ltPath;
    }

    @JsonIgnoreProperties(ignoreUnknown = true)
    public static class CardMappingItem {
        @ApiModelProperty(value = "卡片标题")
        @JsonProperty("CardTitle")
        private String CardTitle;

        @ApiModelProperty(value = "卡片等级")
        @JsonProperty("CardLevel")
        private String CardLevel;

        @ApiModelProperty(value = "卡片代码")
        @JsonProperty("CardCode")
        private String CardCode;

        @ApiModelProperty(value = "卡片图片")
        @JsonProperty("cardImage")
        private String cardImage;

        @ApiModelProperty(value = "是否同步")
        @JsonProperty("IsSync")
        private String IsSync;

        @ApiModelProperty(value = "LY标题")
        @JsonProperty("LYTitle")
        private String LYTitle;

        @ApiModelProperty(value = "LY等级")
        @JsonProperty("LYLevel")
        private String LYLevel;

        public String getCardImage() {
            return cardImage;
        }

        public void setCardImage(String cardImage) {
            this.cardImage = cardImage;
        }

        public String getCardTitle() {
            return CardTitle;
        }

        public void setCardTitle(String CardTitle) {
            this.CardTitle = CardTitle;
        }

        public String getCardLevel() {
            return CardLevel;
        }

        public void setCardLevel(String CardLevel) {
            this.CardLevel = CardLevel;
        }

        public String getCardCode() {
            return CardCode;
        }

        public void setCardCode(String CardCode) {
            this.CardCode = CardCode;
        }

        public String getIsSync() {
            return IsSync;
        }

        public void setIsSync(String IsSync) {
            this.IsSync = IsSync;
        }

        public String getLYTitle() {
            return LYTitle;
        }

        public void setLYTitle(String LYTitle) {
            this.LYTitle = LYTitle;
        }

        public String getLYLevel() {
            return LYLevel;
        }

        public void setLYLevel(String LYLevel) {
            this.LYLevel = LYLevel;
        }
    }
}
