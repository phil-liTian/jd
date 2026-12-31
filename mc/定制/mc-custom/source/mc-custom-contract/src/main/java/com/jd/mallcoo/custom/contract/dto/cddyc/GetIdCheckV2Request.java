package com.jd.mallcoo.custom.contract.dto.cddyc;

import cn.hutool.core.util.StrUtil;
import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;

public class GetIdCheckV2Request extends BaseUserIdRequest {
    private String name;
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
        if (StrUtil.isEmpty(name)) {
            return "姓名不能为空";
        }
        if (StrUtil.isEmpty(idCard)) {
            return "身份证号不能为空";
        }
        return super.validate();
    }
}
