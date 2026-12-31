package com.jd.mallcoo.custom.mpcore.repository.mongo.community;

import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.base.OperateLog;
import com.jd.mallcoo.custom.pojo.mongo.custom.community.CommunityTopic;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import org.springframework.data.mongodb.core.FindAndModifyOptions;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;

/**
 * @author liuxiaoqing45
 * @date 2022-12-03
 */
@Repository
public class CommunityTopicRepository extends BaseRepository<CommunityTopic> {
    /**
     * 根据id获取话题详情
     * @return
     */
    public CommunityTopic getTopicById(long id,long mallId){
        var where= Criteria.where(DBConsts.ID).is(id).and(DBConsts.MAll_ID).is(mallId);
        return  mongoTemplate.findOne(new Query(where), CommunityTopic.class);
    }

    /**
     * 绑定标签
     * @return
     */
    public CommunityTopic bindLabel(CommunityTopic topic){
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        var where= Criteria.where(DBConsts.MAll_ID).is(topic.getMallid())
                .and(DBConsts.ID).is(topic.getId()).and(DBConsts.IS_DEL).ne(true);
        Update update = new Update();
        update.set("LabelId", topic.getLabelId());
        update.set("LabelName", topic.getLabelName());
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        update.set(DBConsts.UPDATOR,currentUser.getName());
        update.set(DBConsts.UPDATOR_ID,currentUser.getId());
        var log=new OperateLog(currentUser.getId(),currentUser.getName(), LocalDateTime.now(),"绑定标签");
        update.push("Logs", log);
        update.set("ManualLog",log);
        Query query = new Query(where);
        FindAndModifyOptions options=new FindAndModifyOptions();
        options.returnNew(true);
        return  mongoTemplate.findAndModify(query, update, options, CommunityTopic.class);
    }

    /**
     * 获取推荐话题的数量
     * @return
     */
    public long getRecommendTopicCount(long mallId){
        var where= Criteria.where(DBConsts.MAll_ID).is(mallId).and("Status").is(2);
        return  mongoTemplate.count(new Query(where), CommunityTopic.class);
    }

    /**
     * 变更装填
     * @return
     */
    public CommunityTopic updateStatus(long mallId, long id,int status){
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        var where= Criteria.where(DBConsts.MAll_ID).is(mallId)
                .and(DBConsts.ID).is(id).and(DBConsts.IS_DEL).ne(true);
        Update update = new Update();
        update.set("Status", status);
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        update.set(DBConsts.UPDATOR,currentUser.getName());
        update.set(DBConsts.UPDATOR_ID,currentUser.getId());
        var log=new OperateLog(currentUser.getId(),currentUser.getName(), LocalDateTime.now(),status==0?"停用":"推荐");
        update.push("Logs", log);
        update.set("ManualLog",log);
        Query query = new Query(where);
        FindAndModifyOptions options=new FindAndModifyOptions();
        options.returnNew(true);
        return  mongoTemplate.findAndModify(query, update, options, CommunityTopic.class);
    }

    /**
     * 清除其他的推荐
     * @param mallId
     * @param id
     */
    public void  batchCleanRecommend(long mallId, long id){
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        var where= Criteria.where(DBConsts.MAll_ID).is(mallId)
                .and(DBConsts.ID).ne(id).and(DBConsts.IS_DEL).ne(true).and("Status").is(2);
        Update update = new Update();
        update.set("Status", 1);
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        update.set(DBConsts.UPDATOR,currentUser.getName());
        update.set(DBConsts.UPDATOR_ID,currentUser.getId());
        var log=new OperateLog(currentUser.getId(),currentUser.getName(), LocalDateTime.now(),"取消推荐");
        update.push("Logs", log);
        update.set("ManualLog",log);
        Query query = new Query(where);
        mongoTemplate.updateMulti(query, update,  CommunityTopic.class);
    }
}
