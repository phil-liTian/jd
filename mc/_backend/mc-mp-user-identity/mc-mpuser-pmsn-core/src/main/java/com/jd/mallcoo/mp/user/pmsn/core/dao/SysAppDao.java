package com.jd.mallcoo.mp.user.pmsn.core.dao;

import com.jd.mallcoo.mp.user.pojo.SysApp;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.MongoTemplate;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Component;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 系统层级仓储
 *
 * @author xingyuyang
 * @date 2022-03-29
 */
@Component
public class SysAppDao {

    private static final String ID = "_id";
    private static final String SysName = "SysName";
    private static final String SysID = "SysID";
    private static final String APPID = "APPID";
    private static final String APPName = "APPName";
    private static final String Desc = "Desc";
    private static final String MenuType = "MenuType";
    private static final String DisName = "DisName";
    private static final String Icon = "Icon";
    private static final String Url = "Url";
    private static final String NameIcon = "NameIcon";
    private static final String CreatorID = "CreatorID";
    private static final String Creator = "Creator";
    private static final String CreateTime = "CreateTime";
    private static final String UpdatorID = "UpdatorID";
    private static final String Updator = "Updator";
    private static final String UpdateTime = "UpdateTime";
    private static final String Status = "Status";
    private static final Class<SysApp> SYSAPP_CLASS = SysApp.class;

    /**
     * 默认排序
     */
    private final static Sort DEFAULT_SORT = Sort.by(Sort.Order.desc(ID));

    @Autowired
    private MongoTemplate mongoTemplate;

    /**
     * 保存系统层级
     */
    public long saveSysApp(SysApp entity) {

        if (entity.getId() > 0) {
            Query query = new Query(Criteria.where(ID).is(entity.getId()));
            Update update = new Update()
                    .set(APPName, entity.getAppName())
                    .set(APPID, entity.getAppId())
                    .set(Desc, entity.getDesc())
                    .set(MenuType, entity.getMenuType())
                    .set(Url, entity.getUrl())
                    .set(Icon, entity.getIcon())
                    .set(NameIcon, entity.getNameIcon())
                    .set(DisName, entity.getDisName())
                    .set(Updator, entity.getUpdator())
                    .set(UpdatorID, entity.getUpdatorId())
                    .set(UpdateTime, LocalDateTime.now());
            mongoTemplate.updateFirst(query, update, SYSAPP_CLASS);

        } else {
            mongoTemplate.insert(entity);
        }
        return entity.getId();
    }

    /**
     * 通过ID查询系统层级（状态正常）
     */
    public SysApp getSysAppById(long id) {
        Query query = new Query(Criteria.where(ID).is(id).and(Status).is(1));
        return mongoTemplate.findOne(query, SYSAPP_CLASS);
    }

    /**
     * 通过ID删除系统层级
     */
    public Boolean deleteSysAppById(long id, String userName, Long userId) {

        Query query = new Query(Criteria.where(ID).is(id));
        Update update = new Update()
                .set(Status, -1)
                .set(Updator, userName)
                .set(UpdatorID, userId)
                .set(UpdateTime, LocalDateTime.now());
        mongoTemplate.updateFirst(query, update, SYSAPP_CLASS);

        return true;
    }

    /**
     * 查询有效系统层级
     */
    public List<SysApp> getSysAppList() {
        Query query = new Query(Criteria.where(Status).is(1));
        var list = mongoTemplate.find(query, SYSAPP_CLASS);
        return list;
    }

    /**
     * 通过APPID查询系统
     */
    public SysApp getSysAppByAppId(Integer appId) {
        Criteria cert = Criteria.where(APPID).is(appId);
        Query query = new Query(cert);
        return mongoTemplate.findOne(query, SYSAPP_CLASS);
    }

    /**
     * 查询已存在的appid
     */
    public SysApp getExistByAppId(long id, Integer appId) {
        Criteria cert = Criteria.where(APPID).is(appId);
        if (id > 0) {
            cert.and(ID).ne(id);
        }
        Query query = new Query(cert);
        return mongoTemplate.findOne(query, SYSAPP_CLASS);
    }
}
