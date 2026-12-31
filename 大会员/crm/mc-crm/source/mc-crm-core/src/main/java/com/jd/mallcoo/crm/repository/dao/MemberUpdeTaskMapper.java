package com.jd.mallcoo.crm.repository.dao;

import com.baomidou.mybatisplus.core.mapper.BaseMapper;
import com.jd.mallcoo.crm.pojo.MemberUpdeTask;

import java.time.LocalDateTime;
import java.util.List;

public interface MemberUpdeTaskMapper extends BaseMapper<MemberUpdeTask> {
    /**
     * 会员升级作业查询升级Task表，返回一千条
     * */
    List<MemberUpdeTask> getMemberUpdeTaskList(LocalDateTime create_time);
}