package com.jd.mallcoo.mp.user.service;

import com.jd.mallcoo.mp.user.common.Pager;
import com.jd.mallcoo.mp.user.contract.auth.GetLoginLogByMIdRequest;
import com.jd.mallcoo.mp.user.contract.auth.dto.LoginLogStaticDto;
import com.jd.mallcoo.mp.user.dao.LoginLogDao;
import com.jd.mallcoo.mp.user.pojo.LoginLog;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.time.LocalDate;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.Date;
import java.util.List;

/**
 * @author damon
 * @date 2020-08-14
 */
@Service
public class LoginLogService {
    @Autowired
    private LoginLogDao loginLogDao;

    /**
     * 分页查询登录日志
     *
     * @param userId    用户id
     * @param startTime 日志记录开始时间
     * @param endTime   日志记录截止时间
     * @param pageIndex 页索引
     * @param pageSize  页大小
     * @return
     */
    public Pager<LoginLog> listLoginLogs(Long userId, Date startTime, Date endTime, int pageIndex, int pageSize) {
        return loginLogDao.getPageList(userId, startTime, endTime, pageIndex, pageSize);
    }

    /**
     * 以商场维度统计单商场用户登录次数，按周统计前十二自然周数据
     */
    public List<LoginLogStaticDto> getLoginLogStaticByMall(GetLoginLogByMIdRequest request) {

        List<LoginLogStaticDto> result = new ArrayList<>();
        var today = LocalDateTime.now();
        var firstDayOfWeek = LocalDate.now().plusDays(-today.getDayOfWeek().getValue() + 1).atTime(0, 0, 0);
        result.add(new LoginLogStaticDto(firstDayOfWeek, today));
        for (int i = 0; i < 11; i++) {
            result.add(new LoginLogStaticDto(firstDayOfWeek.plusDays(-7 * (i + 1)), firstDayOfWeek.plusDays(-7 * i).plusSeconds(-1)));
        }
        for (var item : result) {
            var count = loginLogDao.getCountByMall(request.getMallId(), item.getStartTime(), item.getEndTime(), request.getUserType(), request.getLogType());
            item.setCount(count);
        }
        return result;
    }
}
