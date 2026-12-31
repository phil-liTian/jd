package com.jd.mallcoo.custom.pojo.mongo.custom.njgh;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseIDEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 南京光环来宾楼 - 参观预约每日库存（按「时段 + 日期」维度记录已预约量）
 *
 * 说明：NJGHReservationTimeSlot 仅承载时段配置（开放时间、上限、开放日等），
 * 运行时的每日名额占用统一落在本表，(SlotId + ReserveDate) 唯一。
 *
 * @author liuxiaoqing45
 */
@Document(collection = "NJGHReservationDailyStock")
public class NJGHReservationDailyStock extends BaseIDEntity {

    /**
     * 所属票种ID
     */
    @Field("TicketId")
    private Long ticketId;

    /**
     * 时间段ID
     */
    @Field("SlotId")
    private Long slotId;

    /**
     * 预约日期（格式：yyyy-MM-dd）
     */
    @Field("ReserveDate")
    private String reserveDate;

    /**
     * 当日该时段已预约名额
     */
    @Field("BookedCount")
    private Integer bookedCount;

    public Long getTicketId() { return ticketId; }
    public void setTicketId(Long ticketId) { this.ticketId = ticketId; }

    public Long getSlotId() { return slotId; }
    public void setSlotId(Long slotId) { this.slotId = slotId; }

    public String getReserveDate() { return reserveDate; }
    public void setReserveDate(String reserveDate) { this.reserveDate = reserveDate; }

    public Integer getBookedCount() { return bookedCount; }
    public void setBookedCount(Integer bookedCount) { this.bookedCount = bookedCount; }
}