package com.jd.mallcoo.custom.mp.contract.dto.yidigang;

public class DeleteCarInfoRequest {
    private String carinfoId;
    private String operatorId;
    private String operatorLogin;

    public String getCarinfoId() {
        return carinfoId;
    }

    public void setCarinfoId(String carinfoId) {
        this.carinfoId = carinfoId;
    }

    public String getOperatorId() {
        return operatorId;
    }

    public void setOperatorId(String operatorId) {
        this.operatorId = operatorId;
    }

    public String getOperatorLogin() {
        return operatorLogin;
    }

    public void setOperatorLogin(String operatorLogin) {
        this.operatorLogin = operatorLogin;
    }
}
