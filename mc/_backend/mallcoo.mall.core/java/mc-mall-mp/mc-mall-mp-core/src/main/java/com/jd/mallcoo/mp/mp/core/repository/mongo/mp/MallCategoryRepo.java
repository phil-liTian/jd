package com.jd.mallcoo.mp.mp.core.repository.mongo.mp;

import com.jd.mallcoo.mp.common.Pager;
import com.jd.mallcoo.mp.common.enums.Status;
import com.jd.mallcoo.mp.mp.core.repository.mongo.base.SPMallBaseRepository;
import com.jd.mallcoo.mp.pojo.entity.MallCategory;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.List;
import java.util.regex.Pattern;

/**
 * 商场业态 Repository (MP 管理后台)
 * 原 C#: MallCategoryRepo
 * 继承: MallSPBaseRepository.mongo<MallCategory, Long>
 * 数据库: SP_Mall (标准版)
 *
 * 注意：数据库字段名使用 @Field 注解值
 * MallID, Name, Code, ParentID, Level, Status, Order
 */
@Repository
public class MallCategoryRepo extends SPMallBaseRepository<MallCategory, Long> {

    // ==================== 字段常量 ====================
    private static final String MALL_ID = "MallID";
    private static final String PARENT_ID = "ParentID";
    private static final String CODE = "Code";
    private static final String NAME = "Name";
    private static final String LEVEL = "Level";
    private static final String STATUS = "Status";
    private static final String ORDER = "Order";
    private static final String COLOR = "Color";
    private static final String ICON = "Icon";
    private static final String CREATE_TIME = "CreateTime";
    private static final String UPDATE_TIME = "UpdateTime";
    private static final String CREATOR_ID = "CreatorID";
    private static final String CREATOR = "Creator";
    private static final String UPDATOR_ID = "UpdatorID";
    private static final String UPDATOR = "Updator";
    private static final String CATEGORY_TYPE = "CategoryType";

    // ==================== 查询方法 ====================

    /**
     * 根据商场ID和状态查询业态列表（排除指定状态）
     */
    public List<MallCategory> findListByMallIDAndStatusNot(Long mallID, Integer status) {
        Query query = new Query(
                Criteria.where(MALL_ID).is(mallID)
                        .and(STATUS).ne(status)
        );
        return getList(query);
    }

    /**
     * 根据商场ID、父ID和状态查询业态列表
     */
    public List<MallCategory> findListByMallIDAndParentIDAndStatus(Long mallID, Integer parentID, Integer status) {
        Query query = new Query(
                Criteria.where(MALL_ID).is(mallID)
                        .and(PARENT_ID).is(parentID)
                        .and(STATUS).is(status)
        );
        return getList(query);
    }

    /**
     * 根据商场ID和父ID查询业态列表
     */
    public List<MallCategory> findListByMallIDAndParentID(Long mallID, Integer parentID) {
        Query query = new Query(
                Criteria.where(MALL_ID).is(mallID)
                        .and(PARENT_ID).is(parentID)
                        .and(STATUS).ne(Status.Deleted.getCode())
        );
        return getList(query);
    }

    /**
     * 根据商场ID查询业态列表
     */
    public List<MallCategory> findListByMallIDAndStatus(Long mallID, Status status) {
        Query query = new Query(
                Criteria.where(MALL_ID).is(mallID)
                        .and(STATUS).is(status.getCode())
        );
        return getList(query);
    }

    /**
     * 根据商场ID和Code查询业态
     */
    public MallCategory getByMallIDAndCode(Long mallID, Integer code) {
        Query query = new Query(
                Criteria.where(MALL_ID).is(mallID)
                        .and(CODE).is(code)
        );
        return getMongoTemplate().findOne(query, getEntityClass());
    }

    /**
     * 查找指定商场下非删除状态的最大Code记录
     */
    public MallCategory getTopByMallIDAndStatusNotOrderByCodeDesc(Long mallID, Integer status) {
        Query query = new Query(
                Criteria.where(MALL_ID).is(mallID)
                        .and(STATUS).ne(status)
        ).with(Sort.by(Sort.Direction.DESC, CODE));
        return getMongoTemplate().findOne(query, getEntityClass());
    }

    /**
     * 根据商场ID、父ID、名称查询非删除状态的业态
     */
    public MallCategory getByMallIDAndParentIDAndNameAndStatusNot(Long mallID, Integer parentID, String name, Integer status) {
        Query query = new Query(
                Criteria.where(MALL_ID).is(mallID)
                        .and(PARENT_ID).is(parentID)
                        .and(NAME).is(name)
                        .and(STATUS).ne(status)
        );
        return getMongoTemplate().findOne(query, getEntityClass());
    }

    /**
     * 根据商场ID、名称、层级查询非删除状态的业态
     */
    public MallCategory getByMallIDAndNameAndLevelAndStatusNot(Long mallID, String name, Integer level, Integer status) {
        Query query = new Query(
                Criteria.where(MALL_ID).is(mallID)
                        .and(NAME).is(name)
                        .and(LEVEL).is(level)
                        .and(STATUS).ne(status)
        );
        return getMongoTemplate().findOne(query, getEntityClass());
    }

