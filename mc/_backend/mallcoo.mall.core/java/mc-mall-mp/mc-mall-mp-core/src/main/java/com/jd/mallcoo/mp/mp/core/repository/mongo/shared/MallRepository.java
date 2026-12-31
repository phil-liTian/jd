package com.jd.mallcoo.mp.mp.core.repository.mongo.shared;

import com.jd.mallcoo.mp.common.Pager;
import com.jd.mallcoo.mp.common.enums.Status;
import com.jd.mallcoo.mp.common.enums.maintenance.MaintenanceStatus;
import com.jd.mallcoo.mp.mp.core.repository.mongo.base.SPMallBaseRepository;
import com.jd.mallcoo.mp.pojo.entity.group.Mall;
import com.mongodb.client.result.UpdateResult;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.*;
import java.util.regex.Pattern;
import java.util.stream.Collectors;

/**
 * 项目版商场 Repository
 * 对应数据库: Mallcoo
 */
@Repository
public class MallRepository extends SPMallBaseRepository<Mall, Long> {

    // ==================== MongoDB 字段常量 ====================
    private static final String ID = "_id";
    private static final String STATUS = "Status";
    private static final String MALL_TYPE = "MallType";
    private static final String CITY = "City";
    private static final String ONLINE = "Online";
    private static final String IS_ONLINE = "IsOnline";
    private static final String NAME = "Name";
    private static final String EN_NAME = "ENName";
    private static final String PIN_YIN = "PinYin";
    private static final String GROUP_ID = "GroupID";
    private static final String GROUP_NAME = "GroupName";
    private static final String SUB_GROUP_ID = "SubGroupID";
    private static final String SUB_GROUP_NAME = "SubGroupName";
    private static final String UPDATE_TIME = "UpdateTime";
    private static final String UPDATOR_ID = "UpdatorID";
    private static final String UPDATOR = "Updator";
    private static final String LOCATION = "Location";
    private static final String DISTRICT = "District";
    private static final String ADDRESS = "Address";
    private static final String AREA_ID = "AreaID";
    private static final String AREA_NAME = "AreaName";
    private static final String CITY_AREA_ID = "CityAreaID";
    private static final String CITY_AREA_NAME = "CityAreaName";
    private static final String PROJECT_TYPE_ID = "ProjectTypeID";
    private static final String PROJECT_TYPE_NAME = "ProjectTypeName";
    private static final String PROJECT_LEVEL_ID = "ProjectLevelID";
    private static final String PROJECT_LEVEL_NAME = "ProjectLevelName";
    private static final String PRODUCTS = "Products";
    private static final String PRODUCT_DESC = "ProductDesc";
    private static final String BUSINESS_MANAGER = "BusinessManager";
    private static final String PROJECT_MANAGER = "ProjectManager";
    private static final String CUSTOMER_MANAGER = "CustomerManager";
    private static final String MANAGER = "Manager";
    private static final String MANAGER_POSITION = "ManagerPosition";
    private static final String MANAGER_MOBILE = "ManagerMobile";
    private static final String MANAGER_EMAIL = "ManagerEmail";
    private static final String CONTACTS = "Contacts";
    private static final String CONTACTS_POSITION = "ContactsPosition";
    private static final String CONTACTS_MOBILE = "ContactsMobile";
    private static final String CONTACTS_EMAIL = "ContactsEmail";
    private static final String MALL_AREA = "MallArea";
    private static final String OPEN_TIME = "OpenTime";
    private static final String LOSS = "Loss";
    private static final String LOSS_TIME = "LossTime";
    private static final String LOSS_REASON = "LossReason";
    private static final String LOSS_TYPE_ID = "LossTypeID";
    private static final String LOSS_TYPE = "LossType";
    private static final String THIRD_SUPPLIER = "ThirdSupplier";
    private static final String SERVICE_END_TIME = "ServiceEndTime";
    private static final String MAINTENANCE_STATUS = "MaintenanceStatus";
    private static final String MAINTENANCE_IS_FORCED_DISUSE = "MaintenanceIsForcedDisuse";
    private static final String MAINTENANCE_END_TIME = "MaintenanceEndTime";
    private static final String MAINTENANCE_IS_EMERGENCY_DELAY = "MaintenanceIsEmergencyDelay";
    private static final String MAINTENANCE_AREA_ID = "MaintenanceAreaID";
    private static final String MAINTENANCE_RENEWAL = "MaintenanceRenewal";
    private static final String MAINTENANCE_ONLINE_TIME = "MaintenanceOnlineTime";

    // ==================== 缓存的正则表达式 Pattern ====================
    private static final Pattern NAME_PATTERN_CACHE = Pattern.compile(".*", Pattern.CASE_INSENSITIVE);

    public List<Mall> findListByCriteria(Criteria criteria) {
        return getMongoTemplate().find(Query.query(criteria), getEntityClass());
    }

    public List<Mall> findList(Query query) {
        return getMongoTemplate().find(query, getEntityClass());
    }

    /**
     * 根据Query查询商场列表（兼容方法）
     */
    public List<Mall> getList(Query query) {
        return getMongoTemplate().find(query, getEntityClass());
    }

    /**
     * 根据Criteria查询商场列表（兼容方法）
     */
    public List<Mall> getList(Criteria criteria) {
        return getMongoTemplate().find(Query.query(criteria), getEntityClass());
    }

    /**
     * 根据ID查询商场
     * @param id 商场ID
     * @return 商场实体
     */
    public Mall findById(Long id) {
        Criteria criteria = Criteria.where(ID).is(id);
        Query query = Query.query(criteria);
        return getMongoTemplate().findOne(query, getEntityClass());
    }

    public Mall findByIdAndStatus(Long id, Integer status) {
        Criteria criteria = Criteria.where(ID).is(id)
            .and(STATUS).is(status);
        Query query = Query.query(criteria);
        return getMongoTemplate().findOne(query, getEntityClass());
    }

    public List<Mall> findListByStatus(Integer status) {
        Criteria criteria = Criteria.where(STATUS).is(status);
        return findListByCriteria(criteria);
    }


    public List<Mall> findListByIdListAndMallType(List<Long> idList, int mallType) {
        Criteria criteria = Criteria.where(ID).in(idList)
                .and(MALL_TYPE).is(mallType);
        return findListByCriteria(criteria);
    }

    public void deleteMall(Long mid, Long updatorId, String updator) {
        Query query = Query.query(Criteria.where(ID).is(mid));
        Update update = Update.update(UPDATE_TIME, LocalDateTime.now())
                .set(UPDATOR_ID, updatorId)
                .set(UPDATOR, updator)
                .set(STATUS, Status.Deleted.getCode());
        getMongoTemplate().updateFirst(query, update, getEntityClass());
    }

    public List<Mall> findAll() {
        return getMongoTemplate().findAll(getEntityClass());
    }

    public UpdateResult updateMany(Query query, Update update) {
       return getMongoTemplate().updateMulti(query, update, getEntityClass());
    }

    public List<Mall> findListByGroup(Long groupId) {
        Query query = new Query()
                .addCriteria(Criteria.where(GROUP_ID).is(groupId))
                .addCriteria(Criteria.where(STATUS).is(Status.Normal.getCode()));
        return getMongoTemplate().find(query, getEntityClass());
    }

