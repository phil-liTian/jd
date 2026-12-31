package com.jd.mallcoo.custom.mpcore.repository.mongo.community;

import com.jd.mallcoo.custom.mp.contract.request.community.AuditArticleRequest;
import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.base.OperateLog;
import com.jd.mallcoo.custom.pojo.mongo.custom.community.CommunityArticle;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.FindAndModifyOptions;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.List;

@Repository
public class CommunityArticleRepository  extends BaseIDRepository<CommunityArticle> {
    /**
     * 获取需要审核的塘
     * @param mallId
     * @param id
     * @return
     */
    public CommunityArticle getArticle(long mallId, long id){
        var where= Criteria.where(DBConsts.MAll_ID).is(mallId).and(DBConsts.IS_DEL)
                .ne(true).and(DBConsts.ID).is(id);
        var query=new Query(where);
        return mongoTemplate.findOne(query, CommunityArticle.class);
    }

    /**
     * 删除
     * @param mallId
     * @param id
     * @return
     */
    public CommunityArticle delArticle(long mallId, long id){
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        var where= Criteria.where(DBConsts.MAll_ID).is(mallId)
                .and(DBConsts.ID).is(id).and(DBConsts.IS_DEL).ne(true).and("Status").ne(-2);
        Update update = new Update();
        update.set("Status", -2);
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        update.set(DBConsts.UPDATOR,currentUser.getName());
        update.set(DBConsts.UPDATOR_ID,currentUser.getId());
        var log=new OperateLog(currentUser.getId(),currentUser.getName(), LocalDateTime.now(),"删除");
        update.push("Logs", log);
        update.set("ManualLog",log);
        Query query = new Query(where);
        FindAndModifyOptions options=new FindAndModifyOptions();
        options.returnNew(true);
        return  mongoTemplate.findAndModify(query, update, options, CommunityArticle.class);
    }

    /**
     * 批量删除
     * @param mallId
     * @param ids
     * @return
     */
    public long batchDelArticle(long mallId, List<Long> ids)
    {
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        var where= Criteria.where(DBConsts.MAll_ID).is(mallId)
                .and(DBConsts.ID).in(ids).and(DBConsts.IS_DEL).ne(true).and("Status").ne(-2);
        Update update = new Update();
        update.set("Status", -2);
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        update.set(DBConsts.UPDATOR,currentUser.getName());
        update.set(DBConsts.UPDATOR_ID,currentUser.getId());
        var log=new OperateLog(currentUser.getId(),currentUser.getName(), LocalDateTime.now(),"删除");
        update.push("Logs", log);
        update.set("ManualLog",log);
        Query query = new Query(where);
        FindAndModifyOptions options=new FindAndModifyOptions();
        options.returnNew(true);
        return  mongoTemplate.updateMulti(query, update, CommunityArticle.class).getModifiedCount();
    }

    /**
     * 获取下一贴id
     * @return
     */
    public long getNextId(long mallId,long Id,boolean isAudit){
        var where= Criteria.where(DBConsts.MAll_ID).is(mallId)
                .and(DBConsts.IS_DEL).ne(true).and(DBConsts.ID).lt(Id);
        if(isAudit){
            where=where.and("ManualReviewStatus").in(0,1);
        }
        Query query=new Query(where);
        query.with(Sort.by(Sort.Direction.DESC, DBConsts.ID));
        var   communityArticle=mongoTemplate.findOne(query,CommunityArticle.class);
        if(communityArticle!=null){
           return communityArticle.getId();
        }
        return 0;
    }

    /**
     * 审核帖
     * @return
     */
    public CommunityArticle updateArticleStatus(AuditArticleRequest request){
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        var where= Criteria.where(DBConsts.MAll_ID).is(request.getMallID())
                .and(DBConsts.ID).is(request.getId())
                .and(DBConsts.IS_DEL).ne(true);
        Update update = new Update();
        update.set("ManualReviewStatus", request.getStatus());
        if(request.getStatus()==3){
            update.set("Status", -2);
        }
        var log= new OperateLog(currentUser.getId(),
                currentUser.getName(),LocalDateTime.now(),
                "审核");
        update.set("ManualLog", log);
        log.setRemarks(request.getRemarks());
        update.push("Logs", log);
        Query query = new Query(where);
        FindAndModifyOptions options=new FindAndModifyOptions();
        options.returnNew(true);
        return  mongoTemplate.findAndModify(query, update, options, CommunityArticle.class);
    }

    /**
     * 删除塘关联帖
     * @param mallId
     * @param circleId
     * @return
     */
    public long batchDelArticleByCircleId(long mallId,long circleId)
    {
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        var where= Criteria.where(DBConsts.MAll_ID).is(mallId)
                .and("CircleInfo.Id").is(circleId).and(DBConsts.IS_DEL)
                .ne(true).and("Status").ne(-2);
        Update update = new Update();
        update.set("Status", -2);
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        update.set(DBConsts.UPDATOR,currentUser.getName());
        update.set(DBConsts.UPDATOR_ID,currentUser.getId());
        var log=new OperateLog(currentUser.getId(),currentUser.getName(),
                LocalDateTime.now(),"删除塘");
        update.push("Logs", log);
        update.set("ManualLog",log);
        Query query = new Query(where);
        FindAndModifyOptions options=new FindAndModifyOptions();
        options.returnNew(true);
        return  mongoTemplate.updateMulti(query, update, CommunityArticle.class).getModifiedCount();
    }

    /**
     * 批量删除塘关联帖
     * @param mallId
     * @param circleIds
     * @return
     */
    public long batchDelArticleByCircleIds(long mallId,List<Long> circleIds)
    {
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        var where= Criteria.where(DBConsts.MAll_ID).is(mallId)
                .and("CircleInfo.Id").in(circleIds).and(DBConsts.IS_DEL)
                .ne(true).and("Status").ne(-2);
        Update update = new Update();
        update.set("Status", -2);
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        update.set(DBConsts.UPDATOR,currentUser.getName());
        update.set(DBConsts.UPDATOR_ID,currentUser.getId());
        var log=new OperateLog(currentUser.getId(),currentUser.getName(),
                LocalDateTime.now(),"删除塘");
        update.push("Logs", log);
        update.set("ManualLog",log);
        Query query = new Query(where);
        FindAndModifyOptions options=new FindAndModifyOptions();
        options.returnNew(true);
        return  mongoTemplate.updateMulti(query, update, CommunityArticle.class).getModifiedCount();
    }

    public CommunityArticle updateArticleBaseLikeCount(long mallId,long id,long baseLikeCount){
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        var where= Criteria.where(DBConsts.MAll_ID).is(mallId)
                .and(DBConsts.ID).is(id)
                .and(DBConsts.IS_DEL).ne(true);
        Update update = new Update();
        update.set("BaseLikeCount",baseLikeCount);
        var log= new OperateLog(currentUser.getId(),
                currentUser.getName(),LocalDateTime.now(),
                "更新增量点赞数");
        update.set("ManualLog", log);
        update.push("Logs", log);
        Query query = new Query(where);
        FindAndModifyOptions options=new FindAndModifyOptions();
        options.returnNew(true);
        return  mongoTemplate.findAndModify(query, update, options, CommunityArticle.class);
    }
}
