package com.jd.mallcoo.crm.mp.repository.dao;

import com.baomidou.mybatisplus.core.mapper.BaseMapper;
import com.jd.mallcoo.crm.mp.domain.RegionSimple;
import com.jd.mallcoo.crm.pojo.Region;
import org.apache.ibatis.annotations.Param;
import org.springframework.stereotype.Repository;

import java.util.List;

/**
 * <p>
 * 区域表（省市区） Mapper 接口
 * </p>
 *
 * @author zzc
 * @since 2020-09-03
 */
public interface RegionMapper extends BaseMapper<Region> {
    /**
     * 查询指定层级的行政区域
     *
     * @param depth 层级，1-省，2-市，3-区
     * @return
     */
    List<RegionSimple> selectRegionsByDepth(@Param("depth") Integer depth);

    /**
     * 通过父节点id查询子节点行政区域
     *
     * @param parentId 父节点id
     * @return
     */
    List<RegionSimple> selectRegionsByParentId(@Param("parentId") Long parentId);

    /**
     * 查询所有行政区域
     *
     * @return
     */
    List<RegionSimple> selectAll();
}
