package com.jd.mallcoo.datarepair.service;

import cn.hutool.core.collection.CollUtil;
import com.alibaba.excel.EasyExcel;
import com.alibaba.excel.read.listener.PageReadListener;
import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.crm.pojo.Bonus;
import com.jd.mallcoo.datarepair.domain.BonusSimpleExcelModel;
import com.jd.mallcoo.datarepair.repository.BonusRepository;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.util.Comparator;
import java.util.List;
import java.util.Scanner;
import java.util.stream.Collectors;

/**
 * @author yuanchengman
 * @date 2023-01-03
 */
@Service
public class BonusService {
    @Autowired
    private BonusRepository bonusRepository;

    /**
     * 移除重复数据
     */
    public void removeDuplicateData() {
        //读取Excel数据，表头格式：bonus_pool_id,user_id
        System.out.println("请输入xlsx文件完整数据");
        Scanner scanner = new Scanner(System.in);
        String pathName = scanner.next();

        EasyExcel.read(pathName, BonusSimpleExcelModel.class, new PageReadListener<BonusSimpleExcelModel>(dataList -> {
            for (BonusSimpleExcelModel model : dataList) {
                handle(model);
            }
        })).sheet().doRead();

        System.out.println("bonus重复数据处理完成");

    }

    private void handle(BonusSimpleExcelModel model) {
        //保留优先级：当前可用积分值大的 -> 总积分值大的 -> update_time大的
        System.out.println("处理中...");
        if (model == null) {
            return;
        }

        List<Bonus> bonusList = bonusRepository.getByPoolIdUserId(model.getBonusPoolId(), model.getUserId());
        if (CollUtil.isEmpty(bonusList) || bonusList.size() == 1) {
            return;
        }

        List<Bonus> notNormalList = bonusList.stream().filter(t -> t.getBizStatus() != BizStatusEnum.NORMAL.getCode()).collect(Collectors.toList());
        for (Bonus bonus : notNormalList) {
            bonusRepository.removeById(bonus.getId());
        }

        List<Bonus> todoList = bonusList.stream().filter(t -> t.getBizStatus() == BizStatusEnum.NORMAL.getCode())
                .sorted(Comparator.comparing(Bonus::getBonus).reversed().thenComparing(Bonus::getUpdateTime).reversed())
                .skip(1)
                .collect(Collectors.toList());

        for (Bonus bonus : todoList) {
            bonusRepository.removeById(bonus.getId());
        }
    }
}