    public long countByGroup(Long groupId, String city) {
        Query query = buildGroupQuery(groupId, city, false);
        return getMongoTemplate().count(query, getEntityClass());
    }

    /**
     * 根据集团ID查询所有非删除的商场
     * @param groupId 集团ID
     * @return 商场列表
     */
    public List<Mall> findListByGroupId(Long groupId) {
        Criteria criteria = Criteria.where(GROUP_ID).is(groupId)
                .and(STATUS).ne(Status.Deleted.getCode());
        return getMongoTemplate().find(Query.query(criteria), getEntityClass());
    }

    public List<Mall> pageByGroup(Long groupId, String city, int pageIndex, int pageSize) {
        Query query = buildGroupQuery(groupId, city, true);
        query.with(Sort.by(Sort.Direction.ASC, NAME));
        query.skip((long) (pageIndex - 1) * pageSize).limit(pageSize);
        return getMongoTemplate().find(query, getEntityClass());
    }

    // ==================== 兼容方法（保留旧方法名） ====================

    /**
     * 根据状态获取商场列表（兼容方法）
     */
    public List<Mall> findByStatus(Integer status) {
        return findListByStatus(status);
    }

    /**
     * 根据ID列表和商场类型获取商场列表（兼容方法）
     */
    public List<Mall> findByIdListAndMallType(List<Long> idList, int mallType) {
        return findListByIdListAndMallType(idList, mallType);
    }

    /**
     * 获取集团商场列表（兼容方法）
     */
    public List<Mall> getByGroup(List<Long> mallIdList, Long groupId, Long subgroupId) {
        return findListWithGroupInfo(mallIdList, groupId, subgroupId);
    }

    /**
     * 分页查询商场列表（兼容方法）
     */
    public List<Mall> getList(List<Long> mallIDList, String city,
                              Integer online, Integer status,
                              Integer malltype, String keywords,
                              int pageIndex, int pageSize) {
        return pageByPermission(mallIDList, city, online, status, malltype, keywords, pageIndex, pageSize);
    }

    /**
     * 统计商场数量（兼容方法）
     */
    public long getCount(List<Long> mallIDList, String city,
                         Integer online, Integer status,
                         Integer malltype, String keywords) {
        return countByPermission(mallIDList, city, online, status, malltype, keywords);
    }

    /**
     * 运营管理列表查询（兼容方法）
     */
    public MallPageResult getMallList(Long mallID, List<Long> product,
                                       Long signAreaID, Long areaID,
                                       Long projectTypeID, Long projectLevelID,
                                       Long loss, LocalDateTime stopStartTime,
                                       LocalDateTime stopEndTime,
                                       int pageIndex, int pageSize) {
        return pageForOperation(mallID, product, signAreaID, areaID, projectTypeID,
                projectLevelID, loss, stopStartTime, stopEndTime, pageIndex, pageSize);
    }

    /**
     * 高级查询（兼容方法）
     */
    public MallPageResult getSeniorMallList(Long mallID, String city,
                                             Boolean isOnline, Status mallStatus,
                                             String keywords,
                                             MaintenanceStatus maintenanceStatus,
                                             Boolean maintenanceIsEmergencyDelay,
                                             Long maintenanceAreaID,
                                             String maintenanceRenewal,
                                             LocalDateTime maintenanceStartTime,
                                             LocalDateTime maintenanceEndTime,
                                             LocalDateTime maintenanceOnlineStartTime,
                                             LocalDateTime maintenanceOnlineEndTime,
                                             List<Long> product, Long areaID,
                                             Long cityAreaID, Long projectTypeID,
                                             Long projectLevelID, Long loss,
                                             LocalDateTime stopStartTime,
                                             LocalDateTime stopEndTime,
                                             int pageIndex, int pageSize) {
        return pageSenior(mallID, city, isOnline, mallStatus, keywords, maintenanceStatus,
                maintenanceIsEmergencyDelay, maintenanceAreaID, maintenanceRenewal,
                maintenanceStartTime, maintenanceEndTime, maintenanceOnlineStartTime,
                maintenanceOnlineEndTime, product, areaID, cityAreaID, projectTypeID,
                projectLevelID, loss, stopStartTime, stopEndTime, pageIndex, pageSize);
    }

    private Query buildGroupQuery(Long groupId, String city, boolean withSort) {
        Query query = new Query()
                .addCriteria(Criteria.where(GROUP_ID).is(groupId))
                .addCriteria(Criteria.where(STATUS).ne(Status.Deleted.getCode()));
        if (city != null && !city.isEmpty()) {
            query.addCriteria(Criteria.where(CITY).regex("^" + Pattern.quote(city)));
        }
        return query;
    }

    /**
     * 查询商场列表（支持权限过滤、城市、上线状态、商场类型、关键词等）
     */
    public List<Mall> pageByPermission(List<Long> mallIDList, String city,
                                       Integer online, Integer status,
                                       Integer malltype, String keywords,
                                       int pageIndex, int pageSize) {
        Query query = buildPermissionQuery(mallIDList, city, online, status, malltype, keywords);
        query.with(Sort.by(Sort.Direction.DESC, UPDATE_TIME));
        query.skip((long) (pageIndex - 1) * pageSize).limit(pageSize);
        return getMongoTemplate().find(query, getEntityClass());
    }

    /**
     * 查询商场数量（支持权限过滤、城市、上线状态、商场类型、关键词等）
     */
    public long countByPermission(List<Long> mallIDList, String city,
                                  Integer online, Integer status,
                                  Integer malltype, String keywords) {
        Query query = buildPermissionQuery(mallIDList, city, online, status, malltype, keywords);
        return getMongoTemplate().count(query, getEntityClass());
    }

    /**
     * 构建查询条件
     */
    private Query buildPermissionQuery(List<Long> mallIDList, String city,
                                       Integer online, Integer status,
                                       Integer malltype, String keywords) {
        Query query = new Query();
        
        // 权限过滤
        if (mallIDList != null && !mallIDList.isEmpty()) {
            query.addCriteria(Criteria.where(ID).in(mallIDList));
        }
        
        // 城市筛选
        if (city != null && !city.isEmpty()) {
            query.addCriteria(Criteria.where(CITY).is(city));
        }
        
        // 上线状态筛选
        if (online != null) {
            query.addCriteria(Criteria.where(ONLINE).is(online == 1));
        }
        
        // 状态筛选
        if (status != null) {
            query.addCriteria(Criteria.where(STATUS).is(status));
        }
        
        // 商场类型筛选
        if (malltype != null) {
            query.addCriteria(Criteria.where(MALL_TYPE).is(malltype));
        }
        
        // 关键词搜索（商场名称）
        if (keywords != null && !keywords.isEmpty()) {
            query.addCriteria(Criteria.where(NAME).regex(keywords, "i"));
        }
        
        return query;
    }

    // ==================== 以下方法从 MallRepo 复制 ====================

    /**
     * 根据ID获取商场
     */
    public Mall get(Long mallId) {
        return findById(mallId);
    }

    /**
     * 根据ID获取商场信息
     * 对齐老版 QrCodeExportService.handling 中的 mallRepository.getMallInfo(...)
     */
    public Mall getMallInfo(Long mallId) {
        return findById(mallId);
    }

