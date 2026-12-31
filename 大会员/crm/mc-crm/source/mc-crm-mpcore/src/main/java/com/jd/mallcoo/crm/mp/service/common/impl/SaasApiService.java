package com.jd.mallcoo.crm.mp.service.common.impl;

import com.jd.mallcoo.crm.mp.client.UserCenterApi;
import com.jd.mallcoo.crm.mp.client.model.usercenter.ChangeMobileRequest;
import com.jd.mallcoo.crm.mp.service.common.ApiService;
import com.jd.mallcoo.crm.usercenter.contract.ChangeMobileUserCenterRequest;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import org.springframework.beans.factory.annotation.Autowired;

/**
 * crm3.0 Saas版调用用户中心接口服务
 *
 * @author yuanchengman
 * @date 2021-08-03
 */
public class SaasApiService implements ApiService {

    @Autowired
    private UserCenterApi userCenterApi;

    @Override
    public BizResult changeMpMobile(Long groupId, Long projectId, ChangeMobileRequest request) {
        ChangeMobileUserCenterRequest userCenterRequest = new ChangeMobileUserCenterRequest();
        userCenterRequest.setProjectId(request.getProjectId());
        userCenterRequest.setUserId(request.getUserId());
        userCenterRequest.setNewMobile(request.getNewMobile());
        userCenterRequest.setOldMobile(request.getOldMobile());
        userCenterRequest.setRemark(request.getRemark());
        userCenterRequest.setUpdatorId(request.getUpdatorId());
        userCenterRequest.setUpdator(request.getUpdator());

        ResultVO resultVO = userCenterApi.changeUserMobile(userCenterRequest);

        return resultVO.code == 1 ? new BizResult() : new BizResult(resultVO.code, resultVO.msg);
    }
}
