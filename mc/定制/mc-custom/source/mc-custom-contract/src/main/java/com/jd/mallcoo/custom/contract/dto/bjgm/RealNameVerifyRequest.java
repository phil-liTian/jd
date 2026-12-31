package com.jd.mallcoo.custom.contract.dto.bjgm;

import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import org.apache.commons.lang3.StringUtils;

/**
 * @Author penghaiqing3
 * @Date 2025/2/7 14:28
 * @Desc 实名认证
 */
public class RealNameVerifyRequest extends BaseUserIdRequest {

    /**
     * 姓名
     */
    private String name;
    /**
     * 身份证号
     */
    private String idCard;

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public String getIdCard() {
        return idCard;
    }

    public void setIdCard(String idCard) {
        this.idCard = idCard;
    }

    @Override
    public String validate() {
        if(StringUtils.isBlank(name))
            return "姓名不能为空";
        if(StringUtils.isBlank(idCard))
            return "身份证不能为空";
        return super.validate();
    }
}
