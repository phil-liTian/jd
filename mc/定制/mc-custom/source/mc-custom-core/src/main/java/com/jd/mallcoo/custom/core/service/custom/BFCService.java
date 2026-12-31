package com.jd.mallcoo.custom.core.service.custom;

import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.common.utils.BizResultUtil;
import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import com.jd.mallcoo.custom.contract.base.mq.MQCustomUseCouponRequest;
import com.jd.mallcoo.custom.contract.base.mq.MQUseCouponRequest;
import com.jd.mallcoo.custom.contract.dto.bfc.Identity_checkResponse;
import com.jd.mallcoo.custom.core.client.thirdapi.ThirdApi;
import com.jd.mallcoo.custom.core.client.thirdapi.request.AnyRequest;
import com.jd.mallcoo.custom.core.service.ServiceBase;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.util.ArrayList;

@Service
public class BFCService extends ServiceBase {
    @Autowired
    private ThirdApi thirdApi;

    public Boolean isXingxXuanMember(BaseUserIdRequest request) {
        var mallcard = getCurrUserCard(request);
        var resp = thirdApi.AnyMallCard(new AnyRequest() {{
            setArgs(new ArrayList<>() {{
                add(mallcard.getMobile());
            }});
            setMallID(request.getMallID());
            setMethod("identity_check");
        }});
        if(resp.getCode()==1){

            var data = resp.getFormatData(Identity_checkResponse.class);
            if (0 == data.getCode() && data.getSucceed()) {
                return data.getBody().isEMember();
            }
            throw new BizException(0, data.getMessage());
        }
        throw new BizException(0,resp.getMessage());
    }

    /**
     * 券核销事件
     */
    public BizResult useCoupon(MQCustomUseCouponRequest request) {

        if (request.MallID <= 0 || request.UserID <= 0 || request.CouponID <= 0
                || StringUtils.isEmpty(request.VCode)) {
            return BizResultUtil.fail("参数异常");
        }
        if(!StringUtils.isEmpty(request.CustomMallID)){
            boolean isIn = ("|" + request.CustomMallID + "|").contains("|" + request.MallID + "|");
            if(!isIn){
                return BizResultUtil.fail("活动不在当前商场");
            }
        }

        var resp = thirdApi.AnyMallCard(new AnyRequest() {{
            setArgs(new ArrayList<>() {{
                add(request.VCode);
            }});
            setMallID(request.MallID);
            setMethod("RedeemByOutCode");
        }});
        if(resp.getCode()==1){
            return BizResultUtil.success();
        }
        return BizResultUtil.fail(resp.getMessage());
    }

}
