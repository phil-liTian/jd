package com.jd.mallcoo.crm.mp.service;

import com.jd.mallcoo.crm.mp.contract.response.dto.Page;
import com.jd.mallcoo.crm.mp.domain.ChangeMobileHistoryPageQueryParam;
import com.jd.mallcoo.crm.mp.repository.ChangeMobileHistoryRepository;
import com.jd.mallcoo.crm.pojo.ChangeMobileHistory;
import org.springframework.stereotype.Service;

import javax.annotation.Resource;
import java.util.ArrayList;
import java.util.List;

/**
 * @author YUANCHENGMAN
 * @date 2020-09-15
 */
@Service
public class ChangeMobileHistoryService {

    @Resource
    private ChangeMobileHistoryRepository changeMobileHistoryRepository;

    /**
     * 分页查询用户手机号变更记录
     *
     * @param param 查询参数
     * @return
     */
    public Page<ChangeMobileHistory> getUserMobileChangeHistories(ChangeMobileHistoryPageQueryParam param) {
        List<ChangeMobileHistory> list = new ArrayList<>();

        long totalCount = changeMobileHistoryRepository.selectCountByUserId(param);
        if(totalCount > 0) {
            list = changeMobileHistoryRepository.selectPageByUserId(param);
        }

        return new Page<>(param.getPageIndex(), param.getPageSize(), totalCount, list);
    }
}
