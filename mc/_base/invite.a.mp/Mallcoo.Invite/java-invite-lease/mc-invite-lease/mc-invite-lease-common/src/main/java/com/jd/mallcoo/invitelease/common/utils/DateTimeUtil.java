package com.jd.mallcoo.invitelease.common.utils;

import io.micrometer.common.util.StringUtils;
import org.apache.logging.log4j.core.util.datetime.FastDateFormat;

import java.math.BigDecimal;
import java.math.RoundingMode;
import java.text.DateFormat;
import java.text.ParseException;
import java.text.SimpleDateFormat;
import java.time.*;
import java.time.format.DateTimeFormatter;
import java.time.format.DateTimeParseException;
import java.util.*;
import java.util.regex.Pattern;

public class DateTimeUtil {
    public static final long SECOND = 1000L;
    public static final long MINUTE = 60 * SECOND;
    public static final long HOUR = 60 * MINUTE;
    public static final long DAY = 24 * HOUR;
    public static final long WEEK = 7 * DAY;
    public final static String DATE_FORMAT = "yyyy-MM-dd";
    public final static String DATE_FORMAT_YY_MM = "yyyy-MM";
    public final static String DATETIME_FORMAT = "yyyy-MM-dd HH:mm:ss";
    public final static String DATETIME_FORMATHHMM = "yyyy-MM-dd HH:mm";
    public final static String DATETIME_LONG_FORMAT = "yyyy-MM-dd HH:mm:ss.SSS";
    public final static String DATETIMETLONG_FORMAT = "yyyy-MM-dd'T'HH:mm:ssXXX";
    public final static String DATETIMETLONG_FORMAT2 = "yyyy-MM-dd'T'HH:mm:ss";
    public final static String DATE_FORMAT_CHINESE = "yyyy年MM月dd日";
    public final static String DATE_FORMAT_YYMM = "yyyy年MM月";
    public final static String YEAR_MONTH_DAY_FORMAT = "yyyyMMdd";
    public final static String YEAR_MONTH_FORMAT = "yyyyMM";
    public final static String YEAR_FORMAT = "yyyy";
    public final static String MONTH_DAY_FORMAT = "MMdd";
    public final static String MONTH_FORMAT = "MM";
    public final static String DAY_FORMAT = "dd";
    public final static String yyyyMMddHHmmss="yyyyMMddHHmmss";
    public final static String yyyyMMddHHmmssSSS="yyyyMMddHHmmssSSS";
    public final static String yyyyMMddHH24mmssSSS="yyyyMMddHH24mmssSSS";
    public final static String yyyy_MM_ddHHmm="yyyy/MM/dd HH:mm";
    public final static String yyyy_MM_ddHHmmss="yyyy/MM/dd HH:mm:ss";
    public final static String DATA_FORMAT_MM_DD = "MM/dd";
    public final static String DATA_FORMAT_MM_DD_STR = "MM月dd日";

    /**
     * 得到一个年,月,日 的Date对象
     *
     * @param y
     *            年
     *
     * @param m
     *            月
     *
     * @param d
     *            日
     *
     * @return
     */
    static public Date date(int y, int m, int d) {
        return date(y, m - 1, d, 0, 0, 0);
    }

    /**
     * 得到一个年,月,日,时,分,秒 的Date对象
     *
     * @param y
     *            年
     *
     * @param m
     *            月
     *
     * @param d
     *            日
     *
     * @param h
     *            时
     *
     * @param ms
     *            分
     *
     * @param s
     *            秒
     *
     * @return
     */
    static public Date date(int y, int m, int d, int h, int ms, int s) {
        Calendar cal = Calendar.getInstance();
        cal.set(y, m, d, h, ms, s);
        return cal.getTime();
    }

    static public Date removeTime(Date d) {
        return setTime(d, 0, 0, 0);
    }
    /**
     * 获取当前时间戳，单位为秒
     * @return
     */
    public static long getCurrentTimeStampOfSec(){
        Calendar calendar=Calendar.getInstance();
        calendar.setTime(new Date());
        return calendar.getTimeInMillis()/1000;
    }

    /**
     * 获取两个时间间的小时数,值含大小
     * @param d1
     * @param d2
     * @return
     */
    public static Long getTwoDateHours(Date d1,Date d2){
        Long t1=d1.getTime();
        Long t2=d2.getTime();
        Long t=t1-t2;
        return t/(1000*60*60);
    }

    /**
     * 设置时间
     *
     * @param d
     * @param h
     * @param m
     * @param s
     * @return
     */
    static public Date setTime(Date d, int h, int m, int s) {
        Calendar cal = Calendar.getInstance();
        cal.setTime(d);
        cal.set(Calendar.HOUR_OF_DAY, h);
        cal.set(Calendar.MINUTE, m);
        cal.set(Calendar.SECOND, s);
        cal.set(Calendar.MILLISECOND, 0);
        return cal.getTime();
    }

    static public String formatDate(String format, Date d) {
        return new SimpleDateFormat(format).format(d);
    }

    static public String formatDate(Date d) {
        if (d == null) {
            return null;
        }
        return new SimpleDateFormat(DATE_FORMAT).format(d);
    }

    static public String formatDateTime(Date d) {
        if (d == null) {
            return null;
        }
        return new SimpleDateFormat(DATETIME_FORMAT).format(d);
    }
    static public String formatDateTimeHHMM(Date d) {
        if (d == null) {
            return null;
        }
        return new SimpleDateFormat(DATETIME_FORMATHHMM).format(d);
    }

    public static String formatPeriod(long period) {
        StringBuffer buf = new StringBuffer(20);
        long d;
        long r = period;
        d = r / DateTimeUtil.DAY;
        r = r % DateTimeUtil.DAY;
        if (d != 0) {
            buf.append(d).append("d");
        }
        d = r / DateTimeUtil.HOUR;
        r = r % DateTimeUtil.HOUR;
        if (d != 0) {
            buf.append(d).append("h");
        }
        d = r / DateTimeUtil.MINUTE;
        r = r % DateTimeUtil.MINUTE;
        if (d != 0) {
            buf.append(d).append("m");
        }
        d = r / DateTimeUtil.SECOND;
        r = r % DateTimeUtil.SECOND;
        if (d != 0 || r != 0) {
            buf.append(d);
            if (r != 0) {
                buf.append(".").append(r);
            }
            buf.append("s");
        }
        return buf.toString();
    }

    /**
     * 根据传入的格式,将一个字符转换成个的Date对象,如果转换失败则返回默认的Date
     *
     * @param v
     *            要转换的字符串
     *
     * @param fm
     *            格式
     * @param def
     *            默认的Date对象
     * @return
     */
    static public Date parse(String v, String fm, Date def) {
        if (v == null || v.length() == 0){
            return def;
        }
        try {
            return new SimpleDateFormat(fm).parse(v);
        } catch (Exception e) {
            return def;
        }
    }
    /**
     * 根据传入的格式,将一个字符转换成个的Date对象,如果转换失败则返回默认的Date
     *
     * @param v
     *            要转换的字符串
     *
     * @param fm
     *            格式
     * @return
     */
    static public Date parse(String v, String fm) {
        try {
            return new SimpleDateFormat(fm).parse(v);
        } catch (Exception e) {
            e.printStackTrace();
            return null;
        }
    }

    /**
     * yyyy-MM-dd
     */
    static public Date parseDate(String v, Date def) {
        return parse(v, "yyyy-MM-dd", def);
    }

    /**
     * yyyy-MM-dd HH:mm:ss.SSS
     */
    static public Date parseLongDateTime(String v, Date def) {
        return parse(v, DATETIME_LONG_FORMAT, def);
    }

