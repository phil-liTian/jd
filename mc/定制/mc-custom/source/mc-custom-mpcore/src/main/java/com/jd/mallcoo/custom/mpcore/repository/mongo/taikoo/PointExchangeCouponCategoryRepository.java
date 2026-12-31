package com.jd.mallcoo.custom.mpcore.repository.mongo.taikoo;

import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.taikoo.PointExchangeCouponCategory;
import com.jd.mallcoo.custom.pojo.mongo.custom.taikoo.TglMemberLevelConfig;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.util.List;

/**
 * @Author penghaiqing3
 * @Date 2024/12/30 14:43
 * @Desc 太古里 积分兑券分类配置
 */
@Repository
public class PointExchangeCouponCategoryRepository extends BaseRepository<PointExchangeCouponCategory> {

    public List<PointExchangeCouponCategory> getCategoryListByMallId(Long mallID) {
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(mallID).and(DBConsts.IS_DEL).is(false);
        Query query = new Query(criteria);
        query.with(Sort.by(Sort.Direction.ASC, "weight"));
        return query(query);
    }

    public PointExchangeCouponCategory getCategoryByIdAndMallId(Long mallID, Long id) {
        Criteria criteria = Criteria.where(DBConsts.ID).is(id)
                .and(DBConsts.MAll_ID).is(mallID);
        return queryOne(criteria);
    }

    public void updateChildRelatedMall(long id, boolean relatedMall) {
        Query query = new Query(Criteria.where("parentId").is(id));
        Update update = new Update();
        update.set("relatedMall",relatedMall);
        var up_rel = this.mongoTemplate.updateMulti(query,update,PointExchangeCouponCategory.class);
    }

    public void delChildCategory(long id) {
        Query query = new Query(Criteria.where("parentId").is(id));
        Update update = new Update();
        update.set("IsDel",true);
        var up_rel = this.mongoTemplate.updateMulti(query,update,PointExchangeCouponCategory.class);
    }

    public void changeChildCategoryStatus(long id,int status) {
        Query query = new Query(Criteria.where("parentId").is(id));
        Update update = new Update();
        update.set("BizStatus",status==0?2:1);
        var up_rel = this.mongoTemplate.updateMulti(query,update,PointExchangeCouponCategory.class);
    }
}
