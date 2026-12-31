package com.jd.mallcoo.custom.core.service.custom;

import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.contract.dto.txssj.platauthreceiptResponse;
import com.jd.mallcoo.custom.core.client.thirdapi.ThirdApi;
import com.jd.mallcoo.custom.core.client.thirdapi.request.AnyRequest;
import com.jd.mallcoo.custom.core.service.ServiceBase;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.util.ArrayList;

@Service
public class TXSSJService extends ServiceBase {

    @Autowired
    private ThirdApi thirdApi;

    public platauthreceiptResponse.platauthreceiptData platauthreceipt(BaseMallIDRequest request) {
        var resp = thirdApi.AnyMallCard(new AnyRequest() {{
            setMallID(request.getMallID());
            setMethod("platauthreceipt");
            setArgs(new ArrayList<>());
        }});
        return resp.getFormatData(platauthreceiptResponse.class).getData();
    }
}