    /**
     * yyyy-MM-dd HH:mm:ss.SSS
     */
    static public Date parseLongDateTime(String v, long def) {
        return parse(v, DATETIME_LONG_FORMAT, new Date(def));
    }

    static public long parseDate(String v, long def) {
        Date r = parse(v, "yyyy-MM-dd", new Date(def));
        return r.getTime();
    }

    /**
     * yyyy-MM-dd HH:mm:ss
     */
    static public Date parseDateTime(String v, Date def) {
        return parse(v, "yyyy-MM-dd HH:mm:ss", def);
    }

    static public long parseDateTime(String v, long def) {
        Date r = parse(v, "yyyy-MM-dd HH:mm:ss", new Date(def));
        return r.getTime();
    }

    /**
     * 格式化日期
     * @param date
     * @return
     * @throws Exception
     */
    public static Date parse(String date){
        Date dateReturn = null;
        try {
            SimpleDateFormat sdf = new SimpleDateFormat(DATETIME_FORMAT);
            dateReturn = sdf.parse(date);
        } catch (ParseException e) {
            e.printStackTrace();
        }
        return dateReturn;
    }

    /**
     * 格式化日期
     * @param date
     * @return
     * @throws Exception
     */
    public static Date parseDate(String date) throws Exception{
        return new SimpleDateFormat(DATE_FORMAT).parse(date);
    }

    public static Date parseToDate(String date) throws Exception{
        return new SimpleDateFormat(DATE_FORMAT_YY_MM).parse(date);
    }

    /**
     * 得到一个星期的第一天的时间,默认这个星期的第一天为星期天 00:00:00
     *
     * @param date
     * @return
     */
    public static Date getFirstDayOfWeek(Date date) {
        return getFirstDayOfWeek(date, Calendar.SUNDAY);
    }

    /**
     * 得到某一天的该星期的第一日 00:00:00
     *
     * @param date
     * @param firstDayOfWeek
     *            一个星期的第一天为星期几
     *
     * @return
     */
    public static Date getFirstDayOfWeek(Date date, int firstDayOfWeek) {
        Calendar cal = Calendar.getInstance();
        if (date != null){
            cal.setTime(date);
        }
        cal.setFirstDayOfWeek(firstDayOfWeek);
        cal.set(Calendar.DAY_OF_WEEK, firstDayOfWeek);
        cal.set(Calendar.HOUR_OF_DAY, 0);
        cal.set(Calendar.MINUTE, 0);
        cal.set(Calendar.SECOND, 0);
        cal.set(Calendar.MILLISECOND, 0);
        return cal.getTime();
    }

    /**
     * 得到一个星期的最后一日的时间,默认这个星期的第一天为星期天 00:00:00
     *
     * @param date
     * @return
     */
    public static Date getLastDayOfWeek(Date date) {
        return getFirstDayOfWeek(date, Calendar.SUNDAY);
    }

    /**
     * 得到指定日期相关的周的最后一日 00:00:00
     *
     * @param date
     * @param firstDayOfWeek
     * @return
     */
    public static Date getLastDayOfWeek(Date date, int firstDayOfWeek) {
        Calendar cal = Calendar.getInstance();
        if (date != null){
            cal.setTime(date);
        }
        cal.setFirstDayOfWeek(firstDayOfWeek);
        cal.set(Calendar.DAY_OF_WEEK, firstDayOfWeek);
        cal.add(Calendar.DAY_OF_WEEK, 6);
        cal.set(Calendar.HOUR_OF_DAY, 0);
        cal.set(Calendar.MINUTE, 0);
        cal.set(Calendar.SECOND, 0);
        cal.set(Calendar.MILLISECOND, 0);
        return cal.getTime();
    }

    /**
     * 得到指定日期的在这个月的第一日. 00:00:00
     *
     * @param date
     * @return
     */
    public static Date getFirstDayOfMonth(Date date) {
        Calendar cal = Calendar.getInstance();
        if (date != null){
            cal.setTime(date);
        }
        cal.set(Calendar.DAY_OF_MONTH, 1);
        cal.set(Calendar.HOUR_OF_DAY, 0);
        cal.set(Calendar.MINUTE, 0);
        cal.set(Calendar.SECOND, 0);
        cal.set(Calendar.MILLISECOND, 0);
        return cal.getTime();
    }

    /**
     * 得到本年指定日期的相关月份的最后一日 00:00:00
     *
     * @param date
     * @return
     */
    public static Date getLastDayOfMonthThisYear(Date date) {
        Calendar cal = Calendar.getInstance();
        if (date != null){
            cal.setTime(date);
        }
        cal.set(Calendar.DAY_OF_MONTH,
                cal.getActualMaximum(Calendar.DAY_OF_MONTH));
        cal.set(Calendar.HOUR_OF_DAY, 0);
        cal.set(Calendar.MINUTE, 0);
        cal.set(Calendar.SECOND, 0);
        cal.set(Calendar.MILLISECOND, 0);
        return cal.getTime();
    }

    /**
     * 判断是否为合法的时间格式
     *
     * @param date
     * @return
     */
    public static boolean isDateTimeFormat(String date) {
        if (date == null) {
            return false;
        }
        if (date.trim().replaceAll("\\s+", " ").length() > DateTimeUtil.DATETIME_FORMAT
                .length()) {
            return false;
        }
        if (!Pattern
                .matches(
                        "[12]{1}[09]{1}\\d{2}-[01]?[0-9]?-[0-3]?[0-9]?\\s+[0-5]?[0-9]?:[0-5]?[0-9]?:[0-5]?[0-9]?",
                        date)) {
            return false;
        }
        return true;
    }

    /**
     * 判断传入的字符串是否为指定日期格式的合法格式
     *
     * @param date
     *            日期字符串(如:1999,2008等)
     * @param format
     *            格式(yyyyMMdd,yyyy-MM-dd等格式)
     * @return true - 合法格式,false - 非法格式
     */
    public static boolean isRightDate(String date, String format) {
        if (date == null || format == null) {
            return false;
        }

        try {
            new SimpleDateFormat(format).parse(date);
        } catch (ParseException e) {
            return false;
        }
        return true;
    }

    // 每月的天数

    public final static int[] dayArray = new int[] { 31, 28, 31, 30, 31, 30,
            31, 31, 30, 31, 30, 31 };

    /**
     * 将日期制定格式化
     *
     * @param date
     * @param pattern
     * @return
     * @author 袁金锋
     */
    public static String formatDate(Date date, String pattern) {
        return (new SimpleDateFormat(pattern)).format(date);
    }

    /**
     * 将日期制定格式化(长日期格式 [yyyy-MM-dd HH:mm:ss.SSS])
     *
     * @param date
     */
    public static String formatLongDateTime(Date date) {
        return formatDate(date, DATETIME_LONG_FORMAT);
    }

    /**
     * 将日期制定格式化(长日期格式 [yyyy-MM-dd HH:mm:ss.SSS])
     *
     */
    public static String formatLongDateTime(long time) {
        return formatDate(new Date(time), DATETIME_LONG_FORMAT);
    }

    /**
     * 判定指定年份是否是闰年
     *
     *
     * @param year
     *            年
     *
     * @return
     * @author 袁金锋
     */
    public static boolean isLeapYear(int year) {
        if ((year % 400) == 0){
            return true;
        }
        else if ((year % 4) == 0) {
            if ((year % 100) == 0){
                return false;
            } else{
                return true;
            }
        } else{
            return false;
        }
    }

