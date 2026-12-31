package com.jd.mallcoo.crm.repository;

import com.baomidou.mybatisplus.core.conditions.query.LambdaQueryWrapper;
import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.crm.enums.BusinessPoolTypeEnum;
import com.jd.mallcoo.crm.pojo.BusinessPool;
import com.jd.mallcoo.crm.repository.dao.BusinessPoolMapper;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.stereotype.Repository;
import org.springframework.util.CollectionUtils;

import javax.annotation.Resource;
import java.util.ArrayList;
import java.util.List;

@Repository
public class BusinessPoolRepository {
    @Resource
    private BusinessPoolMapper businessPoolMapper;

    @Value("${cloud.deploy:false}")
    private boolean cloud;

    @Resource
    private OrganizeRepository organizeRepository;

    public BusinessPool SelectOne(Long bonusPoolId) {
        return businessPoolMapper.selectById(bonusPoolId);
    }

    public List<BusinessPool> getBusinessPoolList() {
        if (cloud) {
            List<Long> organizeIds = organizeRepository.getOrganizeCloudCrmIds();
            if (CollectionUtils.isEmpty(organizeIds)) {
                return new ArrayList<>();
            }

            List<Integer> listBusinessType = new ArrayList<>();
            listBusinessType.add(BusinessPoolTypeEnum.BONUS.getCode());
            listBusinessType.add(BusinessPoolTypeEnum.MEMBER_BONUS.getCode());
            LambdaQueryWrapper<BusinessPool> queryWrapper = new QueryWrapper<BusinessPool>().lambda();
            queryWrapper.eq(BusinessPool::getBizStatus, BizStatusEnum.NORMAL.getCode())
                    .in(BusinessPool::getBusinessType, listBusinessType)
                    .in(BusinessPool::getGroupId, organizeIds);

            return businessPoolMapper.selectList(queryWrapper);
        } else {
            List<Integer> listBusinessType = new ArrayList<>();
            listBusinessType.add(BusinessPoolTypeEnum.BONUS.getCode());
            listBusinessType.add(BusinessPoolTypeEnum.MEMBER_BONUS.getCode());
            LambdaQueryWrapper<BusinessPool> queryWrapper = new QueryWrapper<BusinessPool>().lambda();
            queryWrapper.eq(BusinessPool::getBizStatus, BizStatusEnum.NORMAL.getCode())
                    .in(BusinessPool::getBusinessType, listBusinessType);

            //region 测试临时加
            //todo 测试临时加(梁善辉)
//        //List<Long> listIds = Arrays.asList(263L, 264L, 232L, 260L, 231L, 230L, 229L, 228L, 227L, 226L, 225L, 209L, 208L, 207L, 206L, 205L, 204L, 203L, 202L, 224L, 233L, 244L, 256L, 253L, 251L, 257L, 255L);
//        //List<Long> listIds = Arrays.asList(224L);
//        //List<Long> listIds = Arrays.asList(147L, 237L);
//         List<Long> listIds = Arrays.asList(292L);
//        queryWrapper.in(BusinessPool::getId, listIds);
            //endregion

            return businessPoolMapper.selectList(queryWrapper);
        }
    }
}
