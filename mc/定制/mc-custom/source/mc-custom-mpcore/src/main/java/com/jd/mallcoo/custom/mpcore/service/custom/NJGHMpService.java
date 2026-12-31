package com.jd.mallcoo.custom.mpcore.service.custom;

import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.common.utils.AdviceConvert;
import com.jd.mallcoo.custom.common.utils.JsonUtil;
import com.jd.mallcoo.custom.contract.dto.njgh.NJGHReservationSubOrderCodeDto;
import com.jd.mallcoo.custom.contract.dto.njgh.NJGHReservationSubOrderDto;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.dto.njgh.*;
import com.jd.mallcoo.custom.mp.contract.request.njgh.*;
import com.jd.mallcoo.custom.mpcore.repository.mongo.common.CustomComponentRepository;
import com.jd.mallcoo.custom.mpcore.repository.mongo.njgh.*;
import com.jd.mallcoo.custom.mpcore.service.ServiceBase;
import com.jd.mallcoo.custom.pojo.mongo.common.CustomComponent;
import com.jd.mallcoo.custom.pojo.mongo.custom.njgh.*;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Service;

import java.time.LocalDate;
import java.util.*;
import java.util.stream.Collectors;

/**
 * 南京光环来宾楼 - B端 Service
 *
 * @author liuxiaoqing45
 */
@Service
public class NJGHMpService extends ServiceBase {

    private static final String COMPONENT_CODE = "NJGH_visitor_building_home";

    @Autowired
    private CustomComponentRepository componentRepository;

    @Autowired
    private NJGHMuralSpaceConfigRepository muralSpaceConfigRepository;

    @Autowired
    private NJGHReservationColumnRepository reservationColumnRepository;

    @Autowired
    private NJGHReservationTicketRepository reservationTicketRepository;

    @Autowired
    private NJGHReservationTimeSlotRepository reservationTimeSlotRepository;

    @Autowired
    private NJGHReservationPageConfigRepository reservationPageConfigRepository;

    @Autowired
    private NJGHReservationOrderRepository reservationOrderRepository;

    @Autowired
    private NJGHTicketVerificationLogRepository ticketVerificationLogRepository;

    @Autowired
    private NJGHAudioGuideConfigRepository audioGuideConfigRepository;

    @Autowired
    private NJGHReservationSubOrderRepository reservationSubOrderRepository;

    @Autowired
    private NJGHReservationSubOrderCodeRepository reservationSubOrderCodeRepository;

    // region 首页配置

    /**
     * 获取首页配置（返回原始 JSON 字符串）
     */
    public String getHomePageConfig(BaseMallIDRequest request) {
        var result = componentRepository.getComponent(request.getMallID(), COMPONENT_CODE);
        if (result == null) {
            return "";
        }
        return result.getComponentContent();
    }

    /**
     * 保存/更新首页配置
     */
    public Boolean saveHomePageConfig(SaveNJGHHomePageConfigRequest request) {
        // 将 DTO 字段序列化为 JSON 存入 ComponentContent
        NJGHHomePageConfigDto dto = new NJGHHomePageConfigDto();
        dto.setBgImageUrl(request.getBgImageUrl());
        if (request.getNavButtons() != null) {
            var navButtons = request.getNavButtons().stream().map(nb -> {
                NJGHHomePageConfigDto.NavButton btn = new NJGHHomePageConfigDto.NavButton();
                btn.setName(nb.getName());
                btn.setIcon(nb.getIcon());
                btn.setUrl(nb.getUrl());
                return btn;
            }).collect(java.util.stream.Collectors.toList());
            dto.setNavButtons(navButtons);
        }
        String content = JsonUtil.obj2String(dto);

        CustomComponent component = new CustomComponent();
        component.setMallid(request.getMallID());
        component.setComponentCode(COMPONENT_CODE);
        component.setComponentContent(content);
        defaualVal(component);

        if (componentRepository.existsByCode(request.getMallID(), COMPONENT_CODE)) {
            component = componentRepository.updateComponent(component);
            if (component == null) {
                throw new BizException("操作失败");
            }
        } else {
            component = componentRepository.saveEntity(component);
            if (component.getId() <= 0) {
                throw new BizException("操作失败");
            }
        }
        return true;
    }

    // endregion

    // region 壁画空间配置（多展区模型）

    /**
     * 获取壁画空间展区列表（按 id 升序，即插入顺序）
     * <p>
     * 从「单文档全局配置」升级为「多展区管理」，每个 NJGHMuralSpaceConfig 文档对应一个展区。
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
     * 获取壁画空间展区详情
     */
    public NJGHMuralSpaceConfigDto getMuralSpaceDetail(DeleteNJGHMuralSpaceSceneRequest request) {
        if (request.getId() == null || request.getId() <= 0) {
            throw new BizException("展区 ID 不能为空");
        }
        NJGHMuralSpaceConfig entity = muralSpaceConfigRepository.queryById(request.getId());
        if (entity == null || !entity.getMallid().equals(request.getMallID())) {
            throw new BizException("展区不存在");
        }
        return toMuralSpaceDto(entity);
    }

    /**
     * 新增或更新壁画空间展区
     */
    public Boolean saveMuralSpaceScene(SaveNJGHMuralSpaceSceneRequest request) {
        if (StringUtils.isBlank(request.getName())) {
            throw new BizException("展区名称必填");
        }
        if (request.getDisplayType() == null
                || (request.getDisplayType() != 1 && request.getDisplayType() != 2)) {
            throw new BizException("展示类型非法（1=富文本，2=图文列表）");
        }
        if (request.getDisplayType() == 1 && StringUtils.isBlank(request.getRichTextContent())) {
            throw new BizException("富文本内容必填");
        }
        if (request.getDisplayType() == 2
                && (request.getImageItems() == null || request.getImageItems().isEmpty())) {
            throw new BizException("图文条目必填");
        }

        NJGHMuralSpaceConfig entity;
        if (request.getId() != null && request.getId() > 0) {
            NJGHMuralSpaceConfig existing = muralSpaceConfigRepository.queryById(request.getId());
            if (existing == null || !existing.getMallid().equals(request.getMallID())) {
                throw new BizException("展区不存在");
            }
            // queryById 返回普通对象(无CGLIB代理)，setter不会填充changeMap，
            // 导致 saveEntity→updateById→createUpdate 返回null，更新不生效。
            // 使用 CreateEntity(true) 创建CGLIB代理副本，使setter变更可被追踪。
            entity = existing.CreateEntity(true);
        } else {
            entity = new NJGHMuralSpaceConfig();
            entity.setMallid(request.getMallID());
        }
        entity.setName(request.getName());
        entity.setDisplayType(request.getDisplayType());
        entity.setRichTextContent(request.getRichTextContent());
        if (request.getImageItems() != null) {
            List<NJGHMuralSpaceConfig.ImageItem> items = new ArrayList<>();
            for (SaveNJGHMuralSpaceSceneRequest.ImageItem it : request.getImageItems()) {
                   NJGHMuralSpaceConfig.ImageItem e = new NJGHMuralSpaceConfig.ImageItem();
                e.setImageUrl(it.getImageUrl());
                e.setTitle(it.getTitle());
                e.setSubtitle(it.getSubtitle());
                items.add(e);
            }
            entity.setImageItems(items);
        } else {
            entity.setImageItems(null);
        }
        muralSpaceConfigRepository.saveEntity(entity);
        return true;
    }

