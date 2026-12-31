package com.jd.mallcoo.custom.mpcore.repository.mongo.xhj;

import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.xhj.ScrollMessageConfig;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import org.springframework.data.mongodb.core.FindAndModifyOptions;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;

@Repository
public class ScrollMessageConfigRepository extends BaseRepository<ScrollMessageConfig> {
    /**
     * 根据mallId获取配置
     * @return
     */
    public ScrollMessageConfig getConfigByMallId(long mallId){
        var where = Criteria.where(DBConsts.MAll_ID).is(mallId).and("IsDel").ne(true);
        return mongoTemplate.findOne(new Query(where), ScrollMessageConfig.class);
    }

    /**
     * 更新配置
     * @return
     */
    public ScrollMessageConfig UpdateConfig(ScrollMessageConfig config){
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        Criteria criteria = Criteria.where(DBConsts.ID).is(config.getId());
        Update update = new Update();
        update.set("Message", config.getMessage());
        update.set("HasShow",config.isHasShow());
        update.set("Url",config.getUrl());
        update.set("SystemId",config.getSystemId());
        update.set(DBConsts.UPDATOR_ID,currentUser.getId());
        update.set(DBConsts.UPDATOR,currentUser.getName());
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        FindAndModifyOptions options=new FindAndModifyOptions();
        options.returnNew(true);
        var newConfig = mongoTemplate.findAndModify(new Query(criteria), update, options,ScrollMessageConfig.class);
        return newConfig;
    }
}
