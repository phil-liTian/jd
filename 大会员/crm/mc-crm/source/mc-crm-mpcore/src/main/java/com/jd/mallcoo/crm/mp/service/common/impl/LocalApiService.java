package com.jd.mallcoo.crm.mp.service.common.impl;

import com.jd.mallcoo.crm.mp.client.OpenApi;
import com.jd.mallcoo.crm.mp.client.model.usercenter.ChangeMobileRequest;
import com.jd.mallcoo.crm.mp.client.model.usercenter.ChangeMobileV2Request;
import com.jd.mallcoo.crm.mp.service.common.ApiService;
import com.jd.mallcoo.crm.openapi.contract.OpenApiResult;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.springframework.beans.factory.annotation.Autowired;

/**
 * @author yuanchengman
 * @date 2021-08-03
 */
public class LocalApiService implements ApiService {
    @Autowired
    private OpenApi openApi;

    @Override
    public BizResult changeMpMobile(Long groupId, Long projectId, ChangeMobileRequest request) {
        ChangeMobileV2Request requestV2 = new ChangeMobileV2Request();
        requestV2.setUserId(request.getUserId());
        requestV2.setNewMobile(request.getNewMobile());
        requestV2.setOldMobile(request.getOldMobile());
        requestV2.setRemark(request.getRemark());
        requestV2.setUpdatorId(request.getUpdatorId());
        requestV2.setUpdator(request.getUpdator());

        OpenApiResult result = openApi.changeMpMobile(groupId, projectId, requestV2);
        return result.success() ? new BizResult() : new BizResult(result.getCode(), result.getMessage());
    }
}