    /**
     * 删除壁画空间展区
     */
    public Boolean deleteMuralSpaceScene(DeleteNJGHMuralSpaceSceneRequest request) {
        if (request.getId() == null || request.getId() <= 0) {
            throw new BizException("展区 ID 不能为空");
        }
        NJGHMuralSpaceConfig entity = muralSpaceConfigRepository.queryById(request.getId());
        if (entity == null || !entity.getMallid().equals(request.getMallID())) {
            throw new BizException("展区不存在");
        }
        muralSpaceConfigRepository.delById(request.getId());
        return true;
    }

    /**
     * 实体 → DTO 转换
     */
    private NJGHMuralSpaceConfigDto toMuralSpaceDto(NJGHMuralSpaceConfig entity) {
        NJGHMuralSpaceConfigDto dto = new NJGHMuralSpaceConfigDto();
        dto.setId(entity.getId());
        dto.setName(entity.getName());
        dto.setDisplayType(entity.getDisplayType());
        dto.setRichTextContent(entity.getRichTextContent());
        if (entity.getImageItems() != null) {
            List<NJGHMuralSpaceConfigDto.ImageItem> items = new ArrayList<>();
            for (NJGHMuralSpaceConfig.ImageItem it : entity.getImageItems()) {
                NJGHMuralSpaceConfigDto.ImageItem d = new NJGHMuralSpaceConfigDto.ImageItem();
                d.setImageUrl(it.getImageUrl());
                d.setTitle(it.getTitle());
                d.setSubtitle(it.getSubtitle());
                items.add(d);
            }
            dto.setImageItems(items);
        }
        return dto;
    }

    // endregion

    // region 壁画空间配置（旧单文档模型，@Deprecated 保留兼容）

    /**
     * @deprecated 已升级为多展区模型，请使用 {@link #getMuralSpaceList(BaseMallIDRequest)}
     */
    @Deprecated
    public NJGHMuralSpaceConfigDto getMuralSpaceConfig(BaseMallIDRequest request) {
        List<NJGHMuralSpaceConfigDto> list = getMuralSpaceList(request);
       return list.isEmpty() ? new NJGHMuralSpaceConfigDto() : list.get(0);
    }

    /**
     * @deprecated 已升级为多展区模型，切换类型改由 {@link #saveMuralSpaceScene(SaveNJGHMuralSpaceSceneRequest)} 中的 displayType 决定
     */
    @Deprecated
    public Boolean switchMuralSpaceDisplayType(SwitchMuralSpaceDisplayTypeRequest request) {
        throw new BizException("接口已废弃，请使用新的展区保存接口 SaveMuralSpaceScene");
    }

    /**
     * @deprecated 已升级为多展区模型，请使用 {@link #saveMuralSpaceScene(SaveNJGHMuralSpaceSceneRequest)}
     */
    @Deprecated
    public Boolean saveMuralSpaceRichText(SaveMuralSpaceRichTextRequest request) {
        throw new BizException("接口已废弃，请使用新的展区保存接口 SaveMuralSpaceScene");
    }

    /**
     * @deprecated 已升级为多展区模型，请使用 {@link #saveMuralSpaceScene(SaveNJGHMuralSpaceSceneRequest)}
     */
    @Deprecated
    public Boolean saveMuralSpaceImageItems(SaveMuralSpaceImageItemsRequest request) {
        throw new BizException("接口已废弃，请使用新的展区保存接口 SaveMuralSpaceScene");
    }

    // endregion

    // region 参观预约配置

    /**
     * 获取参观预约完整配置（栏目 + 票种 + 时间段）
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
            pageDto.setStatus(pageConfig.getStatus());
            dto.setPageConfig(pageDto);
        }

        // 查询栏目
        List<NJGHReservationColumn> columns = reservationColumnRepository.queryByMallId(mallId);
        if (columns == null) {
            columns = new ArrayList<>();
        }
        // 按排序权重排序，相同时按 id 升序（保证创建顺序：自主游览在前、金牌讲解在后）
        columns.sort(Comparator.comparingInt((NJGHReservationColumn c) -> c.getSortWeight() != null ? c.getSortWeight() : 0).thenComparingLong(NJGHReservationColumn::getId));

        List<NJGHReservationConfigDto.ColumnItem> columnItems = new ArrayList<>();

        // 栏目名称缺省时按索引回填默认名：栏目1=自主游览，栏目2=金牌讲解
        String[] queryDefaultColumnNames = {"自主游览", "金牌讲解"};
        int colIndex = 0;
        for (NJGHReservationColumn col : columns) {
            NJGHReservationConfigDto.ColumnItem item = new NJGHReservationConfigDto.ColumnItem();
            item.setId(col.getId());
            String columnName = col.getColumnName();
            if (StringUtils.isBlank(columnName) && colIndex < queryDefaultColumnNames.length) {
                columnName = queryDefaultColumnNames[colIndex];
            }
            item.setColumnName(columnName);
            colIndex++;
            item.setImageUrl(col.getImageUrl());
            item.setVisitNotice(col.getVisitNotice());
            item.setSortWeight(col.getSortWeight());
            item.setStatus(col.getStatus());

            // 查询该栏目下的票种
            List<NJGHReservationTicket> tickets = reservationTicketRepository.query(
                Criteria.where("MallID").is(mallId).and("ColumnId").is(col.getId())
            );
            System.out.println("[NJGH-DEBUG] getReservationConfig: col.getId=" + col.getId() + ", tickets.size=" + (tickets != null ? tickets.size() : "null"));
            List<NJGHReservationConfigDto.TicketItem> ticketItems = new ArrayList<>();
            if (tickets != null) {
                tickets.sort(Comparator.comparingInt(t -> t.getSortWeight() != null ? t.getSortWeight() : 0));
                for (NJGHReservationTicket t : tickets) {
                    NJGHReservationConfigDto.TicketItem ti = new NJGHReservationConfigDto.TicketItem();
                    ti.setId(t.getId());
                    ti.setColumnId(t.getColumnId());
                    ti.setTicketName(t.getTicketName());
                    ti.setPersonCount(t.getPersonCount());
                    ti.setPriceType(t.getPriceType());
                    ti.setPrice(t.getPrice());
                    ti.setServiceContent(t.getServiceContent());
                    ti.setIconUrl(t.getIconUrl());
                    ti.setSortWeight(t.getSortWeight());
                    ti.setStatus(t.getStatus());

                    // 查询该票种下的时间段
                    List<NJGHReservationTimeSlot> timeSlots = reservationTimeSlotRepository.query(
                        Criteria.where("MallID").is(mallId).and("TicketId").is(t.getId())
                    );
                    List<NJGHReservationConfigDto.TimeSlotItem> slotItems = new ArrayList<>();
                    if (timeSlots != null) {
                        timeSlots.sort(Comparator.comparingInt(s -> s.getSortWeight() != null ? s.getSortWeight() : 0));
                        for (NJGHReservationTimeSlot s : timeSlots) {
                            NJGHReservationConfigDto.TimeSlotItem si = new NJGHReservationConfigDto.TimeSlotItem();
                            si.setId(s.getId());
                            si.setTicketId(s.getTicketId());
                            si.setStartTime(s.getStartTime());
                            si.setEndTime(s.getEndTime());
                            si.setLimitType(s.getLimitType());
                            si.setMaxCapacity(s.getMaxCapacity());
                            si.setBookedCount(s.getBookedCount());
                            si.setOpenDays(s.getOpenDays());
                            si.setSortWeight(s.getSortWeight());
                            si.setStatus(s.getStatus());
                            slotItems.add(si);
                        }
                    }
                    ti.setTimeSlots(slotItems);

                    ticketItems.add(ti);
                }
            }
            item.setTickets(ticketItems);

            columnItems.add(item);
        }
        dto.setColumns(columnItems);
        return dto;
    }

    /**
     * 保存/更新栏目（最多2个限制校验）
     */
    public Boolean saveReservationColumn(SaveReservationColumnRequest request) {
        long mallId = request.getMallID();
        // 校验：新增时，最多2个栏目
        if (request.getId() == null || request.getId() <= 0) {
            long count = reservationColumnRepository.count(
                Criteria.where("MallID").is(mallId)
            );
            if (count >= 2) {
                throw new BizException("最多只能配置2个栏目");
            }
        }

        NJGHReservationColumn entity;
        if (request.getId() != null && request.getId() > 0) {
            NJGHReservationColumn existing = reservationColumnRepository.queryById(request.getId());
            if (existing == null) {
                throw new BizException("栏目不存在");
            }
            // queryById 返回普通对象(无CGLIB代理)，需用CreateEntity(true)创建代理副本以追踪变更
            entity = existing.CreateEntity(true);
        } else {
            entity = new NJGHReservationColumn();
            entity.setMallid(mallId);
        }

        entity.setColumnName(request.getColumnName());
        entity.setImageUrl(request.getImageUrl());
        entity.setVisitNotice(request.getVisitNotice());
        entity.setSortWeight(request.getSortWeight() != null ? request.getSortWeight() : 0);
        entity.setStatus(request.getStatus() != null ? request.getStatus() : 1);

        reservationColumnRepository.saveEntity(entity);
        return true;
    }

