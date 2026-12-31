package com.jd.mallcoo.custom.mpcore.repository.mongo.community;

import cn.hutool.db.Db;
import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.base.OperateLog;
import com.jd.mallcoo.custom.pojo.mongo.custom.community.CommunityChannel;
import com.jd.mallcoo.custom.pojo.mongo.custom.community.CommunityCircle;
import com.jd.mallcoo.custom.pojo.mongo.custom.community.CommunityLabel;
import com.jd.mallcoo.custom.pojo.mongo.custom.community.CommunityRecommendArticle;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import org.springframework.data.mongodb.core.FindAndModifyOptions;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.List;

/**
 * @author liuxiaoqing
 * @date 2022-12-23
 * @description
 */
@Repository
public class CommunityRecommendArticleRepository  extends BaseRepository<CommunityRecommendArticle>
{

    public  CommunityRecommendArticle getRecommendArticleByArticleId(long mallId, long articleId){
        var where= Criteria.where(DBConsts.MAll_ID).is(mallId).and(DBConsts.IS_DEL)
                .ne(true).and("ArticleId").is(articleId);
        var query=new Query(where);
        return mongoTemplate.findOne(query, CommunityRecommendArticle.class);
    }

    /**
     * 获取需要审核的塘
     * @param mallId
     * @param id
     * @return
     */
    public CommunityRecommendArticle getRecommendArticle(long mallId, long id){
        var where= Criteria.where(DBConsts.MAll_ID).is(mallId).and(DBConsts.IS_DEL)
                .ne(true).and(DBConsts.ID).is(id);
        var query=new Query(where);
        return mongoTemplate.findOne(query, CommunityRecommendArticle.class);
    }
    /**
     * 删除
     * @param mallId
     * @param id
     * @return
     */
    public CommunityRecommendArticle delRecommendArticle(long mallId, long id){
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        var where= Criteria.where(DBConsts.MAll_ID).is(mallId)
                .and(DBConsts.ID).is(id).and(DBConsts.IS_DEL).ne(true);
        Update update = new Update();
        update.set(DBConsts.IS_DEL, true);
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        update.set(DBConsts.UPDATOR,currentUser.getName());
        update.set(DBConsts.UPDATOR_ID,currentUser.getId());
        var log=new OperateLog(currentUser.getId(),currentUser.getName(), LocalDateTime.now(),"删除");
        Query query = new Query(where);
        FindAndModifyOptions options=new FindAndModifyOptions();
        options.returnNew(true);
        return  mongoTemplate.findAndModify(query, update, options, CommunityRecommendArticle.class);
    }

    /**
     * 批量删除
     * @param mallId
     * @param ids
     * @return
     */
    public long batchDelRecommendArticle(long mallId, List<Long> ids)
    {
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        var where= Criteria.where(DBConsts.MAll_ID).is(mallId)
                .and(DBConsts.ID).in(ids).and(DBConsts.IS_DEL).ne(true);
        Update update = new Update();
        update.set(DBConsts.IS_DEL, true);
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        update.set(DBConsts.UPDATOR,currentUser.getName());
        update.set(DBConsts.UPDATOR_ID,currentUser.getId());
        var log=new OperateLog(currentUser.getId(),currentUser.getName(), LocalDateTime.now(),"删除");
        Query query = new Query(where);
        return  mongoTemplate.updateMulti(query, update, CommunityRecommendArticle.class).getModifiedCount();
    }

    /**
     * 变更权重
     *
     * @param id
     * @param rank
     * @return
     */
    public CommunityRecommendArticle updateRank(long id, long rank) {
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        Criteria criteria = Criteria.where(DBConsts.ID).is(id);
        Update update = new Update();
        update.set("Rank", rank);
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        update.set(DBConsts.UPDATOR, currentUser.getName());
        update.set(DBConsts.UPDATOR_ID, currentUser.getId());
        Query query = new Query(criteria);
        FindAndModifyOptions options = new FindAndModifyOptions();
        options.returnNew(true);
        return mongoTemplate.findAndModify(query, update, options, CommunityRecommendArticle.class);
    }

    /**
     * 获取推荐数量
     * @return
     */
    public long getRecommendCount(long mallId,int recommendedType,long channelId){
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(mallId).and(DBConsts.IS_DEL).ne(true)
                .and("RecommendedType").is(recommendedType);
        if(recommendedType==2){
            criteria=criteria.and("ChannelId").is(channelId);
        }
        return mongoTemplate.count(new Query(criteria),  CommunityRecommendArticle.class);
    }
}
