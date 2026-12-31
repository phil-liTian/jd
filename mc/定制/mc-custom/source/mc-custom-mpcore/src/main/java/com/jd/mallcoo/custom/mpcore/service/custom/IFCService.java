package com.jd.mallcoo.custom.mpcore.service.custom;

import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.common.utils.DateTimeUtil;
import com.jd.mallcoo.custom.common.utils.ModelConverterUtil;
import com.jd.mallcoo.custom.mp.contract.base.IdRequest;
import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.dto.ifc.StafferDto;
import com.jd.mallcoo.custom.mp.contract.request.ifc.*;
import com.jd.mallcoo.custom.mp.contract.response.ifc.VenueModelResponse;
import com.jd.mallcoo.custom.mp.contract.response.ifc.VenueOrderModelResponse;
import com.jd.mallcoo.custom.mpcore.client.msg2.MessageCenterClient;
import com.jd.mallcoo.custom.mpcore.client.msg2.dto.SendMessageRequest;
import com.jd.mallcoo.custom.mpcore.client.msg2.dto.UserAuth;
import com.jd.mallcoo.custom.mpcore.client.user.ClientUser;
import com.jd.mallcoo.custom.mpcore.client.user.dto.ModifyVipBonusRevokeRequest;
import com.jd.mallcoo.custom.mpcore.repository.mongo.AutoIncrementedStringRepository;
import com.jd.mallcoo.custom.mpcore.repository.mongo.ifc.IFCStafferRepository;
import com.jd.mallcoo.custom.mpcore.repository.mongo.ifc.IFCVenueManagementRepository;
import com.jd.mallcoo.custom.mpcore.repository.mongo.ifc.IFCVenueOrderRepository;
import com.jd.mallcoo.custom.mpcore.service.AsyncService;
import com.jd.mallcoo.custom.mpcore.service.ServiceBase;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.base.OperateLog;
import com.jd.mallcoo.custom.pojo.mongo.custom.ifc.IFCVenueManagement;
import com.jd.mallcoo.custom.pojo.mongo.custom.ifc.IFCVenueOrder;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.BeanUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Service;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.HashMap;
import java.util.List;
import java.util.Map;
import java.util.regex.Pattern;

@Service
public class IFCService extends ServiceBase {
    @Autowired
    private IFCVenueManagementRepository ifcVenueManagementRepository;

    @Autowired
    private IFCVenueOrderRepository ifcVenueOrderRepository;

    @Autowired
    private MessageCenterClient messageCenterClient;

    @Autowired
    private AsyncService asyncService;

    @Autowired
    private AutoIncrementedStringRepository autoIncrementedStringRepository;

    @Autowired
    private ClientUser clientUser;

    //region 场馆配置
    public Pager<VenueModelResponse> getVenueList(GetVenueListRequest request) {
        Pager<VenueModelResponse> pageInfo = ifcVenueManagementRepository.qryVenueListPage(request);
        return pageInfo;
    }

    public VenueModelResponse getVenueDetail(IdRequest request) {
        IFCVenueManagement detail = ifcVenueManagementRepository.getVenueDetailByID(request);
        if(detail != null){
            return ModelConverterUtil.toVo(detail, VenueModelResponse.class);
        }
        return null;
    }

    public Boolean saveVenueConfig(SaveVenueDetailRequest request) {
        //验证预约有效期
        if(StringUtils.isEmpty(request.getStartTime()) || StringUtils.isEmpty(request.getEndTime())){
            throw new BizException(0, "操作失败，请输入场馆预约时间！");
        }else{
            Long startTimeLong = Long.valueOf(request.getStartTime().replace(":",""));
            Long endTimeLong = Long.valueOf(request.getEndTime().replace(":",""));
            if(startTimeLong.longValue() >= endTimeLong.longValue()){
                throw new BizException(0, "操作失败，请输入正确的场馆预约时间！");
            }
        }
        //实体构建
        IFCVenueManagement entity = IFCVenueManagement.CreateEntity(IFCVenueManagement.class);
        BeanUtils.copyProperties(request, entity);
        entity.setId(request.getId());
        entity.setMallid(request.getMallID());
        defaualVal(entity);

        if (request.getId() <= 0) {
            var itemNo = autoIncrementedStringRepository.getNextCode(""+request.getMallID(), request.getMallID(), IFCVenueManagement.class.getName(),
                    "VenueNo", "0000000");
            entity.setVenueNo(itemNo);
            entity.setStatus(2);
        }

        //修改或新增
        IFCVenueManagement venueSaveOrUpdate = ifcVenueManagementRepository.saveEntity(entity);
        //修改操作
        if (venueSaveOrUpdate == null) {
            throw new BizException(0, "操作失败，请稍后重试！");
        }
        return true;
    }


