package com.jd.mallcoo.crm.repository;

import com.baomidou.mybatisplus.core.conditions.query.LambdaQueryWrapper;
import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.jd.mallcoo.crm.pojo.Organize;
import com.jd.mallcoo.crm.repository.dao.OrganizeMapper;
import org.springframework.stereotype.Repository;

import javax.annotation.Resource;
import java.util.List;

/**
 * @author zzc
 * 集团仓储
 */
@Repository
public class GroupRepository {
    @Resource
    private OrganizeMapper mapper;

    public Organize getById(Long id) {
        return mapper.selectById(id);
    }


    public List<Organize> getByIds(List<Long> ids) {
        LambdaQueryWrapper<Organize> queryWrapper = new QueryWrapper<Organize>().lambda();
        queryWrapper.in(Organize::getId, ids);
        return mapper.selectList(queryWrapper);
    }
}
