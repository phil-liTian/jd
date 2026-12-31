package com.jd.mallcoo.custom.mp.contract.dto.message;

import io.swagger.annotations.ApiModelProperty;
import lombok.Data;

/**
 * @author : penghaiqing3
 * @date : 2024/6/6 16:25
 * @desc : 文件描述
 */
public class AccountManagerDto {
    /**
     * 客户经理ID
     */
    @ApiModelProperty(value = "客户经理ID")
    private Long managerId;

    /**
     * 客户经理账户
     */
    @ApiModelProperty(value = "客户经理账户")
    private String managerAccount;

    /**
     * 客户经理姓名
     */
    @ApiModelProperty(value = "客户经理姓名")
    private String managerName;

    /**
     * 手机号
     */
    @ApiModelProperty(value = "手机号")
    private String managerMobile;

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
}
