package com.jd.paas.custom.api.core.repository.mongo.spmall.homepage;

import com.jd.paas.custom.api.core.repository.mongo.GrandJoyBaseRepository;
import com.jd.paas.custom.pojo.mongo.homepage.BannerDurationConfig;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;

/**
 * 轮播图时长配置数据访问层
 */
@Repository
public class BannerDurationConfigRepository extends GrandJoyBaseRepository<BannerDurationConfig, Long> {

    /**
     * 获取轮播图时长配置（单例）
     */
    public BannerDurationConfig getBannerDurationConfig() {
        Criteria criteria = Criteria.where("IsDel").is(false).and("Status").is(1);
        Query query = new Query(criteria);
        BannerDurationConfig config = this.get(query);

        // 如果不存在配置，创建默认配置
        if (config == null) {
            config = new BannerDurationConfig();
            config.setTopBannerDuration(5);
            config.setMiddleBannerDuration(5);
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