    /**
     * 取得指定日期的所处月份的最后一天
     *
     *
     * @param date
     *            指定日期。
     *
     * @return 指定日期的所处月份的最后一天
     *
     * @author 袁金锋
     */
    public static Date getLastDayOfMonth(Date date) {
        Calendar gc = Calendar.getInstance();
        gc.setTime(date);
        gc.add(Calendar.MONTH, 1);
        gc.add(Calendar.DAY_OF_MONTH, -1 * (gc.get(Calendar.DAY_OF_MONTH)));

        gc.set(Calendar.HOUR_OF_DAY, 23);
        gc.set(Calendar.MINUTE, 59);
        gc.set(Calendar.SECOND, 59);
        return new Date(gc.getTimeInMillis());
    }

    /**
     * 给日期+00:00:00
     *
     * @param date
     * @return
     */
    public static Date getStartDateByDate(Date date) {
        GregorianCalendar gc = (GregorianCalendar) Calendar.getInstance();
        gc.setTime(date);
        gc.set(Calendar.HOUR_OF_DAY, 0);
        gc.set(Calendar.MINUTE, 0);
        gc.set(Calendar.SECOND, 0);
        gc.set(Calendar.MILLISECOND, 0);
        return new Date(gc.getTimeInMillis());
    }

    /**
     * 给日期时间改为：23:59:59 999
     *
     * @param date
     * @return
     */
    public static Date getEndDateByDate(Date date) {
        GregorianCalendar gc = (GregorianCalendar) Calendar.getInstance();
        gc.setTime(date);
        gc.set(Calendar.HOUR_OF_DAY, 23);
        gc.set(Calendar.MINUTE, 59);
        gc.set(Calendar.SECOND, 59);
        gc.set(Calendar.MILLISECOND, 999);
        return new Date(gc.getTimeInMillis());
    }

    /**
     * 取得指定日期
     *
     * @param year
     *            年
     *
     * @param month
     *            月
     *
     * @param day
     *            日
     *
     * @return
     * @author 袁金锋
     */
    public static synchronized Date getDateTime(int year, int month, int day) {
        GregorianCalendar gc = (GregorianCalendar) Calendar.getInstance();
        if (isLeapYear(year) && month == 1) {// 润年的2月

            day = day + 1;
        }
        gc.set(year, month, day);
        return new Date(gc.getTimeInMillis());
    }

    /**
     * 获取服务器当前日期
     *
     *
     * @return Date 服务器当前日期
     */
    public static Date getNowDateByServer() {
        return new Date(System.currentTimeMillis());
    }

    /**
     * 获取服务器当前年
     *
     * @return Integer 服务器当前年
     */
    public static Integer getNowYearByServer() {
        GregorianCalendar gc = (GregorianCalendar) Calendar.getInstance();
        gc.setTime(getNowDateByServer());
        return gc.get(Calendar.YEAR);
    }

    /**
     * 获取服务器当前月
     *
     * @return Integer 服务器当前月
     */
    public static Integer getNowMonthByServer() {
        GregorianCalendar gc = (GregorianCalendar) Calendar.getInstance();
        gc.setTime(getNowDateByServer());
        return gc.get(Calendar.MONTH) + 1;
    }

    /**
     * 获取服务器当前日
     *
     * @return Integer 服务器当前日
     */
    public static Integer getNowDayByServer() {
        GregorianCalendar gc = (GregorianCalendar) Calendar.getInstance();
        gc.setTime(getNowDateByServer());
        return gc.get(Calendar.DAY_OF_MONTH);
    }

    /**
     * 把一个Date对象格式化成一个“yyyy-MM-dd”日期字符串（不包括时间）
     *
     *
     * @param tm
     *            Date
     * @return String
     * @author 袁金锋
     */
    public static String formatDateToString(Date tm) {
        if (tm == null) {
            return "";
        }
        return formatDate(tm, DATE_FORMAT);
    }

    /**
     * 把日期转换成一个date_formatr日期字符串(年月)
     */
    public static String formatDateToStringYYMM(Date tm) {
        if (tm == null) {
            return "";
        }
        return formatDate(tm, DATE_FORMAT_YY_MM);
    }
    /**
     * 把日期转换成一个date_formatr日期字符串(YYYY年MM月)
     */
    public static String formatDateYYMM(Date tm) {
        if (tm == null) {
            return "";
        }
        return formatDate(tm, DATE_FORMAT_YYMM);
    }

    /**
     * 把日期转换成一个date_formatr日期字符串(YYYY年MM月)
     */
    public static String formatDateyyyyMMddHHmmss(Date tm) {
        if (tm == null) {
            return "";
        }
        return formatDate(tm, yyyyMMddHHmmss);
    }


    /**
     * 把服务器日期格式化成一个date_format日期字符串（不包括时间）
     *
     * @param date_format
     *            String 格式化样式
     *
     * @return String
     * @author 袁金锋
     */
    public static String formatDateToString(String date_format) {
        return formatDate(getNowDateByServer(), date_format);
    }

    /**
     * 把一个Date对象格式化成一个date_format日期字符串（不包括时间）
     *
     * @param tm
     *            Date
     * @param date_format
     *            String 格式化样式
     *
     * @return String
     * @author 袁金锋
     */
    public static String formatDateToString(Date tm, String date_format) {
        if (tm == null) {
            return "";
        }
        return formatDate(tm, date_format);
    }

    /**
     * 取上月
     *
     *
     * @param sMonth
     *            String 月份，格式为:yyyymm
     * @return String
     */
    public static String getLastMonth(String sMonth) {
        String sTmpYear, sTmpMonth;
        int iYear, iMonth;
        iYear = Integer.parseInt(sMonth.substring(0, 4));
        iMonth = Integer.parseInt(sMonth.substring(4, 6));
        if (iMonth == 1) {
            iYear--;
            iMonth = 12;
        } else {
            iMonth--;
        }
        sTmpYear = "0000" + Integer.toString(iYear);
        sTmpMonth = "00" + Integer.toString(iMonth);
        return sTmpYear.substring(sTmpYear.length() - 4, sTmpYear.length())
                + sTmpMonth.substring(sTmpMonth.length() - 2,
                sTmpMonth.length());
    }

    /**
     * 取下月
     *
     *
     * @param sMonth
     *            String 月份，格式为:yyyymm
     * @return String
     */
    public static String getNextMonth(String sMonth) {
        String sTmpYear, sTmpMonth;
        int iYear, iMonth;
        iYear = Integer.parseInt(sMonth.substring(0, 4));
        iMonth = Integer.parseInt(sMonth.substring(4, 6));
        if (iMonth == 12) {
            iYear++;
            iMonth = 1;
        } else {
            iMonth++;
        }
        sTmpYear = "0000" + Integer.toString(iYear);
        sTmpMonth = "00" + Integer.toString(iMonth);
        return sTmpYear.substring(sTmpYear.length() - 4)
                + sTmpMonth.substring(sTmpMonth.length() - 2);
    }

    /**
     *
     * @return 需要的年月
     */
    public static String getRelativeMonth(String sMonth, int shiftValue) {
        int tempMonth = Integer.parseInt(sMonth.substring(0, 4)) * 12
                + Integer.parseInt(sMonth.substring(4, 6));
        tempMonth = tempMonth + shiftValue;
        if (tempMonth % 12 == 0) {
            return (tempMonth / 12 - 1) + "12";
        } else {
            String sTmpMonth = "00" + tempMonth % 12;
            return (tempMonth / 12)
                    + sTmpMonth.substring(sTmpMonth.length() - 2);
        }
    }

    /**
     * 取得两个月份之间相差的月数
     *
     *
     * @param begMonth
     *            String 格式为'yyyymm'
     * @param endMonth
     *            String 格式为'yyyymm'
     * @return int
     */
    public static int calcuMonth(String begMonth, String endMonth) {
        int result = 0;
        //
        if ((begMonth == null || begMonth.length() != 6)
                || (endMonth == null || endMonth.length() != 6)) {
            return result;
        }
        result = 12
                * (Integer.parseInt(endMonth.substring(0, 4)) - Integer
                .parseInt(begMonth.substring(0, 4)))
                + Integer.parseInt(endMonth.substring(4))
                - Integer.parseInt(begMonth.substring(4));
        return result;
    }

