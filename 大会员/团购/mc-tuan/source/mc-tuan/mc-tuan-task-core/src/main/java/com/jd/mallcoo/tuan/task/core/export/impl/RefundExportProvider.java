package com.jd.mallcoo.tuan.task.core.export.impl;

import cn.hutool.core.util.DesensitizedUtil;
import com.jd.mallcoo.framework.utils.JsonUtil;
import com.jd.mallcoo.tuan.common.enums.ExportEnum;
import com.jd.mallcoo.tuan.common.enums.OrderRefundStatus;
import com.jd.mallcoo.tuan.common.enums.TuanType;
import com.jd.mallcoo.tuan.common.upload.FileService;
import com.jd.mallcoo.tuan.common.utils.DesensitizationUtil;
import com.jd.mallcoo.tuan.common.utils.EnumUtil;
import com.jd.mallcoo.tuan.pojo.mongo.Category;
import com.jd.mallcoo.tuan.pojo.mongo.TuanOffer;
import com.jd.mallcoo.tuan.pojo.mysql.entity.RefundOrder;
import com.jd.mallcoo.tuan.service.contract.dto.*;
import com.jd.mallcoo.tuan.task.core.export.ExportProvider;
import com.jd.mallcoo.tuan.task.core.repository.mongo.CategoryRepository;
import com.jd.mallcoo.tuan.task.core.repository.mongo.OrderExtendRepository;
import com.jd.mallcoo.tuan.task.core.repository.mongo.TuanRepository;
import com.jd.mallcoo.tuan.task.core.repository.mysql.OrderGoodsInfoRepository;
import com.jd.mallcoo.tuan.task.core.repository.mysql.OrderItemRepository;
import com.jd.mallcoo.tuan.task.core.repository.mysql.OrderRepository;
import com.jd.mallcoo.tuan.task.core.repository.mysql.RefundOrderRepository;
import com.jd.mallcoo.tuan.task.core.service.PayService;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.time.format.DateTimeFormatter;
import java.util.ArrayList;
import java.util.List;
import java.util.stream.Collectors;

@Service
public class RefundExportProvider extends ExportProvider<RefundOrderExport> {

    @Autowired
    private FileService fileService;
    @Autowired
    private RefundOrderRepository refundOrderRep;
    @Autowired
    private TuanRepository tuanRep;
    @Autowired
    private CategoryRepository categoryRep;
    @Autowired
    private PayService payService;

    @Override
    protected List<RefundOrderExport> getList(String param, int page, int limit, DesensitizationModel desensitizationModel) {
        List<RefundOrderExport> result = new ArrayList<>();
        RefundOrderQueryModel request = JsonUtil.parseObject(param, RefundOrderQueryModel.class);
        var listPage = refundOrderRep.getRefundOrdersByModel(request, page, limit);
        setList(listPage.getRecords(), desensitizationModel, result);
        return result;
    }

    protected void setList(List<RefundOrder> list, DesensitizationModel desensitizationModel, List<RefundOrderExport> result) {
        List<Long> tids = list.stream().map(RefundOrder::getTuanId).distinct().collect(Collectors.toList());
        if (!tids.isEmpty()) {
            List<TuanOffer> tuans = tuanRep.getTuanListByIds(tids);
            List<Long> categoryIds = tuans.stream().map(TuanOffer::getCategoryId).collect(Collectors.toList());
            if (!categoryIds.isEmpty()) {
                var channelInfoList = payService.getPayChannelSupportList();

                List<Category> tuanCategories = categoryRep.getByIds(categoryIds);
                list.forEach(o -> {
                    RefundOrderExport export = new RefundOrderExport();
                    export.setOrderId(o.getOrderId());
                    export.setId(o.getId());
                    export.setTuanType(EnumUtil.getDesc(o.getTuanType(), TuanType.class));
                    export.setTuanId(o.getTuanId() + "");
                    export.setTuanName(o.getTuanName());
                    export.setApplyTime(o.getApplyTime()== null ? "--" : o.getApplyTime().format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss")));
                    export.setCash(o.getCash() == null ? "" : o.getCash().toString());
                    export.setScore(o.getScore() == null ? "" : o.getScore().toString());
                    export.setRefundTime(o.getRefundTime()== null ? "--" : o.getRefundTime().format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss")));
                    export.setRefundStatus(EnumUtil.getDesc(o.getRefundStatus(), OrderRefundStatus.class));
                    export.setAuditUser(o.getAuditUser());
                    export.setRefundReason(o.getRefundReason());
                    export.setRefundNumber(o.getRefundNumber());


                    TuanOffer tuan = tuans.stream().filter(t -> t.getId() == (o.getTuanId())).findFirst().orElse(null);
                    if (tuan != null) {
                        Category category = tuanCategories.stream().filter(tc -> tc.getId() == (tuan.getCategoryId())).findFirst().orElse(null);
                        export.setTuanCategoryName(category != null ? category.getName() : null);
                    }
                    export.setScoreRefundStatusDesc(getScoreStatusRefundDesc(o.getScoreRefundStatus()));
                    export.setCashRefundStatusDesc(getCashStatusDesc(o.getRefundStatus()));
                    export.setChannelDesc(getPayChannelDesc(channelInfoList, o.getPayChannel()));
                    export.setNickName(DesensitizationUtil.desensitized(o.getNickName(), DesensitizedUtil.DesensitizedType.USER_ID, desensitizationModel.getIsNickName()));
                    export.setUserMobile(DesensitizationUtil.desensitized(o.getUserMobile(), DesensitizedUtil.DesensitizedType.MOBILE_PHONE, desensitizationModel.getIsSMobile()));
                    result.add(export);
                });
            }
        }
    }

    @Override
    protected String upload(List<RefundOrderExport> data) {
        return fileService.generateExcel(data, RefundOrderExport.class, ExportEnum.RefundOrder.getDesc());
    }

    @Override
    public boolean needDesensitization() {
        return true;
    }

    @Override
    public ExportEnum getExportType() {
        return ExportEnum.RefundOrder;
    }
}
