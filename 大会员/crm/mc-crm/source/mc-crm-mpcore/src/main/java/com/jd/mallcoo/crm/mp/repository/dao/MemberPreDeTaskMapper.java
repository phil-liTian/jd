package com.jd.mallcoo.crm.mp.repository.dao;

import com.baomidou.mybatisplus.core.mapper.BaseMapper;
import com.jd.mallcoo.crm.pojo.MemberPreDeTask;
import org.apache.ibatis.annotations.Param;

import java.util.List;

/**
 * <p>
 * 预降级计算任务表 Mapper 接口
 * </p>
 *
 * @author zzc
 * @since 2020-09-10
 */
public interface MemberPreDeTaskMapper extends BaseMapper<MemberPreDeTask> {
    /**
     * 查询集团下的任务数量
     *
     * @param groupId 集团id
     * @return
     */
    long selectCountGroupId(@Param("groupId") Long groupId);
}