    /**
     * 获取商场列表
     */
    public List<Mall> getList() {
        return findAll();
    }

    /**
     * 根据集团ID获取商场列表
     */
    public List<Mall> findListByGroupAndMallIds(Long groupId, List<Long> mallIdList) {
        Query query = new Query(Criteria.where(GROUP_ID).is(groupId));
        if (mallIdList != null && !mallIdList.isEmpty()) {
            query.addCriteria(Criteria.where(ID).in(mallIdList));
        }
        return getMongoTemplate().find(query, getEntityClass());
    }

    /**
     * 根据ID列表获取商场（兼容方法）
     */
    public List<Mall> getSPList(List<Long> idList) {
        return findListByIds(idList);
    }

    /**
     * 根据ID列表获取商场
     */
    public List<Mall> findListByIds(List<Long> idList) {
        Query query = new Query(Criteria.where(ID).in(idList));
        return getMongoTemplate().find(query, getEntityClass());
    }

    /**
     * 查询用户所管理的商场（兼容方法）
     */
    public List<Mall> getMallByCmsUser(List<Long> idList) {
        return findListByCmsUser(idList);
    }

    /**
     * 查询用户所管理的商场
     */
    public List<Mall> findListByCmsUser(List<Long> idList) {
        Query query = new Query(Criteria.where(STATUS).is(Status.Normal.getCode()));
        if (idList != null && !idList.isEmpty()) {
            query.addCriteria(Criteria.where(ID).in(idList));
        }
        return getMongoTemplate().find(query, getEntityClass());
    }

    /**
     * 通过IDList查询商场名称（兼容方法）
     */
    public List<String> getNameByIDList(List<Long> idList) {
        return findListNameByIds(idList);
    }

    /**
     * 通过IDList查询商场名称
     */
    public List<String> findListNameByIds(List<Long> idList) {
        Query query = new Query(Criteria.where(ID).in(idList));
        List<Mall> list = getMongoTemplate().find(query, getEntityClass());
        return list.stream()
                .map(Mall::getName)
                .collect(Collectors.toList());
    }

    /**
     * 根据IDList与商场名称查询（兼容方法）
     */
    public List<Mall> getListByNameAndIDList(List<Long> idList, String name, int limit) {
        return findListByNameAndIds(idList, name, limit);
    }

    /**
     * 根据IDList与商场名称查询
     */
    public List<Mall> findListByNameAndIds(List<Long> idList, String name, int limit) {
        Query query = new Query();
        query.addCriteria(Criteria.where(STATUS).is(Status.Normal.getCode()));
        if (idList != null && !idList.isEmpty()) {
            query.addCriteria(Criteria.where(ID).in(idList));
        }
        if (name != null && !name.isEmpty()) {
            Pattern pattern = Pattern.compile(name, Pattern.CASE_INSENSITIVE);
            query.addCriteria(new Criteria().orOperator(
                    Criteria.where(NAME).regex(pattern),
                    Criteria.where(EN_NAME).regex(pattern),
                    Criteria.where(PIN_YIN).regex(pattern)
            ));
        }
        query.limit(limit);
        return getMongoTemplate().find(query, getEntityClass());
    }

    /**
     * 根据城市和名称查询商场列表（兼容方法）
     */
    public List<Mall> getList(String city, String name, int pageIndex, int pageSize) {
        return pageByCityAndName(city, name, pageIndex, pageSize);
    }

    /**
     * 根据城市和名称查询商场列表
     */
    public List<Mall> pageByCityAndName(String city, String name, int pageIndex, int pageSize) {
        Query query = new Query();
        query.addCriteria(Criteria.where(STATUS).is(Status.Normal.getCode()));

        if (city != null && !city.isEmpty()) {
            String[] cities = city.split(",");
            query.addCriteria(Criteria.where(CITY).in((Object[]) cities));
        }

        if (name != null && !name.isEmpty()) {
            String lowerName = name.toLowerCase();
            Pattern pattern = Pattern.compile(lowerName, Pattern.CASE_INSENSITIVE);
            query.addCriteria(new Criteria().orOperator(
                    Criteria.where(NAME).regex(pattern),
                    Criteria.where(EN_NAME).regex(pattern),
                    Criteria.where(PIN_YIN).regex(pattern)
            ));
        }

        query.with(Sort.by(Sort.Direction.ASC, NAME));
        query.limit(pageSize);
        query.skip((long) (pageIndex - 1) * pageSize);

        return getMongoTemplate().find(query, getEntityClass());
    }

    /**
     * 根据ID列表查找商场
     */
    public List<Mall> findListByIds(Iterable<Long> ids) {
        Query query = new Query();
        query.addCriteria(Criteria.where(STATUS).is(Status.Normal.getCode()));
        query.addCriteria(Criteria.where(ID).in(ids));
        return getMongoTemplate().find(query, getEntityClass());
    }

    /**
     * 查找商场集合（关联集团子集团）
     */
    public List<Mall> findListWithGroup(List<Long> mallIds, List<Long> subGroupIds, List<Long> groupIds) {
        Query query = new Query();
        query.addCriteria(Criteria.where(STATUS).ne(Status.Deleted.getCode()));

        if (mallIds != null && !mallIds.isEmpty()) {
            query.addCriteria(Criteria.where(ID).in(mallIds));
        }
        if (subGroupIds != null && !subGroupIds.isEmpty()) {
            query.addCriteria(Criteria.where(SUB_GROUP_ID).in(subGroupIds));
        }
        if (groupIds != null && !groupIds.isEmpty()) {
            query.addCriteria(Criteria.where(GROUP_ID).in(groupIds));
        }

        return getMongoTemplate().find(query, getEntityClass());
    }

    /**
     * 查询非删除的商场集合
     */
    public List<Mall> findListNotDeletedByIds(Iterable<Long> ids) {
        Query query = new Query();
        query.addCriteria(new Criteria().orOperator(
                Criteria.where(STATUS).is(Status.Normal.getCode()),
                Criteria.where(STATUS).is(Status.Freezed.getCode())
        ));
        query.addCriteria(Criteria.where(ID).in(ids));
        return getMongoTemplate().find(query, getEntityClass());
    }

    /**
     * 根据集团ID和城市获取商场列表
     */
    public List<Mall> findListByGroupAndCity(Long groupid, String city) {
        Query query = new Query();
        query.addCriteria(Criteria.where(GROUP_ID).is(groupid));
        query.addCriteria(Criteria.where(STATUS).is(Status.Normal.getCode()));

        if (city != null && !city.isEmpty()) {
            query.addCriteria(Criteria.where(CITY).regex("^" + Pattern.quote(city)));
        }

        return getMongoTemplate().find(query, getEntityClass());
    }

    /**
     * 查询所有非删除的商场集合
     */
    public List<Mall> findListNotDeleted() {
        Query query = new Query(Criteria.where(STATUS).ne(Status.Deleted.getCode()));
        return getMongoTemplate().find(query, getEntityClass());
    }

    /**
     * 获取商场列表（只包含ID和Name）
     */
    public List<Mall> findListSimple() {
        Query query = new Query();
        return getMongoTemplate().find(query, getEntityClass());
    }

    /**
     * 保存商场
     */
    public void save(Mall mall) {
        if (mall.getId() != null) {
            update(mall.getId(), mall);
        } else {
            super.insert(mall);
        }
    }

