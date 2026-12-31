package com.jdd.mallcoo.crm.risk.control.service.common.impl;

import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import com.jdd.mallcoo.crm.risk.control.client.CrmV3Api;
import com.jdd.mallcoo.crm.risk.control.client.vo.v3.UserBlackWhiteRequest;
import com.jdd.mallcoo.crm.risk.control.service.common.UserDataService;
import com.jdd.mallcoo.risk.control.common.utils.ResultVOUtil;
import org.springframework.beans.factory.annotation.Autowired;

/**
 * crm 3.0
 *
 * @author yuanchengman
 * @date 2020-12-11
 */
public class UserDataServiceV3Impl implements UserDataService {
    @Autowired
    private CrmV3Api crmV3Api;

    @Override
    public boolean updateUserBlackWhite(Long userId, Long projectId, Integer blackWhite) {
        UserBlackWhiteRequest request = new UserBlackWhiteRequest();
        request.setUserId(userId);
        request.setBlackWhite(blackWhite);

        ResultVO<BizResult> resultVO = crmV3Api.updateUserBlackWhite(request);

        ResultVOUtil.checkResultVO(resultVO);

        return true;
    }
}
