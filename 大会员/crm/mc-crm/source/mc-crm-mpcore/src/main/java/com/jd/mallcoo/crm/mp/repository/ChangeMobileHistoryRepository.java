package com.jd.mallcoo.crm.mp.repository;

import com.baomidou.mybatisplus.extension.service.impl.ServiceImpl;
import com.jd.mallcoo.crm.mp.aspect.AutoFill;
import com.jd.mallcoo.crm.mp.aspect.AutoFillTypeEnum;
import com.jd.mallcoo.crm.mp.domain.ChangeMobileHistoryPageQueryParam;
import com.jd.mallcoo.crm.mp.repository.dao.ChangeMobileHistoryMapper;
import com.jd.mallcoo.crm.pojo.ChangeMobileHistory;
import org.springframework.stereotype.Repository;

import javax.annotation.Resource;
import java.util.List;

/**
 * @author YUANCHENGMAN
 * @date 2020-10-24
 */
@Repository
public class ChangeMobileHistoryRepository extends ServiceImpl<ChangeMobileHistoryMapper, ChangeMobileHistory> {

    @Resource
    private ChangeMobileHistoryMapper mapper;

    @AutoFill(autoFillType = AutoFillTypeEnum.INSERT)
    public boolean insert(ChangeMobileHistory changeMobileHistory) {
        return mapper.insert(changeMobileHistory) == 1;
    }

    @Override
    @AutoFill(autoFillType = AutoFillTypeEnum.UPDATE)
    public boolean updateById(ChangeMobileHistory changeMobileHistory) {
        return mapper.updateById(changeMobileHistory) == 1;
    }

    public long selectCountByUserId(ChangeMobileHistoryPageQueryParam param) {
        return mapper.selectCountByUserId(param);
    }

    public List<ChangeMobileHistory> selectPageByUserId(ChangeMobileHistoryPageQueryParam param) {
        return mapper.selectPageByUserId(param);
    }
}
