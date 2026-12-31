package com.jd.mallcoo.cardvoucher.ts.service.historydatakeep.keepprovider;

import com.jd.mallcoo.cardvoucher.entity.log.OperatingLog;
import com.jd.mallcoo.cardvoucher.ts.repository.log.OperatingLogRepository;
import com.jd.mallcoo.cardvoucher.ts.service.historydatakeep.IKeep;
import com.jd.mallcoo.cardvoucher.ts.service.historydatakeep.KeepBase;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Component;

import java.time.LocalDateTime;
import java.util.List;

/**
 * OperatingLog表数据留存处理
 */
@Component
public class OperatingLogData extends KeepBase implements IKeep<OperatingLog> {

    @Autowired
    private OperatingLogRepository operatingLogRepository;

    @Override
    public List<OperatingLog> getList() {
        throw new UnsupportedOperationException("Not implemented");
    }

    @Override
    public void keep(List<OperatingLog> list) {
        throw new UnsupportedOperationException("Not implemented");
    }

    @Override
    public void remove(List<OperatingLog> list) {
        throw new UnsupportedOperationException("Not implemented");
    }

    @Override
    public void doit() {
        // 只保留最近6个月的数据
        LocalDateTime sixMonthsAgo = LocalDateTime.now().minusMonths(6);
        operatingLogRepository.deleteByOperatingTimeBefore(sixMonthsAgo);
    }
}
