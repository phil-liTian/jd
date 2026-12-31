package com.jd.mallcoo.invoicecenter.service.core.client.op.dto;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author : penghaiqing3
 * @date : 2023/10/18 14:45
 * @desc : 文件描述
 */
public class InvoiceTitleDynamicDto {
    private boolean isdefault;
    private String logonid;
    private String openbankaccount;
    private String openbankname;
    private String taxregisterno;
    private String titlename;
    private String titletype;
    private String useraddress;
    private String useremail;
    private String userid;
    private String usermobile;
    public void setIsdefault(boolean isdefault) {
        this.isdefault = isdefault;
    }
    public boolean getIsdefault() {
        return isdefault;
    }

    public void setLogonid(String logonid) {
        this.logonid = logonid;
    }
    public String getLogonid() {
        return logonid;
    }

    public void setOpenbankaccount(String openbankaccount) {
        this.openbankaccount = openbankaccount;
    }
    public String getOpenbankaccount() {
        return openbankaccount;
    }

    public void setOpenbankname(String openbankname) {
        this.openbankname = openbankname;
    }
    public String getOpenbankname() {
        return openbankname;
    }

    public void setTaxregisterno(String taxregisterno) {
        this.taxregisterno = taxregisterno;
    }
    public String getTaxregisterno() {
        return taxregisterno;
    }

    public void setTitlename(String titlename) {
        this.titlename = titlename;
    }
    public String getTitlename() {
        return titlename;
    }

    public void setTitletype(String titletype) {
        this.titletype = titletype;
    }
    public String getTitletype() {
        return titletype;
    }

    public void setUseraddress(String useraddress) {
        this.useraddress = useraddress;
    }
    public String getUseraddress() {
        return useraddress;
    }

    public void setUseremail(String useremail) {
        this.useremail = useremail;
    }
    public String getUseremail() {
        return useremail;
    }

    public void setUserid(String userid) {
        this.userid = userid;
    }
    public String getUserid() {
        return userid;
    }

    public void setUsermobile(String usermobile) {
        this.usermobile = usermobile;
    }
    public String getUsermobile() {
        return usermobile;
    }
}