    /**
     * 根据ID获取商场（返回Optional）
     */
    public Mall findByIdOptional(Long id) {
        return findById(id);
    }

    /**
     * 获取所有城市列表（兼容方法）
     */
    public List<String> getListCity() {
        return getListCityAll();
    }

    /**
     * 获取所有城市列表
     */
    public List<String> getListCityAll() {
        Query query = new Query();
        query.addCriteria(Criteria.where(STATUS).ne(Status.Deleted.getCode()));
        query.fields().include(CITY);

        List<Mall> list = getMongoTemplate().find(query, getEntityClass());
        return list.stream()
                .map(Mall::getCity)
                .filter(city -> city != null && !city.isEmpty())
                .distinct()
                .collect(Collectors.toList());
    }

    /**
     * 查询所有有效商场（兼容方法）
     */
    public List<Mall> getMallIDList() {
        return findListIdAndNameNotDeleted();
    }

    /**
     * 根据ID列表查找商场（兼容方法）
     */
    public List<Mall> getListByIds(Iterable<Long> ids) {
        return findListByIds(ids);
    }

    /**
     * 查找商场集合（关联集团子集团）（兼容方法）
     */
    public List<Mall> getMallWithGroup(List<Long> mallIds, List<Long> subGroupIds, List<Long> groupIds) {
        return findListWithGroup(mallIds, subGroupIds, groupIds);
    }

    /**
     * 查询非删除的商场集合（兼容方法）
     */
    public List<Mall> getMallListByIds(Iterable<Long> ids) {
        return findListNotDeletedByIds(ids);
    }

    /**
     * 查询所有非删除的商场集合（兼容方法）
     */
    public List<Mall> getAllMallList() {
        return findListNotDeleted();
    }

    /**
     * 获取商场列表（只包含ID和Name）（兼容方法）
     */
    public List<Mall> getSpList() {
        return findListSimple();
    }

    /**
     * 查询所有有效商场（非删除）（兼容方法）
     */
    public List<Mall> getNormalMall() {
        return findListNormal();
    }

    /**
     * 根据条件获取商场列表（重载版本）
     */
    public List<Mall> pageByCondition(List<Long> mallIDList, String city,
                                      Integer online, Integer status,
                                      Integer mallType, String keywords,
                                      int pageIndex, int pageSize) {
        Query query = buildListQuery(mallIDList, city, online, status, mallType, keywords);
        query.limit(pageSize);
        query.skip((long) (pageIndex - 1) * pageSize);
        return getMongoTemplate().find(query, getEntityClass());
    }

    /**
     * 根据条件获取商场数量（重载版本）
     */
    public long countByCondition(List<Long> mallIDList, String city,
                                 Integer online, Integer status,
                                 Integer mallType, String keywords) {
        Query query = buildListQuery(mallIDList, city, online, status, mallType, keywords);
        return getMongoTemplate().count(query, getEntityClass());
    }

    /**
     * 构建列表查询条件
     */
    private Query buildListQuery(List<Long> mallIDList, String city,
                                 Integer online, Integer status,
                                 Integer mallType, String keywords) {
        Query query = new Query();

        if (mallIDList != null && !mallIDList.isEmpty()) {
            query.addCriteria(Criteria.where(ID).in(mallIDList));
        }

        if (city != null && !city.isEmpty()) {
            query.addCriteria(Criteria.where(CITY).is(city));
        }

        if (online != null) {
            query.addCriteria(Criteria.where(ONLINE).is(online == 1));
        }

        if (status != null) {
            query.addCriteria(Criteria.where(STATUS).is(status));
        } else {
            query.addCriteria(Criteria.where(STATUS).ne(Status.Deleted.getCode()));
        }

        if (mallType != null) {
            query.addCriteria(Criteria.where(MALL_TYPE).is(mallType));
        }

        if (keywords != null && !keywords.isEmpty()) {
            Pattern pattern = Pattern.compile(keywords, Pattern.CASE_INSENSITIVE);
            query.addCriteria(new Criteria().orOperator(
                    Criteria.where(NAME).regex(pattern),
                    Criteria.where(EN_NAME).regex(pattern),
                    Criteria.where(PIN_YIN).regex(pattern)
            ));
        }

        return query;
    }

    /**
     * 根据状态和商场类型获取商场列表
     */
    public List<Mall> findListByStatusAndMallType(Integer status, Integer mallType) {
        Query query = new Query();
        query.addCriteria(Criteria.where(STATUS).is(status));
        query.addCriteria(Criteria.where(MALL_TYPE).is(mallType));
        return getMongoTemplate().find(query, getEntityClass());
    }


    /**
     * 根据ID和状态获取商场
     */
    public Mall getByIdAndStatus(Long id, Integer status) {
        Query query = new Query();
        query.addCriteria(Criteria.where(ID).is(id));
        query.addCriteria(Criteria.where(STATUS).is(status));
        return getMongoTemplate().findOne(query, getEntityClass());
    }

    /**
     * 获取商场列表（使用 Status 枚举）
     */
    public List<Mall> pageWithStatus(List<Long> mallIDList, String city,
                                     Integer online, Status status,
                                     Integer mallType, String keywords,
                                     int pageIndex, int pageSize) {
        Query query = buildQueryWithStatus(mallIDList, city, online, status, mallType, keywords);
        query.with(Sort.by(Sort.Direction.DESC, ID));
        query.limit(pageSize);
        query.skip((long) (pageIndex - 1) * pageSize);

        return getMongoTemplate().find(query, getEntityClass());
    }

    /**
     * 获取商场数量（使用 Status 枚举）
     */
    public long countWithStatus(List<Long> mallIDList, String city,
                                Integer online, Status status,
                                Integer mallType, String keywords) {
        Query query = buildQueryWithStatus(mallIDList, city, online, status, mallType, keywords);
        return getMongoTemplate().count(query, getEntityClass());
    }

    /**
     * 构建查询条件 - 使用 @Field 注解的数据库字段名
     */
    private Query buildQueryWithStatus(List<Long> mallIDList, String city,
                                       Integer online, Status status,
                                       Integer mallType, String keywords) {
        Query query = new Query();
        List<Criteria> criteriaList = new ArrayList<>();

        if (city != null && !city.isEmpty()) {
            criteriaList.add(Criteria.where(CITY).is(city));
        }

        if (online != null) {
            criteriaList.add(Criteria.where(IS_ONLINE).is(online == 1));
        }

        if (mallType != null) {
            criteriaList.add(Criteria.where(MALL_TYPE).is(mallType));
        }

        if (status != null) {
            criteriaList.add(Criteria.where(STATUS).is(status.getCode()));
        } else {
            criteriaList.add(Criteria.where(STATUS).ne(Status.Deleted.getCode()));
        }

        if (mallIDList != null && !mallIDList.isEmpty()) {
            criteriaList.add(Criteria.where(ID).in(mallIDList));
        }

        if (keywords != null && !keywords.isEmpty()) {
            keywords = keywords.replace("+", "\\+");
            int idKey = 0;
            try {
                idKey = Integer.parseInt(keywords);
            } catch (NumberFormatException e) {
                // ignore
            }

            Pattern pattern = Pattern.compile(Pattern.quote(keywords), Pattern.CASE_INSENSITIVE);

            int finalIdKey = idKey;
            criteriaList.add(new Criteria().orOperator(
                    Criteria.where(NAME).regex(pattern),
                    Criteria.where(EN_NAME).regex(pattern),
                    Criteria.where(ID).is(finalIdKey)));
        }

        if (!criteriaList.isEmpty()) {
            query.addCriteria(new Criteria().andOperator(criteriaList.toArray(new Criteria[0])));
        }

        return query;
    }

