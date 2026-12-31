package com.jd.mallcoo.custom.core.service.custom;

import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.contract.dto.njgh.NJGHAudioGuideConfigDto;
import com.jd.mallcoo.custom.contract.dto.njgh.NJGHMuralSpaceConfigDto;
import com.jd.mallcoo.custom.contract.dto.njgh.NJGHReservationConfigDto;
import com.jd.mallcoo.custom.contract.dto.njgh.NJGHReservationPageConfigDto;
import com.jd.mallcoo.custom.contract.dto.njgh.TimeSlotStockDto;
import com.jd.mallcoo.custom.contract.request.njgh.DetailNJGHMuralSpaceRequest;
import com.jd.mallcoo.custom.contract.request.njgh.GetColumnTicketsRequest;
import com.jd.mallcoo.custom.contract.request.njgh.GetTimeSlotStockRequest;
import com.jd.mallcoo.custom.core.repository.mongo.common.CustomComponentRepository;
import com.jd.mallcoo.custom.core.repository.mongo.njgh.*;
import com.jd.mallcoo.custom.core.service.ServiceBase;
import com.jd.mallcoo.custom.pojo.mongo.custom.njgh.*;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Service;

import java.util.ArrayList;
import java.util.Comparator;
import java.util.List;

/**
 * 南京光环来宾楼 - C端 Service
 *
 * @author liuxiaoqing45
 */
@Service
public class NJGHService extends ServiceBase {

    private static final String COMPONENT_CODE = "NJGH_visitor_building_home";

    @Autowired
    private CustomComponentRepository componentRepository;

    @Autowired
    private NJGHMuralSpaceConfigRepository muralSpaceConfigRepository;

    @Autowired
    private NJGHAudioGuideConfigRepository audioGuideConfigRepository;

    @Autowired
    private NJGHReservationColumnRepository reservationColumnRepository;

    @Autowired
    private NJGHReservationPageConfigRepository reservationPageConfigRepository;

    @Autowired
    private NJGHReservationTicketRepository reservationTicketRepository;

    @Autowired
    private NJGHReservationTimeSlotRepository reservationTimeSlotRepository;

    @Autowired
    private NJGHReservationDailyStockRepository reservationDailyStockRepository;

    // region 首页配置

    /**
     * 获取首页配置（返回原始 JSON 字符串供小程序端使用）
     */
    public String getHomePageConfig(BaseMallIDRequest request) {
        var result = componentRepository.getComponent(request.getMallID(), COMPONENT_CODE);
        if (result == null) {
            return "";
        }
        return result.getComponentContent();
    }

    // endregion

    // region 壁画空间配置（多展区）

    /**
     * 获取壁画空间展区列表（C端小程序，按 id 升序即插入顺序）
     */
    public List<NJGHMuralSpaceConfigDto> getMuralSpaceList(BaseMallIDRequest request) {
        List<NJGHMuralSpaceConfig> entities = muralSpaceConfigRepository.queryByMallId(request.getMallID());
        List<NJGHMuralSpaceConfigDto> result = new ArrayList<>();
        if (entities == null || entities.isEmpty()) {
            return result;
        }
        entities.sort((a, b) -> Long.compare(a.getId(), b.getId()));
        for (NJGHMuralSpaceConfig entity : entities) {
            result.add(toMuralSpaceDto(entity));
        }
        return result;
    }

    /**
     * 获取壁画空间展区详情（request 重载，用于 Controller 直接透传）
     */
    public NJGHMuralSpaceConfigDto getMuralSpaceDetail(DetailNJGHMuralSpaceRequest request) {
        return getMuralSpaceDetail(request.getMallID(), request.getId());
    }

    /**
     * 获取壁画空间展区详情（按 id 查询，需校验 mallId 一致）
     */
    public NJGHMuralSpaceConfigDto getMuralSpaceDetail(long mallId, Long id) {
        if (id == null || id <= 0) {
            return new NJGHMuralSpaceConfigDto();
        }
        NJGHMuralSpaceConfig entity = muralSpaceConfigRepository.queryById(id);
        if (entity == null || !Long.valueOf(mallId).equals(entity.getMallid())) {
            return new NJGHMuralSpaceConfigDto();
        }
        return toMuralSpaceDto(entity);
    }

