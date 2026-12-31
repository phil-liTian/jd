package com.jd.mallcoo.crm.repository;

import com.baomidou.mybatisplus.core.conditions.query.LambdaQueryWrapper;
import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.baomidou.mybatisplus.extension.plugins.pagination.Page;
import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.crm.enums.BonusClearRemindInformEnum;
import com.jd.mallcoo.crm.pojo.BonusClearRemindInform;
import com.jd.mallcoo.crm.repository.dao.BonusClearRemindInformMapper;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;

import javax.annotation.Resource;
import java.util.List;

@Service
public class BonusClearRemindInformRepository {
    @Resource
    private BonusClearRemindInformMapper bonusClearRemindInformMapper;

    public BonusClearRemindInform getBonusClearRemindInform(long bonusPoolId) {
        LambdaQueryWrapper<BonusClearRemindInform> queryWrapper = new QueryWrapper<BonusClearRemindInform>().lambda();
        queryWrapper.eq(BonusClearRemindInform::getBonusPoolId, bonusPoolId)
                .eq(BonusClearRemindInform::getBizStatus, BizStatusEnum.NORMAL.getCode())
                .eq(BonusClearRemindInform::getBcrtype, BonusClearRemindInformEnum.INFORM.getCode())
                .eq(BonusClearRemindInform::getIsOpenRemind, 1);

//        Page<BonusClearRemindInform> page = new Page<>(1, 1);
//        Page<BonusClearRemindInform> bonusClearRemindInformPage = bonusClearRemindInformMapper.selectPage(page, queryWrapper);
//        var list = bonusClearRemindInformPage.getRecords();

        queryWrapper.last("limit 1");
        List<BonusClearRemindInform> list = bonusClearRemindInformMapper.selectList(queryWrapper);

        if (!CollectionUtils.isEmpty(list) && list.size() > 0) {
            return list.get(0);
        }
        return null;
    }


    public BonusClearRemindInform getOneBonusClearRemindInform(long bonusPoolId, long projectId) {
        LambdaQueryWrapper<BonusClearRemindInform> queryWrapper = new QueryWrapper<BonusClearRemindInform>().lambda();
        queryWrapper.eq(BonusClearRemindInform::getBonusPoolId, bonusPoolId)
                .eq(BonusClearRemindInform::getProjectId, projectId)
                .eq(BonusClearRemindInform::getBizStatus, BizStatusEnum.NORMAL.getCode())
                .eq(BonusClearRemindInform::getBcrtype, BonusClearRemindInformEnum.REMIND.getCode())
                .eq(BonusClearRemindInform::getIsOpenRemind, 1);
        if (projectId > 0) {
            queryWrapper.eq(BonusClearRemindInform::getIsProjectAloneSetting, 1);
        }
//        Page<BonusClearRemindInform> page = new Page<>(1, 1);
//        Page<BonusClearRemindInform> bonusClearRemindInformPage = bonusClearRemindInformMapper.selectPage(page, queryWrapper);
//        var list = bonusClearRemindInformPage.getRecords();
        queryWrapper.last("limit 1");
        List<BonusClearRemindInform> list = bonusClearRemindInformMapper.selectList(queryWrapper);
        if (!CollectionUtils.isEmpty(list) && list.size() > 0) {
            return list.get(0);
        }
        return null;
    }

    public List<BonusClearRemindInform> getOneBonusClearRemindInform(long bonusPoolId) {
        LambdaQueryWrapper<BonusClearRemindInform> queryWrapper = new QueryWrapper<BonusClearRemindInform>().lambda();
        queryWrapper.eq(BonusClearRemindInform::getBonusPoolId, bonusPoolId)
                .eq(BonusClearRemindInform::getBizStatus, BizStatusEnum.NORMAL.getCode())
                .eq(BonusClearRemindInform::getBcrtype, BonusClearRemindInformEnum.REMIND.getCode())
                .eq(BonusClearRemindInform::getIsOpenRemind, 1)
                .and(t -> t.eq(BonusClearRemindInform::getProjectId, 0L).or().gt(BonusClearRemindInform::getProjectId, 0L).eq(BonusClearRemindInform::getIsProjectAloneSetting, 1));
//        Page<BonusClearRemindInform> page = new Page<>(1, 1);
//        Page<BonusClearRemindInform> bonusClearRemindInformPage = bonusClearRemindInformMapper.selectPage(page, queryWrapper);
//        var list = bonusClearRemindInformPage.getRecords();
//        if (!CollectionUtils.isEmpty(list) && list.size() > 0) {
//            return list.get(0);
//        }
//        return null;
        List<BonusClearRemindInform> bonusClearRemindInformList = bonusClearRemindInformMapper.selectList(queryWrapper);
        return bonusClearRemindInformList;
    }

    public List<BonusClearRemindInform> getNotBonusClearRemindInformProjects(long bonusPoolId) {
        LambdaQueryWrapper<BonusClearRemindInform> queryWrapper = new QueryWrapper<BonusClearRemindInform>().lambda();
        queryWrapper.eq(BonusClearRemindInform::getBonusPoolId, bonusPoolId)
                .eq(BonusClearRemindInform::getBizStatus, BizStatusEnum.NORMAL.getCode())
                .eq(BonusClearRemindInform::getBcrtype, BonusClearRemindInformEnum.REMIND.getCode())
                .eq(BonusClearRemindInform::getIsOpenRemind, 0)
                .gt(BonusClearRemindInform::getProjectId, 0L);

        List<BonusClearRemindInform> bonusClearRemindInformList = bonusClearRemindInformMapper.selectList(queryWrapper);
        return bonusClearRemindInformList;
    }
}
