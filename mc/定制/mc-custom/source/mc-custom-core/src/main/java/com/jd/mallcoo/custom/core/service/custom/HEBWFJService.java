package com.jd.mallcoo.custom.core.service.custom;

import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import com.jd.mallcoo.custom.contract.dto.hebwfj.UpgradeResponse;
import com.jd.mallcoo.custom.core.client.thirdapi.ThirdApi;
import com.jd.mallcoo.custom.core.client.thirdapi.request.AnyRequest;
import com.jd.mallcoo.custom.core.service.ServiceBase;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.util.ArrayList;

/**
 * 哈尔滨王府井服务
 */
@Service
public class HEBWFJService extends ServiceBase {
    @Autowired
    private ThirdApi thirdApi;

    public UpgradeResponse getupgrade(BaseUserIdRequest request) {
        var mallcard = getCurrUserCard(request);
        var resp = thirdApi.AnyMallCard(new AnyRequest() {{
            setMallID(request.getMallID());
            setMethod("upgrade.info");
            setArgs(new ArrayList<>() {{
                add(mallcard.getMobile());
            }});
        }});
        if (resp.getCode() == 1) {
            return resp.getFormatData(UpgradeResponse.class);
        } else {
            throw new BizException(resp.getCode(), resp.getMessage());
        }
    }
}
