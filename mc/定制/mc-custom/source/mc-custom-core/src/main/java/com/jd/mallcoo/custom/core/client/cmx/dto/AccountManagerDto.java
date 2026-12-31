package com.jd.mallcoo.custom.core.client.cmx.dto;

/**
 * @author : penghaiqing3
 * @date : 2024/6/14 11:12
 * @desc : 文件描述
 */
public class AccountManagerDto {
    /**
     * 客户经理账号ID
     */
    private Long CmsUserID;
    /**
     * 客户经理账号
     */
    private String ManagerName;
    /**
     * 真实姓名
     */
    private String ManagerRealName;


    public Long getCmsUserID() {
        return CmsUserID;
    }

    public void setCmsUserID(Long cmsUserID) {
        CmsUserID = cmsUserID;
    }

    public String getManagerName() {
        return ManagerName;
    }

    public void setManagerName(String managerName) {
        ManagerName = managerName;
    }

    public String getManagerRealName() {
        return ManagerRealName;
    }

    public void setManagerRealName(String managerRealName) {
        ManagerRealName = managerRealName;
    }
}
