package com.jdd.mallcoo.crm.risk.control.mp.service;

import com.alibaba.fastjson.JSON;
import com.jdd.mallcoo.crm.risk.control.entity.RiskUserHistory;
import com.jdd.mallcoo.crm.risk.control.mp.domain.RiskUserHistoryPageParam;
import com.jdd.mallcoo.crm.risk.control.mp.objmapping.RiskUserHistoryMapping;
import com.jdd.mallcoo.crm.risk.control.mp.repository.RiskUserHistoryRepository;
import com.jdd.mallcoo.risk.control.common.Page;
import com.jdd.mallcoo.risk.control.mp.contract.request.RiskUserHistoryPageRequest;
import com.jdd.mallcoo.risk.control.mp.contract.response.dto.RiskUserHistoryDTO;
import org.apache.commons.lang3.StringUtils;
import org.apache.logging.log4j.util.Strings;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import javax.validation.constraints.NotNull;
import java.util.ArrayList;
import java.util.List;

/**
 * @author YUANCHENGMAN
 * @date 2020-12-02
 */
@Service
public class RiskUserHistoryService {
    @Autowired
    private RiskUserHistoryRepository riskUserHistoryRepository;

    /**
     * 分页查询特殊名单标记历史
     *
     * @param request
     * @return
     */
    public Page<RiskUserHistoryDTO> getPage(@NotNull RiskUserHistoryPageRequest request) {
        if (request.getUserId() == null) {
            request.setUserId(0L);
        }
        if (request.getUserId().intValue() <= 0 && StringUtils.isBlank(request.getMobile())) {
            return new Page<>(request.getPageIndex(), request.getPageSize(), 0, new ArrayList<>());
        }
        RiskUserHistoryPageParam param = RiskUserHistoryMapping.INSTANCE.toPageParam(request);

        long totalCount = riskUserHistoryRepository.selectPageCount(param);
        List<RiskUserHistoryDTO> list = new ArrayList<>();
        if (totalCount > 0) {
            List<RiskUserHistory> tempList = riskUserHistoryRepository.selectPageList(param);
            for (var item : tempList) {
                var obj = RiskUserHistoryMapping.INSTANCE.toDTO(item);
                if (Strings.isNotBlank(item.getRuleIds())) {
                    List<Long> ruleIds = JSON.parseArray(item.getRuleIds(), Long.class);
                    obj.setRuleIds(ruleIds);
                }
                list.add(obj);
            }
            //list = RiskUserHistoryMapping.INSTANCE.toDTOList(tempList);
        }

        return new Page<>(request.getPageIndex(), request.getPageSize(), totalCount, list);
    }
}
