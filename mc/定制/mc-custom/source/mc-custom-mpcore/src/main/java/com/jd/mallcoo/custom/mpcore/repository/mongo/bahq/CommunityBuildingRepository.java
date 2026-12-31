package com.jd.mallcoo.custom.mpcore.repository.mongo.bahq;

import com.jd.mallcoo.custom.common.enums.BizStatusEnum;
import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.bahq.CommunityBuilding;
import com.jd.mallcoo.custom.pojo.mongo.custom.cddyc.DYCGiftPackage;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.LiteAppComment.AppCommentLabel;
import com.mongodb.client.result.UpdateResult;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.util.List;

@Repository
public class CommunityBuildingRepository extends BaseRepository<CommunityBuilding> {

    /**
     * 根据商场ID查询所有小区楼栋信息
     * @param mallId 商场ID
     * @return 小区楼栋信息列表
     */
    public List<CommunityBuilding> findByMallId(Long mallId) {
        Criteria criteria = Criteria.where("MallID").is(mallId);
        criteria.and("IsDel").is(false);
        Query query = new Query(criteria);
        return mongoTemplate.find(query, CommunityBuilding.class);
    }

    /**
     * 根据商场ID删除所有小区楼栋信息
     * @param mallId 商场ID
     */
    public long deleteByMallId(Long mallId) {
        Criteria criteria = Criteria.where("MallID").is(mallId);
        Query query = new Query(criteria);

        Update update = new Update();
        update.set("IsDel", Boolean.TRUE);

        UpdateResult upsert = mongoTemplate.updateMulti(query, update, CommunityBuilding.class);
        return upsert.getModifiedCount();
    }

}
