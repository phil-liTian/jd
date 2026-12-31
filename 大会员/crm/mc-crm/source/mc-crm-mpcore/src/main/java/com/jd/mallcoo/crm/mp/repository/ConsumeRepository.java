package com.jd.mallcoo.crm.mp.repository;

import com.baomidou.mybatisplus.core.conditions.query.LambdaQueryWrapper;
import com.baomidou.mybatisplus.extension.service.impl.ServiceImpl;
import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.crm.mp.repository.dao.ConsumeMapper;
import com.jd.mallcoo.crm.pojo.Consume;
import org.springframework.stereotype.Repository;

import javax.annotation.Resource;
import java.util.List;

/**
 * @author YUANCHENGMAN
 * @date 2020-10-28
 */
@Repository
public class ConsumeRepository extends ServiceImpl<ConsumeMapper, Consume> {

    @Resource
    private ConsumeMapper mapper;

    public Consume selectByProjectIdTradeId(Long projectId, String tradeId) {
        return mapper.selectByProjectIdTradeId(projectId, tradeId);
    }

    public List<Consume> selectByProjectIdTradeIds(Long projectId, List<String> tradeIds) {
        LambdaQueryWrapper<Consume> queryWrapper = new LambdaQueryWrapper<Consume>()
                .eq(Consume::getProjectId, projectId)
                .in(Consume::getTradeId, tradeIds)
                .eq(Consume::getBizStatus, BizStatusEnum.NORMAL.getCode());
        return mapper.selectList(queryWrapper);
    }
}