    /**
     * 删除栏目（级联删除票种及其时间段）
     */
    public Boolean deleteReservationColumn(DeleteReservationColumnRequest request) {
        long mallId = request.getMallID();
        Long columnId = request.getId();

        // 软删除栏目
        reservationColumnRepository.delById(columnId);

        // 软删除该栏目下的票种及其时间段
        List<NJGHReservationTicket> tickets = reservationTicketRepository.query(
            Criteria.where("MallID").is(mallId).and("ColumnId").is(columnId)
        );
        if (tickets != null) {
            for (NJGHReservationTicket t : tickets) {
                // 软删除该票种下的时间段
                List<NJGHReservationTimeSlot> slots = reservationTimeSlotRepository.query(
                    Criteria.where("MallID").is(mallId).and("TicketId").is(t.getId())
                );
                if (slots != null) {
                    for (NJGHReservationTimeSlot s : slots) {
                        reservationTimeSlotRepository.delById(s.getId());
                    }
                }
                // 软删除票种
                reservationTicketRepository.delById(t.getId());
            }
        }

        return true;
    }

    /**
     * 保存/更新票种
     */
    public Boolean saveReservationTicket(SaveReservationTicketRequest request) {
        // 校验：收费时价格必填
        if (request.getPriceType() != null && request.getPriceType() == 1) {
            if (request.getPrice() == null || request.getPrice().compareTo(java.math.BigDecimal.ZERO) <= 0) {
                throw new BizException("收费票种价格必须大于0");
            }
        }

        NJGHReservationTicket entity;
        if (request.getId() != null && request.getId() > 0) {
            NJGHReservationTicket existing = reservationTicketRepository.queryById(request.getId());
            if (existing == null) {
                throw new BizException("票种不存在");
            }
            // queryById 返回普通对象(无CGLIB代理)，需用CreateEntity(true)创建代理副本以追踪变更
            entity = existing.CreateEntity(true);
        } else {
            entity = new NJGHReservationTicket();
            entity.setMallid(request.getMallID());
        }

        entity.setColumnId(request.getColumnId());
        entity.setTicketName(request.getTicketName());
        entity.setPersonCount(request.getPersonCount());
        entity.setPriceType(request.getPriceType());
        entity.setPrice(request.getPrice());
        entity.setServiceContent(request.getServiceContent());
        entity.setIconUrl(request.getIconUrl());
        entity.setSortWeight(request.getSortWeight() != null ? request.getSortWeight() : 0);
        entity.setStatus(request.getStatus() != null ? request.getStatus() : 1);

        reservationTicketRepository.saveEntity(entity);
        return true;
    }

    /**
     * 删除票种（级联删除其时间段）
     */
    public Boolean deleteReservationTicket(DeleteReservationTicketRequest request) {
        long mallId = request.getMallID();
        Long ticketId = request.getId();

        // 软删除该票种下的时间段
        List<NJGHReservationTimeSlot> slots = reservationTimeSlotRepository.query(
            Criteria.where("MallID").is(mallId).and("TicketId").is(ticketId)
        );
        if (slots != null) {
            for (NJGHReservationTimeSlot s : slots) {
                reservationTimeSlotRepository.delById(s.getId());
            }
        }

        // 软删除票种
        reservationTicketRepository.delById(ticketId);
        return true;
    }

    /**
     * 保存/更新时间段（人数限制必填校验）
     */
    public Boolean saveReservationTimeSlot(SaveReservationTimeSlotRequest request) {
        // 校验：勾选人数限制但未填写上限数量
        if (request.getLimitType() != null && request.getLimitType() == 1) {
            if (request.getMaxCapacity() == null || request.getMaxCapacity() <= 0) {
                throw new BizException("人数上限为必填项，且必须大于0");
            }
        }

        // 校验 openDays 格式（逗号分隔1-7）
        validateOpenDays(request.getOpenDays());

        NJGHReservationTimeSlot entity;
        if (request.getId() != null && request.getId() > 0) {
            NJGHReservationTimeSlot existing = reservationTimeSlotRepository.queryById(request.getId());
            if (existing == null) {
                throw new BizException("时间段不存在");
            }
            // queryById 返回普通对象(无CGLIB代理)，需用CreateEntity(true)创建代理副本以追踪变更
            entity = existing.CreateEntity(true);
        } else {
            entity = new NJGHReservationTimeSlot();
            entity.setMallid(request.getMallID());
        }

        entity.setTicketId(request.getTicketId());
        entity.setStartTime(request.getStartTime());
        entity.setEndTime(request.getEndTime());
        entity.setLimitType(request.getLimitType());
        entity.setMaxCapacity(request.getMaxCapacity());
        entity.setOpenDays(request.getOpenDays());
        entity.setSortWeight(request.getSortWeight() != null ? request.getSortWeight() : 0);
        entity.setStatus(request.getStatus() != null ? request.getStatus() : 1);

        reservationTimeSlotRepository.saveEntity(entity);
        return true;
    }