    private NJGHMuralSpaceConfigDto toMuralSpaceDto(NJGHMuralSpaceConfig entity) {
        NJGHMuralSpaceConfigDto dto = new NJGHMuralSpaceConfigDto();
        dto.setId(entity.getId());
        dto.setName(entity.getName());
        dto.setDisplayType(entity.getDisplayType());
        dto.setRichTextContent(entity.getRichTextContent());
        if (entity.getImageItems() != null) {
            List<NJGHMuralSpaceConfigDto.ImageItem> items = new ArrayList<>();
            for (NJGHMuralSpaceConfig.ImageItem item : entity.getImageItems()) {
                NJGHMuralSpaceConfigDto.ImageItem i = new NJGHMuralSpaceConfigDto.ImageItem();
                i.setImageUrl(item.getImageUrl());
                i.setTitle(item.getTitle());
                i.setSubtitle(item.getSubtitle());
                items.add(i);
            }
            dto.setImageItems(items);
        }
        return dto;
    }

    // endregion

    // region 语音讲解配置（列表模型：每条记录 = 一个讲解点位）

    /**
     * 获取语音讲解点位列表（小程序端，返回该商场所有讲解点位）
     */
    public List<NJGHAudioGuideConfigDto> getAudioGuideList(BaseMallIDRequest request) {
        List<NJGHAudioGuideConfig> entities = audioGuideConfigRepository.queryByMallId(request.getMallID());
        List<NJGHAudioGuideConfigDto> result = new ArrayList<>();
        if (entities == null || entities.isEmpty()) {
            return result;
        }
        entities.sort((a, b) -> Long.compare(a.getId(), b.getId()));
        for (NJGHAudioGuideConfig entity : entities) {
            result.add(toAudioGuideDto(entity));
        }
        return result;
    }

    /**
     * 获取语音讲解点位详情（request 重载，用于 Controller 直接透传）
     */
    public NJGHAudioGuideConfigDto getAudioGuideDetail(com.jd.mallcoo.custom.contract.request.njgh.DetailNJGHAudioGuideRequest request) {
        return getAudioGuideDetail(request.getMallID(), request.getId());
    }

    /**
     * 获取语音讲解点位详情（按 id 查询，需校验 mallId 一致）
     */
    public NJGHAudioGuideConfigDto getAudioGuideDetail(long mallId, Long id) {
        if (id == null || id <= 0) {
            return new NJGHAudioGuideConfigDto();
        }
        NJGHAudioGuideConfig entity = audioGuideConfigRepository.queryById(id);
        if (entity == null || !Long.valueOf(mallId).equals(entity.getMallid())) {
            return new NJGHAudioGuideConfigDto();
        }
        return toAudioGuideDto(entity);
    }

    private NJGHAudioGuideConfigDto toAudioGuideDto(NJGHAudioGuideConfig entity) {
        NJGHAudioGuideConfigDto dto = new NJGHAudioGuideConfigDto();
        dto.setId(entity.getId());
        dto.setName(entity.getName());
        dto.setZh(toLangItemDto(entity.getZh()));
        dto.setEn(toLangItemDto(entity.getEn()));
        return dto;
    }

    private NJGHAudioGuideConfigDto.LangItem toLangItemDto(NJGHAudioGuideConfig.LangItem item) {
        if (item == null) {
            return null;
        }
        NJGHAudioGuideConfigDto.LangItem dto = new NJGHAudioGuideConfigDto.LangItem();
        dto.setRichTextContent(item.getRichTextContent());
        dto.setVideoId(item.getVideoId());
        dto.setFeedId(item.getFeedId());
        dto.setFeedToken(item.getFeedToken());
        return dto;
    }

    // endregion

    // region 参观预约配置

