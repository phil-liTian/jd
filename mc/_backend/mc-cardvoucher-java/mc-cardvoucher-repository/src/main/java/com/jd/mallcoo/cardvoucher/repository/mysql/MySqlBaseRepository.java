package com.jd.mallcoo.cardvoucher.repository.mysql;

import com.baomidou.dynamic.datasource.DynamicRoutingDataSource;
import com.baomidou.dynamic.datasource.toolkit.DynamicDataSourceContextHolder;
import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.baomidou.mybatisplus.core.conditions.update.UpdateWrapper;
import com.baomidou.mybatisplus.core.mapper.BaseMapper;
import com.baomidou.mybatisplus.core.metadata.TableInfo;
import com.baomidou.mybatisplus.core.metadata.TableInfoHelper;
import com.baomidou.mybatisplus.core.toolkit.ClassUtils;
import org.apache.ibatis.session.SqlSession;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.context.ApplicationContext;

import javax.sql.DataSource;
import java.lang.reflect.ParameterizedType;
import java.sql.Connection;
import java.util.List;
import java.util.Map;

/**
 * MySQL 基础仓储兼容层
 * 提供与原 MongoRepository 同名方法签名，内部用 BaseMapper + Wrapper 实现
 *
 * 对应原 C#: MongoRepository<TEntity, TKey>
 *
 * @param <TEntity> 实体类型
 * @param <TKey>    主键类型
 */
public abstract class MySqlBaseRepository<TEntity, TKey> {

    public static final String LongID = "_id";

    @Autowired
    protected SqlSession sqlSession;

    @Autowired
    protected ApplicationContext applicationContext;

    protected final Class<TEntity> entityClass;

    @SuppressWarnings("unchecked")
    protected MySqlBaseRepository() {
        // 通过泛型反射获取实体类型
        ParameterizedType pt = (ParameterizedType) getClass().getGenericSuperclass();
        // 可能有多级继承，向上查找
        Class<?> cls = getClass();
        while (!(cls.getGenericSuperclass() instanceof ParameterizedType)) {
            cls = cls.getSuperclass();
        }
        pt = (ParameterizedType) cls.getGenericSuperclass();
        this.entityClass = (Class<TEntity>) pt.getActualTypeArguments()[0];
    }

    /**
     * 获取对应实体的 BaseMapper
     * 子类可 override 以注入具体 Mapper
     *
     * 优先通过 MyBatis-Plus 的 TableInfo 获取已注册的 Mapper 类名（currentNamespace），
     * 避免 entityClass.getName() + "Mapper" 约定因 Mapper 与实体不在同包而 ClassNotFoundException。
     *
     * 注意：必须从 Spring 容器获取 Mapper bean（已被 dynamic-datasource 的 @DS 拦截器增强），
     * 不能用 sqlSession.getMapper()——后者返回未被 AOP 增强的原生 MapperProxy，
     * 会导致 Mapper 接口上的 @DS 注解失效、SQL 路由到线程残留的错误数据源。
     */
    @SuppressWarnings("unchecked")
    protected BaseMapper<TEntity> getMapper() {
        Class<?> mapperClass;
        // 1. 优先从 MyBatis-Plus TableInfo 获取已注册的 Mapper 类
        TableInfo tableInfo = TableInfoHelper.getTableInfo(entityClass);
        if (tableInfo != null) {
            mapperClass = ClassUtils.toClassConfident(tableInfo.getCurrentNamespace());
        } else {
            // 2. 回退：约定命名（实体类全限定名 + "Mapper"）
            String mapperName = entityClass.getName() + "Mapper";
            try {
                mapperClass = Class.forName(mapperName);
            } catch (ClassNotFoundException e) {
                throw new RuntimeException("Cannot find mapper for entity: " + entityClass.getName()
                        + ". Tried TableInfo namespace and convention name: " + mapperName, e);
            }
        }
        return (BaseMapper<TEntity>) applicationContext.getBean(mapperClass);
    }

    /**
     * 插入单条实体
     */
    public void insert(TEntity entity) {
        this.getMapper().insert(entity);
    }

    /**
     * 批量插入，每 500 条一批
     */
    public void insertBatch(List<TEntity> list) {
        if (list == null || list.isEmpty()) {
            return;
        }
        BaseMapper<TEntity> mapper = getMapper();
        int batchSize = 500;
        for (int i = 0; i < list.size(); i += batchSize) {
            int end = Math.min(i + batchSize, list.size());
            List<TEntity> batch = list.subList(i, end);
            for (TEntity entity : batch) {
                mapper.insert(entity);
            }
        }
    }

    /**
     * 查询单条
     */
    public TEntity get(QueryWrapper<TEntity> qw) {
        return getMapper().selectOne(qw);
    }

    /**
     * 查询列表
     */
    public List<TEntity> getList(QueryWrapper<TEntity> qw) {
        return getMapper().selectList(qw);
    }

    /**
     * 查询总数
     */
    public long count(QueryWrapper<TEntity> qw) {
        return getMapper().selectCount(qw);
    }

    /**
     * 删除
     */
    public long delete(QueryWrapper<TEntity> qw) {
        return getMapper().delete(qw);
    }

    /**
     * 更新（单条/多条由 Wrapper 条件决定）
     */
    public void updateOne(UpdateWrapper<TEntity> uw) {
        getMapper().update(null, uw);
    }

    /**
     * 更新多条（与 updateOne 实现相同，由 Wrapper 条件决定影响行数）
     */
    public void updateMany(UpdateWrapper<TEntity> uw) {
        getMapper().update(null, uw);
    }

    /**
     * findOneAndUpdate - 原子更新并返回更新后的实体
     *
     * 实现方案：UPDATE ... WHERE + affectedRows 判断 + SELECT 返回更新后行
     * 并发安全：两个并发请求只有一个能匹配到目标状态并更新成功
     *
     * @param qw 查询条件（用于 SELECT 回读）
     * @param uw 更新条件（包含 WHERE + SET）
     * @return 更新后的实体，若未匹配则返回 null
     */
    public TEntity findOneAndUpdate(QueryWrapper<TEntity> qw, UpdateWrapper<TEntity> uw) {
        int affectedRows = getMapper().update(null, uw);
        if (affectedRows > 0) {
            return getMapper().selectOne(qw);
        }
        return null;
    }
}