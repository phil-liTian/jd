package com.jd.mallcoo.custom.core.repository.mongo.community;

import com.jd.mallcoo.custom.core.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.core.repository.mongo.ISortFunction;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.base.OperateLog;
import com.jd.mallcoo.custom.pojo.mongo.custom.community.CommunityDraftCircle;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.FindAndModifyOptions;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2022-09-16
 */
@Repository
public class CommunityDraftCircleRepository extends BaseIDRepository<CommunityDraftCircle> {

    /**
     * 判断当前用户名下是否有商家塘
     * @return
     */
    public  boolean getExistsShopCircleByUserId(long mallId,long userId){
        var where= Criteria.where(DBConsts.MAll_ID).is(mallId)
                .and("UserId").is(userId).and("AuditStatus").is(0)
                .and("Type").is(2)
                .and(DBConsts.IS_DEL).ne(true);
        return mongoTemplate.exists(new Query(where),CommunityDraftCircle.class);
    }
    /**
     * 根据塘编号获取塘
     * @return
     */
    public  CommunityDraftCircle getDraftCircleByCircleNo(long mallId,String circleNo){
        var where= Criteria.where(DBConsts.MAll_ID).is(mallId)
                .and("CircleNo").is(circleNo)
                .and(DBConsts.IS_DEL).ne(true);
        return mongoTemplate.findOne(new Query(where), CommunityDraftCircle.class);
    }

    /**
     * 分页获取数据
     * @return
     */
    public List<CommunityDraftCircle>  getDraftCircleList(long skip,int pageSize,long userId,long mallId){
        var where = Criteria.where(DBConsts.MAll_ID)
                .is(mallId).and("UserId").is(userId).and("AuditStatus").in(-1,0);
        Query query = new Query(where);
        query.skip(skip);
        query.limit(pageSize);
        ISortFunction sort = x -> x.with(Sort.by(Sort.Direction.DESC, "AuditStatus"))
                .with(Sort.by(Sort.Direction.DESC, DBConsts.CREATE_TIME));
        sort.result(query);
        return mongoTemplate.find(query, CommunityDraftCircle.class);
    }
    /**
     * 根据ID获取塘详情
     * @return
     */
    public CommunityDraftCircle getDraftCircleById(long mallId, long id){
        var where= Criteria.where(DBConsts.MAll_ID).is(mallId)
                .and(DBConsts.IS_DEL).ne(true).and(DBConsts.ID).is(id);
        return  mongoTemplate.findOne(new Query(where),CommunityDraftCircle.class);
    }
    /**
     * 根据ID获取塘详情
     * @return
     */
    public CommunityDraftCircle getDraftCircleById(long mallId, long id,int auditStatus){
        var where= Criteria.where(DBConsts.MAll_ID).is(mallId)
                .and(DBConsts.IS_DEL).ne(true).and(DBConsts.ID).is(id).and("AuditStatus").is(auditStatus);
        return  mongoTemplate.findOne(new Query(where),CommunityDraftCircle.class);
    }
    /**
     * 根据ID获取塘详情
     * @return
     */
    public CommunityDraftCircle getDraftCircleByNo(long mallId, String circleNo){
        var where= Criteria.where(DBConsts.MAll_ID).is(mallId)
               .and("CircleNo").is(circleNo);
        return  mongoTemplate.findOne(new Query(where),CommunityDraftCircle.class);
    }
    /**
     * 更新塘信息
     * @param circle
     */
    public CommunityDraftCircle updateDraftCircle(CommunityDraftCircle circle,boolean hasChangeType){
        var where = Criteria.where(DBConsts.ID).is(circle.getId());
        Update update = new Update();
        update.set("Name",circle.getName());
        update.set("BriefIntro",circle.getBriefIntro());
        update.set("Background",circle.getBackground());
        update.set("ShopData",circle.getShopData());
        update.set("HasShowShopInfo",circle.isHasShowShopInfo());
        update.set("AuditStatus",circle.getAuditStatus());
        update.set("AuditInfo",null);
        if(hasChangeType){
            update.set("Type",circle.getType());
        }
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        var options=new FindAndModifyOptions();
        options.upsert(true);
        return mongoTemplate.findAndModify(new Query(where),update,options,CommunityDraftCircle.class);
    }

    /**
     * 更新塘信息
     * @param mallId
     * @param id
     * @param auditStatus
     * @return
     */
    public CommunityDraftCircle updateAuditStatus(long mallId, long id,int auditStatus,long userId,String nickName){
        var where = Criteria.where(DBConsts.ID).is(id).and(DBConsts.MAll_ID).is(mallId).and("AuditStatus").in(0,-1);
        Update update = new Update();
        update.set("AuditStatus",auditStatus);
        update.push("Logs",new OperateLog(userId,nickName,LocalDateTime.now(),"撤销申请"));
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        var options=new FindAndModifyOptions();
        options.upsert(true);
        return mongoTemplate.findAndModify(new Query(where),update,options,CommunityDraftCircle.class);
    }
}
