package com.jd.mallcoo.crm.mp.repository;

import com.baomidou.mybatisplus.extension.service.impl.ServiceImpl;
import com.jd.mallcoo.crm.mp.domain.RegionSimple;
import com.jd.mallcoo.crm.mp.repository.dao.RegionMapper;
import com.jd.mallcoo.crm.pojo.Region;
import org.springframework.stereotype.Repository;

import javax.annotation.Resource;
import java.util.List;

/**
 * @author YUANCHENGMAN
 * @date 2020-10-27
 */
@Repository
public class RegionRepository extends ServiceImpl<RegionMapper, Region> {

    @Resource
    private RegionMapper mapper;

    public List<RegionSimple> selectRegionsByDepth(Integer depth) {
        return mapper.selectRegionsByDepth(depth);
    }

    public List<RegionSimple> selectRegionsByParentId(Long parentId) {
        return mapper.selectRegionsByParentId(parentId);
    }

    public List<RegionSimple> selectAll() {
        return mapper.selectAll();
    }
}
