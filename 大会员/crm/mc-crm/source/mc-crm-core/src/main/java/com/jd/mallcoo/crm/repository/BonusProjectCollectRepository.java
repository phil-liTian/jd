package com.jd.mallcoo.crm.repository;

import com.baomidou.mybatisplus.extension.service.impl.ServiceImpl;
import com.jd.mallcoo.crm.pojo.BonusProjectCollect;
import com.jd.mallcoo.crm.repository.dao.BonusProjectCollectMapper;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

/**
 * @author yuanchengman
 * @date 2021-01-13
 */
@Service
public class BonusProjectCollectRepository extends ServiceImpl<BonusProjectCollectMapper, BonusProjectCollect> {

    @Autowired
    private BonusProjectCollectMapper mapper;

    public boolean updateBatchByReportId(Long reportId, int bizStatus) {
        return mapper.updateBatchByReportId(reportId, bizStatus);
    }
}