    /**
     * 根据商场ID列表查询有效商场
     */
    public List<Mall> findListNormalByIds(List<Long> mallIdList) {
        Query query = new Query();
        query.addCriteria(Criteria.where(STATUS).is(Status.Normal.getCode()));
        query.addCriteria(Criteria.where(ID).in(mallIdList));

        query.fields()
                .include(ID)
                .include(NAME)
                .include(LOCATION)
                .include(CITY)
                .include(DISTRICT)
                .include(ADDRESS);

        return getMongoTemplate().find(query, getEntityClass());
    }

    /**
     * 查询所有有效商场
     */
    public List<Mall> findListIdAndNameNotDeleted() {
        Query query = new Query();
        query.addCriteria(Criteria.where(STATUS).ne(Status.Deleted.getCode()));

        query.fields()
                .include(ID)
                .include(NAME);

        return getMongoTemplate().find(query, getEntityClass());
    }

    /**
     * 根据商场ID列表查询有效商场（兼容方法）
     */
    public List<Mall> getListByMallIDList(List<Long> mallIdList) {
        return findListNormalByIds(mallIdList);
    }

    /**
     * 集团层查询商场（兼容方法）
     */
    public List<Mall> getByGroupParam(List<Long> mallIdList, Long groupId, Long subgroupId) {
        return findListWithGroupInfo(mallIdList, groupId, subgroupId);
    }

    /**
     * 集团层查询商场
     */
    public List<Mall> findListWithGroupInfo(List<Long> mallIdList, Long groupId, Long subgroupId) {
        Query query = new Query();

        if (mallIdList != null && !mallIdList.isEmpty()) {
            query.addCriteria(Criteria.where(ID).in(mallIdList));
        }

        if (groupId != null) {
            query.addCriteria(Criteria.where(GROUP_ID).is(groupId));
        }

        if (subgroupId != null) {
            query.addCriteria(Criteria.where(SUB_GROUP_ID).is(subgroupId));
        }

        query.fields()
                .include(ID)
                .include(NAME)
                .include(GROUP_ID)
                .include(GROUP_NAME)
                .include(SUB_GROUP_ID)
                .include(SUB_GROUP_NAME);

        return getMongoTemplate().find(query, getEntityClass());
    }

    /**
     * 获取集团商场分页列表（兼容方法）
     */
    public List<Mall> getGroupMallPageListParam(List<Long> mallIdList, Long groupId,
                                                 Long subgroupId, Long mallId,
                                                 String city, Integer online,
                                                 Status status, Integer mallType,
                                                 int pageIndex, int pageSize) {
        return pageGroupMall(mallIdList, groupId, subgroupId, mallId, city, online, status, mallType, pageIndex, pageSize);
    }

    /**
     * 获取集团商场分页列表
     */
    public List<Mall> pageGroupMall(List<Long> mallIdList, Long groupId,
                                    Long subgroupId, Long mallId,
                                    String city, Integer online,
                                    Status status, Integer mallType,
                                    int pageIndex, int pageSize) {
        Query query = buildGroupMallQuery(mallIdList, groupId, subgroupId, mallId, city, online, status, mallType);
        query.with(Sort.by(Sort.Direction.DESC, ID));
        query.limit(pageSize);
        query.skip((long) (pageIndex - 1) * pageSize);

        return getMongoTemplate().find(query, getEntityClass());
    }

    /**
     * 获取集团商场分页列表（返回 Pager 对象）
     *
     * @param mallIdList 商场ID列表（可选）
     * @param groupId    集团ID（可选）
     * @param subgroupId 子集团ID（可选）
     * @param mallId     商场ID（可选）
     * @param city       城市（可选）
     * @param online     上线状态（可选）
     * @param status     状态（可选）
     * @param mallType   商场类型（可选）
     * @param pageIndex  页码，从1开始
     * @param pageSize   每页大小
     * @return 分页结果对象
     */
    public Pager<Mall> pageByGroupMall(List<Long> mallIdList, Long groupId,
                                       Long subgroupId, Long mallId,
                                       String city, Integer online,
                                       Status status, Integer mallType,
                                       int pageIndex, int pageSize) {
        Query query = buildGroupMallQuery(mallIdList, groupId, subgroupId, mallId, city, online, status, mallType);

        // 统计总数
        long totalCount = getMongoTemplate().count(query, getEntityClass());
        if (totalCount == 0) {
            return new Pager<>(pageIndex, pageSize, totalCount, new ArrayList<>());
        }

        // 分页查询
        query.with(Sort.by(Sort.Direction.DESC, ID));
        query.limit(pageSize);
        query.skip((long) (pageIndex - 1) * pageSize);
        List<Mall> data = getMongoTemplate().find(query, getEntityClass());

        return new Pager<>(pageIndex, pageSize, totalCount, data);
    }

    /**
     * 获取集团商场数量（兼容方法）
     */
    public long getGroupMallCountParam(List<Long> mallIdList, Long groupId,
                                       Long subgroupId, Long mallId,
                                       String city, Integer online,
                                       Status status, Integer mallType) {
        return countGroupMall(mallIdList, groupId, subgroupId, mallId, city, online, status, mallType);
    }

    /**
     * 获取集团商场数量
     */
    public long countGroupMall(List<Long> mallIdList, Long groupId,
                               Long subgroupId, Long mallId,
                               String city, Integer online,
                               Status status, Integer mallType) {
        Query query = buildGroupMallQuery(mallIdList, groupId, subgroupId, mallId, city, online, status, mallType);
        return getMongoTemplate().count(query, getEntityClass());
    }

    /**
     * 构建集团商场查询条件
     */
    private Query buildGroupMallQuery(List<Long> mallIdList, Long groupId,
                                      Long subgroupId, Long mallId,
                                      String city, Integer online,
                                      Status status, Integer mallType) {
        Query query = new Query();

        if (groupId != null && groupId > 0) {
            query.addCriteria(Criteria.where(GROUP_ID).is(groupId));
        }

        if (subgroupId != null && subgroupId > 0) {
            query.addCriteria(Criteria.where(SUB_GROUP_ID).is(subgroupId));
        }

        if (mallId != null && mallId > 0) {
            query.addCriteria(Criteria.where(ID).is(mallId));
        }

        if (city != null && !city.isEmpty()) {
            query.addCriteria(Criteria.where(CITY).is(city));
        }

        if (online != null) {
            query.addCriteria(Criteria.where(IS_ONLINE).is(online == 1));
        }

        if (mallType != null) {
            query.addCriteria(Criteria.where(MALL_TYPE).is(mallType));
        }

        if (status != null) {
            query.addCriteria(Criteria.where(STATUS).is(status.getCode()));
        } else {
            query.addCriteria(Criteria.where(STATUS).ne(Status.Deleted.getCode()));
        }

        if (mallIdList != null && !mallIdList.isEmpty()) {
            query.addCriteria(Criteria.where(ID).in(mallIdList));
        }

        return query;
    }

