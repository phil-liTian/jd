package com.jd.mallcoo.datarepair.service;

import cn.hutool.core.collection.CollUtil;
import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.datarepair.domain.LogicSimple;
import com.jd.mallcoo.datarepair.dto.LogicUpdateDto;
import com.jd.mallcoo.datarepair.repository.UserInfoRepo;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.text.MessageFormat;
import java.time.LocalDateTime;
import java.util.Comparator;
import java.util.List;
import java.util.stream.Collectors;

/**
 * @author yuanchengman
 * @date 2022-12-13
 */
@Service
public class UserInfoService {
    private static final int LIMIT = 5000;

    @Autowired
    private UserInfoRepo userInfoRepo;

    /**
     * 历史数据更新logicId
     */
    public void updateLogicId() {
        System.out.println("UserInfoService.updateLogicId begin");
        LocalDateTime preTime = LocalDateTime.now();

        try {
            long minId = 0L;
            long count = 0L;
            do {
                LocalDateTime now = LocalDateTime.now();
                if (now.getMinute() - preTime.getMinute() > 1) {
                    System.out.println(MessageFormat.format("Id:{0} 执行中...", minId));
                    preTime = now;
                }

                //查询一批并处理
                List<LogicSimple> users = userInfoRepo.getList(minId, LIMIT);
                if (CollUtil.isEmpty(users)) {
                    break;
                }

                minId = users.stream().max(Comparator.comparing(LogicSimple::getId)).get().getId();

                List<LogicUpdateDto> dtos = users.stream()
                        .filter(t -> t.getBizStatus() != BizStatusEnum.NORMAL.getCode())
                        .map(UserInfoService::getUserLogicDto)
                        .collect(Collectors.toList());

                count += dtos.size();

                userInfoRepo.batchUpdateLogicId(dtos);
            } while (true);

            System.out.println(MessageFormat.format("UserInfoService.updateLogicId 处理完成，共处理{0}条", count));
        } catch (Exception e) {
            System.out.println("UserInfoService.updateLogicId ex" + e);
        }
    }

    private static LogicUpdateDto getUserLogicDto(LogicSimple user) {
        LogicUpdateDto dto = new LogicUpdateDto();
        dto.setId(user.getId());
        if (user.getBizStatus() == BizStatusEnum.NORMAL.getCode()) {
            dto.setLogicId(0L);
        } else {
            dto.setLogicId(user.getId());
        }
        return dto;
    }
}
