package com.jd.mallcoo.custom.mpcore.repository.mongo.community;

import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.base.OperateLog;
import com.jd.mallcoo.custom.pojo.mongo.custom.community.CommunityComment;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import org.springframework.data.mongodb.core.FindAndModifyOptions;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.List;

@Repository
public class CommunityCommentRepository extends BaseIDRepository<CommunityComment> {
    /**
     * 获取需要审核的塘
     * @param mallId
     * @param id
     * @return
     */
    public CommunityComment getComment(long mallId, long id){
        var where= Criteria.where(DBConsts.MAll_ID).is(mallId).and(DBConsts.IS_DEL)
                .ne(true).and(DBConsts.ID).is(id);
        var query=new Query(where);
        return mongoTemplate.findOne(query, CommunityComment.class);
    }

    /**
     * 删除
     * @param mallId
     * @param id
     * @return
     */
    public CommunityComment delComment(long mallId, long id){
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        var where= Criteria.where(DBConsts.MAll_ID).is(mallId)
                .and(DBConsts.ID).is(id).and(DBConsts.IS_DEL).ne(true).and("Status").is(1);
        Update update = new Update();
        update.set("Status", 0);
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        update.set(DBConsts.UPDATOR,currentUser.getName());
        update.set(DBConsts.UPDATOR_ID,currentUser.getId());
        var log=new OperateLog(currentUser.getId(),currentUser.getName(), LocalDateTime.now(),"删除");
        update.push("Logs", log);
        update.set("ManualLog",log);
        Query query = new Query(where);
        FindAndModifyOptions options=new FindAndModifyOptions();
        options.returnNew(true);
        return  mongoTemplate.findAndModify(query, update, options, CommunityComment.class);
    }

    /**
     * 批量删除
     * @param mallId
     * @param ids
     * @return
     */
    public long batchDelComment(long mallId, List<Long> ids)
    {
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        var where= Criteria.where(DBConsts.MAll_ID).is(mallId)
                .and(DBConsts.ID).in(ids).and(DBConsts.IS_DEL).ne(true).and("Status").in(1,2);
        Update update = new Update();
        update.set("Status", 0);
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        update.set(DBConsts.UPDATOR,currentUser.getName());
        update.set(DBConsts.UPDATOR_ID,currentUser.getId());
        var log=new OperateLog(currentUser.getId(),currentUser.getName(), LocalDateTime.now(),"删除");
        update.push("Logs", log);
        update.set("ManualLog",log);
        Query query = new Query(where);
        FindAndModifyOptions options=new FindAndModifyOptions();
        options.returnNew(true);
        return  mongoTemplate.updateMulti(query, update, CommunityComment.class).getModifiedCount();
    }
}
