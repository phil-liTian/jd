package com.jd.mallcoo.tuan.api.core.service;

import com.jd.mallcoo.tuan.api.core.repository.redis.UserRiskRepository;
import com.jd.mallcoo.tuan.common.enums.CodeEnum;
import com.jd.mallcoo.tuan.common.enums.UserRiskLevel;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.time.Duration;

@Service
public class UserRiskService {

    @Autowired
    private UserRiskRepository userRiskRepository;

    public boolean checkUserRisk(long mallId, long userId, UserRiskLevel userRiskLevel) {
        return userRiskRepository.checkUserRisk(mallId, userId, userRiskLevel);
    }

    /**
     * 分析返回数据，目前只有一个目的，就是添加黑名单
     */
    public void analysisResponse(long mallId, long userId, int code) {
        if (code == CodeEnum.TuanNotStarted.getCode()) {
            userRiskRepository.setUserRisk(mallId, userId, Duration.ofSeconds(600), UserRiskLevel.Four);
        }
    }
}
