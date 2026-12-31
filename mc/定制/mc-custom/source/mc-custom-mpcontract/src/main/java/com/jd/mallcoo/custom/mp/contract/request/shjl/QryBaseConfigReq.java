package com.jd.mallcoo.custom.mp.contract.request.shjl;

import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;

/**
 * @Autor： ygm
 * @date： 2022/2/24
 * @description：
 */
public class QryBaseConfigReq extends BaseMallIDRequest {

    @Override
    public String validate() {
        if (getMallID() == null) {
            throw new BizException(-1, "商场ID不能为空");
        }
        return null;
    }
}
