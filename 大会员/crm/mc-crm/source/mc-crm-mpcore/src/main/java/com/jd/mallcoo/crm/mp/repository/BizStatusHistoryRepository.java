package com.jd.mallcoo.crm.mp.repository;

import com.baomidou.mybatisplus.extension.service.impl.ServiceImpl;
import com.jd.mallcoo.crm.mp.aspect.AutoFill;
import com.jd.mallcoo.crm.mp.aspect.AutoFillTypeEnum;
import com.jd.mallcoo.crm.mp.domain.MemberBizStatusHistory;
import com.jd.mallcoo.crm.mp.domain.MemberBizStatusHistoryPageQueryParam;
import com.jd.mallcoo.crm.mp.domain.UserBizStatusHistory;
import com.jd.mallcoo.crm.mp.domain.UserBizStatusHistoryPageQueryParam;
import com.jd.mallcoo.crm.mp.repository.dao.BizStatusHistoryMapper;
import com.jd.mallcoo.crm.pojo.BizStatusHistory;
import org.springframework.stereotype.Repository;

import javax.annotation.Resource;
import java.util.List;

/**
 * @author YUANCHENGMAN
 * @date 2020-10-14
 */
@Repository
public class BizStatusHistoryRepository extends ServiceImpl<BizStatusHistoryMapper, BizStatusHistory> {

    @Resource
    private BizStatusHistoryMapper mapper;

    @AutoFill(autoFillType = AutoFillTypeEnum.INSERT)
    public boolean insert(BizStatusHistory bizStatusHistory) {
        return super.save(bizStatusHistory);
    }

    @Override
    @AutoFill(autoFillType = AutoFillTypeEnum.UPDATE)
    public boolean updateById(BizStatusHistory bizStatusHistory) {
        return super.updateById(bizStatusHistory);
    }

    public List<UserBizStatusHistory> selectListOfUser(UserBizStatusHistoryPageQueryParam param) {
        return mapper.selectListOfUser(param);
    }

    public long selectCountOfUser(UserBizStatusHistoryPageQueryParam param) {
        return mapper.selectCountOfUser(param);
    }

    public List<MemberBizStatusHistory> selectListOfMember(MemberBizStatusHistoryPageQueryParam param) {
        return mapper.selectListOfMember(param);
    }

    public long selectCountOfMember(MemberBizStatusHistoryPageQueryParam param) {
        return mapper.selectCountOfMember(param);
    }
}
