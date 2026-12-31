package com.jd.mallcoo.crm.repository;

import com.baomidou.mybatisplus.core.conditions.query.LambdaQueryWrapper;
import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.crm.enums.CrmTypeEnum;
import com.jd.mallcoo.crm.pojo.Organize;
import com.jd.mallcoo.crm.repository.dao.OrganizeMapper;
import org.springframework.stereotype.Repository;
import org.springframework.util.CollectionUtils;
import javax.annotation.Resource;
import java.util.ArrayList;
import java.util.List;
import java.util.stream.Collectors;

@Repository
public class OrganizeRepository {
    @Resource
    private OrganizeMapper organizeMapper;

    public List<Long> getOrganizeCloudCrmIds() {
        LambdaQueryWrapper<Organize> queryWrapper = new QueryWrapper<Organize>().lambda();
        queryWrapper.eq(Organize::getCrmType, CrmTypeEnum.CLOUDGROUPCRM3.getCode())
                .eq(Organize::getBizStatus, BizStatusEnum.NORMAL.getCode());
        queryWrapper.select(Organize::getId);
        List<Organize> organizeList = organizeMapper.selectList(queryWrapper);
        if (!CollectionUtils.isEmpty(organizeList)) {
            List<Long> listIds = organizeList.stream().map(m -> m.getId()).collect(Collectors.toList());
            return listIds;
        }
        return new ArrayList<>();
    }
}