    /**
     * 获取dateTime的00期间
     *
     * @param dateTime
     *            日期
     * @return dateTime的00期间
     */
    public static String getYearFirstAcctTermNoByDate(Date dateTime) {
        GregorianCalendar gc = (GregorianCalendar) Calendar.getInstance();
        gc.setTime(dateTime);
        return gc.get(Calendar.YEAR) + "00";
    }

    public static Date getFirstDateForYear(Date dateTime) {
        GregorianCalendar gc = (GregorianCalendar) Calendar.getInstance();
        gc.setTime(dateTime);
        return null;
    }

    /**
     * 获取年
     *
     *
     * @param dateTime
     *            日期
     * @return 年
     */
    public static int getYearByDate(Date dateTime) {
        GregorianCalendar gc = (GregorianCalendar) Calendar.getInstance();
        gc.setTime(dateTime);
        return gc.get(Calendar.YEAR);
    }

    /**
     * 获取月
     *
     *
     * @param dateTime
     *            日期
     * @return 月
     */
    public static int getMonthByDate(Date dateTime) {
        GregorianCalendar gc = (GregorianCalendar) Calendar.getInstance();
        gc.setTime(dateTime);
        return gc.get(Calendar.MONTH) + 1;
    }

    /**
     * 获取日
     *
     *
     * @param dateTime
     *            日期
     * @return 日
     */
    public static int getDayByDate(Date dateTime) {
        GregorianCalendar gc = (GregorianCalendar) Calendar.getInstance();
        gc.setTime(dateTime);
        return gc.get(Calendar.DAY_OF_MONTH);
    }

    /**
     * 获得上一天
     *
     *
     * @param dateTime
     * @return
     */
    public static Date getBeforeDay(Date dateTime) {
        Calendar gc = Calendar.getInstance();
        gc.setTime(dateTime);
        gc.add(Calendar.DAY_OF_MONTH, -1);
        return gc.getTime();
    }

    /**
     * 获得下一天
     *
     *
     * @param dateTime
     * @return
     */
    public static Date getNextDay(Date dateTime) {
        Calendar gc = Calendar.getInstance();
        gc.setTime(dateTime);
        gc.add(Calendar.DAY_OF_MONTH, +1);
        return gc.getTime();
    }

    /**
     * 根据日期获取会计区间
     *
     * @param time
     *            时间
     * @return 会计区间
     */
    public static String createAcctTermNoByDate(Date time) {
        String acctTermNo = "";
        GregorianCalendar gc = (GregorianCalendar) Calendar.getInstance();
        gc.setTime(time);
        acctTermNo += gc.get(Calendar.YEAR);
        acctTermNo += gc.get(Calendar.MONTH) >= 9 ? (gc.get(Calendar.MONTH) + 1)
                : ("0" + (gc.get(Calendar.MONTH) + 1));
        return acctTermNo;
    }

    /**
     * 根据日期取得年月字符串
     *
     *
     * @param time
     * @return
     */
    public static String getYearMonth(Date time) {
        Calendar cal = Calendar.getInstance();
        cal.setTime(time);
        return String.valueOf(cal.get(Calendar.YEAR))
                + ((cal.get(Calendar.MONTH) >= 9) ? String.valueOf(cal
                .get(Calendar.MONTH) + 1) : "0"
                + String.valueOf(cal.get(Calendar.MONTH) + 1));
    }

    /**
     * 根据年月生成会计期间
     *
     * @param year
     *            年
     *
     * @param month
     *            月
     *
     * @retu+rn 会计区间
     */
    public static Date conversionDate(int year, int month) {
        Calendar c = Calendar.getInstance();
        c.set(year, month, 0);
        return c.getTime();
    }

    /**
     * 获得某会计期间所在月份的第一天
     *
     *
     * @param AcctTermNo
     * @return
     */
    public static Date getFirstDayOfMonthByAcctTermNo(String AcctTermNo) {
        int year = Integer.parseInt(AcctTermNo.substring(0, 4));
        int month = Integer.parseInt(AcctTermNo.substring(4, 6));
        Date date = date(year, month, 1);
        return getStartDateByDate(date);
    }

    /**
     * 判断结束日期大于起始日期 返回 false
     *
     * @param startDate
     *            起始日期
     * @param endDate
     *            结束日期
     * @return
     */
    public static boolean compareDate(Date startDate, Date endDate) {
        if (endDate.after(startDate)) {
            return true;
        }
        return false;
    }

    /**
     * 根据开始时间和结束时间,得到之间的所有时间(按月份)
     *
     * @param startDate
     * @param endDate
     * @return
     */
    public static List<Date> getBetweenDates(Date startDate, Date endDate) {
        if (startDate == null) {
            if (endDate != null) {
                return Arrays.asList(new Date[] { endDate });
            }
        } else {
            if (endDate == null) {
                return Arrays.asList(new Date[] { startDate });
            }
        }
        List<Date> dates = new ArrayList<Date>();
        if (startDate.getTime() > endDate.getTime()) {
            return dates;
        }

        Calendar startCal = Calendar.getInstance();
        startCal.setTime(startDate);
        Calendar endCal = Calendar.getInstance();
        endCal.setTime(endDate);

        int startYear = 0;
        int startMonth = 0;
        int endYear = endCal.get(Calendar.YEAR);
        int endMonth = endCal.get(Calendar.MONTH);

        while (true) {
            dates.add(new Date(startCal.getTime().getTime()));
            startYear = startCal.get(Calendar.YEAR);
            startMonth = startCal.get(Calendar.MONTH);

            if (startYear == endYear && startMonth == endMonth) {
                break;
            }
            startCal.add(Calendar.MONTH, 1);
        }
        return dates;
    }

    /**
     * 根据开始时间和结束时间,得到之间的所有时间(按月份)
     *
     * @param startDate
     * @param endDate
     * @return
     */
    public static List<String> getBetweenDates(Date startDate, Date endDate,
                                               String dateFormat) {
        List<String> lst = new ArrayList<String>();
        List<Date> listDate = getBetweenDates(startDate, endDate);
        //
        //if (CollectionUtils.notEmpty(listDate)) {
        if(true){
            for (Date d : listDate) {
                lst.add(formatDate(d, dateFormat));
            }
        }
        return lst;
    }

    /**
     * 增加月份,返回新日期
     *
     *
     * @param sYearMonthDay
     *            Date 年月份
     *
     * @param months
     *            int 月数
     * @return
     */
    public static Date addMonth(Date sYearMonthDay, int months) {
        Calendar cal = Calendar.getInstance();
        cal.setTime(sYearMonthDay);
        cal.add(Calendar.MONTH, months);
        cal.set(Calendar.HOUR, 0);
        cal.set(Calendar.MINUTE, 0);
        cal.set(Calendar.SECOND, 0);
        return cal.getTime();
    }

    /**
     * 添加分钟
     * @param date
     * @param minute
     * @return
     */
    public static Date addMinute(Date date,int minute){
        Calendar cal=Calendar.getInstance();
        cal.setTime(date);
        cal.add(Calendar.MINUTE, minute);
        return cal.getTime();
    }

    /**
     * 添加秒
     * @param date
     * @return
     */
    public static Date addSecond(Date date,int second){
        Calendar cal=Calendar.getInstance();
        cal.setTime(date);
        cal.add(Calendar.SECOND,second);
        return cal.getTime();
    }



