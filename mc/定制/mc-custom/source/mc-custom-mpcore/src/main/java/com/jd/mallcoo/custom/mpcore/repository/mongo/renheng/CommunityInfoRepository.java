package com.jd.mallcoo.custom.mpcore.repository.mongo.renheng;

import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.renheng.CommunityInfo;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.mongodb.ReadPreference;
import org.springframework.data.mongodb.core.FindAndModifyOptions;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;

/**
 * @author liuxiaoqing45
 * @date 2023-10-20
 */
@Repository
public class CommunityInfoRepository extends BaseRepository<CommunityInfo> {

    /**
     * 获取城市
     * @return
     */
    public  CommunityInfo getCity(long mallId,String cityName){
        Criteria where = Criteria.where("MallID").is(mallId).and("CityName").is(cityName).and(DBConsts.IS_DEL).ne(true).and("ParentId").is(0);
        try {
            mongoTemplate.setReadPreference(ReadPreference.primaryPreferred());
            return mongoTemplate.findOne(new Query(where), CommunityInfo.class);
        } catch (Exception ex) {
            throw new BizException(0, "获取城市异常");
        } finally {
            mongoTemplate.setReadPreference(ReadPreference.secondaryPreferred());
        }
    }

    /**
     * 判断是否存在
     * @return
     */
    public boolean exists(long mallId,String cityName,String communityName,Long id) {
        try {
            mongoTemplate.setReadPreference(ReadPreference.primaryPreferred());
            Criteria where = Criteria.where("MallID").is(mallId)
                    .and("CityName").is(cityName)
                    .and("CommunityName").is(communityName)
                    .and(DBConsts.IS_DEL).ne(true);
            if (id != null && id > 0) {
                where = where.and(DBConsts.ID).ne(id);
            }
            return mongoTemplate.exists(new Query(where), CommunityInfo.class);
        } catch (Exception ex) {
            return true;
        } finally {
            mongoTemplate.setReadPreference(ReadPreference.secondaryPreferred());
        }
    }

    /**
     * 获取城市
     * @return
     */
    public  CommunityInfo getCommunityInfoById(long Id){
        Criteria where = Criteria.where(DBConsts.ID).is(Id).and(DBConsts.IS_DEL).ne(true);
        try {
            mongoTemplate.setReadPreference(ReadPreference.primaryPreferred());
            return mongoTemplate.findOne(new Query(where), CommunityInfo.class);
        } catch (Exception ex) {
            throw new BizException(0, "获取城市异常");
        } finally {
            mongoTemplate.setReadPreference(ReadPreference.secondaryPreferred());
        }
    }

    /**
     * 判断城市下有没有社区
     * @return
     */
    public boolean existsCommunityByParentId(long mallId,Long parentId) {
        try {
            mongoTemplate.setReadPreference(ReadPreference.primaryPreferred());
            Criteria where = Criteria.where("MallID").is(mallId)
                    .and("ParentId").is(parentId)
                    .and(DBConsts.IS_DEL).ne(true);
            return mongoTemplate.exists(new Query(where), CommunityInfo.class);
        } catch (Exception ex) {
            return  true;
        } finally {
            mongoTemplate.setReadPreference(ReadPreference.secondaryPreferred());
        }
    }

    /**
     * 删除
     * @param mallId
     * @param id
     * @return
     */
    public CommunityInfo deleteCommunity(long mallId,long id){
        Criteria where = Criteria.where(DBConsts.MAll_ID).is(mallId)
                .and(DBConsts.ID).is(id)
                .and(DBConsts.IS_DEL).ne(true);
        Update update = new Update();
        var user= AuthContextUtil.getCurrentUser();
        update.set(DBConsts.IS_DEL, true);
        update.set(DBConsts.UPDATOR_ID,user.getId());
        update.set(DBConsts.UPDATOR,user.getName());
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        FindAndModifyOptions options=new FindAndModifyOptions();
        options.returnNew(true);
        var newConfig = mongoTemplate.findAndModify(new Query(where), update, options, CommunityInfo.class);
        return  newConfig;
    }
}