    /* 更新权重值 */
    public Boolean updateVenueRank(UpdateVenueStatusRequest request) {
        IFCVenueManagement entity = IFCVenueManagement.CreateEntity(IFCVenueManagement.class);
        entity.setId(request.getId());
        entity.setRank(request.getRank());
        defaualVal(entity);
        return ifcVenueManagementRepository.updateById(entity);
    }

    /**
     * 修改场馆 状态
     */
    public Boolean changeVenueStatus(UpdateVenueStatusRequest request) {
        IFCVenueManagement entity = IFCVenueManagement.CreateEntity(IFCVenueManagement.class);
        if (request.getStatus() != null) {
            if (request.getStatus() == 1) {
                //上架
                entity.setStatus(1);
            } else if (request.getStatus() == 2) {
                //下架
                entity.setStatus(2);
            } else if (request.getStatus() == -1) {
                //删除
                entity.setIsDel(true);
            }
            entity.setId(request.getId());
            IFCVenueManagement queryById = ifcVenueManagementRepository.queryById(entity);
            if (queryById == null) {
                throw new BizException(0, "此活动信息不存在！");
            }
            defaualVal(entity);
            if (ifcVenueManagementRepository.updateById(entity)) {
                return true;
            }
            throw new BizException(0, "操作失败！");
        }
        throw new BizException(0, "此操作不存在！");
    }

    //endregion

    //region 场馆订单接口
    public Pager<VenueOrderModelResponse> getVenueOrderList(GetVenueOrderListRequest request) {
        Pager<VenueOrderModelResponse> pageInfo = ifcVenueOrderRepository.qryVenueOrderListPage(request);

        if(pageInfo != null && pageInfo.getData() != null){
            for (VenueOrderModelResponse orderDto : pageInfo.getData()) {
                String apStr = "";
                if(orderDto.getAppointmentDate() != null){
                    apStr = DateTimeUtil.getLocalDateTimeToStr(orderDto.getAppointmentDate(),"yyyy-MM-dd");
                }
                if(orderDto.getAppointmentStartTime() != null && orderDto.getAppointmentEndTime() != null){
                    String sTime = appointmentTimeToString(orderDto.getAppointmentStartTime());
                    String eTime = appointmentTimeToString(orderDto.getAppointmentEndTime());
                    orderDto.setAppointmentDateStr(String.format("%s %s-%s", apStr, sTime, eTime));
                }
            }
        }

        return pageInfo;
    }
    private String appointmentTimeToString(long time) {
        String timeStr = String.valueOf(time);
        if (timeStr.length() >= 2) {
            timeStr = insertStr(timeStr, timeStr.length() - 2, ':'); // 插入冒号
            return String.format("%5s", timeStr).replace(' ', '0'); // 自动前补零
        }
        return "";
    }

    private String insertStr(String str, int index, char ch) {
        StringBuilder sb = new StringBuilder(str);
        sb.insert(index, ch);
        return sb.toString();
    }

    /**
     * 查询订单备注
     * @param request
     * @return
     */
    public VenueOrderModelResponse getVenueOrderRemark(IdRequest request){
        IFCVenueOrder order = ifcVenueOrderRepository.queryById(request.getId());
        if (order == null) {
            throw new BizException(0, "此订单不存在！");
        }
        return ModelConverterUtil.toVo(order, VenueOrderModelResponse.class);
    }

