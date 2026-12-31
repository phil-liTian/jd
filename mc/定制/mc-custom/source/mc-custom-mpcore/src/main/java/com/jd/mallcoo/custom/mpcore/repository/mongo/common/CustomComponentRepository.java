package com.jd.mallcoo.custom.mpcore.repository.mongo.common;

import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.common.CustomComponent;
import org.springframework.data.mongodb.core.FindAndModifyOptions;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

/**
 * @author liuxiaoqing45
 * @date 2023-10-28
 */
@Repository
public class CustomComponentRepository extends BaseRepository<CustomComponent> {

    /**
     * 获取组件内容
     *
     * @return
     */
    public CustomComponent getComponent(long mallId, String code) {
        var where= Criteria.where(DBConsts.MAll_ID).is(mallId)
                .and("ComponentCode").is(code);
        return mongoTemplate.findOne(new Query(where),CustomComponent.class);
    }

    /**
     * 判断code是否存在
     * @param mallId
     * @param code
     * @return
     */
    public boolean existsByCode(long mallId, String code){
        var where= Criteria.where(DBConsts.MAll_ID).is(mallId)
                .and("ComponentCode").is(code);
        return mongoTemplate.exists(new Query(where),CustomComponent.class);
    }

    /**
     * 更新成功
     * @param component
     * @return
     */
    public CustomComponent updateComponent(CustomComponent component){
        var where= Criteria.where(DBConsts.MAll_ID).is(component.getMallid())
                .and("ComponentCode").is(component.getComponentCode());
        Update update = new Update();
        update.set("ComponentContent",component.getComponentContent());
        update.set(DBConsts.UPDATE_TIME, component.getUpdateTime());
        update.set(DBConsts.UPDATOR,component.getUpdator());
        update.set(DBConsts.UPDATOR_ID,component.getUpdatorId());
        Query query = new Query(where);
        FindAndModifyOptions options=new FindAndModifyOptions();
        options.returnNew(true);
        return mongoTemplate.findAndModify(new Query(where),update,CustomComponent.class);
    }
}