    /**
     * 校验开放日期格式：逗号分隔的 1-7 数字（1=周一...7=周日），允许为空（表全周开放）
     */
    private void validateOpenDays(String openDays) {
        if (StringUtils.isBlank(openDays)) {
            return;
        }
        if (!openDays.matches("^[1-7](,[1-7])*$")) {
            throw new BizException("开放日期格式错误，应为逗号分隔的1-7数字（1=周一...7=周日）");
        }
    }

    /**
     * 删除时间段
     */
    public Boolean deleteReservationTimeSlot(DeleteReservationTimeSlotRequest request) {
        reservationTimeSlotRepository.delById(request.getId());
        return true;
    }

    /**
     * 参观预约整页配置批量保存（页面级 upsert + 栏目/票种/时间段按 id 增改、差集软删）
     *
     * 约定：新增传 id=0 或不传 id；请求中未出现的既有 id 执行软删
     */
    public Boolean saveReservationPageConfig(SaveReservationPageConfigRequest request) {
        long mallId = request.getMallID();

        // 1. 页面级配置 upsert（单文档）
        NJGHReservationPageConfig pageConfig = upsertPageConfig(mallId, request);
        savePageConfigChildren(pageConfig, mallId, request);

        return true;
    }

    /**
     * 页面级配置：queryOneByMallId 判存在 → 存在则走 CreateEntity(true) 增量更新，不存在则新建
     */
    private NJGHReservationPageConfig upsertPageConfig(long mallId, SaveReservationPageConfigRequest request) {
        NJGHReservationPageConfig existing = reservationPageConfigRepository.queryOneByMallId(mallId);
        NJGHReservationPageConfig entity;
        if (existing != null) {
            entity = existing.CreateEntity(true);
        } else {
            entity = new NJGHReservationPageConfig();
            entity.setMallid(mallId);
        }
        entity.setPageName(request.getPageName());
        entity.setBannerUrls(request.getBannerUrls());
        entity.setVisitNotice(request.getVisitNotice());
        entity.setPurchaseNotice(request.getPurchaseNotice());
        entity.setStatus(request.getStatus() != null ? request.getStatus() : 1);
        reservationPageConfigRepository.saveEntity(entity);
        return entity;
    }

    /**
     * 栏目 + 票种 + 时间段：按 id 分流增/改，请求中未出现的既有 id 差集软删
     */
    private void savePageConfigChildren(NJGHReservationPageConfig pageConfig, long mallId, SaveReservationPageConfigRequest request) {
        List<SaveReservationPageConfigRequest.ColumnItem> columnsReq = request.getColumns() != null ? request.getColumns() : new ArrayList<>();

        // 栏目名称缺省时填默认名：栏目1=自主游览，栏目2=金牌讲解
        String[] defaultColumnNames = {"自主游览", "金牌讲解"};
        for (int i = 0; i < columnsReq.size() && i < defaultColumnNames.length; i++) {
            SaveReservationPageConfigRequest.ColumnItem colReq = columnsReq.get(i);
            if (StringUtils.isBlank(colReq.getColumnName())) {
                colReq.setColumnName(defaultColumnNames[i]);
            }
        }

        // 2. 栏目层：按 id 分流 + 差集软删
        List<NJGHReservationColumn> existingColumns = reservationColumnRepository.queryByMallId(mallId);
        Map<Long, SaveReservationPageConfigRequest.ColumnItem> columnReqMap = new HashMap<>();
        List<SaveReservationPageConfigRequest.ColumnItem> newColumns = new ArrayList<>();
        // 记录请求中出现的所有栏目 ID（含已有+新增后的），用于差集软删判断
        Set<Long> requestedColumnIds = new HashSet<>();
        for (SaveReservationPageConfigRequest.ColumnItem colReq : columnsReq) {
            if (colReq.getId() != null && colReq.getId() > 0) {
                columnReqMap.put(colReq.getId(), colReq);
                requestedColumnIds.add(colReq.getId());
            } else {
                newColumns.add(colReq);
            }
        }

        // 更新已有栏目
        if (existingColumns != null) {
            for (NJGHReservationColumn col : existingColumns) {
                SaveReservationPageConfigRequest.ColumnItem colReq = columnReqMap.get(col.getId());
                if (colReq != null) {
                    upsertColumn(col, mallId, colReq);
                }
            }
        }
        // 新增栏目（捕获返回的 ID 回填到 colReq，供后续票种保存时关联 columnId）
        for (SaveReservationPageConfigRequest.ColumnItem colReq : newColumns) {
            NJGHReservationColumn newCol = new NJGHReservationColumn();
            newCol.setMallid(mallId);
            newCol.setColumnName(colReq.getColumnName());
            newCol.setImageUrl(colReq.getImageUrl());
            newCol.setVisitNotice(colReq.getVisitNotice());
            newCol.setSortWeight(colReq.getSortWeight() != null ? colReq.getSortWeight() : 0);
            newCol.setStatus(colReq.getStatus() != null ? colReq.getStatus() : 1);
            NJGHReservationColumn savedCol = reservationColumnRepository.saveEntity(newCol);
            colReq.setId(savedCol.getId());
            requestedColumnIds.add(savedCol.getId());
        }

        // 差集软删：请求中未出现的既有栏目（用 requestedColumnIds 而非已清空的 columnReqMap）
        Set<Long> columnIdsToDelete = existingColumns != null ? new HashSet<>(existingColumns.stream().map(NJGHReservationColumn::getId).collect(Collectors.toSet())) : new HashSet<>();
        columnIdsToDelete.removeAll(requestedColumnIds);
        for (Long colId : columnIdsToDelete) {
            reservationColumnRepository.delById(colId);
        }

        // 3. 票种层 + 时间段层（合并处理：先保存票种获取ID，再保存其下的时间段）
        List<NJGHReservationTicket> existingTickets = reservationTicketRepository.queryByMallId(mallId);
        Map<Long, NJGHReservationTicket> existingTicketMap = existingTickets != null ? new HashMap<>(
                existingTickets.stream().collect(Collectors.toMap(NJGHReservationTicket::getId, t -> t))) : new HashMap<>();
        Set<Long> ticketIdsToDelete = new HashSet<>(existingTicketMap.keySet());

        // 时间段差集软删准备
        List<NJGHReservationTimeSlot> existingTimeSlots = reservationTimeSlotRepository.queryByMallId(mallId);
        Map<Long, NJGHReservationTimeSlot> existingSlotMap = existingTimeSlots != null ? new HashMap<>(
                existingTimeSlots.stream().collect(Collectors.toMap(NJGHReservationTimeSlot::getId, s -> s))) : new HashMap<>();
        Set<Long> slotIdsToDelete = new HashSet<>(existingSlotMap.keySet());

        for (SaveReservationPageConfigRequest.ColumnItem colReq : columnsReq) {
            System.out.println("[NJGH-DEBUG] colReq.getId=" + colReq.getId() + ", columnName=" + colReq.getColumnName());
            if (colReq.getTickets() == null) continue;
            for (SaveReservationPageConfigRequest.TicketItem ticketReq : colReq.getTickets()) {
                Long ticketId = ticketReq.getId();
                NJGHReservationTicket savedTicket;
                if (ticketId != null && ticketId > 0 && existingTicketMap.containsKey(ticketId)) {
                    // 更新已有票种
                    NJGHReservationTicket ticket = existingTicketMap.get(ticketId).CreateEntity(true);
                    ticket.setTicketName(ticketReq.getTicketName());
                    ticket.setPersonCount(ticketReq.getPersonCount());
                    ticket.setPriceType(ticketReq.getPriceType());
                    ticket.setPrice(ticketReq.getPrice());
                    ticket.setServiceContent(ticketReq.getServiceContent());
                    ticket.setIconUrl(ticketReq.getIconUrl());
                    ticket.setSortWeight(ticketReq.getSortWeight() != null ? ticketReq.getSortWeight() : 0);
                    ticket.setStatus(ticketReq.getStatus() != null ? ticketReq.getStatus() : 1);
                    savedTicket = reservationTicketRepository.saveEntity(ticket);
                    ticketIdsToDelete.remove(ticketId);
                } else {
                    // 新增票种
                    NJGHReservationTicket ticket = new NJGHReservationTicket();
                    ticket.setMallid(mallId);
                    ticket.setColumnId(colReq.getId());
                    ticket.setTicketName(ticketReq.getTicketName());
                    ticket.setPersonCount(ticketReq.getPersonCount());
                    ticket.setPriceType(ticketReq.getPriceType());
                    ticket.setPrice(ticketReq.getPrice());
                    ticket.setServiceContent(ticketReq.getServiceContent());
                    ticket.setIconUrl(ticketReq.getIconUrl());
                    ticket.setSortWeight(ticketReq.getSortWeight() != null ? ticketReq.getSortWeight() : 0);
                    ticket.setStatus(ticketReq.getStatus() != null ? ticketReq.getStatus() : 1);
                    savedTicket = reservationTicketRepository.saveEntity(ticket);
                    System.out.println("[NJGH-DEBUG] new ticket saved: id=" + savedTicket.getId() + ", columnId=" + ticket.getColumnId() + ", ticketName=" + ticket.getTicketName());
                }

                // 保存该票种下的时间段
                if (ticketReq.getTimeSlots() == null) continue;
                Long effectiveTicketId = savedTicket.getId();
                for (SaveReservationPageConfigRequest.TimeSlotItem slotReq : ticketReq.getTimeSlots()) {
                    // 开放日期格式校验
                    validateOpenDays(slotReq.getOpenDays());
                    Long slotId = slotReq.getId();
                    if (slotId != null && slotId > 0 && existingSlotMap.containsKey(slotId)) {
                        // 更新已有时间段
                        NJGHReservationTimeSlot slot = existingSlotMap.get(slotId).CreateEntity(true);
                        slot.setTicketId(effectiveTicketId);
                        slot.setStartTime(slotReq.getStartTime());
                        slot.setEndTime(slotReq.getEndTime());
                        slot.setLimitType(slotReq.getLimitType());
                        slot.setMaxCapacity(slotReq.getMaxCapacity());
                        slot.setOpenDays(slotReq.getOpenDays());
                        slot.setSortWeight(slotReq.getSortWeight() != null ? slotReq.getSortWeight() : 0);
                        slot.setStatus(slotReq.getStatus() != null ? slotReq.getStatus() : 1);
                        reservationTimeSlotRepository.saveEntity(slot);
                        slotIdsToDelete.remove(slotId);
                    } else {
                        // 新增时间段
                        NJGHReservationTimeSlot slot = new NJGHReservationTimeSlot();
                        slot.setMallid(mallId);
                        slot.setTicketId(effectiveTicketId);
                        slot.setStartTime(slotReq.getStartTime());
                        slot.setEndTime(slotReq.getEndTime());
                        slot.setLimitType(slotReq.getLimitType());
                        slot.setMaxCapacity(slotReq.getMaxCapacity());
                        slot.setOpenDays(slotReq.getOpenDays());
                        slot.setSortWeight(slotReq.getSortWeight() != null ? slotReq.getSortWeight() : 0);
                        slot.setStatus(slotReq.getStatus() != null ? slotReq.getStatus() : 1);
                        reservationTimeSlotRepository.saveEntity(slot);
                    }
                }
            }
        }
        // 差集软删：请求中未出现的既有票种
        for (Long id : ticketIdsToDelete) {
            reservationTicketRepository.delById(id);
        }
        // 差集软删：请求中未出现的既有时间段
        for (Long slotId : slotIdsToDelete) {
            reservationTimeSlotRepository.delById(slotId);
        }
    }

