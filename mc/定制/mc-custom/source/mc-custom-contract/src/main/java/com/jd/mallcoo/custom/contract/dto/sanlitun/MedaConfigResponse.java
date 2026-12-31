package com.jd.mallcoo.custom.contract.dto.sanlitun;

import java.util.List;

public class MedaConfigResponse {
    private Long medalId;
    private String icon;
    private String color;
    private String name_en;
    private String gifUrl;
    private String dynamicBadge;
    private String greyMedalImg;

    private Long imsPlanId;

    public String getGreyMedalImg() {
        return greyMedalImg;
    }

    public void setGreyMedalImg(String greyMedalImg) {
        this.greyMedalImg = greyMedalImg;
    }

    public Long getImsPlanId() {
        return imsPlanId;
    }

    public void setImsPlanId(Long imsPlanId) {
        this.imsPlanId = imsPlanId;
    }

    private List<Reward> rewardList;

    public List<Reward> getRewardList() {
        return rewardList;
    }

    public void setRewardList(List<Reward> rewardList) {
        this.rewardList = rewardList;
    }

    public Long getMedalId() {
        return medalId;
    }

    public void setMedalId(Long medalId) {
        this.medalId = medalId;
    }

    public String getIcon() {
        return icon;
    }

    public void setIcon(String icon) {
        this.icon = icon;
    }

    public String getColor() {
        return color;
    }

    public void setColor(String color) {
        this.color = color;
    }

    public String getName_en() {
        return name_en;
    }

    public void setName_en(String name_en) {
        this.name_en = name_en;
    }

    public String getGifUrl() {
        return gifUrl;
    }

    public void setGifUrl(String gifUrl) {
        this.gifUrl = gifUrl;
    }

    public String getDynamicBadge() {
        return dynamicBadge;
    }

    public void setDynamicBadge(String dynamicBadge) {
        this.dynamicBadge = dynamicBadge;
    }


    public static class Reward {
        private String buttonName;
        private String url;
        private String rewardName;
        private String rewardExplain;

        public String getButtonName() {
            return buttonName;
        }

        public void setButtonName(String buttonName) {
            this.buttonName = buttonName;
        }

        public String getUrl() {
            return url;
        }

        public void setUrl(String url) {
            this.url = url;
        }

        public String getRewardName() {
            return rewardName;
        }

        public void setRewardName(String rewardName) {
            this.rewardName = rewardName;
        }

        public String getRewardExplain() {
            return rewardExplain;
        }

        public void setRewardExplain(String rewardExplain) {
            this.rewardExplain = rewardExplain;
        }
    }
}
