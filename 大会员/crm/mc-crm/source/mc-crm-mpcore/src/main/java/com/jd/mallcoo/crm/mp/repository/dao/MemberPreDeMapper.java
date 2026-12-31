package com.jd.mallcoo.crm.mp.repository.dao;

import com.baomidou.mybatisplus.core.mapper.BaseMapper;
import com.jd.mallcoo.crm.mp.domain.MemberPreDePageQueryParam;
import com.jd.mallcoo.crm.mp.domain.MemberPreDeWrapper;
import com.jd.mallcoo.crm.pojo.MemberPreDe;

import java.util.List;

/**
 * <p>
 * 预降级记录 Mapper 接口
 * </p>
 *
 * @author zzc
 * @since 2020-09-10
 */
public interface MemberPreDeMapper extends BaseMapper<MemberPreDe> {

    List<MemberPreDeWrapper> selectWrapperPage(MemberPreDePageQueryParam param);

    long selectWrapperCount(MemberPreDePageQueryParam param);
}
