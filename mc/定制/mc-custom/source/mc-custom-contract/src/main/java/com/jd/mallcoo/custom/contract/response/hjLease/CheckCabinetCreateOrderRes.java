package com.jd.mallcoo.custom.contract.response.hjLease;

public class CheckCabinetCreateOrderRes {

    //true： 当前设备可以创建订单； false: 当前设备无法创建订单
    private Boolean resultStatus;
    //无法创建订单原因 ，如果可以创建 ，此字段为空
    private String failReason;

    public Boolean getResultStatus() {
        return resultStatus;
    }

    public void setResultStatus(Boolean resultStatus) {
        this.resultStatus = resultStatus;
    }

    public String getFailReason() {
        return failReason;
    }

    public void setFailReason(String failReason) {
        this.failReason = failReason;
    }
}
