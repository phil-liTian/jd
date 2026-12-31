package com.jd.mallcoo.custom.mpcore.repository.mongo.xinghe;

import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.xinghe.BindCarSetting;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;

/**
 * @author liuxiaoqing45
 * @date 2024-11-21
 */
@Repository
public class BindCarSettingRepository extends BaseRepository<BindCarSetting> {

    /**
     * 获取配置
     * @param projectId
     * @param projectType
     * @return
     */
    public  BindCarSetting getSetting( long projectId, int projectType){
        Criteria criteria = Criteria.where("ProjectId").is(projectId).and("ProjectType").is(projectType);
        return mongoTemplate.findOne(new Query(criteria),BindCarSetting.class);
    }

    /**
     * 更新数据
     * @param bindCarSetting
     * @return
     */
    public  BindCarSetting updateSetting(BindCarSetting bindCarSetting){
        Criteria criteria = Criteria.where("ProjectId").is(bindCarSetting.getProjectId())
                .and("ProjectType").is(bindCarSetting.getProjectType()).and(DBConsts.IS_DEL).is(false);
        Update update = new Update();
        CMSUserDTO currUser= AuthContextUtil.getCurrentUser();
        update.set("BindCarNumber",bindCarSetting.getBindCarNumber());
        update.set("MonthNumberLimited",bindCarSetting.getMonthNumberLimited());
        update.set("MonthPlateNoBindUserNumberLimited",bindCarSetting.getMonthPlateNoBindUserNumberLimited());
        update.set("MonthPlateNoNumberLimited",bindCarSetting.getMonthPlateNoNumberLimited());
        update.set(DBConsts.UPDATOR_ID,currUser.getId());
        update.set(DBConsts.UPDATOR,currUser.getName());
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        return mongoTemplate.findAndModify
                (new Query(criteria), update, BindCarSetting.class);
    }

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
