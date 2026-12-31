package com.jd.mallcoo.mp.user.pmsn.core.dao;

import com.jd.mallcoo.mp.user.common.ModelConverter;
import com.jd.mallcoo.mp.user.common.Pager;
import com.jd.mallcoo.mp.user.contract.pmsn.GetSysPermissionConfigRequest;
import com.jd.mallcoo.mp.user.contract.pmsn.dto.SysPermissionConfigDTO;
import com.jd.mallcoo.mp.user.pojo.SysPermissionConfig;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.MongoTemplate;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Component;

import java.util.ArrayList;
import java.util.List;

/**
 * 系统层级仓储
 *
 * @author xingyuyang
 * @date 2022-04-20
 */
@Component
public class SysPermissionConfigDao {

    private static final String ID = "_id";
    private static final String PermissionType = "PermissionType";
    private static final String ConfigType = "ConfigType";
    private static final String MallGroupID = "MallGroupID";
    private static final String MallGroupName = "MallGroupName";
    private static final String MallID = "MallID";
    private static final String MallName = "MallName";
    private static final String CreatorID = "CreatorID";
    private static final String Creator = "Creator";
    private static final String CreateTime = "CreateTime";
    private static final String UpdatorID = "UpdatorID";
    private static final String Updator = "Updator";
    private static final String UpdateTime = "UpdateTime";
    private static final String Status = "Status";
    private static final Class<SysPermissionConfig> SYSPERMISSIONCONFIG_CLASS = SysPermissionConfig.class;

    /**
     * 默认排序
     */
    private final static Sort DEFAULT_SORT = Sort.by(Sort.Order.asc(ID));

    @Autowired
    private MongoTemplate mongoTemplate;

    /**
     * 保存系统权限配置
     */
    public long saveSysPermissionConfig(SysPermissionConfig entity) {
        mongoTemplate.insert(entity);
        return entity.getId();
    }

    /**
     * 分页查询系统权限配置列表
     */
    public Pager<SysPermissionConfigDTO> getPage(GetSysPermissionConfigRequest request) {
        var permissionType = request.getPermissionType();
        var mallId = request.getMallId();
        var mallGroupId = request.getMallGroupId();
        var pageIndex = request.getPageIndex();
        var pageSize = request.getPageSize();

        Criteria criteria = Criteria.where(Status).is(1);
        if (permissionType != null) {
            criteria.and(PermissionType).is(permissionType);
        }
        if (mallId != null && mallId > 0) {
            criteria.and(MallID).is(mallId);
        }
        if (mallGroupId != null && mallGroupId > 0) {
            criteria.and(MallGroupID).is(mallGroupId);
        }
        Query query = new Query(criteria);
        long count = this.mongoTemplate.count(query, SYSPERMISSIONCONFIG_CLASS);
        List<SysPermissionConfig> data = new ArrayList<>();
        if (count > 0) {
            query.skip((long) (pageIndex - 1) * pageSize);
            query.limit(pageSize);
            query.with(DEFAULT_SORT);
            data = this.mongoTemplate.find(query, SYSPERMISSIONCONFIG_CLASS);
        }
        return new Pager<>(pageIndex, pageSize, count, ModelConverter.toVos(data, SysPermissionConfigDTO.class));
    }

    public SysPermissionConfig getSysPermissionConfigById(Long id) {
        Query query = new Query(Criteria.where(ID).is(id).and(Status).is(1));
        return mongoTemplate.findOne(query, SYSPERMISSIONCONFIG_CLASS);
    }
}
