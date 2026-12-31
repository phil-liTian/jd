package com.jd.mallcoo.mp.task.core.service;

import com.jd.mallcoo.mp.pojo.entity.Region;
import com.jd.mallcoo.mp.task.core.repository.mongo.RegionRepository;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.util.List;

/**
 * 区域服务
 */
@Service
public class RegionService {

    @Autowired
    private RegionRepository regionRepository;

    /**
     * 获取区域列表
     *
     * @return 区域列表
     */
    public List<Region> getRegionList() {
        return regionRepository.getRegionList();
    }

    /**
     * 修改名称
     *
     * @param id      区域ID
     * @param name    新名
     * @param version 版本
     */
    public void modifyName(Long id, String name, int version) {
        regionRepository.modifyName(id, name, version);
    }

    /**
     * 根据ID列表修改状
     *
     * @param idList  ID列表
     * @param version 版本
     */
    public void modifyStatusByIdList(List<Long> idList, int version) {
        regionRepository.modifyStatusByIdList(idList, version);
    }

    /**
     * 更新状
     *
     * @param id     区域ID
     * @param status 状
     */
    public void updateStatus(Long id, int status) {
        regionRepository.updateStatus(id, status);
    }

    /**
     * 批量插入
     *
     * @param regionList 区域列表
     */
    public void insertBatch(List<Region> regionList) {
        regionRepository.insertBatch(regionList);
    }

    /**
     * 修改区域版本
     *
     * @param id      区域ID
     * @param name    名称
     * @param status  状
     * @param version 版本
     */
    public void modifyRegionVersionById(Long id, String name, int status, int version) {
        regionRepository.modifyRegionVersionById(id, name, status, version);
    }
}