    /**
     * 根据集团ID获取商场列表
     */
    public List<Mall> pageByGroupId(Long groupID, int pageIndex, int pageSize) {
        Query query = new Query();
        query.addCriteria(Criteria.where(GROUP_ID).is(groupID));
        query.addCriteria(Criteria.where(STATUS).ne(Status.Deleted.getCode()));

        query.with(Sort.by(Sort.Direction.DESC, ID));
        query.limit(pageSize);
        query.skip((long) (pageIndex - 1) * pageSize);

        return getMongoTemplate().find(query, getEntityClass());
    }

    /**
     * 获取集团下商场数量
     */
    public long countByGroupId(Long groupID) {
        Query query = new Query();
        query.addCriteria(Criteria.where(GROUP_ID).is(groupID));
        query.addCriteria(Criteria.where(STATUS).ne(Status.Deleted.getCode()));

        return getMongoTemplate().count(query, getEntityClass());
    }

    /**
     * 获取所有正常商场
     */
    public List<Mall> findListWithGroupInfo() {
        Query query = new Query();
        query.addCriteria(Criteria.where(STATUS).is(Status.Normal.getCode()));

        query.fields()
                .include(ID)
                .include(NAME)
                .include(GROUP_ID)
                .include(GROUP_NAME)
                .include(SUB_GROUP_ID)
                .include(SUB_GROUP_NAME);

        return getMongoTemplate().find(query, getEntityClass());
    }

    /**
     * 运营管理列表查询
     */
    public MallPageResult pageForOperation(Long mallID, List<Long> product,
                                            Long signAreaID, Long areaID,
                                            Long projectTypeID, Long projectLevelID,
                                            Long loss, LocalDateTime stopStartTime,
                                            LocalDateTime stopEndTime,
                                            int pageIndex, int pageSize) {
        Query query = buildOperationQuery(mallID, product, signAreaID, areaID, projectTypeID,
                projectLevelID, loss, stopStartTime, stopEndTime);

        query.with(Sort.by(Sort.Direction.DESC, ID));
        query.limit(pageSize);
        query.skip((long) (pageIndex - 1) * pageSize);

        List<Mall> list = getMongoTemplate().find(query, getEntityClass());
        long count = getMongoTemplate().count(query, getEntityClass());

        return new MallPageResult(list, count);
    }

    /**
     * 构建运营管理查询条件
     */
    private Query buildOperationQuery(Long mallID, List<Long> product,
                                       Long signAreaID, Long areaID,
                                       Long projectTypeID, Long projectLevelID,
                                       Long loss, LocalDateTime stopStartTime,
                                       LocalDateTime stopEndTime) {
        Query query = new Query();
        query.addCriteria(Criteria.where(STATUS).ne(Status.Deleted.getCode()));
        query.addCriteria(Criteria.where(MALL_TYPE).is(1));

        if (mallID != null) {
            query.addCriteria(Criteria.where(ID).is(mallID));
        }

        if (product != null && !product.isEmpty()) {
            query.addCriteria(Criteria.where(PRODUCTS).in(product));
        }

        if (signAreaID != null) {
            query.addCriteria(Criteria.where("SignAreaID").is(signAreaID));
        }

        if (areaID != null) {
            query.addCriteria(Criteria.where(AREA_ID).is(areaID));
        }

        if (projectTypeID != null) {
            query.addCriteria(Criteria.where(PROJECT_TYPE_ID).is(projectTypeID));
        }

        if (projectLevelID != null) {
            query.addCriteria(Criteria.where(PROJECT_LEVEL_ID).is(projectLevelID));
        }

        if (loss != null) {
            query.addCriteria(Criteria.where(LOSS).is(loss));
        }

        if (stopStartTime != null) {
            query.addCriteria(Criteria.where(SERVICE_END_TIME).gte(stopStartTime));
        }

        if (stopEndTime != null) {
            query.addCriteria(Criteria.where(SERVICE_END_TIME).lt(stopEndTime.plusDays(1).minusNanos(1)));
        }

        return query;
    }

    /**
     * 高级查询
     */
    public MallPageResult pageSenior(Long mallID, String city, Boolean isOnline,
                                     Status mallStatus, String keywords,
                                     MaintenanceStatus maintenanceStatus,
                                     Boolean maintenanceIsEmergencyDelay,
                                     Long maintenanceAreaID, String maintenanceRenewal,
                                     LocalDateTime maintenanceStartTime,
                                     LocalDateTime maintenanceEndTime,
                                     LocalDateTime maintenanceOnlineStartTime,
                                     LocalDateTime maintenanceOnlineEndTime,
                                     List<Long> product, Long areaID,
                                     Long cityAreaID, Long projectTypeID,
                                     Long projectLevelID, Long loss,
                                     LocalDateTime stopStartTime,
                                     LocalDateTime stopEndTime,
                                     int pageIndex, int pageSize) {
        Query query = buildSeniorQuery(mallID, city, isOnline, mallStatus, keywords,
                maintenanceStatus, maintenanceIsEmergencyDelay, maintenanceAreaID,
                maintenanceRenewal, maintenanceStartTime, maintenanceEndTime,
                maintenanceOnlineStartTime, maintenanceOnlineEndTime, product, areaID,
                cityAreaID, projectTypeID, projectLevelID, loss, stopStartTime, stopEndTime);

        query.with(Sort.by(Sort.Direction.DESC, ID));
        query.limit(pageSize);
        query.skip((long) (pageIndex - 1) * pageSize);

        List<Mall> list = getMongoTemplate().find(query, getEntityClass());
        long count = getMongoTemplate().count(query, getEntityClass());

        return new MallPageResult(list, count);
    }

