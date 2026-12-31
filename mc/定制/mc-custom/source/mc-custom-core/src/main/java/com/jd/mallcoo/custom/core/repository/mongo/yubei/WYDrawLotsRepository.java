package com.jd.mallcoo.custom.core.repository.mongo.yubei;

import com.jd.mallcoo.custom.common.enums.dlsdgc.SendCouponStatusEnum;
import com.jd.mallcoo.custom.core.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.base.OperateLog;
import com.jd.mallcoo.custom.pojo.mongo.custom.dlsdgc.GiftExchangeOrder;
import com.jd.mallcoo.custom.pojo.mongo.custom.wuyue.GoodsSpecModel;
import com.jd.mallcoo.custom.pojo.mongo.custom.wuyue.WYDrawLots;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2022-05-31
 */
@Repository
public class WYDrawLotsRepository extends BaseRepository<WYDrawLots> {
    /**
     * 根据ID活动
     * @return
     */
    public WYDrawLots getBestTradingById(long id,long mallId) {
        var where = Criteria.where(DBConsts.ID).is(id).and(DBConsts.MAll_ID).is(mallId).and("IsDel").ne(true);
        return mongoTemplate.findOne(new Query(where), WYDrawLots.class);
    }



    /**
     * 更新状态
     */
    public boolean updateDrawLotsStatus(long id, Integer drawStatus, List<GoodsSpecModel> specList, OperateLog log) {
        Criteria criteria = Criteria.where(DBConsts.ID).is(id);
        Update update = new Update();
        if (drawStatus != null) {
            update.set("DrawStatus", drawStatus);//开奖状态
        }
        if(specList != null && specList.size() > 0){
            update.set("GoodsSpecModelList", specList);
        }
        if (log != null) {
            update.push("Logs", log);
        }
        // 检查是否设置了更新字段
        if (update.getUpdateObject().isEmpty()) {
            // 未设置更新字段
            return false;
        }
        var updateResult = mongoTemplate.updateFirst(new Query(criteria), update, WYDrawLots.class);
        return updateResult.getModifiedCount() > 0;
    }



}
