package com.jd.mallcoo.custom.contract.dto.xgll;

import com.jd.mallcoo.custom.contract.base.ICustomValidate;

public class MemberbindStatusChangeRequest implements ICustomValidate {
    private String mallcooCardNo;
    /**
     * 0：表示解绑1：表示绑定
     */
    private Integer status;
    private String xgllCardNo;
    private Long mallID;

    public String getMallcooCardNo() {
        return mallcooCardNo;
    }

    public void setMallcooCardNo(String mallcooCardNo) {
        this.mallcooCardNo = mallcooCardNo;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

    public String getXgllCardNo() {
        return xgllCardNo;
    }

    public void setXgllCardNo(String xgllCardNo) {
        this.xgllCardNo = xgllCardNo;
    }

    @Override
    public String validate() {
        return null;
    }

    public Long getMallID() {
        return mallID;
    }

    public void setMallID(Long mallID) {
        this.mallID = mallID;
    }
}
