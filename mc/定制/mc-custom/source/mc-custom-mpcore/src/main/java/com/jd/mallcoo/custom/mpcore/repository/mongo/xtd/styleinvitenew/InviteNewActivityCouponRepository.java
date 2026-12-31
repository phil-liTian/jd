package com.jd.mallcoo.custom.mpcore.repository.mongo.xtd.styleinvitenew;

import com.jd.mallcoo.custom.common.utils.ModelConverterUtil;
import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.dto.xtd.styleinvitenew.InviteNewActivityCouponDto;
import com.jd.mallcoo.custom.mp.contract.request.xtd.styleinvitenew.InviteNewActivityCouponListRequest;
import com.jd.mallcoo.custom.mp.contract.request.xtd.styleinvitenew.UpdateInviteNewActivityCouponRequest;
import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.xtd.styleinvitenew.InviteNewActivityCoupon;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import org.apache.commons.lang3.StringUtils;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.BulkOperations;
import org.springframework.data.mongodb.core.FindAndModifyOptions;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.data.util.Pair;
import org.springframework.stereotype.Repository;
import org.springframework.util.CollectionUtils;

import java.time.LocalDateTime;
import java.util.List;
import java.util.regex.Pattern;

/**
 * @author liuxiaoqing45
 * @date 2022-11-17
 */
@Repository
public class InviteNewActivityCouponRepository extends BaseRepository<InviteNewActivityCoupon> {
    /**
     * 获取配置
     * @return
     */
    public List<InviteNewActivityCoupon> getCoupons(long mallId, long activityId){
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(mallId).and("ActivityId").is(activityId).and(DBConsts.IS_DEL).ne(true);
        return mongoTemplate.find(new Query(criteria), InviteNewActivityCoupon.class);
    }

    /**
     * 更新状态
     * @return
     */
    public boolean updateStatusByActivityId(int status,long activityId){
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        Criteria criteria = Criteria.where("ActivityId").is(activityId);
        Update update = new Update();
        update.set(DBConsts.UPDATOR_ID,currentUser.getId());
        update.set(DBConsts.UPDATOR,currentUser.getName());
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        if(status==-1){
            update.set("IsDel",true);
        }
        update.set("Status",status);
        var result = mongoTemplate.updateMulti(new Query(criteria), update, InviteNewActivityCoupon.class);
        return result.getModifiedCount()>0;
    }

    /**
     * 批量操作
     */
    public  void bulkOps( List<InviteNewActivityCoupon> addCoupons,List<Pair<Query, Update>> updateCoupons){
        BulkOperations operations = mongoTemplate.bulkOps(BulkOperations.BulkMode.UNORDERED, InviteNewActivityCoupon.class);
        if(!CollectionUtils.isEmpty(updateCoupons)){
            operations.upsert(updateCoupons);
        }
        if(!CollectionUtils.isEmpty(addCoupons)){
            operations.insert(addCoupons);
        }
        operations.execute();
    }

    /**
     * 分页获取记录
     * @param request
     * @return
     */
    public Pager<InviteNewActivityCouponDto> getActivityCouponList(InviteNewActivityCouponListRequest request){
        Criteria criteria = Criteria.where("MallID").is(request.getMallID());
        Criteria cri=null;
        if(StringUtils.isNotEmpty(request.getCouponName())){
            Pattern pattern = Pattern.compile("^.*" + request.getCouponName() + ".*$", Pattern.CASE_INSENSITIVE);
            criteria=criteria.and("CouponName").regex(pattern);
        }
        if(request.getStatus()!=null){
            criteria.and("Status").is(request.getStatus());
        }else{
            criteria.and("Status").in(0,1);
        }
        if(request.getShopId()!=null){
            criteria.and("ShopId").is(request.getShopId());
        }
        criteria.and("ActivityId").is(request.getActivityId());
        Query query = new Query(criteria);
        long totalCount = mongoTemplate.count(query, InviteNewActivityCoupon.class);
        query.skip((request.getPageIndex() - 1) * request.getPageSize());
        query.limit(request.getPageSize());
        query.with(Sort.by(Sort.Direction.DESC, DBConsts.ID));

        List<InviteNewActivityCoupon> list = mongoTemplate.find(query, InviteNewActivityCoupon.class);
        var dto = ModelConverterUtil.toVos(list, InviteNewActivityCouponDto.class);
        return new Pager(request.getPageIndex(), request.getPageSize(), totalCount, dto);
    }

    /**
     * 获取券
     * @return
     */
    public InviteNewActivityCoupon getCoupon(long mallId, long id){
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(mallId).and(DBConsts.ID).is(id).and(DBConsts.IS_DEL).ne(true);
        return mongoTemplate.findOne(new Query(criteria), InviteNewActivityCoupon.class);
    }

    /**
     * 更新券信息
     * @return
     */
    public InviteNewActivityCoupon updateCoupon(UpdateInviteNewActivityCouponRequest request){
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        Criteria criteria = Criteria.where(DBConsts.ID).is(request.getId());
        Update update = new Update();
        update.set(DBConsts.UPDATOR_ID,currentUser.getId());
        update.set(DBConsts.UPDATOR,currentUser.getName());
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        update.set("CouponName", request.getCouponName());
        update.set("CouponSubtitle", request.getCouponSubtitle());
        update.set("ShopName", request.getShopName());
        update.set("ShopLogo", request.getShopLogo());
        update.set("ShopPhoto", request.getShopPhoto());
        update.set("SharePicture",request.getSharePicture());
        update.set("RewardCount",request.getRewardCount());
        if(request.getUpdatePutInCount()!=0){
            update.inc("RemainCount",request.getUpdatePutInCount());
            update.inc("PutInCount",request.getUpdatePutInCount());
        }
        var options=new FindAndModifyOptions();
        options.returnNew(true);
        return mongoTemplate.findAndModify(new Query(criteria), update, InviteNewActivityCoupon.class);
    }

    /**
     * 更新状态
     * @return
     */
    public boolean updateStatus(int status,long id){
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        Criteria criteria = Criteria.where(DBConsts.ID).is(id);
        Update update = new Update();
        update.set(DBConsts.UPDATOR_ID,currentUser.getId());
        update.set(DBConsts.UPDATOR,currentUser.getName());
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        if(status==-1){
            update.set("IsDel",true);
        }else{
            update.set("IsDel",false);
        }
        update.set("Status",status);
        var result = mongoTemplate.findAndModify(new Query(criteria), update, InviteNewActivityCoupon.class);
        return result !=null;
    }

    /**
     * 判断商户是否存在
     * @param activityId
     * @param shopId
     * @return
     */
    public boolean existsByShopId(long activityId,long shopId){
        Criteria criteria = Criteria.where("ActivityId").is(activityId).and("ShopId").is(shopId)
                .and("Status").in(0,1);
       return mongoTemplate.exists(new Query(criteria),InviteNewActivityCoupon.class);
    }

    /**
     * 券信息
     * @return
     */
    public List<InviteNewActivityCoupon> getCoupons(long mallId, List<Long> ids){
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(mallId).and(DBConsts.ID).in(ids);
        return mongoTemplate.find(new Query(criteria), InviteNewActivityCoupon.class);
    }
}
