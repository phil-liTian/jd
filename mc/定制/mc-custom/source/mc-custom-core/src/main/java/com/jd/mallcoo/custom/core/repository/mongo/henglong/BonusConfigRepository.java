package com.jd.mallcoo.custom.core.repository.mongo.henglong;

import com.jd.mallcoo.custom.contract.dto.henglong.BonusConfigResponse;
import com.jd.mallcoo.custom.core.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.custom.henglong.BonusConfig;
import com.jd.mallcoo.custom.pojo.mongo.custom.yidigang.GlobalConfig;
import org.springframework.stereotype.Repository;

/**
 * @author liupeng
 * @date 2022/1/7, 0007 16:07
 */
@Repository
public class BonusConfigRepository extends BaseRepository<BonusConfig> {
    public BonusConfig getBonusConfig(long mallid) {
        BonusConfig entity = BonusConfig.CreateEntity(BonusConfig.class);
        entity.setMallid(mallid);
        return queryByMallId(entity);
    }

}
