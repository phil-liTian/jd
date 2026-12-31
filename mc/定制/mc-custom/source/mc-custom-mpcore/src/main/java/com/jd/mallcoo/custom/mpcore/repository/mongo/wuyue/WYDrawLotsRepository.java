package com.jd.mallcoo.custom.mpcore.repository.mongo.wuyue;

import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.request.yubei.WYDrawLotsRequest;
import com.jd.mallcoo.custom.mp.contract.request.yubei.WYDrawLotsUserRequest;
import com.jd.mallcoo.custom.mp.contract.response.yubei.WYDrawLotsResponse;
import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.wuyue.WYDrawLots;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.mongodb.core.MongoTemplate;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.List;

@Repository
public class WYDrawLotsRepository extends BaseRepository<WYDrawLots> {

    @Autowired
    private MongoTemplate mongoTemplate;

    public WYDrawLots getWYDrawLotsByID(long id) {
        /**
         * 根据id查询信息
         */
        WYDrawLots entity = WYDrawLots.CreateEntity(WYDrawLots.class);
        entity.setId(id);
        return queryById(entity);
    }

    public Pager<WYDrawLotsResponse> qryWYDrawLotsPage(WYDrawLotsRequest req) {

        Criteria criteria = Criteria.where("MallID").is(req.getMallID());
        if (StringUtils.isNotEmpty(req.getTitle())) {
            criteria.and("Title").regex(".*" + req.getTitle() + ".*");
        }
        if(req.getStatus() != null){
            if(req.getStatus() == 3){
                criteria.and("Status").ne(1);
            }else if(req.getStatus() == 2){
                criteria.and("Status").ne(0);
            }else{
                criteria.and("Status").is(req.getStatus());
            }
        }
        if(req.getHasWhiteList() != null){
            criteria.and("HasWhiteList").is(req.getHasWhiteList()==1?true:false);
        }

        if (req.getShowTimeStart() != null && req.getShowTimeEnd() != null) {
            Criteria endTime = Criteria.where("ShowEndTime").gte(req.getShowTimeStart()); //展示结束时间 大于等于 搜索开始时间
            Criteria startTime = Criteria.where("ShowStartTime").lte(req.getShowTimeEnd()); //展示开始时间 小于【等于】 搜索结束时间
            criteria.andOperator(endTime, startTime);
        }

        if (req.getSubscribeTimeStart() != null && req.getSubscribeTimeEnd() != null) {
            Criteria endTime = Criteria.where("EndTime").gte(req.getSubscribeTimeStart()); //预约截止时间 大于等于 搜索开始时间
            Criteria startTime = Criteria.where("StartTime").lte(req.getSubscribeTimeEnd()); //预约截止时间 小于【等于】 搜索结束时间
            criteria.andOperator(endTime, startTime);
        }

        if (req.getDrawTimeStart() != null && req.getDrawTimeEnd() != null) {
            Criteria endTime = Criteria.where("DrawTime").gte(req.getDrawTimeStart()); //开奖时间 大于等于 搜索开始时间
            Criteria startTime = Criteria.where("DrawTime").lte(req.getDrawTimeEnd()); //开奖时间 小于【等于】 搜索结束时间
            criteria.andOperator(endTime, startTime);
        }

        return getPage(req.getPageIndex(), req.getPageSize(), criteria, WYDrawLotsResponse.class, "Rank");
    }


    /**
     * 批量管理员操作
     * @return
     */
    public boolean BatchUpdateStatus(List<Long> ids, long mallId, int status){
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        Criteria criteria = Criteria.where(DBConsts.ID).in(ids).and(DBConsts.MAll_ID).is(mallId);
        Update update = new Update();
        update.set("Status",status);
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        update.set(DBConsts.UPDATOR_ID, currentUser.getId());
        update.set(DBConsts.UPDATOR, currentUser.getName());
        Query query = new Query(criteria);
        var updateResult =mongoTemplate.updateMulti(query, update, WYDrawLots.class);
        return updateResult.getModifiedCount() > 0;
    }


    public Pager<WYDrawLotsResponse> qryWYDrawLotsPageByUser(WYDrawLotsUserRequest request) {

        Criteria criteria = Criteria.where(DBConsts.ID).in(request.getIdList()).and(DBConsts.MAll_ID).is(request.getMallID());
        criteria.and("Status").is(1);
        LocalDateTime nowDate = LocalDateTime.now();
        Criteria endTime = Criteria.where("EndTime").gte(nowDate); //预约截止时间 大于等于 搜索开始时间
        Criteria startTime = Criteria.where("StartTime").lte(nowDate); //预约截止时间 小于【等于】 搜索结束时间
        criteria.andOperator(endTime, startTime);

        return getPage(request.getPageIndex(), request.getPageSize(), criteria, WYDrawLotsResponse.class, "Rank");
    }


}
