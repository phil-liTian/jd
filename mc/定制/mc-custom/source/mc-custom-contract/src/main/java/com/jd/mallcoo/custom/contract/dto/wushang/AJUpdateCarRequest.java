package com.jd.mallcoo.custom.contract.dto.wushang;

import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;

public class AJUpdateCarRequest extends BaseUserIdRequest
{
    private String strType;
    private  String strOriCarNo;
    private  String strNewCarNo;

    public String getStrType() {
        return strType;
    }

    public void setStrType(String strType) {
        this.strType = strType;
    }

    public String getStrOriCarNo() {
        return strOriCarNo;
    }

    public void setStrOriCarNo(String strOriCarNo) {
        this.strOriCarNo = strOriCarNo;
    }

    public String getStrNewCarNo() {
        return strNewCarNo;
    }

    public void setStrNewCarNo(String strNewCarNo) {
        this.strNewCarNo = strNewCarNo;
    }
}
