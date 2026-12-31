package com.jd.mallcoo.custom.contract.response.xtd3;

import java.util.List;

/**
 * 新天地V3 卡级全局背景配置响应（C 端）
 */
public class Xtd3CardLevelBgConfigResponse {

    /** 各卡级背景图列表 */
    private List<CardLevelBgItem> items;

    public List<CardLevelBgItem> getItems() { return items; }
    public void setItems(List<CardLevelBgItem> items) { this.items = items; }

    public static class CardLevelBgItem {
        /** 卡级编码（MemberCardConfigModel.code） */
        private String cardLevelID;
        /** 卡级名称 */
        private String cardLevelName;
        /** 背景图地址 */
        private String backgroundImage;

        public String getCardLevelID() { return cardLevelID; }
        public void setCardLevelID(String cardLevelID) { this.cardLevelID = cardLevelID; }
        public String getCardLevelName() { return cardLevelName; }
        public void setCardLevelName(String cardLevelName) { this.cardLevelName = cardLevelName; }
        public String getBackgroundImage() { return backgroundImage; }
        public void setBackgroundImage(String backgroundImage) { this.backgroundImage = backgroundImage; }
    }
}
