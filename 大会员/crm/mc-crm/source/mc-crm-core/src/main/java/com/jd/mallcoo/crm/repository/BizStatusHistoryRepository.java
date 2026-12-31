package com.jd.mallcoo.crm.repository;

import com.jd.mallcoo.crm.pojo.BizStatusHistory;
import com.jd.mallcoo.crm.repository.dao.BizStatusHistoryMapper;
import org.springframework.stereotype.Repository;

import javax.annotation.Resource;

@Repository
public class BizStatusHistoryRepository {
    @Resource
    private BizStatusHistoryMapper mapper;

    public int insert(BizStatusHistory entity) {
        return mapper.insert(entity);
    }

}
