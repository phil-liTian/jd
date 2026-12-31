package com.jd.mallcoo.custom.mpcore.repository.mongo.zhonghuan;

import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.tianhuan.nationalCoupon.NationalActivity;
import com.jd.mallcoo.custom.pojo.mongo.custom.zhaoshang.DoorConfig;
import com.jd.mallcoo.custom.pojo.mongo.custom.zhonghuan.ReserveParkingSpaceConfig;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;

/**
 * @author liuxiaoqing45
 * @date 2025/11/11
 */
@Repository
public class ReserveParkingSpaceConfigRepository extends BaseRepository<ReserveParkingSpaceConfig> {

    /**
     * 获取配置
     * @param mallId
     * @return
     */
    public ReserveParkingSpaceConfig getConfig(long mallId) {
        var where = Criteria.where(DBConsts.MAll_ID).is(mallId).and("IsDel").ne(true);
        return mongoTemplate.findOne(new Query(where), ReserveParkingSpaceConfig.class);
    }

    /**
     * 更新配置
     * @param config
     * @return
     */
    public ReserveParkingSpaceConfig updateConfig(ReserveParkingSpaceConfig config) {
        var criteria = Criteria.where(DBConsts.MAll_ID).is(config.getMallid()).and("IsDel").ne(true);
        Update update = new Update();
        update.set("BannerInfo",config.getBannerInfo());
        update.set("ServiceContent",config.getServiceContent());
        update.set("CustomerServicePhone",config.getCustomerServicePhone());
        update.set("CardTypeIds",config.getCardTypeIds());
        update.set("UseAgreement",config.getUseAgreement());
        update.set("ParkCode",config.getParkCode());
        update.set("ParkName",config.getParkName());
        update.set("BookingPlaceId",config.getBookingPlaceId());
        update.set("BookingPlaceName",config.getBookingPlaceName());
        update.set("PlateLimitByPerson",config.getPlateLimitByPerson());
        update.set(DBConsts.UPDATOR_ID,config.getUpdatorId());
        update.set(DBConsts.UPDATOR,config.getUpdator());
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        return mongoTemplate.findAndModify
                (new Query(criteria), update, ReserveParkingSpaceConfig.class);
    }
}
