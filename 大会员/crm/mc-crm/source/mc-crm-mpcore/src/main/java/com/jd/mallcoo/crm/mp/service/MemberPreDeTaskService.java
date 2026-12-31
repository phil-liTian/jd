package com.jd.mallcoo.crm.mp.service;

import com.jd.mallcoo.crm.mp.repository.MemberPreDeTaskRepository;
import org.springframework.stereotype.Service;

import javax.annotation.Resource;

/**
 * @author YUANCHENGMAN
 * @date 2020-09-17
 */
@Service
public class MemberPreDeTaskService {

    @Resource
    private MemberPreDeTaskRepository memberPreDeTaskRepository;

    /**
     * 查询集团下的任务数量
     *
     * @param groupId 集团id
     * @return
     */
    public long getCountByGroupId(Long groupId) {
        return memberPreDeTaskRepository.selectCountGroupId(groupId);
    }
}