    /**
     * 获取传入日期月份+months 所在月的会计区间
     *
     * @param time
     *            日期
     * @param months
     *            月
     * @return 会计期间
     */
    public static String getUpAcctTermNoForDate(Date time, int months) {
        Calendar cal = Calendar.getInstance();
        cal.setTime(time);
        cal.add(Calendar.MONTH, months);
        cal.set(Calendar.HOUR, 0);
        cal.set(Calendar.MINUTE, 0);
        cal.set(Calendar.SECOND, 0);
        return createAcctTermNoByDate(cal.getTime());
    }

    /**
     * 获取传入日期的所在年的1月1日
     *
     *
     * @param dateTime
     *            日期
     * @return Date
     */
    public static Date getFirstYearDay(Date dateTime) {
        GregorianCalendar gc = (GregorianCalendar) Calendar.getInstance();
        gc.setTime(dateTime);
        gc.get(Calendar.YEAR);
        gc.set(gc.get(Calendar.YEAR), 0, 1);
        return gc.getTime();
    }

    /**
     * 生成新的时间
     *
     * @param oriDateTime
     *            Date 原来的时间
     *
     * @param type
     *            int 滚动类型 GregorianCalendar
     * @param rolls
     *            int 滚动的数量
     *
     * @return Date
     * @add by dingji
     */
    public static Date genNewDateTime(Date oriDateTime, int type, int rolls) {
        GregorianCalendar c1 = new GregorianCalendar();
        c1.setTime(oriDateTime);
        c1.add(type, rolls);
        return c1.getTime();
    }

    /**
     * 添加天
     *
     *
     * @param v
     * @param day
     * @return date
     */
    static public Date addDays(Date v, int day) {
        Calendar cal = Calendar.getInstance();
        cal.setTime(v);
        cal.add(Calendar.DAY_OF_MONTH, day);
        return cal.getTime();
    }

    /**
     * 获取某日期的年月
     *
     * @param date
     * @return String yyyyMM
     */
    public static String getYearMonthToYYYYMM(Date date) {
        String yearMonth = "";
        if (date.getMonth() + 1 < 10) {
            yearMonth = (date.getYear() + 1900) + "0" + (date.getMonth() + 1);
        } else {
            yearMonth = (date.getYear() + 1900) + "" + (date.getMonth() + 1);
        }
        return yearMonth;
    }

    /**
     * 获得上月日期(yyyyMM)
     *
     * @param yyyymm
     * @return
     */
    public static String getPreMonthYYYYMM(String yyyymm) {
        String str = yyyymm.substring(0, 4) + "-" + yyyymm.substring(4, 6)
                + "-01";
        DateFormat df = new SimpleDateFormat("yyyy-MM-dd");
        try {
            Date date = new Date(df.parse(str).getTime());
            return getYearMonthToYYYYMM(genNewDateTime(date,
                    GregorianCalendar.MONTH, -1));
        } catch (ParseException e) {
            e.printStackTrace();
            return null;
        }
    }

    public static LocalDate getLocalDateFromYYYYMMDDStr(String yyyymmdd) {
        if(StringUtils.isEmpty(yyyymmdd) || yyyymmdd.length() != 8){
            return null;
        }
        try {
            String dateString = yyyymmdd.substring(0, 4) + "-" + yyyymmdd.substring(4, 6)
                    + "-" + yyyymmdd.substring(6, 8);
            DateTimeFormatter df = DateTimeFormatter.ofPattern(DATE_FORMAT);
//            LocalDate date = LocalDate.parse(dateString);
            return LocalDate.parse(dateString);//date.atStartOfDay();

        } catch (Exception e) {
            e.printStackTrace();
            return null;
        }
    }
    public static String getLocalDateToStr(LocalDate localDate, String format){
        DateTimeFormatter formatter = DateTimeFormatter.ofPattern(format);
        String dateString = localDate.format(formatter);
        return  dateString;
    }

    public static String StringYearMonthByAcctTermNo(String accTermNO, int month) {
        String str = accTermNO.substring(0, 4) + "-"
                + accTermNO.substring(4, 6) + "-01";
        DateFormat df = new SimpleDateFormat("yyyy-MM-dd");
        try {
            Date date = new Date(df.parse(str).getTime());
            return getYearMonthToYYYYMM(genNewDateTime(date,
                    GregorianCalendar.MONTH, month));
        } catch (ParseException e) {
            e.printStackTrace();
            return null;
        }
    }

    /**
     * 返回两个时间相差多少天
     *
     * @param startDate
     * @param endDate
     * @return int 天数
     */
    public static int getBetweenDays(Date startDate, Date endDate) {
        return Math.abs(Long.valueOf((removeTime(startDate).getTime() - removeTime(
                endDate).getTime())
                / DAY).intValue());
    }


    /** 格式化为yyyyMMddHHmmss*/
    public static String formatTime(long time) {
        return formatTime(time, "yyyyMMddHHmmss");
    }
    public static String formatTime(long time,String formatter)
    {
        SimpleDateFormat df = new SimpleDateFormat(formatter);
        return df.format(new Date(time));
    }
    /**
     * 得到月初
     *
     * @param year
     * @param month
     *            (1--12)
     * @return java.util.Date
     * @add by dj
     */
    public static Date getStartMonthDate(int year, int month) {
        Calendar calendar = Calendar.getInstance();
        calendar.set(year, month - 1, 1);
        return calendar.getTime();
    }

    /**
     * 得到月末
     *
     * @param year
     * @param month
     *            (1--12)
     * @return java.util.Date
     * @add by dj
     */
    public static Date getEndMonthDate(int year, int month) {
        Calendar calendar = Calendar.getInstance();
        calendar.set(year, month - 1, 1);
        int day = calendar.getActualMaximum(Calendar.DAY_OF_MONTH);
        calendar.set(year, month - 1, day);
        return calendar.getTime();
    }

    public static Date getEndMonthDate(String yearmonth) {
        int year = Integer.parseInt(yearmonth.substring(0, 4));
        int month = Integer.parseInt(yearmonth.substring(4, 6));
        return getEndMonthDate(year, month);
    }

    /**
     * 得到月末最后时间
     *
     * @param yearmonth
     *            yyyyMM
     * @return java.util.Date
     */
    public static Date getEndMonthDateTime(String yearmonth) {
        Date date = getEndMonthDate(yearmonth);
        return getEndDateByDate(date);
    }

    /**
     * 计算二个时间段的月数之差
     *
     * @param endDate
     *            结束时间, startDate 开始时间
     * @return 月数
     * @author tiack
     */
    public static long betweenMonths(Date endDate, Date startDate) {
        Calendar cal = Calendar.getInstance();
        cal.clear();
        cal.setTime(endDate);
        long endmonths = cal.get(Calendar.YEAR) * 12 + cal.get(Calendar.MONTH);
        cal.setTime(startDate);
        long startmonths = cal.get(Calendar.YEAR) * 12
                + cal.get(Calendar.MONTH);
        return endmonths - startmonths;
    }

    /**
     * 计算二个时间段的之差（年，月，日之差）
     *
     * @param enddate
     * @param startdate
     * @param flag
     *            Y:年,M:月,D:日
     * @return
     */
    public static long betweenDate(Date enddate, Date startdate, String flag) {
        if ("Y".equalsIgnoreCase(flag)) {
            return Math.abs(getYearByDate(enddate) - getYearByDate(startdate));
        } else if ("M".equalsIgnoreCase(flag)) {
            return betweenMonths(enddate, startdate);
        } else if ("D".equalsIgnoreCase(flag)) {
            return getBetweenDays(startdate, enddate);
        }
        return 0;
    }

    /**
     * 增加月数
     *
     * @param source
     *            日期
     * @param months
     *            月数
     * @return 新日期
     * @author tiack
     */
    public static Date addMonths(Date source, int months) {
        Date newDate = (Date) source.clone();
        Calendar cal = Calendar.getInstance();
        cal.clear();
        cal.setTime(newDate);
        cal.add(Calendar.MONTH, months);
        return cal.getTime();
    }

