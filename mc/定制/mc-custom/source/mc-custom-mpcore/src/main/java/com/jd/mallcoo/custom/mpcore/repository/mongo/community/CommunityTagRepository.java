package com.jd.mallcoo.custom.mpcore.repository.mongo.community;

import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.community.CommunityTag;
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
 * @author liuxiaoqing45
 * @date 2022-09-19
 */
@Repository
public class CommunityTagRepository extends BaseRepository<CommunityTag> {
    /**
     * 更新标签
     * @return
     */
    public CommunityTag updateTag(CommunityTag tag){
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        Criteria criteria = Criteria.where(DBConsts.ID).is(tag.getId());
        Update update = new Update();
        update.set("Name", tag.getName());
        update.set("Thumbnail", tag.getThumbnail());
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        update.set(DBConsts.UPDATOR,currentUser.getName());
        update.set(DBConsts.UPDATOR_ID,currentUser.getId());
        Query query = new Query(criteria);
        FindAndModifyOptions options=new FindAndModifyOptions();
        options.returnNew(true);
        return  mongoTemplate.findAndModify(query, update, options, CommunityTag.class);
    }

    /**
     * 根据id获取标签信息
     * @return
     */
    public CommunityTag getCommunityTagById(long mallId,long id){
        var where= Criteria.where(DBConsts.MAll_ID).is(mallId).and(DBConsts.IS_DEL)
                .ne(true).and(DBConsts.ID).is(id);
        var query=new Query(where);
        return mongoTemplate.findOne(query,CommunityTag.class);
    }

    /**
     * 根据mallId获取标签信息(不分页)
     * @param mallId
     * @return
     */
    public List<CommunityTag> getCommunityTagsByMallId(long mallId){
        var where= Criteria.where(DBConsts.MAll_ID).is(mallId).and(DBConsts.IS_DEL)
                .ne(true);
        var query=new Query(where);
        query.fields().include(DBConsts.ID,"Name","TagNo");
        return mongoTemplate.find(query,CommunityTag.class);
    }
}
