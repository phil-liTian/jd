package com.jd.mallcoo.custom.mpcore.repository.mongo.yubei;

import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.yubei.PunchInConfig;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;

/**
 * @author liuxiaoqing45
 * @date 2022-07-05
 */
@Repository
public class PunchInConfigRepository extends BaseRepository<PunchInConfig> {
    /***
     * 更新
     * @return
     */
    public boolean updateConfig(PunchInConfig config){
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        Criteria criteria = Criteria.where(DBConsts.ID).is(config.getId());
        Update update = new Update();
        update.set(DBConsts.UPDATOR_ID,currentUser.getId());
        update.set(DBConsts.UPDATOR,currentUser.getName());
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        update.set("PunchInSuccessTip",config.getPunchInSuccessTip());
        update.set("OpenStockReminder",config.isOpenStockReminder());
        if(config.isOpenStockReminder()){
            update.set("StockReminder",config.getStockReminder());
        }else{
            update.set("StockReminder",null);
        }
        var result = mongoTemplate.findAndModify(new Query(criteria), update, PunchInConfig.class);
        return result !=null;
    }

    /**
     * 根据MallIDjk
     * @param mallId
     * @return
     */
    public PunchInConfig getConfig(long mallId){
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(mallId);
        return  mongoTemplate.findOne(new Query(criteria),PunchInConfig.class);
    }
}