    /**
     * 更新已有栏目（queryById + CreateEntity(true) 增量更新）
     */
    private void upsertColumn(NJGHReservationColumn existing, long mallId, SaveReservationPageConfigRequest.ColumnItem colReq) {
        NJGHReservationColumn entity = existing.CreateEntity(true);
        entity.setColumnName(colReq.getColumnName());
        entity.setImageUrl(colReq.getImageUrl());
        entity.setVisitNotice(colReq.getVisitNotice());
        entity.setSortWeight(colReq.getSortWeight() != null ? colReq.getSortWeight() : 0);
        entity.setStatus(colReq.getStatus() != null ? colReq.getStatus() : 1);
        reservationColumnRepository.saveEntity(entity);
    }

    // endregion

    // region 预约订单

    /**
     * 获取预约订单列表（B端，多维筛选 + 分页 + 联表装配）
     */
    public Pager<NJGHReservationOrderListDto> getReservationOrderList(GetReservationOrderListRequest request) {
        long mallId = request.getMallID();
        int pageIndex = request.getPageIndex() != null && request.getPageIndex() > 0 ? request.getPageIndex() : 1;
        int pageSize = request.getPageSize() != null && request.getPageSize() > 0 ? request.getPageSize() : 20;

        // 动态组装查询条件（B端不展示待支付和取消支付的订单）
        Criteria criteria = Criteria.where("MallID").is(mallId)
                .and("OrderStatus").nin(1, 9);
        if (StringUtils.isNotBlank(request.getOrderNo())) {
            criteria = criteria.and("OrderNo").is(request.getOrderNo());
        }
        if (request.getOrderStatus() != null) {
            criteria = criteria.and("OrderStatus").is(request.getOrderStatus());
        }
        if (StringUtils.isNotBlank(request.getReserveDateStart()) && StringUtils.isNotBlank(request.getReserveDateEnd())) {
            String reserveDateEndPlusOne = LocalDate.parse(request.getReserveDateEnd()).plusDays(1).toString();
            criteria = criteria.and("ReserveDate").gte(request.getReserveDateStart()).lt(reserveDateEndPlusOne);
        } else if (StringUtils.isNotBlank(request.getReserveDateStart())) {
            criteria = criteria.and("ReserveDate").gte(request.getReserveDateStart());
        } else if (StringUtils.isNotBlank(request.getReserveDateEnd())) {
            String reserveDateEndPlusOne = LocalDate.parse(request.getReserveDateEnd()).plusDays(1).toString();
            criteria = criteria.and("ReserveDate").lt(reserveDateEndPlusOne);
        }
        if (StringUtils.isNotBlank(request.getTimeSlotText())) {
            criteria = criteria.and("TimeSlotText").is(request.getTimeSlotText());
        }
        if (StringUtils.isNotBlank(request.getMobile())) {
            criteria = criteria.and("Mobile").is(request.getMobile());
        }
        if (request.getId() != null && request.getId() > 0) {
            criteria = criteria.and("_id").is(request.getId());
        }
        if (request.getUserId() != null && request.getUserId() > 0) {
            criteria = criteria.and("UserId").is(request.getUserId());
        }
        if (StringUtils.isNotBlank(request.getColumnName())) {
            criteria = criteria.and("ColumnName").is(request.getColumnName());
        }
        if (request.getCreateTimeStart() != null && request.getCreateTimeEnd() != null) {
            criteria = criteria.and("CreateTime").gte(request.getCreateTimeStart()).lt(request.getCreateTimeEnd());
        } else if (request.getCreateTimeStart() != null) {
            criteria = criteria.and("CreateTime").gte(request.getCreateTimeStart());
        } else if (request.getCreateTimeEnd() != null) {
            criteria = criteria.and("CreateTime").lt(request.getCreateTimeEnd());
        }
        if (request.getPayTimeStart() != null && request.getPayTimeEnd() != null) {
            criteria = criteria.and("PayTime").gte(request.getPayTimeStart()).lt(request.getPayTimeEnd());
        } else if (request.getPayTimeStart() != null) {
            criteria = criteria.and("PayTime").gte(request.getPayTimeStart());
        } else if (request.getPayTimeEnd() != null) {
            criteria = criteria.and("PayTime").lt(request.getPayTimeEnd());
        }
        if (request.getRefundTimeStart() != null && request.getRefundTimeEnd() != null) {
            criteria = criteria.and("RefundTime").gte(request.getRefundTimeStart()).lt(request.getRefundTimeEnd());
        } else if (request.getRefundTimeStart() != null) {
            criteria = criteria.and("RefundTime").gte(request.getRefundTimeStart());
        } else if (request.getRefundTimeEnd() != null) {
            criteria = criteria.and("RefundTime").lt(request.getRefundTimeEnd());
        }

        // 预加载栏目/票种/时段映射，供 AdviceConvert 联表装配
        List<NJGHReservationColumn> columns = reservationColumnRepository.queryByMallId(mallId);
        Map<Long, String> columnMap = new HashMap<>();
        if (columns != null) {
            for (NJGHReservationColumn c : columns) {
                columnMap.put(c.getId(), c.getColumnName());
            }
        }
        List<NJGHReservationTicket> tickets = reservationTicketRepository.queryByMallId(mallId);
        Map<Long, String> ticketMap = new HashMap<>();
        if (tickets != null) {
            for (NJGHReservationTicket t : tickets) {
                ticketMap.put(t.getId(), t.getTicketName());
            }
        }
        List<NJGHReservationTimeSlot> timeSlots = reservationTimeSlotRepository.queryByMallId(mallId);
        Map<Long, String> slotMap = new HashMap<>();
        if (timeSlots != null) {
            for (NJGHReservationTimeSlot s : timeSlots) {
                slotMap.put(s.getId(), s.getStartTime() + "-" + s.getEndTime());
            }
        }

        return reservationOrderRepository.getPage(
                pageIndex, pageSize, criteria, NJGHReservationOrderListDto.class, "CreateTime",
                (AdviceConvert<NJGHReservationOrder, NJGHReservationOrderListDto>) (entity, dto) -> {
                    dto.setColumnName(columnMap.get(entity.getColumnId()));
                    dto.setTicketName(ticketMap.get(entity.getTicketId()));
                    dto.setTimeSlotText(slotMap.get(entity.getSlotId()));
                    dto.setOrderStatusText(getOrderStatusText(entity.getOrderStatus()));
                    dto.setPersonCount(entity.getPersonCount());
                    dto.setCreateTime(entity.getCreateTime());
                });
    }

