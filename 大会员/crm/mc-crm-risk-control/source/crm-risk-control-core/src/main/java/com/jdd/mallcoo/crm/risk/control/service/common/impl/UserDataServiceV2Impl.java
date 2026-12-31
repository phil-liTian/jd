package com.jdd.mallcoo.crm.risk.control.service.common.impl;

import com.jdd.mallcoo.crm.risk.control.client.CrmV2Api;
import com.jdd.mallcoo.crm.risk.control.client.vo.v2.UserBlackWhite2Request;
import com.jdd.mallcoo.crm.risk.control.service.common.UserDataService;
import com.jdd.mallcoo.risk.control.common.utils.CrmV2ResultUtil;
import com.jdd.mallcoo.risk.control.common.vo.CrmV2Result;
import org.springframework.beans.factory.annotation.Autowired;

/**
 * crm 2.0
 *
 * @author yuanchengman
 * @date 2020-12-11
 */
public class UserDataServiceV2Impl implements UserDataService {

    @Autowired
    private CrmV2Api crmV2Api;

    @Override
    public boolean updateUserBlackWhite(Long userId, Long projectId, Integer blackWhite) {
        UserBlackWhite2Request request = new UserBlackWhite2Request();
        request.setProjectId(projectId);
        request.setUserId(userId);
        request.setUserAccessType(blackWhite);

        CrmV2Result result = crmV2Api.updateUserBlackWhite(request);
        CrmV2ResultUtil.checkResultVOT(result);
        return true;
    }
}
