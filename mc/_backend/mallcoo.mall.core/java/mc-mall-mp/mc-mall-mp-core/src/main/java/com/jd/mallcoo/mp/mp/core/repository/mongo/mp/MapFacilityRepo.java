package com.jd.mallcoo.mp.mp.core.repository.mongo.mp;

import com.jd.mallcoo.mp.mp.core.repository.mongo.base.SPMallBaseRepository;
import com.jd.mallcoo.mp.pojo.entity.MapFacility;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.util.List;

/**
 * 商场公共设施 Repository (MP 管理后台)
 * 原 C#: MapFacilityRepo
 * 继承: MallSPBaseRepository_Mongo<MapFacility, long>
 * 数据库: SP_Mall (标准版)
 *
 * @author mallcoo
 * @since 2026-05-13
 */
@Repository
public class MapFacilityRepo extends SPMallBaseRepository<MapFacility, Long> {

    /**
     * 数据库字段常量
     */
    private static final String MALL_ID = "MallID";
    private static final String IS_DEFAULT = "IsDefault";
    private static final String SORT_NUM = "SortNum";
    private static final String STATUS = "Status";

    /**
     * 获取最大排序号
     *
     * @return 最大排序号，如果不存在则返回1
     */
    public int getMaxSort() {
        Query query = new Query(
                Criteria.where(MALL_ID).gte(0)
                        .and(IS_DEFAULT).is(false)
        ).with(Sort.by(Sort.Direction.DESC, SORT_NUM))
         .limit(1);

        List<MapFacility> list = getList(query);
        if (list == null || list.isEmpty()) {
            return 1;
        }
        return list.get(0).getSortNum();
    }

    /**
     * 根据商场ID获取设施列表
     *
     * @param mallId 商场ID
     * @return 设施列表，按排序号升序
     */
    public List<MapFacility> findListByMallId(Long mallId) {
        Query query = new Query(
                Criteria.where(MALL_ID).is(mallId)
        ).with(Sort.by(Sort.Direction.ASC, SORT_NUM));

        return getList(query);
    }

    /**
     * 获取默认设施列表
     *
     * @return 默认设施列表（MallID=0且IsDefault=true且Status=1）
     */
    public List<MapFacility> findListByMallIdAndIsDefault() {
        Query query = new Query(
                Criteria.where(MALL_ID).is(0L)
                        .and(IS_DEFAULT).is(true)
                        .and(STATUS).is(1)
        ).with(Sort.by(Sort.Direction.ASC, SORT_NUM));

        return getList(query);
    }

    /**
     * 根据ID获取设施
     *
     * @param id 设施ID
     * @return 设施实体
     */
    public MapFacility getById(Long id) {
        return findById(id);
    }

    /**
     * 更新设施信息
     *
     * @param id     设施ID
     * @param entity 设施实体
     */
    public void updateById(Long id, MapFacility entity) {
        update(id, entity);
    }

    /**
     * 根据ID删除设施（物理删除）
     *
     * @param id 设施ID
     */
    public void deleteById(Long id) {
        Query query = new Query(Criteria.where("_id").is(id));
        getMongoTemplate().remove(query, getEntityClass());
    }
}