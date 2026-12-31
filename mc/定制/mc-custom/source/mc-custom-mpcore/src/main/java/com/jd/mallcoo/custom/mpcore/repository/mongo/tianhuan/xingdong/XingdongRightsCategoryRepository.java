package com.jd.mallcoo.custom.mpcore.repository.mongo.tianhuan.xingdong;

import com.jd.mallcoo.custom.mp.contract.request.tianhuan.nationalCoupon.UpdateRankCountRequest;
import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.tianhuan.xingdong.XingdongRightsCategory;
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
 * 型动计划权益分类Repository
 * @author liuxiaoqing45
 * @date 2026-01-08
 */
@Repository
public class XingdongRightsCategoryRepository extends BaseRepository<XingdongRightsCategory> {

    /**
     * 更新分类信息
     * @param category
     * @return
     */
    public XingdongRightsCategory updateCategory(XingdongRightsCategory category){
        Criteria criteria = Criteria.where(DBConsts.ID).is(category.getId());
        Update update = new Update();
        update.set("Name", category.getName());
        update.set("Level", category.getLevel());
        update.set("LevelName", category.getLevelName());
        update.set("ActivityName", category.getActivityName());
        //update.set("Type", category.getType());
        update.set("Icon", category.getIcon());
        update.set("Rank", category.getRank());
        update.set(DBConsts.UPDATOR_ID, category.getUpdatorId());
        update.set(DBConsts.UPDATOR, category.getUpdator());
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        return mongoTemplate.findAndModify(
                new Query(criteria), update, XingdongRightsCategory.class);
    }

    /**
     * 根据商场ID和分类ID获取分类
     * @param mallId
     * @param id
     * @return
     */
    public XingdongRightsCategory getCategory(long mallId, long id){
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(mallId)
                .and(DBConsts.ID).is(id)
                .and(DBConsts.IS_DEL).is(false);
        return mongoTemplate.findOne(new Query(criteria), XingdongRightsCategory.class);
    }

    /**
     * 更新分类状态
     * @param category
     * @return
     */
    public XingdongRightsCategory updateCategoryStatus(XingdongRightsCategory category){
        Criteria criteria = Criteria.where(DBConsts.ID).is(category.getId());
        Update update = new Update();
        update.set("Status", category.getStatus());
        update.set(DBConsts.UPDATOR_ID, category.getUpdatorId());
        update.set(DBConsts.UPDATOR, category.getUpdator());
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        return mongoTemplate.findAndModify(
                new Query(criteria), update, XingdongRightsCategory.class);
    }

    /**
     * 更新分类显示状态
     * @param category
     * @return
     */
    public XingdongRightsCategory updateCategoryShowStatus(XingdongRightsCategory category){
        Criteria criteria = Criteria.where(DBConsts.ID).is(category.getId());
        Update update = new Update();
        update.set(DBConsts.UPDATOR_ID, category.getUpdatorId());
        update.set(DBConsts.UPDATOR, category.getUpdator());
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        return mongoTemplate.findAndModify(
                new Query(criteria), update, XingdongRightsCategory.class);
    }

    /**
     * 根据商场ID获取分类列表
     * @param mallId
     * @return
     */
    public List<XingdongRightsCategory> getCategoryList(long mallId){
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(mallId)
                .and(DBConsts.IS_DEL).is(false);
        return mongoTemplate.find(new Query(criteria), XingdongRightsCategory.class);
    }

    /**
     * 获取启用的分类列表
     * @param mallId
     * @return
     */
    public List<XingdongRightsCategory> getEnabledCategoryList(long mallId){
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(mallId)
                .and("Status").is(1)
                .and(DBConsts.IS_DEL).is(false);
        return mongoTemplate.find(new Query(criteria), XingdongRightsCategory.class);
    }

    /**
     * 根据父分类ID获取子分类列表
     * @param mallId
     * @param parentId
     * @return
     */
    public List<XingdongRightsCategory> getCategoryListByParentId(long mallId, long parentId){
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(mallId)
                .and("ParentId").is(parentId)
                .and(DBConsts.IS_DEL).is(false);
        return mongoTemplate.find(new Query(criteria), XingdongRightsCategory.class);
    }

    /**
     * 根据分类编码获取分类
     * @param mallId
     * @param code
     * @return
     */
    public XingdongRightsCategory getCategoryByCode(long mallId, String code){
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(mallId)
                .and("Code").is(code)
                .and(DBConsts.IS_DEL).is(false);
        return mongoTemplate.findOne(new Query(criteria), XingdongRightsCategory.class);
    }

    /**
     * 更新权重
     * @param request 入参
     */
    public XingdongRightsCategory updateRankCount(UpdateRankCountRequest request){
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        Criteria criteria =  Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and(DBConsts.ID).is(request.getId()).and(DBConsts.IS_DEL).is(false);
        Update update = new Update();
        update.set("Rank",request.getRank());
        update.set(DBConsts.UPDATE_TIME,LocalDateTime.now());
        update.set(DBConsts.UPDATOR,currentUser.getName());
        update.set(DBConsts.UPDATOR_ID,currentUser.getId());
        FindAndModifyOptions options=new FindAndModifyOptions();
        options.returnNew(true);
        return mongoTemplate.findAndModify
                (new Query(criteria), update,options, XingdongRightsCategory.class);

    }
}