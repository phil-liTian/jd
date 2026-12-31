package com.jd.mallcoo.invitelease.service.core.client.user.dto;

import java.time.LocalDateTime;
import java.util.List;

/**
 * @author : penghaiqing3
 * @date : 2024/6/3 13:41
 * @desc : 文件描述
 */
public class ModifyVipBonusBatchRequest {

    private List<ModifyVipBonusList> ModifyVipBonusList;

    public List<ModifyVipBonusBatchRequest.ModifyVipBonusList> getModifyVipBonusList() {
        return ModifyVipBonusList;
    }

    public void setModifyVipBonusList(List<ModifyVipBonusBatchRequest.ModifyVipBonusList> modifyVipBonusList) {
        ModifyVipBonusList = modifyVipBonusList;
    }

    public static  class  ModifyVipBonusList{
        private int bonusAction;
        private String refID;
        private double bonus;
        private long userID;
        private long mallID;
        private String reason;
        private LocalDateTime bonusTime;
        private String other;
        private Integer creatorId;
        private String creator;
        public int getBonusAction() {
            return bonusAction;
        }

        public void setBonusAction(int bonusAction) {
            this.bonusAction = bonusAction;
        }

        public String getRefID() {
            return refID;
        }

        public void setRefID(String refID) {
            this.refID = refID;
        }

        public double getBonus() {
            return bonus;
        }

        public void setBonus(double bonus) {
            this.bonus = bonus;
        }

        public long getUserID() {
            return userID;
        }

        public void setUserID(long userID) {
            this.userID = userID;
        }

        public long getMallID() {
            return mallID;
        }

        public void setMallID(long mallID) {
            this.mallID = mallID;
        }

        public String getReason() {
            return reason;
        }

        public void setReason(String reason) {
            this.reason = reason;
        }

        public LocalDateTime getBonusTime() {
            return bonusTime;
        }

        public void setBonusTime(LocalDateTime bonusTime) {
            this.bonusTime = bonusTime;
        }

        public String getOther() {
            return other;
        }

        public void setOther(String other) {
            this.other = other;
        }

        public Integer getCreatorId() {
            return creatorId;
        }

        public void setCreatorId(Integer creatorId) {
            this.creatorId = creatorId;
        }

        public String getCreator() {
            return creator;
        }

        public void setCreator(String creator) {
            this.creator = creator;
        }
    }
}
