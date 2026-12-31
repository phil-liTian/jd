package com.jd.mallcoo.custom.core.repository.mongo.tianhuan.xingdong;

import com.jd.mallcoo.custom.core.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.tianhuan.xingdong.XingdongRights;
import org.springframework.data.mongodb.core.FindAndModifyOptions;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

/**
 * @author liuxiaoqing45
 * @date 2026-01-14
 */
@Repository
public class XingdongRightsRepository extends BaseRepository<XingdongRights> {
    /**
     * 扣减库存
     * @param mallId 商场id
     * @param Id 主键id
     * @param usableCount 数量
     * @return 返回值
     */
    public XingdongRights updateUsableCount(long mallId, long Id, long usableCount){
        Criteria criteria=Criteria.where(DBConsts.ID).is(Id).and(DBConsts.MAll_ID).is(mallId).and(DBConsts.IS_DEL).is(false);
        if(usableCount<0){
            criteria=criteria.and("UsableCount").gte(-usableCount);
        }
        Update update = new Update();
        update.inc("UsableCount",usableCount);
        FindAndModifyOptions options=new FindAndModifyOptions();
        options.returnNew(true);
        return mongoTemplate.findAndModify(new Query(criteria),update,options, XingdongRights.class);
    }
}