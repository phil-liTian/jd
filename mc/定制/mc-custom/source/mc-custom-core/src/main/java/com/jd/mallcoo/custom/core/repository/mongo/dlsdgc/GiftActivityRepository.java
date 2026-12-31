package com.jd.mallcoo.custom.core.repository.mongo.dlsdgc;

import com.jd.mallcoo.custom.core.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.custom.dlsdgc.GiftActivity;
import com.jd.mallcoo.custom.pojo.mongo.custom.henglong.BonusConfig;
import org.springframework.stereotype.Repository;

/**
 * @author liupeng
 * @date 2022/1/7, 0007 16:07
 */
@Repository
public class GiftActivityRepository extends BaseRepository<GiftActivity> {
    public GiftActivity getGiftActivity(long aid) {
        GiftActivity entity = GiftActivity.CreateEntity(GiftActivity.class);
        entity.setId(aid);
        return queryById(entity);
    }

}
