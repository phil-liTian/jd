package com.jd.mallcoo.custom.mpcore.repository.mongo.hj;

import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.LiteAppComment.AppCommentLabel;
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
 * @date 2022-07-27
 */
@Repository
public class AppCommentLabelRepository extends BaseRepository<AppCommentLabel> {

    /**
     * 获取标签详情
     * @param mallId
     * @param id
     * @return
     */
    public  AppCommentLabel getLabelById(long mallId,long id){
        Criteria criteria=Criteria.where(DBConsts.MAll_ID).is(mallId).and(DBConsts.ID).is(id);
        return mongoTemplate.findOne(new Query(criteria), AppCommentLabel.class);
    }

    /**
     * 更新标签
     * @param model
     * @return
     */
    public boolean updateLabel(AppCommentLabel model){
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        Criteria criteria = Criteria.where(DBConsts.ID).is(model.getId());
        Update update = new Update();
        update.set("Name", model.getName());
        update.set("Rank", model.getRank());
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        update.set(DBConsts.UPDATOR,currentUser.getName());
        update.set(DBConsts.UPDATOR_ID,currentUser.getId());
        Query query = new Query(criteria);
        FindAndModifyOptions options=new FindAndModifyOptions();
        options.returnNew(true);
        var updateResult =mongoTemplate.findAndModify(query, update, options,AppCommentLabel.class);
        return updateResult!=null;
    }

    /**
     * 更新权重
     * @param id
     * @param rank
     * @return
     */
    public boolean updateRank(long id,long rank){
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        Criteria criteria = Criteria.where(DBConsts.ID).is(id);
        Update update = new Update();
        update.set("Rank", rank);
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        update.set(DBConsts.UPDATOR,currentUser.getName());
        update.set(DBConsts.UPDATOR_ID,currentUser.getId());
        Query query = new Query(criteria);
        FindAndModifyOptions options=new FindAndModifyOptions();
        options.returnNew(true);
        var updateResult =mongoTemplate.findAndModify(query, update, options,AppCommentLabel.class);
        return updateResult!=null;
    }
    /**
     * 更新权重
     * @param id
     * @param status
     * @return
     */
    public boolean updateStatus(long id,int status){
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        Criteria criteria = Criteria.where(DBConsts.ID).is(id);
        Update update = new Update();
        if(status==1||status==0){
            update.set("Status", status);
        }else{
            update.set("IsDel", true);
        }
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        update.set(DBConsts.UPDATOR,currentUser.getName());
        update.set(DBConsts.UPDATOR_ID,currentUser.getId());
        Query query = new Query(criteria);
        FindAndModifyOptions options=new FindAndModifyOptions();
        options.returnNew(true);
        var updateResult =mongoTemplate.findAndModify(query, update, options,AppCommentLabel.class);
        return updateResult!=null;
    }
    /**
     * 判断名称是否存在
     * @return
     */
    public boolean hasName(String name,long mallId,Long id){
       Criteria where=Criteria.where("Name").is(name).and(DBConsts.MAll_ID).is(mallId).and("IsDel").ne(true);
       if(id!=null){
           where=where.and(DBConsts.ID).ne(id);
       }
       return  mongoTemplate.exists(new Query(where),AppCommentLabel.class);
    }
}
