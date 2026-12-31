package com.jd.paas.custom.mp.core.repository.mongo;

import com.jd.paas.custom.pojo.mongo.student.VerifyPageSetting;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import javax.swing.*;

/**
 * @Author penghaiqing3
 * @Date 2025/2/27 14:43
 * @Desc 学生认证页面配置
 */
@Repository
public class VerifyPageSettingRepository extends GrandJoyBaseRepository<VerifyPageSetting, Long> {

    public VerifyPageSetting queryByMallId(Long mallId) {
        Criteria criteria = Criteria.where("mallId").is(mallId);
        return get(new Query(criteria));
    }
}
