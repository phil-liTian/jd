package com.jd.mallcoo.custom.contract.dto.taikoo;

import java.util.List;

/**
 * @Author penghaiqing3
 * @Date 2025/7/11 14:59
 * @Desc TODO
 */
public class ContractsModel {

    private List<String> mobiles;
    private List<String> emails;

    public List<String> getMobiles() {
        return mobiles;
    }

    public void setMobiles(List<String> mobiles) {
        this.mobiles = mobiles;
    }

    public List<String> getEmails() {
        return emails;
    }

    public void setEmails(List<String> emails) {
        this.emails = emails;
    }
}