    /**
     * 获取预约子单列表（B端，多维筛选 + 分页 + 联表装配）
     */
    public Pager<NJGHReservationSubOrderListDto> getReservationSubOrderList(GetReservationSubOrderListRequest request) {
        long mallId = request.getMallID();
        int pageIndex = request.getPageIndex() != null && request.getPageIndex() > 0 ? request.getPageIndex() : 1;
        int pageSize = request.getPageSize() != null && request.getPageSize() > 0 ? request.getPageSize() : 20;

        // 动态组装查询条件（B端不展示待支付和取消支付的子单）
        Criteria criteria = Criteria.where("MallID").is(mallId);
        // OrderStatus 条件：当用户指定了状态时直接用 is，否则排除待支付(1)和取消支付(9)
        if (request.getOrderStatus() != null) {
            criteria = criteria.and("OrderStatus").is(request.getOrderStatus());
        } else {
            criteria = criteria.and("OrderStatus").nin(1, 9);
        }
        if (StringUtils.isNotBlank(request.getOrderNo())) {
            criteria = criteria.and("OrderNo").is(request.getOrderNo());
        }
        if (StringUtils.isNotBlank(request.getReserveDateStart()) && StringUtils.isNotBlank(request.getReserveDateEnd())) {
            String reserveDateEndPlusOne = LocalDate.parse(request.getReserveDateEnd()).plusDays(1).toString();
            criteria = criteria.and("ReserveDate").gte(request.getReserveDateStart()).lt(reserveDateEndPlusOne);
        } else if (StringUtils.isNotBlank(request.getReserveDateStart())) {
            criteria = criteria.and("ReserveDate").gte(request.getReserveDateStart());
        } else if (StringUtils.isNotBlank(request.getReserveDateEnd())) {
            String reserveDateEndPlusOne = LocalDate.parse(request.getReserveDateEnd()).plusDays(1).toString();
            criteria = criteria.and("ReserveDate").lt(reserveDateEndPlusOne);
        }
        if (StringUtils.isNotBlank(request.getTimeSlotText())) {
            criteria = criteria.and("TimeSlotText").is(request.getTimeSlotText());
        }
        if (request.getUserId() != null && request.getUserId() > 0) {
            criteria = criteria.and("UserId").is(request.getUserId());
        }
        if (StringUtils.isNotBlank(request.getColumnName())) {
            criteria = criteria.and("ColumnName").is(request.getColumnName());
        }
        if (request.getId() != null && request.getId() > 0) {
            criteria = criteria.and("_id").is(request.getId());
        }
        if (request.getCreateTimeStart() != null && request.getCreateTimeEnd() != null) {
            criteria = criteria.and("CreateTime").gte(request.getCreateTimeStart()).lt(request.getCreateTimeEnd());
        } else if (request.getCreateTimeStart() != null) {
            criteria = criteria.and("CreateTime").gte(request.getCreateTimeStart());
        } else if (request.getCreateTimeEnd() != null) {
            criteria = criteria.and("CreateTime").lt(request.getCreateTimeEnd());
        }
        // 支付完成时间查询
        if (request.getPayTimeStart() != null && request.getPayTimeEnd() != null) {
            criteria = criteria.and("PayTime").gte(request.getPayTimeStart()).lt(request.getPayTimeEnd());
        } else if (request.getPayTimeStart() != null) {
            criteria = criteria.and("PayTime").gte(request.getPayTimeStart());
        } else if (request.getPayTimeEnd() != null) {
            criteria = criteria.and("PayTime").lt(request.getPayTimeEnd());
        }
        // 退款完成时间查询
        if (request.getRefundTimeStart() != null && request.getRefundTimeEnd() != null) {
            criteria = criteria.and("RefundTime").gte(request.getRefundTimeStart()).lt(request.getRefundTimeEnd());
        } else if (request.getRefundTimeStart() != null) {
            criteria = criteria.and("RefundTime").gte(request.getRefundTimeStart());
        } else if (request.getRefundTimeEnd() != null) {
            criteria = criteria.and("RefundTime").lt(request.getRefundTimeEnd());
        }

        // Mobile 筛选：子单已有Mobile字段，直接查子单
        if (StringUtils.isNotBlank(request.getMobile())) {
            criteria = criteria.and("Mobile").is(request.getMobile());
        }

        // 预加载栏目/票种/时段映射，供联表装配
        List<NJGHReservationColumn> columns = reservationColumnRepository.queryByMallId(mallId);
        Map<Long, String> columnMap = new HashMap<>();
        if (columns != null) {
            for (NJGHReservationColumn c : columns) {
                columnMap.put(c.getId(), c.getColumnName());
            }
        }
        List<NJGHReservationTicket> tickets = reservationTicketRepository.queryByMallId(mallId);
        Map<Long, String> ticketMap = new HashMap<>();
        if (tickets != null) {
            for (NJGHReservationTicket t : tickets) {
                ticketMap.put(t.getId(), t.getTicketName());
            }
        }
        List<NJGHReservationTimeSlot> timeSlots = reservationTimeSlotRepository.queryByMallId(mallId);
        Map<Long, String> slotMap = new HashMap<>();
        if (timeSlots != null) {
            for (NJGHReservationTimeSlot s : timeSlots) {
                slotMap.put(s.getId(), s.getStartTime() + "-" + s.getEndTime());
            }
        }

        return reservationSubOrderRepository.getPage(
                pageIndex, pageSize, criteria, NJGHReservationSubOrderListDto.class, "CreateTime",
                (AdviceConvert<NJGHReservationSubOrder, NJGHReservationSubOrderListDto>) (entity, dto) -> {
                    dto.setColumnName(entity.getColumnName() != null ? entity.getColumnName() : columnMap.get(entity.getColumnId()));
                    dto.setTicketName(ticketMap.get(entity.getTicketId()));
                    dto.setTimeSlotText(slotMap.get(entity.getSlotId()));
                    dto.setOrderStatusText(getOrderStatusText(entity.getOrderStatus()));
                });
    }

