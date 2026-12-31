package com.jd.mallcoo.custom.core.repository.mongo.xinghe;

import com.jd.mallcoo.custom.core.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.xinghe.BindCarSetting;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

/**
 * @author liuxiaoqing45
 * @date 2024-11-22
 */
@Repository
public class BindCarSettingRepository extends BaseRepository<BindCarSetting> {

    /**
     * 获取集团和商场配置
     * @return
     */
    public BindCarSetting getGroupSetting(long groupId){
        var criteria=Criteria.where(DBConsts.IS_DEL).is(false).and("ProjectType").is(1).and("ProjectId").is(groupId);
        // 执行查询
        return  mongoTemplate.findOne(new Query(criteria), BindCarSetting.class);
    }
}