    /**
     * 构建高级查询条件
     */
    private Query buildSeniorQuery(Long mallID, String city, Boolean isOnline,
                                   Status mallStatus, String keywords,
                                   MaintenanceStatus maintenanceStatus,
                                   Boolean maintenanceIsEmergencyDelay,
                                   Long maintenanceAreaID, String maintenanceRenewal,
                                   LocalDateTime maintenanceStartTime,
                                   LocalDateTime maintenanceEndTime,
                                   LocalDateTime maintenanceOnlineStartTime,
                                   LocalDateTime maintenanceOnlineEndTime,
                                   List<Long> product, Long areaID,
                                   Long cityAreaID, Long projectTypeID,
                                   Long projectLevelID, Long loss,
                                   LocalDateTime stopStartTime,
                                   LocalDateTime stopEndTime) {
        Query query = new Query();
        query.addCriteria(Criteria.where(STATUS).ne(Status.Deleted.getCode()));
        query.addCriteria(Criteria.where(MALL_TYPE).is(1));

        // 商场基础信息
        if (mallID != null) {
            query.addCriteria(Criteria.where(ID).is(mallID));
        }

        if (city != null && !city.isEmpty()) {
            query.addCriteria(Criteria.where(CITY).is(city));
        }

        if (isOnline != null) {
            query.addCriteria(Criteria.where(IS_ONLINE).is(isOnline));
        }

        if (mallStatus != null) {
            query.addCriteria(Criteria.where(STATUS).is(mallStatus.getCode()));
        }

        if (keywords != null && !keywords.isEmpty()) {
            keywords = keywords.replace("+", "\\+");
            int idKey = 0;
            try {
                idKey = Integer.parseInt(keywords);
            } catch (NumberFormatException e) {
                // ignore
            }

            Pattern pattern = Pattern.compile(Pattern.quote(keywords), Pattern.CASE_INSENSITIVE);

            int finalIdKey = idKey;
            query.addCriteria(new Criteria().orOperator(
                    Criteria.where(NAME).regex(pattern),
                    Criteria.where(EN_NAME).regex(pattern),
                    Criteria.where(ID).is(finalIdKey)));
        }

        // 维保信息
        if (maintenanceStatus != null) {
            query.addCriteria(Criteria.where(MAINTENANCE_STATUS).is(maintenanceStatus.getCode()));

            if (maintenanceStatus == MaintenanceStatus.DEACTIVATED) {
                query.addCriteria(new Criteria().orOperator(
                        Criteria.where(MAINTENANCE_STATUS).is(maintenanceStatus.getCode()),
                        Criteria.where(MAINTENANCE_IS_FORCED_DISUSE).is(true)));
            } else if (maintenanceStatus == MaintenanceStatus.DUE_SOON) {
                query.addCriteria(Criteria.where(MAINTENANCE_STATUS).is(MaintenanceStatus.NORMAL.getCode()));
                query.addCriteria(Criteria.where(MAINTENANCE_END_TIME).gt(LocalDateTime.now()));
                query.addCriteria(Criteria.where(MAINTENANCE_END_TIME).lt(LocalDateTime.now().plusDays(60)));
            } else if (maintenanceStatus == MaintenanceStatus.WAIT_AUDIT) {
                query.addCriteria(Criteria.where(MAINTENANCE_IS_FORCED_DISUSE).is(false));
                query.addCriteria(new Criteria().orOperator(
                        Criteria.where(STATUS).is(MaintenanceStatus.EXPIRED.getCode() | MaintenanceStatus.WAIT_AUDIT.getCode()),
                        Criteria.where(MAINTENANCE_STATUS).is(MaintenanceStatus.DELAY_AUDIT.getCode() | MaintenanceStatus.WAIT_AUDIT.getCode()),
                        Criteria.where(MAINTENANCE_STATUS).is(MaintenanceStatus.DEACTIVATED.getCode() | MaintenanceStatus.WAIT_AUDIT.getCode()),
                        Criteria.where(MAINTENANCE_STATUS).is(MaintenanceStatus.NORMAL.getCode() | MaintenanceStatus.WAIT_AUDIT.getCode())));
            } else {
                query.addCriteria(Criteria.where(MAINTENANCE_STATUS).is(maintenanceStatus.getCode()));
                query.addCriteria(Criteria.where(MAINTENANCE_IS_FORCED_DISUSE).is(false));
            }
        }

        if (maintenanceIsEmergencyDelay != null) {
            query.addCriteria(Criteria.where(MAINTENANCE_IS_EMERGENCY_DELAY).is(maintenanceIsEmergencyDelay));
        }

        if (maintenanceAreaID != null) {
            query.addCriteria(Criteria.where(MAINTENANCE_AREA_ID).is(maintenanceAreaID));
        }

        if (maintenanceRenewal != null && !maintenanceRenewal.isEmpty()) {
            query.addCriteria(Criteria.where(MAINTENANCE_RENEWAL).regex(Pattern.quote(maintenanceRenewal)));
        }

        if (maintenanceStartTime != null) {
            query.addCriteria(Criteria.where(MAINTENANCE_END_TIME).gte(maintenanceStartTime));
        }

        if (maintenanceEndTime != null) {
            query.addCriteria(Criteria.where(MAINTENANCE_END_TIME).lte(maintenanceEndTime.plusDays(1).minusNanos(1)));
        }

        if (maintenanceOnlineStartTime != null) {
            query.addCriteria(Criteria.where(MAINTENANCE_ONLINE_TIME).gte(maintenanceOnlineStartTime));
        }

        if (maintenanceOnlineEndTime != null) {
            query.addCriteria(Criteria.where(MAINTENANCE_ONLINE_TIME).lte(maintenanceOnlineEndTime.plusDays(1).minusNanos(1)));
        }

        // 运营信息
        if (areaID != null) {
            query.addCriteria(Criteria.where(AREA_ID).is(areaID));
        }

        if (cityAreaID != null) {
            query.addCriteria(Criteria.where(CITY_AREA_ID).is(cityAreaID));
        }

        if (projectTypeID != null) {
            query.addCriteria(Criteria.where(PROJECT_TYPE_ID).is(projectTypeID));
        }

        if (projectLevelID != null) {
            query.addCriteria(Criteria.where(PROJECT_LEVEL_ID).is(projectLevelID));
        }

        if (product != null && !product.isEmpty()) {
            query.addCriteria(Criteria.where(PRODUCTS).in(product));
        }

        if (loss != null) {
            query.addCriteria(Criteria.where(LOSS).is(loss));
        }

        if (stopStartTime != null) {
            query.addCriteria(Criteria.where(SERVICE_END_TIME).gte(stopStartTime));
        }

        if (stopEndTime != null) {
            query.addCriteria(Criteria.where(SERVICE_END_TIME).lte(stopEndTime.plusDays(1).minusNanos(1)));
        }

        return query;
    }

    /**
     * 修改运营信息
     */
    public boolean updateOperation(Mall entity) {
        Query query = new Query(Criteria.where(ID).is(entity.getId()));

        Update update = new Update()
                .set(AREA_ID, entity.getAreaID())
                .set(AREA_NAME, entity.getAreaName())
                .set(CITY_AREA_ID, entity.getCityAreaID())
                .set(CITY_AREA_NAME, entity.getCityAreaName())
                .set(PROJECT_TYPE_ID, entity.getProjectTypeID())
                .set(PROJECT_TYPE_NAME, entity.getProjectTypeName())
                .set(PROJECT_LEVEL_ID, entity.getProjectLevelID())
                .set(PROJECT_LEVEL_NAME, entity.getProjectLevelName())
                .set(PRODUCTS, entity.getProducts())
                .set("ProductDesc", entity.getProductDesc())
                .set(BUSINESS_MANAGER, entity.getBusinessManager())
                .set(PROJECT_MANAGER, entity.getProjectManager())
                .set(CUSTOMER_MANAGER, entity.getCustomerManager())
                .set(MANAGER, entity.getManager())
                .set(MANAGER_POSITION, entity.getManagerPosition())
                .set(MANAGER_MOBILE, entity.getManagerMobile())
                .set(MANAGER_EMAIL, entity.getManagerEmail())
                .set(CONTACTS, entity.getContacts())
                .set(CONTACTS_POSITION, entity.getContactsPosition())
                .set(CONTACTS_MOBILE, entity.getContactsMobile())
                .set(CONTACTS_EMAIL, entity.getContactsEmail())
                .set(MALL_AREA, entity.getMallArea())
                .set(OPEN_TIME, entity.getOpenTime())
                .set(LOSS, entity.getLoss())
                .set(LOSS_TIME, entity.getLossTime())
                .set(LOSS_REASON, entity.getLossReason())
                .set(LOSS_TYPE_ID, entity.getLossTypeID())
                .set(LOSS_TYPE, entity.getLossType())
                .set(THIRD_SUPPLIER, entity.getThirdSupplier())
                .set(SERVICE_END_TIME, entity.getServiceEndTime())
                .set(UPDATOR_ID, entity.getUpdatorID())
                .set(UPDATOR, entity.getUpdator())
                .set(UPDATE_TIME, LocalDateTime.now());

        Mall updated = getMongoTemplate().findAndModify(query, update, getEntityClass());
        return updated != null;
    }

