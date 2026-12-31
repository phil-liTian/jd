package com.jd.mallcoo.crm.mp.test;

import com.alibaba.fastjson.JSON;
import com.fasterxml.jackson.core.JsonProcessingException;
import com.jd.mallcoo.crm.mp.test.model.Teacher;
import com.jd.mallcoo.framework.utils.JsonUtil;
import org.apache.commons.lang3.StringUtils;
import org.junit.Assert;
import org.junit.Test;

import java.math.BigDecimal;
import java.text.MessageFormat;
import java.time.*;
import java.util.Calendar;
import java.util.Date;

/**
 * @author YUANCHENGMAN
 * @date 2020-10-14
 */
public class TimeTest {

    @Test
    public void test1() {
        BigDecimal divide = BigDecimal.valueOf(360).divide(BigDecimal.valueOf(500000));
        System.out.println(divide);
        LocalDateTime now = LocalDateTime.now();
        LocalDateTime time = now.plusSeconds(-60);
        Assert.assertTrue(true);
    }

    @Test
    public void test2() {
        LocalDateTime standardTime = LocalDateTime.of(2020, 10, 10, 0, 0);
        LocalDateTime standardTime2 = LocalDateTime.of(2020, 10, 10, 0, 0);
        boolean after = standardTime.isAfter(standardTime2);
        boolean before = standardTime.isBefore(standardTime2);
    }

    @Test
    public void test3() {
        Teacher teacher = new Teacher();
        teacher.setName("rose");
        teacher.setBirthday(LocalDate.now());
        teacher.setCreateTime(LocalDateTime.now());
        teacher.setUpdateTime(LocalDateTime.now());

        String json = JsonUtil.serialize(teacher);
        System.out.println(json);

        LocalDate nowLocalDate = LocalDate.now();
        Date date = Date.from(nowLocalDate.atStartOfDay(ZoneOffset.ofHours(8)).toInstant());
        System.out.println(date);
        System.out.println(LocalDateTime.now());
    }

    /**
     * LocalDate 转 Date，再序列化，时间会差一天。
     */
    @Test
    public void test10() throws JsonProcessingException {
        for (int year = 1900; year <= 2021; year++) {
            for (int month = 1; month <= 12; month++) {
                //获取指定年份月份下的最大天数
                Calendar a = Calendar.getInstance();
                a.set(Calendar.YEAR, year);
                a.set(Calendar.MONTH, month - 1);
                a.set(Calendar.DATE, 1);
                a.roll(Calendar.DATE, -1);
                int maxDate = a.get(Calendar.DATE);

                for (int day = 1; day <= maxDate; day++) {
                    LocalDate localdate = LocalDate.of(year, month, day);
                    Date date = localDate2Date(localdate);

                    Teacher teacher = new Teacher();
                    teacher.setBirthday2(date);
                    String str = JsonUtil.serialize(teacher);
                    Object birthday2 = JSON.parseObject(str).get("birthday2");
                    String expected = MessageFormat.format("{0}-{1}-{2}",
                            String.valueOf(year),
                            StringUtils.leftPad(String.valueOf(month), 2, "0"),
                            StringUtils.leftPad(String.valueOf(day), 2, "0"));

                    Assert.assertEquals(expected, birthday2);
                }
            }
        }

    }

    private Date localDate2Date(LocalDate localDate) {
        if (localDate == null) {
            return null;
        }

        ZoneId zoneId = ZoneId.of("GMT+8");
        ZonedDateTime zdt = localDate.atStartOfDay(zoneId);
        return Date.from(zdt.toInstant());
    }

    @Test
    public void test9(){
        System.out.println(StringUtils.prependIfMissing("abcd", "1","2","3"));
        System.out.println(StringUtils.removeStart("/a/bcd", "/"));
        System.out.println(StringUtils.removeStart("a/bcd", "/"));
    }
}
