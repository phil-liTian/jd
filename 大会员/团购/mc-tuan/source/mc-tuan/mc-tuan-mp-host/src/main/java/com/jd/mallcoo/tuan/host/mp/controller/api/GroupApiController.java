package com.jd.mallcoo.tuan.host.mp.controller.api;

import cn.hutool.core.util.DesensitizedUtil;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import com.jd.mallcoo.tuan.common.Pager;
import com.jd.mallcoo.tuan.common.enums.FoundGroupWayType;
import com.jd.mallcoo.tuan.common.enums.GroupMasterPriceType;
import com.jd.mallcoo.tuan.common.enums.GroupStatus;
import com.jd.mallcoo.tuan.common.utils.DesensitizationUtil;
import com.jd.mallcoo.tuan.common.utils.EnumUtil;
import com.jd.mallcoo.tuan.common.utils.ResultVOUtil;
import com.jd.mallcoo.tuan.host.mp.controller.BaseController;
import com.jd.mallcoo.tuan.mp.contract.request.GetGroupOrderListRequest;
import com.jd.mallcoo.tuan.mp.contract.response.GetGroupOrderListModel;
import com.jd.mallcoo.tuan.mp.core.service.OrderBusiness;
import com.jd.mallcoo.tuan.pojo.mongo.GroupFound;
import io.swagger.v3.oas.annotations.Operation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.util.StringUtils;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

import java.time.format.DateTimeFormatter;
import java.util.ArrayList;
import java.util.List;

@RestController
@RequestMapping("GroupApi/")
public class GroupApiController extends BaseController {

    @Autowired
    private OrderBusiness orderBusiness;

    /**
     * 获取拼单列表
     * @param request 获取拼单列表请求
     * @return 拼单列表响应
     */
    @PostMapping("GetGroupOrderList")
    @Operation(summary = "获取拼单列表")
    public ResultVO<Pager<GetGroupOrderListModel>> getGroupOrderList(@RequestBody GetGroupOrderListRequest request) {

        Pager<GroupFound> pager = orderBusiness.getGroupOrderList(request);
        // 获取进件工单列表
        List<GetGroupOrderListModel> result = new ArrayList<>();
        var desensitizationModel = isHasOperatePermission(false);

        for (GroupFound item : pager.getData()) {
            GetGroupOrderListModel model = new GetGroupOrderListModel();
            model.setID(item.getId());
            model.setMallId(item.getMallId());
            model.setMobile(!StringUtils.hasText(item.getMobile()) ? "--" : DesensitizationUtil.desensitized(item.getMobile(), DesensitizedUtil.DesensitizedType.MOBILE_PHONE, desensitizationModel.getIsSMobile()));
            model.setNickName(DesensitizationUtil.desensitized(item.getNickName(), DesensitizedUtil.DesensitizedType.CHINESE_NAME, desensitizationModel.getIsNickName()));
            model.setOfferedNumber(item.getOfferedNumber());
            model.setOpenGroupTime(item.getOpenGroupTime() == null ? "--" : item.getOpenGroupTime().format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss")));
            model.setTuanId(item.getTuanId());
            model.setFoundGroupSuccessTime(item.getFormSuccessTime() == null ? "--" : item.getFormSuccessTime().format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss")));
            model.setFoundGroupWayDesc(EnumUtil.getDesc(item.getFoundGroupWay(), FoundGroupWayType.class));
            model.setGoodsName(item.getTuanName());
            model.setGroupOrderId("PT" + String.format("%08d", item.getId()));
            model.setGroupPeopleNumber(item.getGroupPeopleNumber());
            model.setGroupStatusDesc(EnumUtil.getDesc(item.getGroupStatus(), GroupStatus.class));
            model.setHasMasterPriceDesc(EnumUtil.getDesc(item.getHasMasterPriceType(), GroupMasterPriceType.class));
            result.add(model);
        }
      return ResultVOUtil.success(new Pager<>(request.getPageIndex(), request.getPageSize(), pager.getTotalCount(), result));
    }
}
