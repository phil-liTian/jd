package com.jd.mallcoo.custom.mpcore.repository.mongo.dlsdgc;

import com.jd.mallcoo.custom.common.utils.DateTimeUtil;
import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.request.dlsdgc.GiftActivityDetailRequest;
import com.jd.mallcoo.custom.mp.contract.request.dlsdgc.GiftCouponInfoListRequest;
import com.jd.mallcoo.custom.mp.contract.request.dlsdgc.GiftExchangeOrderListRequest;
import com.jd.mallcoo.custom.mp.contract.response.dlsdgc.GiftCouponInfoResponse;
import com.jd.mallcoo.custom.mp.contract.response.dlsdgc.GiftExchangeOrderResponse;
import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.dlsdgc.GiftCouponInfo;
import org.apache.commons.lang3.StringUtils;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

@Repository
public class GiftCouponInfoRepository extends BaseRepository<GiftCouponInfo> {

    /**
     * 根据ID获取礼品信息
     * @param id
     * @return
     */
    public GiftCouponInfo getGiftCoupon(long id) {
        GiftCouponInfo entity = GiftCouponInfo.CreateEntity(GiftCouponInfo.class);
        entity.setId(id);
        return queryById(entity);
    }

    /**
     * 调整投放券库存
     * @param id
     * @param count
     * @return
     */
    public  boolean UpdateCouponCount(long id,int count)
    {
        Criteria criteria = Criteria.where(DBConsts.ID).is(id);
        Update update = new Update();
        update.inc("RemainCount",-count);
        var updateResult = mongoTemplate.updateFirst(new Query(criteria), update, GiftCouponInfo.class);
        return updateResult.getModifiedCount() > 0;
    }

    public Pager<GiftCouponInfoResponse> qryGiftCouponListPage(GiftCouponInfoListRequest req) {
        Criteria criteria = Criteria.where("MallID").is(req.getMallID());
        //类型  展示时间  标题名称
        if (StringUtils.isNotEmpty(req.getId())) {
            criteria.and("ActivityID").is(Long.parseLong(req.getId()));
        }
        //类型  标题名称
        if (StringUtils.isNotEmpty(req.getCouponName())) {
            criteria.and("CouponName").regex(".*" + req.getCouponName() + ".*");
        }
        //类型 标题名称
        if (StringUtils.isNotEmpty(req.getGiftName())) {
            criteria.and("GiftName").regex(".*" + req.getGiftName() + ".*");
        }
        return getPage(req.getPageIndex(), req.getPageSize(), criteria, GiftCouponInfoResponse.class);
    }



}
