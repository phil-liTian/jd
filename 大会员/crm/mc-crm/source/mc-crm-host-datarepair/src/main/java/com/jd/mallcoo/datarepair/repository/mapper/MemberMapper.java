package com.jd.mallcoo.datarepair.repository.mapper;

import com.baomidou.mybatisplus.core.mapper.BaseMapper;
import com.jd.mallcoo.crm.pojo.Member;
import com.jd.mallcoo.datarepair.domain.LogicSimple;
import org.apache.ibatis.annotations.Param;

import java.util.List;

/**
 * @author yuanchengman
 * @date 2022-12-13
 */
public interface MemberMapper extends BaseMapper<Member> {
    List<LogicSimple> getList(@Param("id") long minId, @Param("limit") int limit);
}
