package com.jd.mallcoo.custom.contract.dto.hebwfj;

public class UpgradeResponse {
    private Double todayConsumeAmount;
    private Double toNextLevelNeedDayConsumeAmount;
    private Double remainCurrentLevelNeedGrowth;
    private Double nextLevelNeedsGrowth;
    private Double yearGrowth;
    private MemberInfo memberInfo;

    public Double getTodayConsumeAmount() {
        return todayConsumeAmount;
    }

    public void setTodayConsumeAmount(Double todayConsumeAmount) {
        this.todayConsumeAmount = todayConsumeAmount;
    }

    public Double getToNextLevelNeedDayConsumeAmount() {
        return toNextLevelNeedDayConsumeAmount;
    }

    public void setToNextLevelNeedDayConsumeAmount(Double toNextLevelNeedDayConsumeAmount) {
        this.toNextLevelNeedDayConsumeAmount = toNextLevelNeedDayConsumeAmount;
    }

    public Double getRemainCurrentLevelNeedGrowth() {
        return remainCurrentLevelNeedGrowth;
    }

    public void setRemainCurrentLevelNeedGrowth(Double remainCurrentLevelNeedGrowth) {
        this.remainCurrentLevelNeedGrowth = remainCurrentLevelNeedGrowth;
    }

    public Double getNextLevelNeedsGrowth() {
        return nextLevelNeedsGrowth;
    }

    public void setNextLevelNeedsGrowth(Double nextLevelNeedsGrowth) {
        this.nextLevelNeedsGrowth = nextLevelNeedsGrowth;
    }

    public Double getYearGrowth() {
        return yearGrowth;
    }

    public void setYearGrowth(Double yearGrowth) {
        this.yearGrowth = yearGrowth;
    }

    public MemberInfo getMemberInfo() {
        return memberInfo;
    }

    public void setMemberInfo(MemberInfo memberInfo) {
        this.memberInfo = memberInfo;
    }

    public static class MemberInfo {
        private String idNo;
        private String birthday;
        private String regTime;
        private String status;
        private String memID;
        private String statusMsg;
        private String mallID;
        private String cardNo;
        private String amount;
        private String curBonus;
        private String level;
        private String totalBonus;
        private String address;
        private String email;
        private String name;
        private String levelName;
        private String gender;
        private String memNo;
        private String qq;
        private String mobile;
        private String mallName;

        public String getIdNo() {
            return idNo;
        }

        public void setIdNo(String idNo) {
            this.idNo = idNo;
        }

        public String getBirthday() {
            return birthday;
        }

        public void setBirthday(String birthday) {
            this.birthday = birthday;
        }

        public String getRegTime() {
            return regTime;
        }

        public void setRegTime(String regTime) {
            this.regTime = regTime;
        }

        public String getStatus() {
            return status;
        }

        public void setStatus(String status) {
            this.status = status;
        }

        public String getMemID() {
            return memID;
        }

        public void setMemID(String memID) {
            this.memID = memID;
        }

        public String getStatusMsg() {
            return statusMsg;
        }

        public void setStatusMsg(String statusMsg) {
            this.statusMsg = statusMsg;
        }

        public String getMallID() {
            return mallID;
        }

        public void setMallID(String mallID) {
            this.mallID = mallID;
        }

        public String getCardNo() {
            return cardNo;
        }

        public void setCardNo(String cardNo) {
            this.cardNo = cardNo;
        }

        public String getAmount() {
            return amount;
        }

        public void setAmount(String amount) {
            this.amount = amount;
        }

        public String getCurBonus() {
            return curBonus;
        }

        public void setCurBonus(String curBonus) {
            this.curBonus = curBonus;
        }

        public String getLevel() {
            return level;
        }

        public void setLevel(String level) {
            this.level = level;
        }

        public String getTotalBonus() {
            return totalBonus;
        }

        public void setTotalBonus(String totalBonus) {
            this.totalBonus = totalBonus;
        }

        public String getAddress() {
            return address;
        }

        public void setAddress(String address) {
            this.address = address;
        }

        public String getEmail() {
            return email;
        }

        public void setEmail(String email) {
            this.email = email;
        }

        public String getName() {
            return name;
        }

        public void setName(String name) {
            this.name = name;
        }

        public String getLevelName() {
            return levelName;
        }

        public void setLevelName(String levelName) {
            this.levelName = levelName;
        }

        public String getGender() {
            return gender;
        }

        public void setGender(String gender) {
            this.gender = gender;
        }

        public String getMemNo() {
            return memNo;
        }

        public void setMemNo(String memNo) {
            this.memNo = memNo;
        }

        public String getQq() {
            return qq;
        }

        public void setQq(String qq) {
            this.qq = qq;
        }

        public String getMobile() {
            return mobile;
        }

        public void setMobile(String mobile) {
            this.mobile = mobile;
        }

        public String getMallName() {
            return mallName;
        }

        public void setMallName(String mallName) {
            this.mallName = mallName;
        }
    }

}
