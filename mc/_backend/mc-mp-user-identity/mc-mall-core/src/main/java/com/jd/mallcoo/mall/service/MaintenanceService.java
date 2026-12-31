package com.jd.mallcoo.mall.service;

import com.jd.mallcoo.mall.dao.MaintenanceDao;
import com.jd.mallcoo.mall.pojo.Maintenance;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

/**
 * @Author: JIANGTAIZHOU
 * @Date: 2020/8/26 10:26
 */
@Service
public class MaintenanceService {

    @Autowired
    private MaintenanceDao maintenanceDao;

    /**
     * 通过商场ID查询维保信息
     *
     * @param mallId 商场ID
     * @return
     */
    public Maintenance getByMallId(long mallId) {
        return maintenanceDao.getByMallId(mallId);
    }
}
