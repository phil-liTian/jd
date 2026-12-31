package com.jd.mallcoo.crm.repository;

import com.baomidou.mybatisplus.extension.service.impl.ServiceImpl;
import com.jd.mallcoo.crm.pojo.BonusPreClearingCollect;
import com.jd.mallcoo.crm.repository.dao.BonusPreClearingCollectMapper;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Repository;

/**
 * @author yuanchengman
 * @date 2021-01-20
 */
@Repository
public class BonusPreClearingCollectRepository extends ServiceImpl<BonusPreClearingCollectMapper, BonusPreClearingCollect> {
    @Autowired
    private BonusPreClearingCollectMapper mapper;

    public boolean updateBatchByReportId(Long reportId, int bizStatus) {
        return mapper.updateBatchByReportId(reportId, bizStatus);
    }
}