    /**
     * 增加年数
     *
     * @param source
     *            日期
     * @param years
     *            年数
     * @return 新日期
     * @author tiack
     */
    public static Date addYears(Date source, int years) {
        Date newDate = (Date) source.clone();
        Calendar cal = Calendar.getInstance();
        cal.clear();
        cal.setTime(newDate);
        cal.add(Calendar.YEAR, years);
        return cal.getTime();
    }

    /**
     * 获得本年的12区间
     *
     * @param date
     * @return
     */
    public static String getCurrentLastAcctTerm(Date date) {
        Calendar cal = Calendar.getInstance();
        cal.setTime(date);
        return String.valueOf(cal.get(Calendar.YEAR)) + "12";
    }

    /**
     * 获得上一年的12区间
     *
     * @param date
     * @return
     */
    public static String getPreviousLastAcctTerm(Date date) {
        Calendar cal = Calendar.getInstance();
        cal.setTime(date);
        return String.valueOf(cal.get(Calendar.YEAR) - 1) + "12";
    }

    public static Date max(Date... dates) {
        if (dates == null || dates.length == 0) {
            return null;
        }
        if (dates.length == 1) {
            return dates[0];
        }
        Date maxDate = dates[0];
        for (Date d : dates) {
            if (d == null) {
                continue;
            }
            if (maxDate == null) {
                maxDate = d;
            }
            if (maxDate == null) {
                continue;
            }
            if (maxDate.compareTo(d) < 0) {
                maxDate = d;
            }
        }
        return maxDate;
    }

    /**
     * 得到当前时区的零时区的时间
     *
     * @return
     */
    public static Date getGMTDate() {
        Date d = new Date();
        return new Date(d.getTime()
                - TimeZone.getDefault().getOffset(System.currentTimeMillis()));
    }

    /**
     * 得到当前时区的某毫秒数的零时区时间
     *
     * @param date
     * @return
     */
    public static Date getGMTDate(long date) {
        Date d = new Date(date);
        return new Date(d.getTime()
                - TimeZone.getDefault().getOffset(System.currentTimeMillis()));
    }

    /**
     * 得到当前时区的某毫秒数的正八时区(GMT+0800)的时间
     *
     * @param date
     * @return
     */
    public static Date getGMTPlus800Date(long date) {
        Date d = new Date(date);
        return new Date(d.getTime()
                - TimeZone.getDefault().getOffset(System.currentTimeMillis())
                + (HOUR * 8));
    }

    /**
     * 得到当前时区的正八时区(GMT+0800)的时间
     *
     * @return
     */
    public static Date getGMTPlus800Date() {
        return getGMTPlus800Date(System.currentTimeMillis());
    }

    public static boolean isSameDay(Date d1, Date d2) {
        if (d1 == null || d2 == null) {
            return false;
        }
        if (d1.getYear() == d2.getYear() && d1.getMonth() == d2.getMonth()
                && d1.getDate() == d2.getDate()) {
            return true;
        }

        return false;
    }

    public static boolean isSameMonth(Date d1, Date d2) {
        if (d1 == null || d2 == null) {
            return false;
        }
        if (d1.getYear() == d2.getYear() && d1.getMonth() == d2.getMonth()) {
            return true;
        }
        return false;
    }
    /**
     * 将类似格式2013-10-06 日期格式化成date 对象
     * */
    public static Date formatDateByStr(String date)
    {
        String[] d = date.split("-");//将字符串拆分
        int y1 = Integer.parseInt(d[0]);//进行转换
        int m1 = Integer.parseInt(d[1]);
        int da1 = Integer.parseInt(d[2]);
        Calendar c = Calendar.getInstance();
        c.set(y1, (m1 - 1), da1);//设置值
        return c.getTime();
    }

    /**
     * 比较是否同一天
     *
     * @param localTime
     *            本地时间
     * @param remoteTime
     *            服务器或者其他地方获取的时间
     * @return
     */
    public static boolean isSameDay(long localTime, long remoteTime) {
        Calendar todayC = Calendar.getInstance(Locale.CHINA);
        todayC.setTimeInMillis(localTime);
        int todayYear = todayC.get(Calendar.YEAR);
        int todayMonth = todayC.get(Calendar.MONTH) + 1;
        int todayDay = todayC.get(Calendar.DAY_OF_MONTH);

        Calendar compareTime = Calendar.getInstance();
        compareTime.setTimeInMillis(remoteTime);
        int year = compareTime.get(Calendar.YEAR);
        int month = compareTime.get(Calendar.MONTH) + 1;
        int day = compareTime.get(Calendar.DAY_OF_MONTH);


        if (year == todayYear && month == todayMonth && day == todayDay) {
            return true;
        }
        return false;
    }
    /**YYYY-MM-dd*/
    public static String formatDate(long d) {
        return new SimpleDateFormat(DATE_FORMAT).format(d);
    }

    /**
     *
     * @throws ParseException
     * @Title：DateTimeUtil.java
     * @Description：得到当地时间是星期几
     * @author：周云峰
     * @time：2015年10月26日下午10:01:33
     * @return：返回值1：星期一、2：星期二、3：星期三、4：星期四、5：星期五、6：星期六、7：星期日
     */
    public static int getWeekOfDate() throws ParseException{
        Date date = new Date();
        SimpleDateFormat format = new SimpleDateFormat("yyyy-MM-dd");
        String formDate = format.format(date);
        Calendar calendar = Calendar.getInstance();
        calendar.setTime(format.parse(formDate));
        int dayForWeek = 0;
        if(calendar.get(Calendar.DAY_OF_WEEK) == 1){
            dayForWeek = 7;
        }else{
            dayForWeek = calendar.get(Calendar.DAY_OF_WEEK) - 1;
        }
        return dayForWeek;
    }

    /**
     * @Title：DateTimeUtil.java
     * @Description：返回当前时间，格式：yyyyMMddHHmmss
     * @author：周云峰
     * @time：2015年11月3日下午3:09:38
     * @return：String
     */
    public static String getTimeOfNow(){
        DateFormat df = new SimpleDateFormat("yyyyMMddHHmmss");
        Date date = new Date();
        String time = df.format(date);
        return time;
    }

    /**
     * @Title：DateTimeUtil.java
     * @Description：返回当前时间，例如格式：yyyyMMdd
     * @author：周云峰
     * @time：2015年11月3日下午3:09:38
     * @return：String
     */
    public static  String  getTimeOfNow (Date date, String format){
        SimpleDateFormat form = new SimpleDateFormat(format);
        String time = form.format(date);//生效日期
        return time ;
    }

    public static String stringFormatConvert(String date, String srcFormat, String targetFormat) throws ParseException {
        return formatDate(new SimpleDateFormat(srcFormat).parse(date), targetFormat);
    }

    public static Date dateFormatConvert(String date, String srcFormat, String targetFormat) throws ParseException {
        SimpleDateFormat sdf = new SimpleDateFormat(targetFormat);

        return sdf.parse(stringFormatConvert(date, srcFormat, targetFormat));
    }

    /**
     * 字符串时间转时间
     *
     * @param dateString 日期字符串
     * @param format     格式化
     */
    public static Date getStrToDate(String dateString, String format) {
        Date date = null;
        try {
            SimpleDateFormat sdf = new SimpleDateFormat(format);
            date = sdf.parse(dateString);
        } catch (ParseException e) {
            e.printStackTrace();
        }
        return date;
    }

