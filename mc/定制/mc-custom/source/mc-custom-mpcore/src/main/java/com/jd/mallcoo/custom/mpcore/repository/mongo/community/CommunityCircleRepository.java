package com.jd.mallcoo.custom.mpcore.repository.mongo.community;

import com.jd.mallcoo.custom.common.utils.ModelConverterUtil;
import com.jd.mallcoo.custom.mp.contract.request.community.ChangeCircleShopRequest;
import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.base.OperateLog;
import com.jd.mallcoo.custom.pojo.mongo.base.ShopInfo;
import com.jd.mallcoo.custom.pojo.mongo.custom.community.CommunityCircle;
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
public class CommunityCircleRepository extends BaseRepository<CommunityCircle> {
    /**
     * 获取需要审核的塘
     * @param mallId
     * @param id
     * @return
     */
    public CommunityCircle getCircle(long mallId, long id){
        var where= Criteria.where(DBConsts.MAll_ID).is(mallId).and(DBConsts.IS_DEL)
                .ne(true).and(DBConsts.ID).is(id);
        var query=new Query(where);
        return mongoTemplate.findOne(query, CommunityCircle.class);
    }

    /**
     * 删除
     * @param mallId
     * @param id
     * @return
     */
    public CommunityCircle delCircle(long mallId, long id){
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
        return  mongoTemplate.findAndModify(query, update, options, CommunityCircle.class);
    }

    /**
     * 批量删除
     * @param mallId
     * @param ids
     * @return
     */
    public long batchDelCircle(long mallId, List<Long> ids)
    {
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        var where= Criteria.where(DBConsts.MAll_ID).is(mallId)
                .and(DBConsts.ID).in(ids).and(DBConsts.IS_DEL).ne(true).and("Status").is(1);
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
        return  mongoTemplate.updateMulti(query, update, CommunityCircle.class).getModifiedCount();
    }

    /**
     *
     * @return
     */
    public  CommunityCircle updateHasUploadVideo(long mallId,long id,boolean hasUploadVideo){
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        var where= Criteria.where(DBConsts.MAll_ID).is(mallId)
                .and(DBConsts.ID).is(id).and(DBConsts.IS_DEL).ne(true)
                .and("Status").is(1);
        Update update = new Update();
        update.set("HasUploadVideo", hasUploadVideo);
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        update.set(DBConsts.UPDATOR,currentUser.getName());
        update.set(DBConsts.UPDATOR_ID,currentUser.getId());
        var log=new OperateLog(currentUser.getId(),currentUser.getName(),
                LocalDateTime.now(),hasUploadVideo?"增加视频权限":"去除视频权限");
        update.push("Logs", log);
        update.set("ManualLog",log);
        Query query = new Query(where);
        FindAndModifyOptions options=new FindAndModifyOptions();
        options.returnNew(true);
        return  mongoTemplate.findAndModify(query, update, options, CommunityCircle.class);
    }

    /**
     *
     * @return
     */
    public  CommunityCircle UpdateManageComment(long mallId,long id,boolean hasManageComment){
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        var where= Criteria.where(DBConsts.MAll_ID).is(mallId)
                .and(DBConsts.ID).is(id).and(DBConsts.IS_DEL).ne(true)
                .and("Status").is(1);
        Update update = new Update();
        update.set("HasManageComment", hasManageComment);
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        update.set(DBConsts.UPDATOR,currentUser.getName());
        update.set(DBConsts.UPDATOR_ID,currentUser.getId());
        var log=new OperateLog(currentUser.getId(),currentUser.getName(),
                LocalDateTime.now(),hasManageComment?"开启评论管理":"关闭评论管理");
        update.push("Logs", log);
        update.set("ManualLog",log);
        Query query = new Query(where);
        FindAndModifyOptions options=new FindAndModifyOptions();
        options.returnNew(true);
        return  mongoTemplate.findAndModify(query, update, options, CommunityCircle.class);
    }

    /**
     * 更新商户
     * @return
     */
    public CommunityCircle updateShop(ChangeCircleShopRequest request, boolean isBind){
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        var where= Criteria.where(DBConsts.MAll_ID).is(request.getMallID())
                .and(DBConsts.ID).is(request.getId());
        var log=new OperateLog(currentUser.getId(),currentUser.getName(),
                LocalDateTime.now(),(isBind?"绑定商户：":"变更商户").concat(request.getShopInfo().getName()));
        Update update = new Update();
        update.push("Logs", log);
        update.set("ManualLog",log);
        update.set("ShopInfo", ModelConverterUtil.toVo(request.getShopInfo(), ShopInfo.class));
        Query query = new Query(where);
        FindAndModifyOptions options=new FindAndModifyOptions();
        options.returnNew(true);
        return  mongoTemplate.findAndModify(query, update, options, CommunityCircle.class);
    }

    /**
     * 判断商户是否重复
     * @return
     */
    public boolean existsShop(long mallId,long shopId,Long id)
    {
        var where= Criteria.where(DBConsts.MAll_ID).is(mallId)
                .and("ShopInfo.Id").is(shopId).and("Status").is(1).and("Type").is(2);
        if(id!=null){
            where=where.and(DBConsts.ID).ne(id);
        }
        Query query = new Query(where);
        return mongoTemplate.exists(query,CommunityCircle.class);
    }

    /**
     * 获取根据编号获取塘信息
     * @param mallId
     * @param circleNo
     * @return
     */
    public CommunityCircle getCircle(long mallId, String circleNo){
        var where= Criteria.where(DBConsts.MAll_ID).is(mallId).and(DBConsts.IS_DEL)
                .ne(true).and("CircleNo").is(circleNo);
        var query=new Query(where);
        return mongoTemplate.findOne(query, CommunityCircle.class);
    }
}
