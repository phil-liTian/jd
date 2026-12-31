package com.jd.mallcoo.custom.core.service.custom;

import com.fasterxml.jackson.databind.JsonNode;
import com.fasterxml.jackson.databind.ObjectMapper;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import com.jd.mallcoo.custom.core.client.thirdapi.ThirdApi;
import com.jd.mallcoo.custom.core.client.thirdapi.request.AnyRequest;
import com.jd.mallcoo.custom.core.service.ServiceBase;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jdd.mallcoo.user.login.LoginUtil;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.util.Arrays;

/**
 * @author liuxiaoqing45
 * @date 2024-12-04
 */
@Service
public class LCGService extends ServiceBase {

    @Autowired
    private ThirdApi thirdApi;

    /**
     * 取会员消费、升级信息
     * @return
     */
    public BizResult getUpConditionInfo(BaseMallIDRequest request) {
        try {
            var userRes=getCurrUser(new BaseUserIdRequest(LoginUtil.getUserId(),request.getMallID()));
            var resp = thirdApi.AnyMallCard(new AnyRequest() {{
                setMallID(request.getMallID());
                setMethod("GetUpConditionInfo");
                setArgs(Arrays.asList(userRes.getMobile()));
            }});
            resp.success();
            ObjectMapper objectMapper = new ObjectMapper();
            JsonNode rootNode = objectMapper.readTree(resp.getData());
            return new BizResult(rootNode);
        }catch (Exception ex){
            return new BizResult(0,"处理数据异常");
        }

    }
}
