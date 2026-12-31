package com.jdd.mallcoo.crm.risk.control.mp.repository;

import com.baomidou.mybatisplus.extension.service.impl.ServiceImpl;
import com.jdd.mallcoo.crm.risk.control.entity.RiskUserHistory;
import com.jdd.mallcoo.crm.risk.control.mp.domain.RiskUserHistoryPageParam;
import com.jdd.mallcoo.crm.risk.control.mp.repository.dao.RiskUserHistoryMapper;
import com.jdd.mallcoo.risk.control.common.autofill.Autofill;
import com.jdd.mallcoo.risk.control.common.autofill.AutofillTypeEnum;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Repository;

import javax.validation.constraints.NotNull;
import java.util.List;

/**
 * @author YUANCHENGMAN
 * @date 2020-12-02
 */
@Repository
public class RiskUserHistoryRepository extends ServiceImpl<RiskUserHistoryMapper, RiskUserHistory> {
    @Autowired
    private RiskUserHistoryMapper mapper;

    @Autofill
    public boolean insert(@NotNull RiskUserHistory entity) {
        return super.save(entity);
    }

    @Autofill(type = AutofillTypeEnum.UPDATE)
    @Override
    public boolean updateById(@NotNull RiskUserHistory entity) {
        return super.updateById(entity);
    }

    public long selectPageCount(RiskUserHistoryPageParam param) {
        return mapper.selectPageCount(param);
    }

    public List<RiskUserHistory> selectPageList(RiskUserHistoryPageParam param) {
        return mapper.selectPageList(param);
    }
}
