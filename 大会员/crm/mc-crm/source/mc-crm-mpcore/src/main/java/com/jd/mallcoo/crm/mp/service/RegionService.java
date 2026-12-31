package com.jd.mallcoo.crm.mp.service;

import com.jd.mallcoo.crm.mp.domain.RegionSimple;
import com.jd.mallcoo.crm.mp.repository.RegionRepository;
import org.springframework.stereotype.Service;

import javax.annotation.Resource;
import javax.validation.constraints.NotNull;
import java.util.List;

/**
 * @author YUANCHENGMAN
 * @date 2020-09-03
 */
@Service
public class RegionService {

    @Resource
    private RegionRepository regionRepository;

    /**
     * 查询指定层级的行政区域
     *
     * @param depth 层级，1-省，2-市，3-区
     * @return
     */
    public List<RegionSimple> getRegionsByDepth(Integer depth) {
        return regionRepository.selectRegionsByDepth(depth);
    }

    /**
     * 通过父节点id查询子节点行政区域
     *
     * @param parentId 父节点id
     * @return
     */
    public List<RegionSimple> getRegionsByParentId(@NotNull Long parentId) {
        return regionRepository.selectRegionsByParentId(parentId);
    }

    /**
     * 查询所有行政区域
     *
     * @return
     */
    public List<RegionSimple> getAll() {
        return regionRepository.selectAll();
    }
}
