package com.jd.mallcoo.custom.mp.contract.dto.message;

import io.swagger.annotations.ApiModelProperty;

/**
 * @author : penghaiqing3
 * @date : 2024/6/6 16:32
 * @desc : 文件描述
 */
public class WeComAccountDto {
    /**
     * 企微账户ID
     */
    @ApiModelProperty(value = "企微账户ID")
    private String weComId;

    /**
     * 企微账户
     */
    @ApiModelProperty(value = "企微账户")
    private String weComAccount;

    /**
     * 企微账户姓名
     */
    @ApiModelProperty(value = "企微账户姓名")
    private String weComName;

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