    /**
     * 修改场馆订单 状态
     */
    public Boolean changeVenueOrderStatus(UpdateVenueOrderStatusRequest request) {
        IFCVenueOrder entity = IFCVenueOrder.CreateEntity(IFCVenueOrder.class);
        if (request.getStatus() != null) {
            entity.setId(request.getId());
            IFCVenueOrder order = ifcVenueOrderRepository.queryById(entity);
            if (order == null) {
                throw new BizException(0, "此订单不存在！");
            }
            entity.setStatus(request.getStatus());
            entity.setRemark(request.getRemark());
            entity.setUpdateTime(LocalDateTime.now());
            entity.setUpdatorId(getCurrUser().getId());
            entity.setUpdator(getCurrUser().getName());
            //驳回订单，回滚积分

            if (ifcVenueOrderRepository.updateById(entity)) {
                if(request.getStatus() == 2){
                    //region 回滚积分
                    try {
                        ModifyVipBonusRevokeRequest modifyVipBonusRevokeRequest=new ModifyVipBonusRevokeRequest();
                        modifyVipBonusRevokeRequest.setMallID(order.getMallid());
                        modifyVipBonusRevokeRequest.setUserID(order.getUserID());
                        modifyVipBonusRevokeRequest.setBonusAction(2000);
                        modifyVipBonusRevokeRequest.setBonus(order.getBonus());
                        String refID = order.getMallid() + "_" + order.getVenueID() + "_" + order.getUserID() + "_" + order.getRecordNo();
                        modifyVipBonusRevokeRequest.setRollBackRefID(refID+"_Revoke");
                        modifyVipBonusRevokeRequest.setRefID(refID);
                        var revokeResult= clientUser.ModifyVipBonusRevoke(modifyVipBonusRevokeRequest);
                        if(revokeResult.getCode()==1){
                            OperateLog log = new OperateLog(getCurrUser().getId(), getCurrUser().getName(), LocalDateTime.now(), "管理员驳回预约，积分回滚");
                            ifcVenueOrderRepository.updateStatus(order.getId(), 2, log);//订单驳回
                        }else{
                            OperateLog log = new OperateLog(getCurrUser().getId(), getCurrUser().getName(), LocalDateTime.now(), "管理员驳回预约，积分回滚失败:".concat(revokeResult.getMessage()));
                            ifcVenueOrderRepository.updateStatus(order.getId(), null, log);
                        }
                    }catch (Exception ex){
                        OperateLog log = new OperateLog(getCurrUser().getId(), getCurrUser().getName(), LocalDateTime.now(), "管理员驳回预约，积分回滚失败:".concat(ex.getMessage()));
                        ifcVenueOrderRepository.updateStatus(order.getId(), null, log);
                    }

                    //region 发消息模板 推送消息  订单驳回，发消息给用户
                    try {
                        asyncService.asyncDo(() -> {
                            IFCVenueManagement venueManagement = ifcVenueManagementRepository.queryById(order.getVenueID());
                            var sendRequest = new SendMessageRequest();
                            sendRequest.Module = "custombusiness";
                            sendRequest.Event = "IFC_VIC_VenueOrder_Reject";
                            Map<String, String> parameters = new HashMap<>();
                            parameters.put("Title", venueManagement.getTitle());
                            parameters.put("RecordNo", order.getRecordNo());
                            parameters.put("RejectTime", DateTimeUtil.getLocalDateTimeToStr(LocalDateTime.now(),""));
                            parameters.put("Remark", request.getRemark());
                            parameters.put("Bonus", order.getBonus().toString());
                            sendRequest.Parameters = parameters;
                            var userAuth = new UserAuth();
                            userAuth.UserId = order.getUserID();
                            userAuth.UserType = 1;
                            sendRequest.UserAuth = userAuth;
                            sendRequest.MallId = request.getMallID();
                            messageCenterClient.sendMessage(sendRequest);
                        });
                    }catch (Exception exception){

                    }
                    //endregion
                }
                return true;
            }
            throw new BizException(0, "操作失败！");
        }
        throw new BizException(0, "此操作不存在！");
    }


    //endregion


    //region 员工认证
    @Autowired
    private IFCStafferRepository  ifcStafferRepository;

    /**
     * 分页获取数据
     * @return
     */
    public BizResult getStafferPageList(StafferPageRequest request){
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID());
        List<Criteria> criteriaList = new ArrayList<>();
        if (!StringUtils.isEmpty(request.getKeywords())) {
            Pattern pattern = Pattern.compile("^.*" + request.getKeywords() + ".*$", Pattern.CASE_INSENSITIVE);
            criteriaList.add(Criteria.where("Name").regex(pattern));
            try {
                criteria=criteria.orOperator(Criteria.where("StafferName").regex(pattern),
                        Criteria.where("StafferCardNo").is(request.getKeywords()),
                        Criteria.where("StafferNo").is(request.getKeywords()),Criteria.where("UserId").is(Long.parseLong(request.getKeywords())));
            }catch (Exception ex){
                criteria=criteria.orOperator(Criteria.where("StafferName").regex(pattern),
                        Criteria.where("StafferCardNo").is(request.getKeywords()),
                        Criteria.where("StafferNo").is(request.getKeywords()));
            }
        }
        if(request.getDutyStatus()!=null){
            criteria=criteria.and("DutyStatus").is(request.getDutyStatus());
        }
        return new BizResult<>(ifcStafferRepository.getPage(request.getPageIndex(), request.getPageSize(), criteria, StafferDto.class,DBConsts.CREATE_TIME));
    }
    //endregion
}