    /**
     * 根据主单ID获取子单列表（B端，附带返回 UCode）
     */
    public List<NJGHReservationSubOrderDto> getSubOrderListByOrderId(GetSubOrderListByOrderIdRequest request) {
        long orderId = request.getOrderId();
        if (orderId <= 0) {
            throw new BizException("主订单ID不能为空");
        }

        // 查询子单列表
        Criteria subOrderCriteria = Criteria.where("OrderId").is(orderId);
        List<NJGHReservationSubOrderDto> subOrderDtos = reservationSubOrderRepository.query(
                subOrderCriteria, NJGHReservationSubOrderDto.class,
                (AdviceConvert<NJGHReservationSubOrder, NJGHReservationSubOrderDto>) (entity, dto) -> {
                    dto.setOrderStatusText(getOrderStatusText(entity.getOrderStatus()));
                });

        if (subOrderDtos == null || subOrderDtos.isEmpty()) {
            return new ArrayList<>();
        }

        // 查询所有子单对应的 UCode 列表
        List<Long> subOrderIds = subOrderDtos.stream()
                .map(NJGHReservationSubOrderDto::getId)
                .collect(Collectors.toList());
        Criteria codeCriteria = Criteria.where("SubOrderId").in(subOrderIds);
        List<NJGHReservationSubOrderCode> codes = reservationSubOrderCodeRepository.query(codeCriteria);

        // 按 SubOrderId 分组
        Map<Long, List<NJGHReservationSubOrderCode>> codeMap = new HashMap<>();
        if (codes != null) {
            for (NJGHReservationSubOrderCode code : codes) {
                codeMap.computeIfAbsent(code.getSubOrderId(), k -> new ArrayList<>()).add(code);
            }
        }

        // 装配 UCode 列表到子单 DTO
        for (NJGHReservationSubOrderDto dto : subOrderDtos) {
            List<NJGHReservationSubOrderCode> subCodes = codeMap.get(dto.getId());
            if (subCodes != null) {
                List<NJGHReservationSubOrderCodeDto> codeDtos = new ArrayList<>();
                for (NJGHReservationSubOrderCode code : subCodes) {
                    NJGHReservationSubOrderCodeDto codeDto = new NJGHReservationSubOrderCodeDto();
                    codeDto.setId(code.getId());
                    codeDto.setSubOrderId(code.getSubOrderId());
                    codeDto.setUniqueCode(code.getUniqueCode());
                    codeDto.setVerifyTime(code.getVerifyTime());
                    codeDtos.add(codeDto);
                }
                dto.setCodes(codeDtos);
            }
        }

        return subOrderDtos;
    }

    /**
     * 根据子单ID获取码记录列表（B端）
     */
    public List<NJGHReservationSubOrderCodeDto> getSubOrderCodeList(GetSubOrderCodeListRequest request) {
        long subOrderId = request.getSubOrderId();
        if (subOrderId <= 0) {
            throw new BizException("子单ID不能为空");
        }

        // 校验子单存在
        NJGHReservationSubOrder subOrder = reservationSubOrderRepository.queryOne(
                Criteria.where("Id").is(subOrderId));
        if (subOrder == null) {
            throw new BizException("子单不存在");
        }

        // 查询码记录（SubOrderId + 未删除）
        Criteria codeCriteria = Criteria.where("SubOrderId").is(subOrderId)
                .and("IsDel").ne(true);
        List<NJGHReservationSubOrderCode> codes = reservationSubOrderCodeRepository.query(codeCriteria);

        // 组装 DTO 列表
        List<NJGHReservationSubOrderCodeDto> codeDtos = new ArrayList<>();
        if (codes != null) {
            for (NJGHReservationSubOrderCode code : codes) {
                NJGHReservationSubOrderCodeDto codeDto = new NJGHReservationSubOrderCodeDto();
                codeDto.setId(code.getId());
                codeDto.setSubOrderId(code.getSubOrderId());
                codeDto.setUniqueCode(code.getUniqueCode());
                codeDto.setVerifyTime(code.getVerifyTime());
                codeDto.setStatus(code.getStatus());
                codeDto.setStatusText(getOrderStatusText(code.getStatus()));
                codeDto.setCancelTime(code.getCancelTime());
                codeDto.setRefundTime(code.getRefundTime());
                codeDtos.add(codeDto);
            }
        }

        return codeDtos;
    }

