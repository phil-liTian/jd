package com.jd.mallcoo.custom.mp.contract.response.xtd3;

import java.util.List;

public class Xtd3CardLevelBgResponse {

    private List<CardLevelBgItem> list;

    public List<CardLevelBgItem> getList() { return list; }
    public void setList(List<CardLevelBgItem> list) { this.list = list; }

    public static class CardLevelBgItem {
        /** 卡级编码 */
        private String cardLevelID;
        /** 卡级名称（来自会员体系，便于展示） */
        private String cardLevelName;
        private String backgroundImage;

        public String getCardLevelID() { return cardLevelID; }
        public void setCardLevelID(String cardLevelID) { this.cardLevelID = cardLevelID; }
        public String getCardLevelName() { return cardLevelName; }
        public void setCardLevelName(String cardLevelName) { this.cardLevelName = cardLevelName; }
        public String getBackgroundImage() { return backgroundImage; }
        public void setBackgroundImage(String backgroundImage) { this.backgroundImage = backgroundImage; }
    }
}
