package com.jd.mallcoo.open.core.mp.mongo.open.service;

import com.jd.mallcoo.open.repository.open.ApiEnumRepository;
import com.jd.mallcoo.open.model.mongo.open.entity.ApiEnum;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.util.List;

@Service
public class ApiEnumService {

    @Autowired
    private ApiEnumRepository apiEnumRepository;

    /**
     * 查询接口参数枚举
     */
    public List<ApiEnum> getApiEnumByRefConfigID(Long refConfigID){

        return apiEnumRepository.findListByRefConfigId(refConfigID);
    }
}
