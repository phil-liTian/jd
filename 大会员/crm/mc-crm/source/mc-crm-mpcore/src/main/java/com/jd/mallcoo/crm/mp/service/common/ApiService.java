package com.jd.mallcoo.crm.mp.service.common;

import com.jd.mallcoo.crm.mp.client.model.usercenter.ChangeMobileRequest;
import com.jd.mallcoo.rpc.rest.entity.BizResult;

/**
 * 修改crm相关数据时调用的接口服务，分为local和saas
 *
 * @author yuanchengman
 * @date 2021-08-03
 */
public interface ApiService {
    /**
     * 修改手机号
     */
    BizResult changeMpMobile(Long groupId, Long projectId, ChangeMobileRequest request);
}
