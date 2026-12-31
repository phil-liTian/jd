package com.jd.mallcoo.custom.core.repository.mongo.xtd;

import com.jd.mallcoo.custom.core.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.xtd.bindcar.XTDBindCarSetting;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

/**
 * @author liuxiaoqing45
 * @date 2024-11-22
 */
@Repository
public class XTDBindCarSettingRepository extends BaseRepository<XTDBindCarSetting> {

    /**
     * 获取集团和商场配置
     * @return
     */
    public XTDBindCarSetting getGroupSetting(long groupId){
        var criteria=Criteria.where(DBConsts.IS_DEL).is(false).and("ProjectType").is(1).and("ProjectId").is(groupId);
        // 执行查询
        return  mongoTemplate.findOne(new Query(criteria), XTDBindCarSetting.class);
    }

    /**
     * 获取配置
     * @param projectId
     * @param projectType
     * @return
     */
    public  XTDBindCarSetting getSetting( long projectId, int projectType){
        Criteria criteria = Criteria.where("ProjectId").is(projectId).and("ProjectType").is(projectType).and(DBConsts.IS_DEL).is(false);
        return mongoTemplate.findOne(new Query(criteria),XTDBindCarSetting.class);
    }
}