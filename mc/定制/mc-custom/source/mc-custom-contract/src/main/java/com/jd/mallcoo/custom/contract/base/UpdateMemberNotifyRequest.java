package com.jd.mallcoo.custom.contract.base;

public class UpdateMemberNotifyRequest {
    private Long mallID;
    private Long userID;
    private Boolean isPerfectMustField;
    private Boolean isPerfectAllField;
    private Boolean isFromOpenCard;

    public Long getMallID() {
        return mallID;
    }

    public void setMallID(Long mallID) {
        this.mallID = mallID;
    }

    public Long getUserID() {
        return userID;
    }

    public void setUserID(Long userID) {
        this.userID = userID;
    }

    public Boolean getIsPerfectMustField() {
        return isPerfectMustField;
    }

    public void setIsPerfectMustField(Boolean perfectMustField) {
        isPerfectMustField = perfectMustField;
    }

    public Boolean getIsPerfectAllField() {
        return isPerfectAllField;
    }

    public void setIsPerfectAllField(Boolean perfectAllField) {
        isPerfectAllField = perfectAllField;
    }

    public Boolean getIsFromOpenCard() {
        return isFromOpenCard;
    }

    public void setIsFromOpenCard(Boolean fromOpenCard) {
        isFromOpenCard = fromOpenCard;
    }
}
