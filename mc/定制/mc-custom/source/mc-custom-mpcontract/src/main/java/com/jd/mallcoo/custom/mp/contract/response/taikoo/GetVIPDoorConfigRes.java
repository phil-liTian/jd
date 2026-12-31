package com.jd.mallcoo.custom.mp.contract.response.taikoo;


import com.jd.mallcoo.custom.mp.contract.base.BaseDto;
import io.swagger.annotations.ApiModelProperty;

import java.util.List;

public class GetVIPDoorConfigRes extends BaseDto {

    @ApiModelProperty(value = "门名称")
    private String doorName;

    @ApiModelProperty(value = "门ID")
    private String doorID;

    @ApiModelProperty(value = "等级规则")
    private List<VIPDoorCardRuleDTO> cardRules;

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

    public List<VIPDoorCardRuleDTO> getCardRules() {
        return cardRules;
    }

    public void setCardRules(List<VIPDoorCardRuleDTO> cardRules) {
        this.cardRules = cardRules;
    }

    public static class VIPDoorCardRuleDTO{

        @ApiModelProperty(value = "卡ID")
        private long cardID;

        @ApiModelProperty(value = "卡名称")
        private String cardTitle;

        @ApiModelProperty(value = "卡等级")
        private Integer cardLevel;

        @ApiModelProperty(value = "使用积分")
        private int bonus;

        @ApiModelProperty(value = "HasSelect")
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
