package com.jd.mallcoo.custom.contract.dto.yidigang;

public class QueryCleanupBonusResponse {
    private Double point;
    private String expiredTime;
    private String memberName;
    private String gradeCode;
    private String mobileNo;
    private Double pointSum;

    public Double getPoint() {
        return point;
    }

    public void setPoint(Double point) {
        this.point = point;
    }

    public String getExpiredTime() {
        return expiredTime;
    }

    public void setExpiredTime(String expiredTime) {
        this.expiredTime = expiredTime;
    }

    public String getMemberName() {
        return memberName;
    }

    public void setMemberName(String memberName) {
        this.memberName = memberName;
    }

    public String getGradeCode() {
        return gradeCode;
    }

    public void setGradeCode(String gradeCode) {
        this.gradeCode = gradeCode;
    }

    public String getMobileNo() {
        return mobileNo;
    }

    public void setMobileNo(String mobileNo) {
        this.mobileNo = mobileNo;
    }

    public Double getPointSum() {
        return pointSum;
    }

    public void setPointSum(Double pointSum) {
        this.pointSum = pointSum;
    }
}
