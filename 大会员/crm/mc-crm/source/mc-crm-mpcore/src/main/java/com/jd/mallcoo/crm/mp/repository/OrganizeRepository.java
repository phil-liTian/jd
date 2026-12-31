package com.jd.mallcoo.crm.mp.repository;

import com.baomidou.mybatisplus.extension.service.impl.ServiceImpl;
import com.jd.mallcoo.crm.mp.aspect.AutoFill;
import com.jd.mallcoo.crm.mp.aspect.AutoFillTypeEnum;
import com.jd.mallcoo.crm.mp.domain.OrganizeBase;
import com.jd.mallcoo.crm.mp.domain.OrganizeDataSimple;
import com.jd.mallcoo.crm.mp.domain.OrganizeSimple;
import com.jd.mallcoo.crm.mp.domain.OrganizeSimplePageParam;
import com.jd.mallcoo.crm.mp.objmapping.OrganizeMapping;
import com.jd.mallcoo.crm.mp.repository.dao.OrganizeMapper;
import com.jd.mallcoo.crm.pojo.Organize;
import org.springframework.stereotype.Repository;

import javax.annotation.Resource;
import java.util.List;

/**
 * @author YUANCHENGMAN
 * @date 2020-09-08
 */
@Repository
public class OrganizeRepository extends ServiceImpl<OrganizeMapper, Organize> {

    @Resource
    private OrganizeMapper organizeMapper;

    /**
     * 查询有效的集团
     *
     * @param id 集团id
     * @return
     */
    public Organize selectById(Long id) {
        return organizeMapper.selectById(id);
    }

    /**
     * 判断集团名称是否存在
     *
     * @param name 集团名称
     * @return
     */
    public boolean isExistByName(String name) {
        return organizeMapper.isExistByName(name);
    }

    /**
     * 查询集团列表
     *
     * @param param 查询参数
     * @return
     */
    public List<OrganizeSimple> listSimpleOrganizes(OrganizeSimplePageParam param) {
        List<OrganizeDataSimple> simples = organizeMapper.listSimpleOrganizes(param);
        List<OrganizeSimple> list = OrganizeMapping.INSTANCE.toSimpleList(simples);
        return list;
    }

    /**
     * 统计集团数量
     *
     * @param param 查询参数
     * @return
     */
    public long countSimpleOrganizes(OrganizeSimplePageParam param) {
        return organizeMapper.countSimpleOrganizes(param);
    }

    /**
     * 通过集团id列表查询集团列表，集团id等于null时查询所有集团。
     *
     * @return
     * @param ids
     */
    public List<OrganizeBase> listAllOrganizes(List<Long> ids) {
        return organizeMapper.listAllOrganizes(ids);
    }

    @AutoFill(autoFillType = AutoFillTypeEnum.INSERT)
    public int insert(Organize organize) {
        return organizeMapper.insert(organize);
    }

    @Override
    @AutoFill(autoFillType = AutoFillTypeEnum.UPDATE)
    public boolean updateById(Organize organize) {
        return super.updateById(organize);
    }
}
