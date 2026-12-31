package com.jd.mallcoo.crm.mp.repository;

import com.baomidou.mybatisplus.extension.service.impl.ServiceImpl;
import com.jd.mallcoo.crm.mp.aspect.AutoFill;
import com.jd.mallcoo.crm.mp.aspect.AutoFillTypeEnum;
import com.jd.mallcoo.crm.mp.domain.CsTicketBonusPageQueryParam;
import com.jd.mallcoo.crm.mp.repository.dao.CsTicketBonusMapper;
import com.jd.mallcoo.crm.pojo.CsTicketBonus;
import org.springframework.stereotype.Repository;

import javax.annotation.Resource;
import java.util.List;

/**
 * @author YUANCHENGMAN
 * @date 2020-10-17
 */
@Repository
public class CsTicketBonusRepository extends ServiceImpl<CsTicketBonusMapper, CsTicketBonus> {

    @Resource
    private CsTicketBonusMapper mapper;

    @AutoFill(autoFillType = AutoFillTypeEnum.INSERT)
    public boolean insert(CsTicketBonus csTicketBonus) {
        return super.save(csTicketBonus);
    }

    @Override
    @AutoFill(autoFillType = AutoFillTypeEnum.UPDATE)
    public boolean updateById(CsTicketBonus csTicketBonus) {
        return super.updateById(csTicketBonus);
    }

    public long selectCountByCondition(CsTicketBonusPageQueryParam param) {
        return mapper.selectCountByCondition(param);
    }

    public List<CsTicketBonus> selectListByCondition(CsTicketBonusPageQueryParam param) {
        return mapper.selectListByCondition(param);
    }

    public CsTicketBonus selectById(Long id) {
        return mapper.selectById(id);
    }
}
