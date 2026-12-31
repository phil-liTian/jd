package com.jd.mallcoo.crm.mp.repository;

import cn.hutool.core.collection.CollUtil;
import com.baomidou.mybatisplus.core.conditions.query.LambdaQueryWrapper;
import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.baomidou.mybatisplus.extension.service.impl.ServiceImpl;
import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.crm.mp.aspect.AutoFill;
import com.jd.mallcoo.crm.mp.aspect.AutoFillTypeEnum;
import com.jd.mallcoo.crm.mp.contract.response.dto.GroupProjectDTO;
import com.jd.mallcoo.crm.mp.domain.*;
import com.jd.mallcoo.crm.mp.repository.dao.InterMobileCodeMapper;
import com.jd.mallcoo.crm.mp.repository.dao.ProjectMapper;
import com.jd.mallcoo.crm.pojo.BonusOrderError;
import com.jd.mallcoo.crm.pojo.InterMobileCode;
import com.jd.mallcoo.crm.pojo.Project;
import org.springframework.stereotype.Repository;

import javax.annotation.Resource;
import javax.validation.constraints.NotNull;
import java.util.ArrayList;
import java.util.List;

/**
 * @author YUANCHENGMAN
 * @date 2020-09-08
 */
@Repository
public class InterMobileCodeRepository extends ServiceImpl<InterMobileCodeMapper, InterMobileCode> {

    @Resource
    private InterMobileCodeMapper mapper;

    public List<InterMobileCode> getAll(){
        LambdaQueryWrapper<InterMobileCode> queryWrapper = new QueryWrapper<InterMobileCode>().lambda();
        queryWrapper.gt(InterMobileCode::getId, 0);

        queryWrapper.orderByDesc(InterMobileCode::getSort);
        return mapper.selectList(queryWrapper);
    }

    public void clearAllData(){
        LambdaQueryWrapper<InterMobileCode> queryWrapper = new QueryWrapper<InterMobileCode>().lambda();
        queryWrapper.gt(InterMobileCode::getId, 0);
        mapper.delete(queryWrapper);
    }

}
