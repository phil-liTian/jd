package com.jd.mallcoo.custom.mpcore.repository.mongo.metazx;

import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.custom.metazx.MetaZXOldMember;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Repository;

/**
 * @author liuxiaoqing45
 * @date 2024-11-05
 */
@Repository
public class MetaZXOldMemberRepository extends BaseRepository<MetaZXOldMember> {

    /**
     * 判断是否存在
     * @param mallId
     * @param openId
     * @return
     */
    public boolean existByOpenIdAndMallId(long mallId,String openId){
        Criteria criteria = Criteria.where("MallID").is(mallId).and("MiniOpenId").is(openId);
        return  this.exist(criteria);
    }
}
