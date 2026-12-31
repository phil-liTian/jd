package com.jd.mallcoo.custom.pojo.mongo.custom.taikoo;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.util.List;

@Document(collection = "TaikooLiVIPOpenDoorConfig")
public class TaikooLiVIPOpenDoorConfig extends BaseMallIdEntity {

    /// <summary>
    /// 门名称
    /// </summary>
    @Field(value = "DoorName")
    private String doorName;

    /**
     * 门ID
     */
    @Field(value = "DoorID")
    private String doorID;

    /// <summary>
    /// 等级规则
    /// </summary>
    @Field(value = "CardRules")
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
        /// <summary>
        /// 卡等级
        /// </summary>
        @Field(value = "CardID")
        private long cardID;
        /// <summary>
        /// 卡名称
        /// </summary>
        @Field(value = "CardTitle")
        private String cardTitle;

        @Field(value = "CardLevel")
        private Integer cardLevel;

        /// <summary>
        /// 使用积分
        /// </summary>
        @Field(value = "Bonus")
        private int bonus;

        @Field(value = "HasSelect")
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
