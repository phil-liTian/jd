package com.jd.mallcoo.custom.core.repository.mongo.tgl;

import com.jd.mallcoo.custom.contract.base.Pager;
import com.jd.mallcoo.custom.contract.dto.taikoo.GiftInfoListRequest;
import com.jd.mallcoo.custom.contract.dto.taikoo.GiftInfoModel;
import com.jd.mallcoo.custom.core.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.core.repository.mongo.ISortFunction;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.base.PurchaseStatistics;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.CouponInfoModel;
import com.jd.mallcoo.custom.pojo.mongo.custom.taikoo.PointExchangeCouponSetting;
import com.jd.mallcoo.custom.pojo.mongo.custom.taikoo.TglCouponInfoModel;
import org.apache.commons.collections4.CollectionUtils;
import org.apache.commons.lang3.StringUtils;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.FindAndModifyOptions;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.List;
import java.util.Optional;

/**
 * @Author penghaiqing3
 * @Date 2024/12/30 14:43
 * @Desc 太古里 积分兑券配置
 */
@Repository
public class PointExchangeCouponSettingRepository extends BaseRepository<PointExchangeCouponSetting> {

    public Pager<GiftInfoModel> giftInfoList(GiftInfoListRequest request) {
        Criteria criteria = Criteria.where("MallID").is(request.getMallID())
                .and(DBConsts.BIZSTATUS).is(1)
                .and("isShow").is(true)
                .and("showStartTime")
                .lt(LocalDateTime.now())
                .and("showEndTime").gt(LocalDateTime.now());
        if (StringUtils.isNotBlank(request.getStyleTag())) {
            criteria.and("styleTags").is(request.getStyleTag());
        }
        if (Optional.ofNullable(request.getCategoryId()).orElse(0L)>0) {
            criteria.and("categoryId").is(request.getCategoryId());
        }
        if (Optional.ofNullable(request.getSubCategoryId()).orElse(0L)>0) {
            criteria.and("subCategoryId").is(request.getSubCategoryId());
        }

        ISortFunction sortFunction = x -> x.with(Sort.by(Sort.Direction.ASC,
                "weight"));
        return getPage(request.getPageIndex(), request.getPageSize(), criteria, GiftInfoModel.class, sortFunction, null);
    }

    public boolean exchangeCoupon(long id, int count) {
        var criteria = Criteria.where(DBConsts.ID).is(id)
                .and("stockCount").gte(count);

        Update update = new Update();
        update.inc("stockCount", -count);
        FindAndModifyOptions options = new FindAndModifyOptions();
        options.returnNew(true);
        PointExchangeCouponSetting andModify = mongoTemplate.findAndModify(new Query(criteria),
                update, options, PointExchangeCouponSetting.class);
        return andModify != null;
    }

    public void updateCoupons(long id, List<TglCouponInfoModel> coupons) {
        Update update = new Update();
        update.set("coupons", coupons);
        mongoTemplate.updateFirst(new Query(Criteria.where(DBConsts.ID).is(id)),update,PointExchangeCouponSetting.class);
    }

    public void updateCoupons(long id, List<TglCouponInfoModel> coupons,int stockCount) {
        Update update = new Update();
        update.set("coupons", coupons);
        update.set("stockCount",stockCount);
        mongoTemplate.updateFirst(new Query(Criteria.where(DBConsts.ID).is(id)),
                update,PointExchangeCouponSetting.class);
    }


    public List<PointExchangeCouponSetting> queryByTag(long mallID, String tagName) {
        var criteria = Criteria.where(DBConsts.MAll_ID).is(mallID)
                .and("styleTags").is(tagName);
        return query(criteria);
    }
}
