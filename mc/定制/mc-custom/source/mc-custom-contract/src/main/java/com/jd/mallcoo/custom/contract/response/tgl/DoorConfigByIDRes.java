package com.jd.mallcoo.custom.contract.response.tgl;

import io.swagger.annotations.ApiModelProperty;

import java.util.List;

public class DoorConfigByIDRes {


    @ApiModelProperty(value = "门名称")
    private String doorName;

    @ApiModelProperty(value = "门ID")
    private String doorID;

    @ApiModelProperty(value = "等级规则")
    private List<VIPDoorCardRule> cardRules;

    public String getDoorName() {
        return doorName;
    }

    public void setDoorName(String doorName) {
        this.doorName = doorName;
    }

    public String getDoorID() {
        return doorID;
    }

    public void setDoorID(String doorID) {
        this.doorID = doorID;
    }

    public List<VIPDoorCardRule> getCardRules() {
        return cardRules;
    }

    public void setCardRules(List<VIPDoorCardRule> cardRules) {
        this.cardRules = cardRules;
    }

    public static class VIPDoorCardRule {

        @ApiModelProperty(value = "卡ID")
        private long cardID;

        @ApiModelProperty(value = "卡名称")
        private String cardTitle;

        @ApiModelProperty(value = "卡等级")
        private Integer cardLevel;

        @ApiModelProperty(value = "使用积分")
        private int bonus;

        @ApiModelProperty(value = "是否支持当前卡级")
        private boolean hasSelect;

        public long getCardID() {
            return cardID;
        }

        public void setCardID(long cardID) {
            this.cardID = cardID;
        }

        public String getCardTitle() {
            return cardTitle;
        }

        public void setCardTitle(String cardTitle) {
            this.cardTitle = cardTitle;
        }

        public Integer getCardLevel() {
            return cardLevel;
        }

        public void setCardLevel(Integer cardLevel) {
            this.cardLevel = cardLevel;
        }

        public int getBonus() {
            return bonus;
        }

        public void setBonus(int bonus) {
            this.bonus = bonus;
        }

        public boolean isHasSelect() {
            return hasSelect;
        }

        public void setHasSelect(boolean hasSelect) {
            this.hasSelect = hasSelect;
        }
    }
}
