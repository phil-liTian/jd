package com.jd.mallcoo.custom.core.repository.mongo.community;

import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.core.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.community.CommunityTagInfo;
import com.jd.mallcoo.custom.pojo.mongo.custom.community.CommunityUser;
import com.mongodb.ReadPreference;
import org.springframework.data.mongodb.core.FindAndModifyOptions;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2022-09-22
 */
@Repository
public class CommunityUserRepository extends BaseIDRepository<CommunityUser> {
    /**
     *获取用户信息
     * @return
     */
    public CommunityUser getCommunityUser(long mallId,long userId){
        var communityUser=getCommunityUserByUserId(userId);
        if(communityUser==null){
            communityUser=CommunityUser.CreateEntity(CommunityUser.class);
            communityUser.setMallid(mallId);
            communityUser.setUserId(userId);
            communityUser=saveEntity(communityUser);
        }
        return communityUser;
    }
    /**
     *根据集团ID和用户id查询用户
     * @param userId
     * @return
     */
    public CommunityUser getCommunityUserByUserId(long userId){
        var where = Criteria.where("UserId").is(userId).and(DBConsts.IS_DEL).ne(true);
        try {
            mongoTemplate.setReadPreference(ReadPreference.primaryPreferred());
            return mongoTemplate.findOne(new Query(where),CommunityUser.class);
        }catch (Exception ex)
        {
            throw new BizException(0, "获取用户异常");
        }finally {
            mongoTemplate.setReadPreference(ReadPreference.secondaryPreferred());
        }
    }

    public CommunityUser updateTagIds(long id, List<CommunityTagInfo> tagInfos){
        var where = Criteria.where(DBConsts.ID).is(id);
        Update update = new Update();
        update.set("TagInfos",tagInfos);
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        var options=new FindAndModifyOptions();
        options.upsert(true);
        var user= mongoTemplate.findAndModify(new Query(where),update,options, CommunityUser.class);
        return  user;
    }

    /**
     * 添加标签ID
     * @param id
     * @param tagId
     * @return
     */
    public CommunityUser addTagIds(long id, CommunityTagInfo tagId){
        var where = Criteria.where(DBConsts.ID).is(id);
        Update update = new Update();
        update.push("TagInfos",tagId);
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        var options=new FindAndModifyOptions();
        options.upsert(true);
        var user= mongoTemplate.findAndModify(new Query(where),update,options, CommunityUser.class);
        return  user;
    }
    /**
     * 塘订阅量
     * @return
     */
    public CommunityUser updateSubscriptionCount(long id,long count){
        var where = Criteria.where(DBConsts.ID).is(id);
        Update update = new Update();
        update.inc("SubscriptionCount",count);
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        var options=new FindAndModifyOptions();
        options.upsert(true);
        var user= mongoTemplate.findAndModify(new Query(where),update,options, CommunityUser.class);
        return  user;
    }

    /**
     * 更新点赞量，阅读量，分享量，收藏量
     * @param id
     * @param count
     * @return
     */
    public CommunityUser updateCount(long id,long count,String field){
        var where = Criteria.where(DBConsts.ID).is(id);
        Update update = new Update();
        update.inc(field,count);
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        var options=new FindAndModifyOptions();
        options.upsert(true);
        var user= mongoTemplate.findAndModify(new Query(where),update,options, CommunityUser.class);
        return  user;
    }
    /**
     * 分页获取哟防护信息
     * @param pageIndex
     * @param pageSize
     * @return
     */
    public List<CommunityUser> getCommunityUserList(int pageIndex, int pageSize){
        var where=Criteria.where(DBConsts.IS_DEL).ne(true);
        var query=new Query(where);
        query.skip((pageIndex - 1) * pageSize);
        query.limit(pageSize);
        return mongoTemplate.find(query, CommunityUser.class);
    }

    /**
     * 更新用户信息数据
     * @return
     */
    public CommunityUser updateCommunityUserData(long id,
                                                 long articleCount,
                                                 long subscriptionCount,
                                                 long likeCount,
                                                 long collectionCount,
                                                 long shareCount,long readCount){
        var where = Criteria.where(DBConsts.ID).is(id);
        Update update = new Update();
        update.set("ArticleCount",articleCount);
        update.set("SubscriptionCount",subscriptionCount);
        update.set("LikeCount",likeCount);
        update.set("CollectionCount",collectionCount);
        update.set("ShareCount",shareCount);
        update.set("ReadCount",readCount);
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        var options=new FindAndModifyOptions();
        options.upsert(true);
        var user= mongoTemplate.findAndModify(new Query(where),update,options, CommunityUser.class);
        return  user;
    }
}
