package com.jd.mallcoo.open.core.mongo.open.service;

import com.jd.mallcoo.open.repository.open.ApiNotifyRepository;
import com.jd.mallcoo.open.model.mongo.open.entity.ApiNotify;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

/**
 * @author zhangzhiheng19
 */
@Service
public class ApiNotifyService {

    @Autowired
    private ApiNotifyRepository apiNotifyRepository;

    /**
     * 根据名称查询已上线的通知配置
     *
     * @param code
     * @return
     */
    public ApiNotify getApiNotify(String code) {

        return apiNotifyRepository.getByCode(code);
    }
}
