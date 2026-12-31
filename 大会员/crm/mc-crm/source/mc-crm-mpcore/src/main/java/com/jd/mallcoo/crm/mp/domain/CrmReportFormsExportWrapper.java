package com.jd.mallcoo.crm.mp.domain;

import com.jd.mallcoo.crm.pojo.CrmReportFormsExport;

/**
 * @author YUANCHENGMAN
 * @date 2020-10-12
 */
public class CrmReportFormsExportWrapper extends CrmReportFormsExport {
    /**
     * 积分池名称
     */
    private String bonusPoolName;

    /**
     * 会员池名称
     */
    private String memberPoolName;

    public String getMemberPoolName() {
        return memberPoolName;
    }

    public void setMemberPoolName(String memberPoolName) {
        this.memberPoolName = memberPoolName;
    }

    public String getBonusPoolName() {
        return bonusPoolName;
    }

    public void setBonusPoolName(String bonusPoolName) {
        this.bonusPoolName = bonusPoolName;
    }
}
