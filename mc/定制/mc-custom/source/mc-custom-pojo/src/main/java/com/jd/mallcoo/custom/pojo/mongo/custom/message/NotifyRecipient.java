package com.jd.mallcoo.custom.pojo.mongo.custom.message;

/**
 * @author : penghaiqing3
 * @date : 2024/6/6 13:43
 * @desc : 通知对象
 */
public class NotifyRecipient {

    /**
     * id
     */
    private String nrId;

    /**
     * 客户经理ID
     */
    private Long managerId;

    /**
     * 客户经理账户
     */
    private String managerAccount;

    /**
     * 客户经理姓名
     */
    private String managerName;

    /**
     * 手机号
     */
    private String managerMobile;

    /**
     * 企微账户ID
     */
    private String weComId;

    /**
     * 企微账户
     */
    private String weComAccount;

    /**
     * 企微账户姓名
     */
    private String weComName;

    public String getNrId() {
        return nrId;
    }

    public void setNrId(String nrId) {
        this.nrId = nrId;
    }

    public Long getManagerId() {
        return managerId;
    }

    public void setManagerId(Long managerId) {
        this.managerId = managerId;
    }

    public String getManagerAccount() {
        return managerAccount;
    }

    public void setManagerAccount(String managerAccount) {
        this.managerAccount = managerAccount;
    }

    public String getManagerName() {
        return managerName;
    }

    public void setManagerName(String managerName) {
        this.managerName = managerName;
    }

    public String getManagerMobile() {
        return managerMobile;
    }

    public void setManagerMobile(String managerMobile) {
        this.managerMobile = managerMobile;
    }

    public String getWeComId() {
        return weComId;
    }

    public void setWeComId(String weComId) {
        this.weComId = weComId;
    }

    public String getWeComAccount() {
        return weComAccount;
    }

    public void setWeComAccount(String weComAccount) {
        this.weComAccount = weComAccount;
    }

    public String getWeComName() {
        return weComName;
    }

    public void setWeComName(String weComName) {
        this.weComName = weComName;
    }
}
