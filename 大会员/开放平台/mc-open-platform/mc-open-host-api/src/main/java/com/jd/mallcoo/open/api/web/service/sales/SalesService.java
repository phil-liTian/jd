package com.jd.mallcoo.open.api.web.service.sales;

import com.jd.mallcoo.open.api.web.client.content.ContentApiClient;
import com.jd.mallcoo.open.api.web.client.content.request.GetSalesDataRequest;
import com.jd.mallcoo.open.api.web.client.content.response.SalesData;
import com.jd.mallcoo.open.api.web.enums.ClientCode;
import com.jd.mallcoo.open.api.web.model.response.APIResponse;
import com.jd.mallcoo.open.api.web.model.response.ResponseBuilder;
import com.jd.mallcoo.open.api.web.model.sales.SalesDataModel;
import lombok.extern.slf4j.Slf4j;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.util.Date;
import java.util.List;
import java.util.stream.Collectors;

/**
 * 销售服务
 * 单日调用量: 30次
 * 转换自 C# SalesService
 */
@Slf4j
@Service
public class SalesService {

    @Autowired
    private ContentApiClient contentApiClient;

    /**
     * 根据时间范围获取销售数据
     * 单日调用量: 30次
     *
     * @param mallID    商场ID
     * @param startTime 开始时间
     * @param endTime   结束时间
     * @return 销售数据列表
     */
    public APIResponse<List<SalesDataModel>> getSalesDataByTime(Long mallID, Date startTime, Date endTime) {
        try {
            log.info("获取销售数据开始 - MallID: {}, StartTime: {}, EndTime: {}", mallID, startTime, endTime);

            GetSalesDataRequest request = new GetSalesDataRequest();
            request.setMallID(mallID);
            request.setStartTime(startTime);
            request.setEndTime(endTime);

            List<SalesData> response = contentApiClient.getSalesDataByTime(request);

            if (response == null) {
                return ResponseBuilder.create(ClientCode.FAIL, "调用内容服务失败");
            }

            List<SalesDataModel> data = response.stream()
                .map(x -> {
                    SalesDataModel model = new SalesDataModel();
                    model.setId(x.getId());
                    model.setIncomeDate(x.getIncomeDate());
                    model.setIncomeAmount(x.getIncomeAmount());
                    model.setIncomeCount(x.getIncomeCount());
                    model.setCashTypeID(x.getCashTypeID());
                    model.setCashType(x.getCashType());
                    model.setShopID(x.getShopID());
                    model.setShopName(x.getShopName());
                    // 照片列表转为逗号分隔字符串
                    if (x.getPhotos() != null && !x.getPhotos().isEmpty()) {
                        model.setPhotos(String.join(",", x.getPhotos()));
                    }
                    model.setStatus(x.getStatus());
                    model.setApproveStatus(x.getApproveStatus());
                    model.setCreatorID(x.getCreatorID());
                    model.setCreator(x.getCreator());
                    model.setCreateTime(x.getCreateTime());
                    model.setApproveTime(x.getApproveTime());
                    model.setApproverID(x.getApproverID());
                    model.setApprover(x.getApprover());
                    model.setReason(x.getReason());
                    model.setRemark(x.getRemark());
                    model.setUpdatorID(x.getUpdatorID());
                    model.setUpdator(x.getUpdator());
                    model.setUpdateTime(x.getUpdateTime());
                    return model;
                })
                .collect(Collectors.toList());

            return ResponseBuilder.success(data);

        } catch (Exception ex) {
            log.error("获取销售数据异常 - MallID: " + mallID, ex);
            return ResponseBuilder.create(ClientCode.FAIL, "接口异常: " + ex.getMessage());
        }
    }
}
