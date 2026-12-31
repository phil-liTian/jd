package com.jd.mallcoo.crm.mp.repository.dao;

import com.baomidou.mybatisplus.core.mapper.BaseMapper;
import com.jd.mallcoo.crm.mp.domain.MemberPoolConfigWrapper;
import com.jd.mallcoo.crm.pojo.MemberPoolConfig;
import org.apache.ibatis.annotations.Param;

/**
 * @author YUANCHENGMAN
 * @date 2020-09-02
 */
public interface MemberPoolConfigMapper extends BaseMapper<MemberPoolConfig> {
    /**
     * 通过会员池id查询有效的会员池配置
     *
     * @param memberPoolId 会员池id
     * @return
     */
    MemberPoolConfig selectByMemberPoolId(@Param("memberPoolId") Long memberPoolId);
}