    /**
     * 删除商场（逻辑删除）
     */
    public boolean deleteLogical(Long mid, Long updatorID, String updator) {
        Query query = new Query(Criteria.where(ID).is(mid));

        Update update = new Update()
                .set(STATUS, Status.Deleted.getCode())
                .set(UPDATOR_ID, updatorID)
                .set(UPDATOR, updator)
                .set(UPDATE_TIME, LocalDateTime.now());

        Mall updated = getMongoTemplate().findAndModify(query, update, getEntityClass());
        return updated != null;
    }

    /**
     * 查询所有有效商场（非删除）
     */
    public List<Mall> findListNormal() {
        Query query = new Query();
        query.addCriteria(new Criteria().orOperator(
                Criteria.where(STATUS).is(Status.Freezed.getCode()),
                Criteria.where(STATUS).is(Status.Normal.getCode())));

        query.fields().include(ID);

        return getMongoTemplate().find(query, getEntityClass());
    }

    // ==================== 以下方法从 SPMallRepository 移动 ====================

    /**
     * 根据集团获取商场列表
     */
    public List<Mall> getByGroupSp(List<Long> mallIdList, Long groupId, Long subgroupId) {
        Query query = new Query();
        query.addCriteria(Criteria.where(STATUS).is(Status.Normal.getCode()));

        if (groupId != null && groupId > 0) {
            query.addCriteria(Criteria.where(GROUP_ID).is(groupId));
        }

        if (subgroupId != null && subgroupId > 0) {
            query.addCriteria(Criteria.where(SUB_GROUP_ID).is(subgroupId));
        }

        if (mallIdList != null && !mallIdList.isEmpty()) {
            query.addCriteria(Criteria.where(ID).in(mallIdList));
        }

        query.with(Sort.by(Sort.Direction.DESC, ID));
        return getMongoTemplate().find(query, getEntityClass());
    }

    /**
     * 获取城市列表（标准版）
     */
    public List<String> getListCitySp() {
        Query query = new Query();
        query.addCriteria(Criteria.where(STATUS).is(Status.Normal.getCode()));
        query.fields().include(CITY);
        return getMongoTemplate().findDistinct(query, CITY, getEntityClass(), String.class);
    }

    /**
     * 获取集团商场数量（标准版）
     */
    public long getGroupMallCountSp(List<Long> mallIdList, Long groupId, Long subgroupId,
                                    Long mallId, String city, Integer online,
                                    Status status, Integer mallType) {
        Query query = buildGroupMallQuerySp(mallIdList, groupId, subgroupId, mallId, city, online, status, mallType);
        return getMongoTemplate().count(query, getEntityClass());
    }

    /**
     * 获取集团商场分页列表（标准版）
     */
    public List<Mall> getGroupMallPageListSp(List<Long> mallIdList, Long groupId, Long subgroupId,
                                              Long mallId, String city, Integer online,
                                              Status status, Integer mallType,
                                              int pageIndex, int pageSize) {
        Query query = buildGroupMallQuerySp(mallIdList, groupId, subgroupId, mallId, city, online, status, mallType);
        query.skip((long) (pageIndex - 1) * pageSize);
        query.limit(pageSize);
        query.with(Sort.by(Sort.Direction.DESC, ID));
        return getMongoTemplate().find(query, getEntityClass());
    }

    /**
     * 获取集团商场分页列表（返回 Pager 对象）
     *
     * @param mallIdList 商场ID列表（可选）
     * @param groupId    集团ID（可选）
     * @param subgroupId 子集团ID（可选）
     * @param mallId     商场ID（可选）
     * @param city       城市（可选）
     * @param online     上线状态（可选）
     * @param status     状态（可选）
     * @param mallType   商场类型（可选）
     * @param pageIndex  页码，从1开始
     * @param pageSize   每页大小
     * @return 分页结果对象
     */
    public Pager<Mall> pageByGroupMallSp(List<Long> mallIdList, Long groupId,
                                          Long subgroupId, Long mallId,
                                          String city, Integer online,
                                          Status status, Integer mallType,
                                          int pageIndex, int pageSize) {
        Query query = buildGroupMallQuerySp(mallIdList, groupId, subgroupId, mallId, city, online, status, mallType);

        // 统计总数
        long totalCount = getMongoTemplate().count(query, getEntityClass());
        if (totalCount == 0) {
            return new Pager<>(pageIndex, pageSize, totalCount, new ArrayList<>());
        }

        // 分页查询
        query.with(Sort.by(Sort.Direction.DESC, ID));
        query.limit(pageSize);
        query.skip((long) (pageIndex - 1) * pageSize);
        List<Mall> data = getMongoTemplate().find(query, getEntityClass());

        return new Pager<>(pageIndex, pageSize, totalCount, data);
    }

    /**
     * 构建集团商场查询条件（标准版）
     */
    private Query buildGroupMallQuerySp(List<Long> mallIdList, Long groupId, Long subgroupId,
                                        Long mallId, String city, Integer online,
                                        Status status, Integer mallType) {
        Query query = new Query();

        // 状态过滤
        if (status != null) {
            query.addCriteria(Criteria.where(STATUS).is(status.getCode()));
        } else {
            query.addCriteria(Criteria.where(STATUS).ne(Status.Deleted.getCode()));
        }

        // 集团ID过滤
        if (groupId != null && groupId > 0) {
            query.addCriteria(Criteria.where(GROUP_ID).is(groupId));
        }

        // 子集团ID过滤
        if (subgroupId != null && subgroupId > 0) {
            query.addCriteria(Criteria.where(SUB_GROUP_ID).is(subgroupId));
        }

        // 商场ID列表过滤
        if (mallIdList != null && !mallIdList.isEmpty()) {
            query.addCriteria(Criteria.where(ID).in(mallIdList));
        }

        // 商场ID过滤
        if (mallId != null && mallId > 0) {
            query.addCriteria(Criteria.where(ID).is(mallId));
        }

        // 城市过滤
        if (city != null && !city.isEmpty()) {
            query.addCriteria(Criteria.where(CITY).is(city));
        }

        // 在线状态过滤
        if (online != null) {
            query.addCriteria(Criteria.where(ONLINE).is(online));
        }

        // 商场类型过滤
        if (mallType != null && mallType > 0) {
            query.addCriteria(Criteria.where(MALL_TYPE).is(mallType));
        }

        return query;
    }

    /**
     * 分页结果内部类
     */
    public static class MallPageResult {
        private final List<Mall> list;
        private final long count;

        public MallPageResult(List<Mall> list, long count) {
            this.list = list;
            this.count = count;
        }

        public List<Mall> getList() {
            return list;
        }

        public long getCount() {
            return count;
        }
    }
}
