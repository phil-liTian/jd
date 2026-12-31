package com.jd.mallcoo.custom.contract.dto.ifc;

/**
 * @author liuxiaoqing45
 * @date 2025-05-22
 */
public class StafferCardDto {

    /**
     * 是否联名卡
     */
    private boolean hasStafferCard;
    /**
     * 是否认证
     */
    private boolean hasNeedAuth;
    /**
     * 公司名称
     */
    private  String companyName;
    /**
     * 员工编号
     */
    private  long stafferId;
    /**
     *  职工姓名
     */
    private String stafferName;

    public String getStafferName() {
        return stafferName;
    }

    public void setStafferName(String stafferName) {
        this.stafferName = stafferName;
    }

    public long getStafferId() {
        return stafferId;
    }

    public void setStafferId(long stafferId) {
        this.stafferId = stafferId;
    }

    public String getCompanyName() {
        return companyName;
    }

    public void setCompanyName(String companyName) {
        this.companyName = companyName;
    }

    public boolean isHasStafferCard() {
        return hasStafferCard;
    }

    public void setHasStafferCard(boolean hasStafferCard) {
        this.hasStafferCard = hasStafferCard;
    }

    public boolean isHasNeedAuth() {
        return hasNeedAuth;
    }

    public void setHasNeedAuth(boolean hasNeedAuth) {
        this.hasNeedAuth = hasNeedAuth;
    }
}
