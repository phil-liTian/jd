package com.jd.mallcoo.crm.mp.repository;

import com.baomidou.mybatisplus.extension.service.impl.ServiceImpl;
import com.jd.mallcoo.crm.mp.repository.dao.ReturnConsumePayMapper;
import com.jd.mallcoo.crm.pojo.ReturnConsumePay;
import org.springframework.stereotype.Repository;

import javax.annotation.Resource;
import java.util.List;

/**
 * @author YUANCHENGMAN
 * @date 2020-10-28
 */
@Repository
public class ReturnConsumePayRepository extends ServiceImpl<ReturnConsumePayMapper, ReturnConsumePay> {

    @Resource
    private ReturnConsumePayMapper mapper;

    public List<ReturnConsumePay> selectByHistoryIds(Long groupId, Long projectId,  List<Long> historyIds) {
        return mapper.selectByHistoryIds(groupId, projectId, historyIds);
    }
}
