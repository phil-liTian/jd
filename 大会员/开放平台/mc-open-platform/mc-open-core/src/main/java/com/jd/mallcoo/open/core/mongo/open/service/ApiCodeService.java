package com.jd.mallcoo.open.core.mongo.open.service;

import com.jd.mallcoo.open.repository.open.ApiCodeRepository;
import com.jd.mallcoo.open.model.mongo.open.entity.ApiCode;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.util.List;

@Service
public class ApiCodeService {

    @Autowired
    private ApiCodeRepository apiCodeRepository;

    /**
     * 查询返回码列表
     */
    public List<ApiCode> getApiCodeList(Long refConfigId) {

        return apiCodeRepository.findListByRefConfigId(refConfigId);
    }

}
