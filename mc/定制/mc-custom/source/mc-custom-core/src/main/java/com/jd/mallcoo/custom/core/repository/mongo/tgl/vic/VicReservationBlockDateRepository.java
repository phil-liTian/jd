package com.jd.mallcoo.custom.core.repository.mongo.tgl.vic;

import com.jd.mallcoo.custom.core.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.core.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.custom.taikoo.vic.VicReservationBlockDate;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Repository;

import java.time.LocalDate;
import java.time.format.DateTimeFormatter;
import java.util.ArrayList;
import java.util.List;
import java.util.stream.Collectors;

/**
 * Vic不可预约日期配置仓库
 */
@Repository
public class VicReservationBlockDateRepository extends BaseRepository<VicReservationBlockDate> {

    /**
     * 获取指定日期范围内的禁用日期
     * @param mallId 商场ID
     * @param startDate 开始日期
     * @param endDate 结束日期
     * @return 禁用日期列表
     */
    public List<String> findBlockDatesInRange(Long mallId, LocalDate startDate, LocalDate endDate) {
        // 获取范围内的所有年月
        List<Integer> yearMonths = getYearMonthsInRange(startDate, endDate);
        
        if (yearMonths.isEmpty()) {
            return List.of();
        }

        // 查询所有相关的禁用日期配置
        List<VicReservationBlockDate> blockDateConfigs = findByMallIdAndYearMonths(mallId, yearMonths);
        
        // 过滤出指定范围内的禁用日期
        return blockDateConfigs.stream()
                .flatMap(config -> config.getBlockDates().stream())
                .filter(dateStr -> {
                    LocalDate blockDate = LocalDate.parse(dateStr, DateTimeFormatter.ofPattern("yyyy-MM-dd"));
                    return !blockDate.isBefore(startDate) && !blockDate.isAfter(endDate);
                })
                .distinct()
                .sorted()
                .collect(Collectors.toList());
    }

    /**
     * 根据商场ID和年月列表查询禁用日期配置
     * @param mallId 商场ID
     * @param yearMonths 年月列表
     * @return 禁用日期配置列表
     */
    private List<VicReservationBlockDate> findByMallIdAndYearMonths(Long mallId, List<Integer> yearMonths) {
        Criteria criteria = Criteria.where("MallID").is(mallId)
                .and("yearMonth").in(yearMonths);
        return query(criteria);
    }

    /**
     * 获取指定日期范围内的所有年月
     * @param startDate 开始日期
     * @param endDate 结束日期
     * @return 年月列表 (yyyyMM格式)
     */
    private List<Integer> getYearMonthsInRange(LocalDate startDate, LocalDate endDate) {
        int startYearMonth = startDate.getYear() * 100 + startDate.getMonthValue();
        int endYearMonth = endDate.getYear() * 100 + endDate.getMonthValue();
        
        if (startYearMonth > endYearMonth) {
            return List.of();
        }
        
        List<Integer> yearMonths = new ArrayList<>();
        for (int yearMonth = startYearMonth; yearMonth <= endYearMonth; yearMonth++) {
            yearMonths.add(yearMonth);
        }
        return yearMonths;
    }

    /**
     * 判断指定日期是否为禁止预约日期
     * @param mallId 商场ID
     * @param targetDate 目标日期
     * @return 是否为禁止预约日期
     */
    public boolean isBlockDate(Long mallId, LocalDate targetDate) {
        // 获取目标日期的年月
        int yearMonth = targetDate.getYear() * 100 + targetDate.getMonthValue();
        
        // 查询该年月的禁用日期配置
        Criteria criteria = Criteria.where("MallID").is(mallId)
                .and("yearMonth").is(yearMonth);
        
        VicReservationBlockDate blockDateConfig = queryOne(criteria);
        
        // 如果配置不存在，返回false
        if (blockDateConfig == null || blockDateConfig.getBlockDates() == null) {
            return false;
        }
        
        // 判断目标日期是否在禁用日期列表中
        String targetDateStr = targetDate.format(DateTimeFormatter.ofPattern("yyyy-MM-dd"));
        return blockDateConfig.getBlockDates().contains(targetDateStr);
    }
}