    /**
     * 获取参观预约配置（C端，仅查询启用状态的栏目/票种/时间段）
     */
    public NJGHReservationConfigDto getReservationConfig(BaseMallIDRequest request) {
        long mallId = request.getMallID();

        NJGHReservationConfigDto dto = new NJGHReservationConfigDto();

        // 查询页面级配置（单文档）
        NJGHReservationPageConfig pageConfig = reservationPageConfigRepository.queryOneByMallId(mallId);
        if (pageConfig != null) {
            NJGHReservationPageConfigDto pageDto = new NJGHReservationPageConfigDto();
            pageDto.setId(pageConfig.getId());
            pageDto.setPageName(pageConfig.getPageName());
            pageDto.setBannerUrls(pageConfig.getBannerUrls());
            pageDto.setVisitNotice(pageConfig.getVisitNotice());
            pageDto.setPurchaseNotice(pageConfig.getPurchaseNotice());
            dto.setPageConfig(pageDto);
        }

        List<NJGHReservationColumn> columns = reservationColumnRepository.query(
            Criteria.where("MallID").is(mallId).and("Status").is(1)
        );
        if (columns == null) {
            columns = new ArrayList<>();
        }
        columns.sort(Comparator.comparingInt((NJGHReservationColumn c) -> c.getSortWeight() != null ? c.getSortWeight() : 0).thenComparingLong(NJGHReservationColumn::getId));

        List<NJGHReservationConfigDto.ColumnItem> columnItems = new ArrayList<>();

        for (NJGHReservationColumn col : columns) {
            NJGHReservationConfigDto.ColumnItem item = new NJGHReservationConfigDto.ColumnItem();
            item.setId(col.getId());
            item.setColumnName(col.getColumnName());
            item.setImageUrl(col.getImageUrl());
            item.setVisitNotice(col.getVisitNotice());
            item.setSortWeight(col.getSortWeight());
            columnItems.add(item);
        }
        dto.setColumns(columnItems);
        return dto;
    }

    /**
     * 按栏目查询票种列表（含时间段配置）（C端）
     *
     * @param request 含 MallID + ColumnId
     * @return 票种列表（每个票种包含其下启用状态的时间段）
     */
    public List<NJGHReservationConfigDto.TicketItem> getColumnTickets(GetColumnTicketsRequest request) {
        long mallId = request.getMallID();
        Long columnId = request.getColumnId();
        if (columnId == null) {
            return new ArrayList<>();
        }

        // 查询该栏目下启用状态的票种
        List<NJGHReservationTicket> tickets = reservationTicketRepository.query(
            Criteria.where("MallID").is(mallId).and("ColumnId").is(columnId).and("Status").is(1)
        );
        List<NJGHReservationConfigDto.TicketItem> ticketItems = new ArrayList<>();
        if (tickets == null) {
            return ticketItems;
        }
        tickets.sort(Comparator.comparingInt(t -> t.getSortWeight() != null ? t.getSortWeight() : 0));

        for (NJGHReservationTicket t : tickets) {
            NJGHReservationConfigDto.TicketItem ti = new NJGHReservationConfigDto.TicketItem();
            ti.setId(t.getId());
            ti.setTicketName(t.getTicketName());
            ti.setIconUrl(t.getIconUrl());
            ti.setPersonCount(t.getPersonCount());
            ti.setPriceType(t.getPriceType());
            ti.setPrice(t.getPrice());
            ti.setServiceContent(t.getServiceContent());
            ti.setSortWeight(t.getSortWeight());

            // 查询该票种下启用状态的时间段
            List<NJGHReservationTimeSlot> timeSlots = reservationTimeSlotRepository.query(
                Criteria.where("MallID").is(mallId).and("TicketId").is(t.getId()).and("Status").is(1)
            );
            List<NJGHReservationConfigDto.TimeSlotItem> slotItems = new ArrayList<>();
            if (timeSlots != null) {
                timeSlots.sort(Comparator.comparingInt(s -> s.getSortWeight() != null ? s.getSortWeight() : 0));
                for (NJGHReservationTimeSlot s : timeSlots) {
                    NJGHReservationConfigDto.TimeSlotItem si = new NJGHReservationConfigDto.TimeSlotItem();
                    si.setId(s.getId());
                    si.setStartTime(s.getStartTime());
                    si.setEndTime(s.getEndTime());
                    si.setLimitType(s.getLimitType());
                    si.setMaxCapacity(s.getMaxCapacity());
                    si.setBookedCount(null);
                    si.setOpenDays(s.getOpenDays());
                    si.setSortWeight(s.getSortWeight());
                    slotItems.add(si);
                }
            }
            ti.setTimeSlots(slotItems);
            ticketItems.add(ti);
        }
        return ticketItems;
    }

