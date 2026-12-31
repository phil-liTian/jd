package com.jd.mallcoo.crm.repository;

import com.baomidou.mybatisplus.extension.service.impl.ServiceImpl;
import com.jd.mallcoo.crm.pojo.BonusStatementCollect;
import com.jd.mallcoo.crm.repository.dao.BonusStatementCollectMapper;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import javax.annotation.Resource;

/**
 * @author yuanchengman
 * @date 2021-01-13
 */
@Service
public class BonusStatementCollectRepository extends ServiceImpl<BonusStatementCollectMapper, BonusStatementCollect> {

    @Resource
    private BonusStatementCollectMapper mapper;

    public boolean updateBatchByReportId(Long reportId, int bizStatus) {
        return mapper.updateBatchByReportId(reportId, bizStatus);
    }
}
