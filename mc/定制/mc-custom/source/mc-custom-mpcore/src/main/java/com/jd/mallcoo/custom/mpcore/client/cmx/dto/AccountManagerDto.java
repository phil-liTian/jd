package com.jd.mallcoo.custom.mpcore.client.cmx.dto;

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
     * 客户经理姓名
     */
    private String RealName;

    /**
     * 客户经理昵称
     */
    private String NickName;

    private String Mobile;

    private String Email;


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

    public String getRealName() {
        return RealName;
    }

    public void setRealName(String realName) {
        RealName = realName;
    }

    public String getNickName() {
        return NickName;
    }

    public void setNickName(String nickName) {
        NickName = nickName;
    }

    public String getMobile() {
        return Mobile;
    }

    public void setMobile(String mobile) {
        Mobile = mobile;
    }

    public String getEmail() {
        return Email;
    }

    public void setEmail(String email) {
        Email = email;
    }
}
