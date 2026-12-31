package com.jd.paas.custom.api.core.repository.mongo.spmall.mypage;

import com.jd.paas.custom.api.core.repository.mongo.GrandJoyBaseRepository;
import com.jd.paas.custom.pojo.mongo.mypage.MyPageCustomerService;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;

/**
 * "我的"页客服信息数据访问层
 */
@Repository
public class MyPageCustomerServiceRepository extends GrandJoyBaseRepository<MyPageCustomerService, Long> {

    /**
     * 获取客服信息配置（单例）
     */
    public MyPageCustomerService getCustomerServiceConfig() {
        Criteria criteria = Criteria.where("IsDel").is(false).and("Status").is(1);
        Query query = new Query(criteria);
        MyPageCustomerService config = this.get(query);

        // 如果不存在配置，创建默认配置
        if (config == null) {
            config = new MyPageCustomerService();
            config.setServicePhone("");
            config.setWorkingHours("");
            config.setCreateTime(LocalDateTime.now());
            config.setCreator("system");
            config.setCreatorId(0L);
            config.setStatus(1);
            config.setDel(false);
            config = this.getMongoTemplate().insert(config);
        }

        return config;
    }
}
