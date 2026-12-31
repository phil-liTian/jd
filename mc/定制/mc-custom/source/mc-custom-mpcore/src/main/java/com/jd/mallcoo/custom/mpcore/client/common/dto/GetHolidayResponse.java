package com.jd.mallcoo.custom.mpcore.client.common.dto;

public class GetHolidayResponse {
    /// <summary>
    /// 日期
    /// </summary>
    public String ID;
    /// <summary>
    /// 是否工作日
    /// </summary>
    public boolean IsWeekday;
    /// <summary>
    /// 是否周末
    /// </summary>
    public boolean IsWeekend;
    /// <summary>
    /// 节假日名称
    /// </summary>
    public String HolidayName;
    /// <summary>
    /// 节假日类型
    /// </summary>
    public String HolidayType;
    /// <summary>
    /// 星期
    /// </summary>
    public String DayOfWeek;
}
