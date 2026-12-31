package com.jd.mallcoo.custom.contract.dto.comm;

import com.jd.mallcoo.custom.contract.base.ICustomValidate;
import org.apache.commons.lang3.StringUtils;

/**
 * @Author penghaiqing3
 * @Date 2024/12/26 20:20
 * @Desc
 */
public class PersonalAuthRequest implements ICustomValidate {
    /**
     * 用户名
     */
    private String userName;

    /**
     * 身份证号
     */
    private String idCard;

    /**
     * 证件类型（1:身份证）
     */
    private int idType = 1;

    /**
     * 来源业务ID
     */
    private String appId;

    public String getUserName() {
        return userName;
    }

    public void setUserName(String userName) {
        this.userName = userName;
    }

    public String getIdCard() {
        return idCard;
    }

    public void setIdCard(String idCard) {
        this.idCard = idCard;
    }

    public int getIdType() {
        return idType;
    }

    public void setIdType(int idType) {
        this.idType = idType;
    }

    public String getAppId() {
        return appId;
    }

    public void setAppId(String appId) {
        this.appId = appId;
    }

    @Override
    public String validate() {
        if(StringUtils.isBlank(this.userName)){
            return "用户名不能为空";
        }
        if(StringUtils.isBlank(this.idCard))
        {
            return "身份证号不能为空";
        }
        if(StringUtils.isBlank(this.appId))
        {
            return "来源应用id不能为空";
        }
        return "";
    }
}
