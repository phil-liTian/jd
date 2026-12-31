package com.jd.mallcoo.crm.repository.dao;

import com.baomidou.mybatisplus.core.mapper.BaseMapper;
import com.jd.mallcoo.crm.pojo.MemberPreDe;
import org.apache.ibatis.annotations.Param;

import java.time.LocalDateTime;
import java.util.List;

/**
 * <p>
 * 预降级记录 Mapper 接口
 * </p>
 *
 * @author zzc
 * @since 2020-09-08
 */

public interface MemberPreDeMapper extends BaseMapper<MemberPreDe> {

    int updateBizStatus(@Param("userId") Long userId,
                        @Param("memberId") Long memberId,
                        @Param("bizStatus") Integer bizStatus,
                        @Param("updateTime") LocalDateTime updateTime);

    int updateBizStatusIds(@Param("ids") List<Long> ids,
                           @Param("bizStatus") Integer bizStatus,
                           @Param("updateTime") LocalDateTime updateTime);
    Long selectMinId();

    Long selectMaxId();


}

