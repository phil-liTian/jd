package com.jd.mallcoo.crm.mp.service;

import com.jd.mallcoo.crm.mp.contract.response.dto.Page;
import com.jd.mallcoo.crm.mp.domain.MemberBizStatusHistory;
import com.jd.mallcoo.crm.mp.domain.MemberBizStatusHistoryPageQueryParam;
import com.jd.mallcoo.crm.mp.domain.UserBizStatusHistory;
import com.jd.mallcoo.crm.mp.domain.UserBizStatusHistoryPageQueryParam;
import com.jd.mallcoo.crm.mp.repository.BizStatusHistoryRepository;
import org.springframework.stereotype.Service;

import javax.annotation.Resource;
import javax.validation.constraints.NotNull;
import java.util.List;

/**
 * @author YUANCHENGMAN
 * @date 2020-09-14
 */
@Service
public class BizStatusHistoryService {

    @Resource
    private BizStatusHistoryRepository bizStatusHistoryRepository;

    /**
     * 分页查询用户冻结解冻记录
     *
     * @param param 查询参数
     * @return
     */
    public Page<UserBizStatusHistory> getUserBizStatusHistories(@NotNull UserBizStatusHistoryPageQueryParam param) {
        List<UserBizStatusHistory> list = bizStatusHistoryRepository.selectListOfUser(param);
        long totalCount = bizStatusHistoryRepository.selectCountOfUser(param);
        return new Page<>(param.getPageIndex(), param.getPageSize(), totalCount, list);
    }

    /**
     * 分页查询会员冻结解冻记录
     *
     * @param param 查询参数
     * @return
     */
    public Page<MemberBizStatusHistory> getMemberBizStatusHistories(MemberBizStatusHistoryPageQueryParam param) {
        List<MemberBizStatusHistory> list = bizStatusHistoryRepository.selectListOfMember(param);
        long totalCount = bizStatusHistoryRepository.selectCountOfMember(param);
        return new Page<>(param.getPageIndex(), param.getPageSize(), totalCount, list);
    }
}
