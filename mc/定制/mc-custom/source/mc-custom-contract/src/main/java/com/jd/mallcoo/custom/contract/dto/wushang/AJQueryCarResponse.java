package com.jd.mallcoo.custom.contract.dto.wushang;

import java.util.List;

public class AJQueryCarResponse {
    private String strCustomerNo;
    private String strOutNo;
    private String strGrade;
    private List<CarNos> carNos;
    private boolean isCanBindSecCarNo;

    public String getStrCustomerNo() {
        return strCustomerNo;
    }

    public void setStrCustomerNo(String strCustomerNo) {
        this.strCustomerNo = strCustomerNo;
    }

    public String getStrOutNo() {
        return strOutNo;
    }

    public void setStrOutNo(String strOutNo) {
        this.strOutNo = strOutNo;
    }

    public String getStrGrade() {
        return strGrade;
    }

    public void setStrGrade(String strGrade) {
        this.strGrade = strGrade;
    }

    public List<CarNos> getCarNos() {
        return carNos;
    }

    public void setCarNos(List<CarNos> carNos) {
        this.carNos = carNos;
    }

    public boolean getIsCanBindSecCarNo() {
        return isCanBindSecCarNo;
    }

    public void setCanBindSecCarNo(boolean isCanBindSecCarNo) {
        this.isCanBindSecCarNo = isCanBindSecCarNo;
    }

    public boolean getCanBindSecCarNo() {
        return isCanBindSecCarNo;
    }
}
