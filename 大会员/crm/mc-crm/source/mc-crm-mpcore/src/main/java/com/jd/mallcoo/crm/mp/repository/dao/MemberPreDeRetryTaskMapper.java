package com.jd.mallcoo.crm.mp.repository.dao;

import com.baomidou.mybatisplus.core.mapper.BaseMapper;
import com.jd.mallcoo.crm.pojo.MemberPreDeRetryTask;
import org.apache.ibatis.annotations.Param;

/**
 * <p>
 * 降级预计算重算任务表 Mapper 接口
 * </p>
 *
 * @author zzc
 * @since 2020-09-24
 */
public interface MemberPreDeRetryTaskMapper extends BaseMapper<MemberPreDeRetryTask> {

    boolean isExistTask(@Param("groupId") Long groupId, @Param("memberPoolId") Long memberPoolId, @Param("runStatus") Integer runStatus);

    MemberPreDeRetryTask selectOneByRunStatus(@Param("groupId") Long groupId, @Param("memberPoolId") Long memberPoolId, @Param("runStatus") Integer runStatus);
}
