package com.jd.mallcoo.custom.mpcore.client.cmx.dto;

/**
 * @author : penghaiqing3
 * @date : 2024/6/14 11:16
 * @desc : 文件描述
 */
public class ManagerItemDto {
    /**
     * 客户经理账号ID
     */
    private Long CmsUserID;
    /**
     * 客户经理账号
     */
    private String ManagerName;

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
}