    /**
     * 时间转换字符串
     *
     * @param date   时间
     * @param format 格式化
     * @return 时间字符串
     */
    public static String getDateToStr(Date date, String format) {
        if (format == null || "".equals(format)) {
            format = "yyyy-MM-dd HH:mm:ss";
        }
        if (date == null) {
            date = new Date();
        }
        return FastDateFormat.getInstance(format).format(date);
    }
    /**
     * 时间转换字符串
     *
     * @param localDateTime   时间
     * @param format 格式化
     * @return 时间字符串
     */
    public static String getLocalDateTimeToStr(LocalDateTime localDateTime, String format) {
        Date date=LocalDateTimeToDate(localDateTime);
        if (format == null || "".equals(format)) {
            format = "yyyy-MM-dd HH:mm:ss";
        }
        if (date == null) {
            date = new Date();
        }
        return FastDateFormat.getInstance(format).format(date);
    }
    /**
     * 字符串转换为时间
     *
     * @param localDateTime   时间
     * @param format 格式化
     * @return LocalDateTime
     */
    public static LocalDateTime getLocalDateTimeFromStr(String localDateTime, String format) {
        if (format == null || "".equals(format)) {
            format = "yyyy-MM-dd HH:mm:ss";
        }
        DateTimeFormatter df = DateTimeFormatter.ofPattern(format);
        return LocalDateTime.parse(localDateTime,df);
    }

    /**
     * RFC3339的时间表示格式化为LocalDateTime
     * @param rfc3339Date 日期时间
     * @date 2020/2/25 20:31
     * @return date
     */
    public static LocalDateTime rfc3339ToLocalDateTime(String rfc3339Date,String format){
        if (format == null || "".equals(format)) {
            format = "yyyy-MM-dd HH:mm:ss";
        }
        SimpleDateFormat sdf = new SimpleDateFormat(format);
        Date date = null;
        try {
            date =  sdf.parse(rfc3339Date);
        } catch (ParseException e) {
            e.printStackTrace();
            return null;
        }
        return Instant.ofEpochMilli(date.getTime()).atZone(ZoneId.systemDefault()).toLocalDateTime();
    }
    /**
     * 根据年月日获取年月
     * @param date
     * @return
     * @throws ParseException
     */
    public static String dateFormatYearMonth(String date) throws ParseException {
        if(StringUtils.isBlank(date)) {
            return "";
        }
        Calendar calendar = Calendar.getInstance();
        calendar.setTime(strToDate(date));
        calendar.set(Calendar.YEAR, calendar.get(Calendar.YEAR));
        calendar.set(Calendar.MONTH, calendar.get(Calendar.MONTH));
        calendar.set(Calendar.DAY_OF_MONTH, calendar.get(Calendar.DAY_OF_MONTH));
        return getDateToStr(calendar.getTime(),DATE_FORMAT_YY_MM);
    }

    /**
     * 字符串转日期
     * @param dateStr 日期字符串
     * @param pattern 日期格式
     * @return
     * @throws ParseException
     */
    public static Date strToDate(String dateStr,String pattern) throws ParseException {
        SimpleDateFormat sdf = new SimpleDateFormat(pattern);
        return sdf.parse(dateStr);
    }

    /**
     *   字符串转日期  默认yyyy-MM-dd格式
     * @param dateStr 日期字符串
     * @return
     * @throws ParseException
     */
    public static Date strToDate(String dateStr) throws ParseException {
        return strToDate(dateStr, DATE_FORMAT);
    }

    /**
     * Date 转 LocalDateTime
     * @param date
     * @return
     */
    public static LocalDateTime dateToLocalDateTime(Date date) {
        return Instant.ofEpochMilli(date.getTime()).atZone(ZoneId.systemDefault()).toLocalDateTime();
    }

    /**
     * localDateTime 转 Date
     * @param localDateTime
     * @return
     */
    public static Date LocalDateTimeToDate(LocalDateTime localDateTime) {
        ZoneId zone = ZoneId.systemDefault();
        Instant instant = localDateTime.atZone(zone).toInstant();
        return Date.from(instant);
    }

    /*
     *
     * @Author zhanglinlin
     * @Description 获取2个日期间的间隔
     * @Date 下午 16:10 2021/3/31 0031
     * @Param [date1, date2, type]
     * @return java.util.List<java.lang.String>
     **/
    public static List<String> getBetweenDateList(String date1, String date2, String type) {
        List list = new ArrayList();
        String format = "yyyy-MM-dd";
        int cType = 0;
        if ("day".equals(type)) {
            format = "yyyy-MM-dd";
            cType = Calendar.DATE;
        } else if ("month".equals(type)) {
            format = "yyyy-MM";
            cType = Calendar.MONTH;
        } else if ("year".equals(type)) {
            format = "yyyy";
            cType = Calendar.YEAR;
        }
        SimpleDateFormat sf = new SimpleDateFormat(format);
        try {
            Date startDate = sf.parse(date1);
            Date endDate = sf.parse(date2);

            Calendar c1 = Calendar.getInstance();
            Calendar c2 = Calendar.getInstance();

            c1.setTime(startDate);
            c2.setTime(endDate);
            list.add(sf.format(c1.getTime()));
            while (c1.compareTo(c2) < 0) {
                c1.add(cType, 1);// 开始日期加一个月直到等于结束日期为止
                Date ss = c1.getTime();
                String str = sf.format(ss);
                list.add(str);
            }
            System.out.print(list);
            return list;
        } catch (Exception e) {
            e.printStackTrace();
        }
        return list;
    }
    /*
     *
     * @Author zhanglinlin
     * @Description 获取两个时间节点之间的月份列表
     * @Date 下午 16:10 2021/3/31 0031
     * @Param [date1, date2, type]
     * @return java.util.List<java.lang.String>
     **/
    public static List<String> getMonthBetween(String minDate, String maxDate){
        ArrayList<String> result = new ArrayList<String>();
        try {
            SimpleDateFormat sdf = new SimpleDateFormat("yyyy-MM");//格式化为年月

            Calendar min = Calendar.getInstance();
            Calendar max = Calendar.getInstance();
            min.setTime(sdf.parse(minDate));
            min.set(min.get(Calendar.YEAR), min.get(Calendar.MONTH), 1);

            max.setTime(sdf.parse(maxDate));
            max.set(max.get(Calendar.YEAR), max.get(Calendar.MONTH), 2);

            Calendar curr = min;
            while (curr.before(max)) {
                result.add(sdf.format(curr.getTime()));
                curr.add(Calendar.MONTH, 1);
            }
        } catch (ParseException e) {
            e.printStackTrace();
        }

        return result;
    }

    /*
     *
     * @Author zhanglinlin
     * @Description 获取与指定日期间隔几天的日期
     * @Date 下午 16:17 2021/3/31 0031
     * @Param [amount]前3天：-3  后3天 3
     * @return java.lang.String
     **/
    public static String getDateAboutDate(String date,Integer amount) {
        SimpleDateFormat sdf = new SimpleDateFormat("yyyy-MM-dd");
        Calendar c = Calendar.getInstance();
        c.set(Calendar.YEAR,(int)Integer.valueOf(date.split("-")[0]));
        c.set(Calendar.MONTH,(int)Integer.valueOf(date.split("-")[1])-1);
        c.set(Calendar.DATE,(int)Integer.valueOf(date.split("-")[2]));
        c.add(Calendar.DATE, amount);
        Date time = c.getTime();
        String preDay = sdf.format(time);
        return preDay;
    }

