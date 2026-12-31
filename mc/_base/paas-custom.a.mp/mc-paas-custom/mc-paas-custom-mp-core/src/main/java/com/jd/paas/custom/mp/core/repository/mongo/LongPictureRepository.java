package com.jd.paas.custom.mp.core.repository.mongo;

import com.jd.paas.custom.common.enums.DBConst;
import com.jd.paas.custom.pojo.mongo.longPicture.LongPicture;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;

/**
 * @author liuxiaoqing45
 * @date 2025-03-27
 */
@Repository
public class LongPictureRepository extends GrandJoyBaseRepository<LongPicture, Long> {

    /**
     * 删除数据
     * @param mallId
     * @param id
     * @return
     */
    public LongPicture deleteByIdAndMallId(long mallId, long id) {
        Criteria criteria = Criteria.where("MallID").is(mallId)
                .and(DBConst.ID).is(id);
        return findOneAndUpdate(new Query(criteria), new Update().set("IsDel", true).set("UpdateTime", LocalDateTime.now()));
    }

    /**
     * 更新数据
     * @param longPicture
     * @return
     */
    public LongPicture updateLongPicture(LongPicture longPicture){
        Criteria criteria = Criteria.where("MallID").is(longPicture.getMallId())
                .and(DBConst.ID).is(longPicture.getId());
        Update update= new Update();
        update.set("UpdatorID",longPicture.getUpdaterId());
        update.set("Updator",longPicture.getUpdater());
        update.set("UpdateTime",LocalDateTime.now());
        update.set("ShopName",longPicture.getShopName());
        update.set("ShopID",longPicture.getShopId());
        update.set("ShopLogo",longPicture.getShopLogo());
        update.set("ShopDoorNo",longPicture.getShopDoorNo());
        update.set("Title",longPicture.getTitle());
        update.set("OuterLinkUrl",longPicture.getOuterLinkUrl());
        update.set("ShowTimeStart",longPicture.getShowTimeStart());
        update.set("ShowTimeEnd",longPicture.getShowTimeEnd());
        update.set("Photo",longPicture.getPhoto());
        return findOneAndUpdate(new Query(criteria), update);
    }
}