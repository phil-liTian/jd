package com.jd.mallcoo.open.contract.service.dto;

import java.util.List;

/**
 * @author zhangzhiheng19
 */
public class AppNotifySimDTO {

    /**
     * 应用id集合
     */
    private List<String> appIdList;

    public List<String> getAppIdList() {
        return this.appIdList;
    }

    public void setAppIdList(List<String> appIdList) {
        this.appIdList = appIdList;
    }
}