    /**
     * 判断是否存在（用于编辑时校验）
     */
    public MallCategory getExists(Integer parentID, Long id, Integer code, Long mallId, Integer status) {
        Criteria criteria = new Criteria();

        if (parentID != null && parentID > 0) {
            criteria.and(PARENT_ID).gt(0);
        } else {
            criteria.and(PARENT_ID).is(0);
        }

        criteria.and(CODE).is(code);

        if (status != null && status != -1) {
            criteria.and(STATUS).ne(status);
        }

        if (mallId != null) {
            criteria.and(MALL_ID).is(mallId);
        }

        if (id != null && id != 0) {
            criteria.and("_id").ne(id);
        }

        Query query = new Query(criteria);
        return getMongoTemplate().findOne(query, getEntityClass());
    }

    /**
     * 获取全部业态 (code=0, parentId=-1)
     */
    public MallCategory getTheAll(Long mallID) {
        Query query = new Query(
                Criteria.where(MALL_ID).is(mallID)
                        .and(CODE).is(0)
                        .and(PARENT_ID).is(-1)
        );
        return getMongoTemplate().findOne(query, getEntityClass());
    }

    // ==================== 分页查询 ====================

    /** 复用 SP 商场仓储的分页模板查询业态。 */
    public Pager<MallCategory> pageByCondition(MallCategoryPageCondition condition) {
        Query query = buildQuery(condition.mallId(), condition.name(), null, condition.parentCode(),
                condition.level(), condition.status());
        Sort sort = Sort.by(Sort.Order.asc(PARENT_ID), Sort.Order.desc(ORDER));
        return getPageList(query, condition.pageIndex(), condition.pageSize(), sort);
    }

    /**
     * 分页查询业态列表
     */
    public List<MallCategory> findListByPage(Long mallID, String name, Integer parentId, Integer level,
                                            Integer status, int pageIndex, int pageSize) {
        Query query = buildQuery(mallID, name, null, parentId, level, status);
        query.skip((long) (pageIndex - 1) * pageSize);
        query.limit(pageSize);
        query.with(Sort.by(Sort.Order.asc("ParentID"), Sort.Order.desc("Order")));
        return getList(query);
    }

    /**
     * 统计数量
     */
    public long countByCondition(Long mallID, String name, Integer parentId, Integer level, Integer status) {
        Query query = buildQuery(mallID, name, null, parentId, level, status);
        return getMongoTemplate().count(query, getEntityClass());
    }

    // ==================== 增删改操作 ====================

    /**
     * 插入业态
     */
    public void insert(MallCategory mallCategory) {
        super.insert(mallCategory);
    }

    /**
     * 更新业态（完整替换）
     */
    public void update(MallCategory mallCategory) {
        Query query = new Query(Criteria.where("_id").is(mallCategory.getId()));
        getMongoTemplate().findAndReplace(query, mallCategory);
    }

    /**
     * 更新业态状态
     */
    public void updateStatus(Long id, Integer status, Long updatorId, String updator) {
        Query query = new Query(Criteria.where("_id").is(id));
        Update update = new Update()
                .set(STATUS, status)
                .set(UPDATE_TIME, LocalDateTime.now())
                .set(UPDATOR_ID, updatorId)
                .set(UPDATOR, updator);
        getMongoTemplate().updateFirst(query, update, getEntityClass());
    }

    /**
     * 更新业态排序
     */
    public void updateOrder(Long id, Integer order, Long updatorId, String updator) {
        Query query = new Query(Criteria.where("_id").is(id));
        Update update = new Update()
                .set(ORDER, order)
                .set(UPDATE_TIME, LocalDateTime.now())
                .set(UPDATOR_ID, updatorId)
                .set(UPDATOR, updator);
        getMongoTemplate().updateFirst(query, update, getEntityClass());
    }

    // ==================== 私有工具方法 ====================

    /**
     * 构建查询条件
     */
    private Query buildQuery(Long mallID, String name, Integer code, Integer parentId,
                             Integer level, Integer status) {
        Query query = new Query();

        if (mallID != null) {
            query.addCriteria(Criteria.where(MALL_ID).is(mallID));
        }

        if (status != null) {
            query.addCriteria(Criteria.where(STATUS).is(status));
        } else {
            query.addCriteria(Criteria.where(STATUS).ne(Status.Deleted.getCode()));
        }

        if (name != null && !name.trim().isEmpty()) {
            Pattern pattern = Pattern.compile(Pattern.quote(name), Pattern.CASE_INSENSITIVE);
            query.addCriteria(new Criteria().orOperator(
                    Criteria.where(NAME).regex(pattern),
                    Criteria.where("PinYin").regex(pattern)));
        }

        if (code != null) {
            query.addCriteria(Criteria.where(CODE).is(code));
        } else {
            query.addCriteria(Criteria.where(CODE).gt(0));
        }

        if (parentId != null) {
            query.addCriteria(Criteria.where(PARENT_ID).is(parentId));
        }

        if (level != null) {
            query.addCriteria(Criteria.where(LEVEL).is(level));
        }

        return query;
    }

    public List<MallCategory> findsubCategoryListByMallIDAndParentIDAndStatus(Long mallID) {
        Query query = new Query(
                Criteria.where(MALL_ID).is(mallID)
                        .and(PARENT_ID).ne(0)
                        .and(STATUS).is(Status.Normal.getCode())
        );
        return getList(query);
    }
}