    /**
     * 获取年末时间
     * 例如：当前年份：2021-04-25 HH:mm:ss
     * @return 返回 2022-01-01 00:00:00
     */
    public static Date getThisYearEnd() {
        Calendar ca = Calendar.getInstance();
        ca.clear(Calendar.MONTH);
        ca.set(Calendar.MONTH, 11);
        ca.set(Calendar.DAY_OF_MONTH,
                ca.getActualMaximum(Calendar.DAY_OF_MONTH));
        //将小时至00
        ca.set(Calendar.HOUR_OF_DAY, 23);
        //将分钟至00
        ca.set(Calendar.MINUTE, 59);
        //将秒至00
        ca.set(Calendar.SECOND, 59);
        //将毫秒至00
        ca.set(Calendar.MILLISECOND, 000);
        return 	ca.getTime();
    }
    /**
     * 获取下一年年末时间
     * 例如：当前年份：2021-04-25 HH:mm:ss
     * @return 返回 2023-01-01 00:00:00
     */
    public static Date getNextYearEnd() {
        Calendar ca = Calendar.getInstance();
        ca.clear(Calendar.MONTH);
        ca.set(Calendar.MONTH, 11);
        ca.set(Calendar.DAY_OF_MONTH,
                ca.getActualMaximum(Calendar.DAY_OF_MONTH));
        //将小时至00
        ca.set(Calendar.HOUR_OF_DAY, 23);
        //将分钟至00
        ca.set(Calendar.MINUTE, 59);
        //将秒至00
        ca.set(Calendar.SECOND, 59);
        //将毫秒至00
        ca.set(Calendar.MILLISECOND, 000);
        //获取下一年
        ca.add(Calendar.YEAR, 1);
        return 	ca.getTime();
    }

    /**
     * 多少天之后
     *
     * @param date 基准时间
     * @param days 天数
     * @return 时间
     */
    public static Date afterSomeDay(Date date, int days) {
        Calendar calendar = Calendar.getInstance();
        calendar.setTime(date);
        calendar.add(Calendar.DATE, days);
        return calendar.getTime();
    }

    /**
     * 返回2个日期之前相差的天数
     *
     * @param start 开始时间(时间型)
     * @param end   结束时间(时间型)
     * @return 天数
     */
    public static Long getTimeInterval(Date start, Date end) {
        if (null == start || null == end) {
            return -1L;
        }
        Date startDate = getCalendar(start, 0, 0, 0, 0).getTime();
        Date endDate = getCalendar(end, 0, 0, 0, 0).getTime();
        return (long) ((endDate.getTime() - startDate.getTime()) / (1000 * 60 * 60 * 24.0) + 0.5);
    }

    /**
     * @param date        日期
     * @param hourOfDay   时
     * @param minute      分
     * @param second      秒
     * @param millisecond 毫秒
     * @return 时间
     */
    public static Calendar getCalendar(Date date, int hourOfDay, int minute, int second, int millisecond) {
        Calendar cal = Calendar.getInstance();
        cal.setTime(date);
        cal.set(Calendar.HOUR_OF_DAY, hourOfDay);
        cal.set(Calendar.MINUTE, minute);
        cal.set(Calendar.SECOND, second);
        cal.set(Calendar.MILLISECOND, millisecond);
        return cal;
    }

    /**
     * 根据指定日期获取 该日期所在月份的第一天
     * @param date 2021-04-25 HH:mm:ss
     * @return 2021-04-01 00:00:00
     */
    public static Date getFirstDayOfMonth2(Date date) {
        Calendar cal = Calendar.getInstance();
        cal.setTime(date);
        cal.set(Calendar.DAY_OF_MONTH,
                cal.getActualMinimum(Calendar.DAY_OF_MONTH));
        cal.set(Calendar.HOUR_OF_DAY, 00);
        cal.set(Calendar.MINUTE, 00);
        cal.set(Calendar.SECOND, 00);
        cal.set(Calendar.MILLISECOND, 000);
        return cal.getTime();
    }
    /**
     * 根据指定日期获取 该日期所在月份的下一月份的第一天
     * @param date 2021-04-25 HH:mm:ss
     * @return 2021-05-01 00:00:00
     */
    public static Date getLastDayOfMonth2(Date date) {
        Calendar cal = Calendar.getInstance();
        cal.setTime(date);
        cal.set(Calendar.DAY_OF_MONTH,
                cal.getActualMinimum(Calendar.DAY_OF_MONTH));
        cal.set(Calendar.HOUR_OF_DAY, 00);
        cal.set(Calendar.MINUTE, 00);
        cal.set(Calendar.SECOND, 00);
        cal.set(Calendar.MILLISECOND, 000);
        //获取下一月
        cal.add(Calendar.MONTH, 1);
        return cal.getTime();
    }

    /**
     * 获取账单日期
     */
    public static String getBillDate(String billDate) {
        if(StringUtils.isBlank(billDate)){
            Calendar cal = Calendar.getInstance();
            cal.setTime(new Date());
            cal.add(Calendar.DAY_OF_YEAR, -1);
            DateFormat format = new SimpleDateFormat(DATE_FORMAT);
            billDate = format.format(cal.getTime());
        }
        return billDate;
    }

    /**
     * 时间格式化为RFC3339的时间表示
     * @param date 日期时间
     * @date 2020/2/25 20:31
     * @return RFC3339的时间表示
     */
    public static String dateToRfc3339(Date date){
        return new SimpleDateFormat("yyyy-MM-dd'T'HH:mm:ssXXX").format(date);
    }

    public static int monthDiff(LocalDateTime dt1,LocalDateTime dt2){
        double month= diffDate(dt1,dt2,0)/30.0;
        BigDecimal b0 = new BigDecimal(month);
        var f0 = b0.setScale(0, RoundingMode.HALF_UP).intValue();
        return  f0;
    }


    /**
     * 计算两个时间差
     * @param begin 开始时间
     * @param end 结束时间
     * @param type 类型
     * @return
     */
    public static  long diffDate(LocalDateTime begin,LocalDateTime end,int type) {
        Duration duration = Duration.between(begin, end);
        switch (type) {
            case 0:
                return duration.toDays();
            case 1:
                return duration.toHours();
            case 2:
                return duration.toMinutes();
            case 3:
                return duration.toSeconds();
            case 4:
                return duration.toMillis();
            case 5:
                return duration.toNanos();
            default:
                return 0;
        }

    }
    public static Date second2Date(long second) {
        return new Date(second * 1000);
    }
    public static String second2DateStr(long second){
        return formatDate(second2Date(second),DATE_FORMAT);
    }

    public static LocalDate second2LcalDate(Long second) {
        ZoneId zone = ZoneId.systemDefault();
        return Instant.ofEpochSecond(second).atZone(zone).toLocalDate();
    }

    public static LocalDateTime parseManyTypeDateTime(String dateTimeString) {
        List<DateTimeFormatter> formatters = new ArrayList<>();
        formatters.add(DateTimeFormatter.ofPattern("yyyy-MM-dd'T'HH:mm:ss.SSSXXX"));
        formatters.add(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss"));
        formatters.add(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss.SSS"));
        formatters.add(DateTimeFormatter.ofPattern("yyyy-MM-dd'T'HH:mm:ss"));
        formatters.add(DateTimeFormatter.ofPattern("yyyy-MM-dd'T'HH:mm:ss.SXXX"));
        formatters.add(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss.S"));
        for (DateTimeFormatter formatter : formatters) {
            try {
                return LocalDateTime.parse(dateTimeString, formatter);
            } catch (DateTimeParseException e) {
                continue;
            }
        }
        return null;
    }

    public static void main(String[] args) throws ParseException {

//        System.out.println(dateFormatConvert("201804", "yyyyMM", "yyyy-MM-dd"));
        System.out.println(second2DateStr(1671433861L));
//        Date date = getStrToDate("2021-06-11 00:00:00","yyyy-MM-dd HH:mm:ss");
//        Date dateEnd = getStrToDate("2021-06-11 23:59:59","yyyy-MM-dd HH:mm:ss");
//        Long timeInterval= getTimeInterval(date,dateEnd);
//        System.out.println(timeInterval);
    }
}