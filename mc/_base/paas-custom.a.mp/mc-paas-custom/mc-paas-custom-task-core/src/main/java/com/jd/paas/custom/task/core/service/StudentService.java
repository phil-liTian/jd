package com.jd.paas.custom.task.core.service;

import com.jd.paas.custom.pojo.mongo.student.VerifyPageSetting;
import com.jd.paas.custom.task.core.dto.OpenCardNotifyDto;
import com.jd.paas.custom.task.core.repository.mongo.StudentVerifyRecordRepository;
import com.jd.paas.custom.task.core.repository.mongo.VerifyPageSettingRepository;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.cache.CacheManager;
import org.springframework.stereotype.Service;

/**
 * @Author penghaiqing3
 * @Date 2025/3/11 16:20
 * @Desc 学生服务
 */
@Service
public class StudentService {
    @Autowired
    private StudentVerifyRecordRepository studentVerifyRecordRepository;
    @Autowired
    private VerifyPageSettingRepository verifyPageSettingRepository;
    @Autowired
    private CacheManager cacheManager;

    private static final String CACHE_NAME = "StudentVerify";

    public void updateMemberInfo(OpenCardNotifyDto openCardNotify) {
        // 尝试从缓存中获取数据
        Boolean needVerify = cacheManager.getCache(CACHE_NAME).get(openCardNotify.getMallID(), Boolean.class);
        if(needVerify == null)
        {
            VerifyPageSetting verifyPageSetting = verifyPageSettingRepository.queryByMallId(openCardNotify.getMallID());
            needVerify = verifyPageSetting == null ? Boolean.FALSE : Boolean.TRUE;
            // 更新认证信息
            cacheManager.getCache(CACHE_NAME).put(openCardNotify.getMallID(), needVerify);
        }
        if (needVerify.booleanValue() == false) {
            return;
        }
        studentVerifyRecordRepository.updateMembersInfo(openCardNotify);
    }
}
