package com.jd.mallcoo.custom.contract.dto.taikoo;

import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;

/**
 * @Author penghaiqing3
 * @Date 2025/3/20 15:03
 * @Desc TODO
 */
public class ContractMobilesRequest extends BaseMallIDRequest {
    /**
     * 商场code
     */
    private String mallCode;

    public String getMallCode() {
        return mallCode;
    }

    public void setMallCode(String mallCode) {
        this.mallCode = mallCode;
    }
}
