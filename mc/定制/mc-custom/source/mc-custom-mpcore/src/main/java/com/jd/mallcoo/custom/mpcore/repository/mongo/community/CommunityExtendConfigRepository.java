package com.jd.mallcoo.custom.mpcore.repository.mongo.community;

import com.alibaba.fastjson.JSON;
import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.base.OperateLog;
import com.jd.mallcoo.custom.pojo.mongo.custom.community.CommunityConfig;
import com.jd.mallcoo.custom.pojo.mongo.custom.community.CommunityExtendConfig;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import org.springframework.data.mongodb.core.FindAndModifyOptions;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;

@Repository
public class CommunityExtendConfigRepository extends BaseRepository<CommunityExtendConfig> {
    /**
     *根据mallId获取config
     * @return
     */
    public CommunityExtendConfig getConfigByMallId(long mallId){
        var where= Criteria.where(DBConsts.MAll_ID).is(mallId).and(DBConsts.IS_DEL).ne(true);
        var config= mongoTemplate.findOne(new Query(where),CommunityExtendConfig.class);
        return  config;
    }

    /**
     * 更新配置
     * @param config
     * @return
     */
    public CommunityExtendConfig updateConfig(CommunityExtendConfig config){
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        Criteria criteria = Criteria.where(DBConsts.ID).is(config.getId());
        Update update = new Update();
        update.set("HasScanImage", config.isHasScanImage());
        update.set("HasScanText", config.isHasScanText());
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        update.set(DBConsts.UPDATOR,currentUser.getName());
        update.set(DBConsts.UPDATOR_ID,currentUser.getId());
        Query query = new Query(criteria);
        FindAndModifyOptions options=new FindAndModifyOptions();
        options.returnNew(true);
        return  mongoTemplate.findAndModify(query, update, options, CommunityExtendConfig.class);
    }
}
