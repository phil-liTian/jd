package com.jd.mallcoo.crm.mp.repository;

import com.baomidou.mybatisplus.extension.service.impl.ServiceImpl;
import com.jd.mallcoo.crm.mp.aspect.AutoFill;
import com.jd.mallcoo.crm.mp.aspect.AutoFillTypeEnum;
import com.jd.mallcoo.crm.mp.domain.ReturnBonusHistoryPageQueryParam;
import com.jd.mallcoo.crm.mp.domain.ReturnBonusHistoryWrapper;
import com.jd.mallcoo.crm.mp.repository.dao.ReturnBonusHistoryMapper;
import com.jd.mallcoo.crm.pojo.ReturnBonusHistory;
import org.springframework.stereotype.Repository;

import javax.annotation.Resource;
import java.util.List;

/**
 * @author YUANCHENGMAN
 * @date 2020-10-27
 */
@Repository
public class ReturnBonusHistoryRepository extends ServiceImpl<ReturnBonusHistoryMapper, ReturnBonusHistory> {

    @Resource
    private ReturnBonusHistoryMapper mapper;

    @Override
    @AutoFill(autoFillType = AutoFillTypeEnum.UPDATE)
    public boolean updateById(ReturnBonusHistory returnBonusHistory) {
        return super.updateById(returnBonusHistory);
    }

    public List<ReturnBonusHistory> selectListByConsBonusHistoryId(Long groupId, Long consBonusHistoryId) {
        return mapper.selectListByConsBonusHistoryId(groupId, consBonusHistoryId);
    }

    public long selectCountByGroupIdProjectId(ReturnBonusHistoryPageQueryParam param) {
        return mapper.selectCountByGroupIdProjectId(param);
    }

    public List<ReturnBonusHistoryWrapper> selectPageByGroupIdProjectId(ReturnBonusHistoryPageQueryParam param) {
        return mapper.selectPageByGroupIdProjectId(param);
    }

    public ReturnBonusHistory selectByCurrentReturnId(Long groupId, Long currentReturnId) {
        return mapper.selectByCurrentReturnId(groupId, currentReturnId);
    }

    public ReturnBonusHistory selectById(Long id) {
        return mapper.selectById(id);
    }
}
