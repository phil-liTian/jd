package com.jd.mallcoo.crm.mp.repository.dao;

import com.baomidou.mybatisplus.core.mapper.BaseMapper;
import com.jd.mallcoo.crm.mp.domain.OrganizeBase;
import com.jd.mallcoo.crm.mp.domain.OrganizeDataSimple;
import com.jd.mallcoo.crm.mp.domain.OrganizeSimplePageParam;
import com.jd.mallcoo.crm.pojo.Organize;
import org.apache.ibatis.annotations.Param;

import java.util.List;

/**
 * @author YUANCHENGMAN
 * @date 2020-08-28
 */
public interface OrganizeMapper extends BaseMapper<Organize> {

    /**
     * 查询有效的集团
     *
     * @param id 集团id
     * @return
     */
    Organize selectById(@Param("id") Long id);

    boolean isExistByName(@Param("name") String name);

    List<OrganizeDataSimple> listSimpleOrganizes(OrganizeSimplePageParam param);

    long countSimpleOrganizes(OrganizeSimplePageParam param);

    /**
     * 通过集团id列表查询集团列表，集团id等于null时查询所有集团。
     *
     * @return
     * @param ids
     */
    List<OrganizeBase> listAllOrganizes(@Param("groupIds") List<Long> ids);
}