    /**
     * 订单状态文案
     */
    private String getOrderStatusText(Integer status) {
        if (status == null) {
            return "";
        }
        switch (status) {
            case 1: return "待支付";
            case 2: return "待核销";
            case 3: return "已核销";
            case 4: return "已取消";
            case 5: return "已过期";
            case 6: return "已退款";
            case 7: return "部分取消";
            case 8: return "部分退款";
            case 9: return "取消支付";
            case 10: return "部分核销";
            default: return "未知";
        }
    }

    // endregion

    // region 核销记录

    /**
     * 获取门票核销记录列表（B端，多维筛选 + 分页）
     */
    public Pager<NJGHTicketVerificationLogDto> getTicketVerificationLogList(GetTicketVerificationLogListRequest request) {
        long mallId = request.getMallID();
        int pageIndex = request.getPageIndex() != null && request.getPageIndex() > 0 ? request.getPageIndex() : 1;
        int pageSize = request.getPageSize() != null && request.getPageSize() > 0 ? request.getPageSize() : 20;

        Criteria criteria = Criteria.where("MallID").is(mallId);
        if (StringUtils.isNotBlank(request.getOrderNo())) {
            criteria = criteria.and("OrderNo").is(request.getOrderNo());
        }
        if (request.getResult() != null) {
            criteria = criteria.and("Result").is(request.getResult());
        }
        if (request.getVerifyTimeStart() != null && request.getVerifyTimeEnd() != null) {
            criteria = criteria.and("VerifyTime").gte(request.getVerifyTimeStart()).lt(request.getVerifyTimeEnd());
        } else if (request.getVerifyTimeStart() != null) {
            criteria = criteria.and("VerifyTime").gte(request.getVerifyTimeStart());
        } else if (request.getVerifyTimeEnd() != null) {
            criteria = criteria.and("VerifyTime").lt(request.getVerifyTimeEnd());
        }

        return ticketVerificationLogRepository.getPage(
                pageIndex, pageSize, criteria, NJGHTicketVerificationLogDto.class, "VerifyTime",
                (AdviceConvert<NJGHTicketVerificationLog, NJGHTicketVerificationLogDto>) (entity, dto) -> {
                    if (entity.getResult() != null) {
                        dto.setResultText(entity.getResult() == 1 ? "成功" : "失败");
                    } else {
                        dto.setResultText("");
                    }
                });
    }

    // endregion

    // region 语音讲解配置（列表模型：每条记录 = 一个讲解点位）

    /**
     * 获取语音讲解列表（分页 + 按语音讲解名称模糊搜索，按 id 升序返回）
     */
    public Pager<NJGHAudioGuideConfigDto> getAudioGuideList(GetNJGHAudioGuideListRequest request) {
        int pageIndex = request.getPageIndex() > 0 ? request.getPageIndex() : 1;
        int pageSize = request.getPageSize() > 0 ? request.getPageSize() : 20;

        Criteria criteria = Criteria.where("MallID").is(request.getMallID());
        if (StringUtils.isNotBlank(request.getName())) {
            // 转义正则特殊字符，避免正则注入
            String keyword = java.util.regex.Pattern.quote(request.getName().trim());
            criteria.and("Name").regex(keyword);
        }

        long total = audioGuideConfigRepository.count(criteria);

        List<NJGHAudioGuideConfigDto> dtoList = new ArrayList<>();
        if (total > 0) {
            org.springframework.data.mongodb.core.query.Query query =
                    new org.springframework.data.mongodb.core.query.Query(criteria);
            query.with(org.springframework.data.domain.Sort.by(
                    org.springframework.data.domain.Sort.Direction.ASC, "_id"));
            query.skip((long) (pageIndex - 1) * pageSize);
            query.limit(pageSize);
            List<NJGHAudioGuideConfig> entities = audioGuideConfigRepository.query(query);
            if (entities != null) {
                for (NJGHAudioGuideConfig entity : entities) {
                    dtoList.add(toAudioGuideDto(entity));
                }
            }
        }
        return new Pager<>(pageIndex, pageSize, total, dtoList);
    }

    /**
     * 获取语音讲解点位详情
     */
    public NJGHAudioGuideConfigDto getAudioGuideDetail(DetailNJGHAudioGuideConfigRequest request) {
        if (request.getId() == null || request.getId() <= 0) {
            throw new BizException("讲解点位 ID 不能为空");
        }
        NJGHAudioGuideConfig entity = audioGuideConfigRepository.queryById(request.getId());
        if (entity == null || !entity.getMallid().equals(request.getMallID())) {
            throw new BizException("讲解点位不存在");
        }
        return toAudioGuideDto(entity);
    }

    /**
     * 新增或更新语音讲解点位（按 id 判空区分）
     */
    public Boolean saveAudioGuideConfig(SaveNJGHAudioGuideConfigRequest request) {
        if (StringUtils.isBlank(request.getName())) {
            throw new BizException("讲解点位名称必填");
        }
        if (request.getZh() == null
                || StringUtils.isBlank(request.getZh().getRichTextContent())) {
            throw new BizException("中文讲解富文本内容必填");
        }
        if (request.getEn() == null
                || StringUtils.isBlank(request.getEn().getRichTextContent())) {
            throw new BizException("英文讲解富文本内容必填");
        }

        NJGHAudioGuideConfig entity;
        if (request.getId() != null && request.getId() > 0) {
            NJGHAudioGuideConfig existing = audioGuideConfigRepository.queryById(request.getId());
            if (existing == null || !existing.getMallid().equals(request.getMallID())) {
                throw new BizException("讲解点位不存在");
            }
            // queryById 返回普通对象(无CGLIB代理)，setter不会填充changeMap，
            // 需要 CreateEntity(true) 生成代理副本以追踪变更（参考壁画空间保存实现）。
            entity = existing.CreateEntity(true);
       } else {
            entity = new NJGHAudioGuideConfig();
            entity.setMallid(request.getMallID());
        }
        entity.setName(request.getName());
        entity.setZh(toLangItemEntity(request.getZh()));
        entity.setEn(toLangItemEntity(request.getEn()));
        audioGuideConfigRepository.saveEntity(entity);
        return true;
    }

    /**
     * 删除语音讲解点位
     */
    public Boolean deleteAudioGuideConfig(DeleteNJGHAudioGuideConfigRequest request) {
        if (request.getId() == null || request.getId() <= 0) {
            throw new BizException("讲解点位 ID 不能为空");
        }
        NJGHAudioGuideConfig entity = audioGuideConfigRepository.queryById(request.getId());
        if (entity == null || !entity.getMallid().equals(request.getMallID())) {
            throw new BizException("讲解点位不存在");
        }
        audioGuideConfigRepository.delById(request.getId());
        return true;
    }

    /**
     * 实体 → DTO 转换（讲解点位）
     */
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

    private NJGHAudioGuideConfig.LangItem toLangItemEntity(SaveNJGHAudioGuideConfigRequest.LangItem req) {
        NJGHAudioGuideConfig.LangItem item = new NJGHAudioGuideConfig.LangItem();
        item.setRichTextContent(req.getRichTextContent());
        item.setVideoId(req.getVideoId());
        item.setFeedId(req.getFeedId());
        item.setFeedToken(req.getFeedToken());
        return item;
    }

    // endregion
}