    // endregion

    // region 时段剩余票查询

    /**
     * 按票种 + 预约日期查询各时段及当日剩余票（C端）
     *
     * - 仅返回启用状态且当日开放（OpenDays 命中）的时段
     * - 限量时段：remainCount = maxCapacity - 当日已预约数（下限 0）
     * - 不限量时段：remainCount = null（表示不限）
     */
    public List<TimeSlotStockDto> getTimeSlotStock(GetTimeSlotStockRequest request) {
        long mallId = request.getMallID();
        List<TimeSlotStockDto> result = new ArrayList<>();
        if (request.getTicketId() == null || request.getReserveDate() == null || request.getReserveDate().isEmpty()) {
            return result;
        }

        // 计算预约日期对应星期（1=周一…7=周日），用于 OpenDays 过滤
        Integer weekDay = parseWeekDay(request.getReserveDate());

        List<NJGHReservationTimeSlot> timeSlots = reservationTimeSlotRepository.query(
            Criteria.where("MallID").is(mallId).and("TicketId").is(request.getTicketId()).and("Status").is(1)
        );
        if (timeSlots == null) {
            return result;
        }
        timeSlots.sort(Comparator.comparingInt(s -> s.getSortWeight() != null ? s.getSortWeight() : 0));

        for (NJGHReservationTimeSlot s : timeSlots) {
            // 开放日过滤：OpenDays 为空表示全周开放
            if (!isOpenOnDay(s.getOpenDays(), weekDay)) {
                continue;
            }

            TimeSlotStockDto item = new TimeSlotStockDto();
            item.setSlotId(s.getId());
            item.setStartTime(s.getStartTime());
            item.setEndTime(s.getEndTime());
            item.setLimitType(s.getLimitType());
            item.setMaxCapacity(s.getMaxCapacity());

            // 查询当日库存占用
            NJGHReservationDailyStock stock = reservationDailyStockRepository
                .queryBySlotAndDate(s.getId(), request.getReserveDate());
            int booked = (stock != null && stock.getBookedCount() != null) ? stock.getBookedCount() : 0;
            item.setBookedCount(booked);

            if (s.getLimitType() != null && s.getLimitType() == 1 && s.getMaxCapacity() != null) {
                int remain = s.getMaxCapacity() - booked;
                item.setRemainCount(Math.max(remain, 0));
            } else {
                // 不限量
                item.setRemainCount(null);
            }
            result.add(item);
        }
        return result;
    }

    /**
     * 解析日期（yyyy-MM-dd）对应星期几：1=周一…7=周日；解析失败返回 null
     */
    private Integer parseWeekDay(String reserveDate) {
        try {
            java.time.LocalDate date = java.time.LocalDate.parse(reserveDate);
            return date.getDayOfWeek().getValue();
        } catch (Exception e) {
            return null;
        }
    }

    /**
     * 判断某时段在指定星期是否开放。
     * OpenDays 为空/null 表示全周开放；weekDay 为 null 时不做过滤（返回 true）。
     */
    private boolean isOpenOnDay(String openDays, Integer weekDay) {
        if (openDays == null || openDays.trim().isEmpty() || weekDay == null) {
            return true;
        }
        for (String d : openDays.split(",")) {
            if (d.trim().equals(String.valueOf(weekDay))) {
                return true;
            }
        }
        return false;
    }

    // endregion
}