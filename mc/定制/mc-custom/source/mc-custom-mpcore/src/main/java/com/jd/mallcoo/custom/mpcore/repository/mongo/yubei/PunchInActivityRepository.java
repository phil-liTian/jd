package com.jd.mallcoo.custom.mpcore.repository.mongo.yubei;

import com.jd.mallcoo.custom.common.utils.ModelConverterUtil;
import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.dto.yubei.PunchInActivityDto;
import com.jd.mallcoo.custom.mp.contract.request.yubei.PunchInActivityListRequest;
import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.yubei.PunchInActivity;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import org.apache.commons.lang3.StringUtils;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;
import java.util.regex.Pattern;

/**
 * @author liuxiaoqing45
 * @date 2022-05-31
 */
@Repository
public class PunchInActivityRepository  extends BaseRepository<PunchInActivity> {
    /**
     * 更新状态
     * @param id
     * @param status
     * @return
     */
    public boolean updateStatus(long id,int status){
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        Criteria criteria = Criteria.where(DBConsts.ID).is(id);
        Update update = new Update();
        update.set(DBConsts.UPDATOR_ID,currentUser.getId());
        update.set(DBConsts.UPDATOR,currentUser.getName());
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        update.set("Status",status);
        var result = mongoTemplate.findAndModify(new Query(criteria), update, PunchInActivity.class);
        return result !=null;
    }
    /**
     * 根据ID活动
     * @return
     */
    public PunchInActivity getActivityById(long id,long mallId) {
        var where = Criteria.where(DBConsts.ID).is(id).and(DBConsts.MAll_ID).is(mallId).and("IsDel").ne(true);
        return mongoTemplate.findOne(new Query(where), PunchInActivity.class);
    }

    /**
     * 根据IDs活动
     * @return
     */
    public List<PunchInActivity> getActivityByIds(List<Long> ids,long mallId) {
        var where = Criteria.where(DBConsts.ID).in(ids).and(DBConsts.MAll_ID).is(mallId).and("IsDel").ne(true);
        return mongoTemplate.find(new Query(where), PunchInActivity.class);
    }
    /**
     * 更新活动
     * @return
     */
    public boolean updateActivity(PunchInActivity activity) {
        Criteria criteria = Criteria.where(DBConsts.ID).is(activity.getId());
        Update update = new Update();
        update.set("Name", activity.getName());
        update.set("Remarks",activity.getRemarks());
        update.set("ShowStartTime",activity.getShowStartTime());
        update.set("ShowEndTime",activity.getShowEndTime());
        update.set("StartTime", activity.getStartTime());
        update.set("EndTime", activity.getEndTime());
        update.set("Rank", activity.getRank());
        update.set("DistanceLimit", activity.getDistanceLimit());
        update.set("AuditCutOffTime", activity.getAuditCutOffTime());
        update.set("ExpireAutomaticAudit", activity.isExpireAutomaticAudit());
        update.set("Thumbnail", activity.getThumbnail());
        update.set("Picture", activity.getPicture());
        update.set("Explain",activity.getExplain());
        update.set("IsRewardBonus", activity.isRewardBonus());
        update.set("RewardBonus", activity.getRewardBonus());
        update.set("IsRewardCoupon", activity.isRewardCoupon());
        if(!activity.isRewardCoupon()){
            update.set("PunchInCount", 0);
            update.set("EstimatePunchInCount", 0);
            update.set("CouponRuleList", new ArrayList<>());
        }else{
            update.set("EstimatePunchInCount", activity.getEstimatePunchInCount());
            update.set("CouponRuleList", activity.getCouponRuleList());
        }
        update.set("Status", activity.getStatus());
        update.set("OfflineAddress", activity.getOfflineAddress());
        update.set(DBConsts.UPDATOR_ID,activity.getUpdatorId());
        update.set(DBConsts.UPDATOR,activity.getUpdator());
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        var updateResult = mongoTemplate.findAndModify(new Query(criteria), update, PunchInActivity.class);
        return updateResult!=null;
    }

    /**
     * 编辑券
     * @return
     */
    public boolean updateCoupon(long id,List<PunchInActivity.PutInCoupon> coupons){
        Criteria criteria = Criteria.where(DBConsts.ID).is(id);
        Update update = new Update();
        update.set("CouponRuleList", coupons);
        update.set("IsDel", false);
        var updateResult = mongoTemplate.updateFirst(new Query(criteria), update, PunchInActivity.class);
        return updateResult.getModifiedCount() > 0;
    }

    /**
     * 编辑数量
     * @return
     */
    public boolean updateCount(long id,int count,List<PunchInActivity.PutInCoupon> coupons){
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        Criteria criteria = Criteria.where(DBConsts.ID).is(id);
        Update update = new Update();
        update.inc("Count", count);
        update.set("CouponRuleList", coupons);
        update.set(DBConsts.UPDATOR_ID,currentUser.getId());
        update.set(DBConsts.UPDATOR,currentUser.getName());
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        var updateResult = mongoTemplate.updateFirst(new Query(criteria), update, PunchInActivity.class);
        return updateResult.getModifiedCount() > 0;
    }
    /**
     * 获取活动分页数据
     * @param request
     * @return
     */
    public Pager<PunchInActivityDto> getActivityPageList(PunchInActivityListRequest request){
        Criteria criteria = Criteria.where("MallID").is(request.getMallID());
        var now=LocalDateTime.now();
        if(request.getStatus()!=null){
            criteria.and("Status").is(request.getStatus());
        }
        if (request.getTimeStart() != null&&request.getTimeEnd()!=null) {
            criteria.andOperator( new Criteria().orOperator(Criteria.where("StartTime").gte(request.getTimeStart()),Criteria.where("EndTime").lte(request.getTimeEnd())));
        }else if(request.getTimeStart() != null){
            criteria.andOperator(Criteria.where("StartTime").gte(request.getTimeStart()));
        }else if(request.getTimeEnd()!=null){
            criteria.andOperator(Criteria.where("EndTime").lte(request.getTimeEnd()));
        }
        if(StringUtils.isNotEmpty(request.getName())){
            Pattern pattern = Pattern.compile("^.*" + request.getName() + ".*$", Pattern.CASE_INSENSITIVE);
            criteria=criteria.and("Name").regex(pattern);
        }
        Query query = new Query(criteria);
        long totalCount = mongoTemplate.count(query, PunchInActivity.class);
        query.skip((request.getPageIndex() - 1) * request.getPageSize());
        query.limit(request.getPageSize());
        query.with(Sort.by(Sort.Direction.DESC, DBConsts.ID));

        List<PunchInActivity> list = mongoTemplate.find(query, PunchInActivity.class);
        var dto = ModelConverterUtil.toVos(list, PunchInActivityDto.class);
        return new Pager<PunchInActivityDto>(request.getPageIndex(), request.getPageSize(), totalCount, dto);
    }
    /**
     * 变更数量
     * @return
     */
    public PunchInActivity changeCount(long id,Integer estimatePunchInCount,Integer punchInCount,Integer validCount,Integer count ){
        Criteria criteria = Criteria.where(DBConsts.ID).is(id);
        Update update = new Update();
        if(punchInCount!=null){
            update.inc("PunchInCount",punchInCount);
        }
        if(validCount!=null){
            update.inc("ValidCount",validCount);
        }
        if(count!=null){
            update.inc("Count",count);
        }
        return mongoTemplate.findAndModify(new Query(criteria), update, PunchInActivity.class);
    }
}
