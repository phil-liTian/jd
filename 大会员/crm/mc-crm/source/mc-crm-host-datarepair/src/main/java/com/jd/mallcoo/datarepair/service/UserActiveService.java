package com.jd.mallcoo.datarepair.service;

import cn.hutool.core.collection.CollUtil;
import com.alibaba.excel.EasyExcel;
import com.alibaba.excel.read.listener.PageReadListener;
import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.crm.pojo.UserActive;
import com.jd.mallcoo.datarepair.domain.UserActiveExcelModel;
import com.jd.mallcoo.datarepair.repository.UserActiveRepository;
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
public class UserActiveService {
    @Autowired
    private UserActiveRepository userActiveRepository;

    public void removeDuplicateData() {
        //读取Excel数据，表头格式：project_id,user_id
        System.out.println("请输入xlsx文件完整数据");
        Scanner scanner = new Scanner(System.in);
        String pathName = scanner.next();

        EasyExcel.read(pathName, UserActiveExcelModel.class, new PageReadListener<UserActiveExcelModel>(dataList -> {
            for (UserActiveExcelModel model : dataList) {
                handle(model);
            }
        })).sheet().doRead();

        System.out.println("user_active重复数据处理完成");
    }

    private void handle(UserActiveExcelModel model) {
        //保留优先级：保留任意一条正常状态数据即可
        System.out.println("处理中...");
        if (model == null) {
            return;
        }

        List<UserActive> userActives = userActiveRepository.getByProjectIdUserId(model.getProjectId(), model.getUserId());
        if (CollUtil.isEmpty(userActives) || userActives.size() == 1) {
            return;
        }

        List<UserActive> notNormalList = userActives.stream().filter(t -> t.getBizStatus() != BizStatusEnum.NORMAL.getCode()).collect(Collectors.toList());
        for (UserActive userActive : notNormalList) {
            userActiveRepository.removeById(userActive.getId());
        }

        List<UserActive> todoList = userActives.stream().filter(t -> t.getBizStatus() == BizStatusEnum.NORMAL.getCode())
                .sorted(Comparator.comparing(UserActive::getUpdateTime).reversed())
                .skip(1)
                .collect(Collectors.toList());

        for (UserActive userActive : todoList) {
            userActiveRepository.removeById(userActive.getId());
        }
    }
}
