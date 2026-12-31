package com.jd.mallcoo.invoicecenter.api.core.service;

import cn.hutool.core.lang.Pair;
import cn.hutool.core.util.StrUtil;
import com.jd.mallcoo.invoicecenter.api.contract.request.*;
import com.jd.mallcoo.invoicecenter.api.contract.response.*;
import com.jd.mallcoo.invoicecenter.api.core.client.mq.RabbitMQClient;
import com.jd.mallcoo.invoicecenter.api.core.client.thirdapi.TrdMallcardClient;
import com.jd.mallcoo.invoicecenter.api.core.client.thirdapi.dto.base.AnyRequest;
import com.jd.mallcoo.invoicecenter.api.core.client.thirdapi.dto.base.AnyResponse;
import com.jd.mallcoo.invoicecenter.api.core.repository.mongo.*;
import com.jd.mallcoo.invoicecenter.common.enums.OrderLogEventEnum;

import com.jd.mallcoo.invoicecenter.common.enums.*;
import com.jd.mallcoo.invoicecenter.common.utils.ExptUtil;
import com.jd.mallcoo.invoicecenter.common.utils.JsonUtil;
import com.jd.mallcoo.invoicecenter.common.utils.ModelConverterUtil;
import com.jd.mallcoo.invoicecenter.common.utils.MyStrUtil;
import com.jd.mallcoo.invoicecenter.pojo.mongo.InvoiceOrderLog;
import com.jd.mallcoo.invoicecenter.pojo.mongo.base.DBConst;

import java.net.URLEncoder;
import java.time.LocalDate;
import java.time.LocalDateTime;

import com.jd.mallcoo.invoicecenter.pojo.mongo.basicconfig.BasicDataConfig;
import com.jd.mallcoo.invoicecenter.pojo.mongo.model.*;

import com.jd.mallcoo.invoicecenter.api.contract.base.BaseResult;
import com.jd.mallcoo.invoicecenter.api.contract.base.BaseResultUtil;
import com.jd.mallcoo.invoicecenter.api.core.client.redis.RedisClient;
import com.jd.mallcoo.invoicecenter.api.core.client.thirdapi.TrdAnyClient;
import com.jd.mallcoo.invoicecenter.pojo.mongo.InvoiceConfig;
import com.jd.mallcoo.invoicecenter.pojo.mongo.InvoiceOrder;
import com.jdd.mallcoo.user.login.LoginUtil;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Service;
import reactor.util.function.Tuple2;

import java.time.format.DateTimeFormatter;
import java.time.temporal.ChronoUnit;
import java.time.temporal.TemporalUnit;
import java.util.ArrayList;
import java.util.Arrays;
import java.util.HashMap;
import java.util.List;

/**
 * @author : penghaiqing3
 * @date : 2023/10/23 15:33
 * @desc : 文件描述
 */
@Service
public class InvoiceOrderService {
    @Autowired
    private InvoiceOrderRepository invoiceOrderRepository;

    @Autowired
    private InvoiceConfigRepository invoiceConfigRepository;

    @Autowired
    private InvoiceOrderLogRepository invoiceOrderLogRepository;

    @Autowired
    private TrdAnyClient trdAnyClient;

    @Autowired
    private RedisClient redisClient;

    @Value("${InvoiceCenter_WebSite}")
    private String invoiceCenter_WebSite;

    @Autowired
    private AutoIncrementedRepository autoIncrementedRepository;

    @Autowired
    private TrdMallcardClient trdMallcardClient;

    @Autowired
    private BasicDataConfigRepository basicDataConfigRepository;

    @Autowired
    private RabbitMQClient rabbitMQClient;


    public BaseResult<InvoiceConfigModel> queryInvoiceConfig(QueryInvoiceConfigRequest request) {
        Criteria criteria = Criteria.where("IsDel").ne(true)
                .and("MallID").is(request.MallID).and("Status").is(1)
                .and("BusinessType").is(request.BusinessType);
        if (StringUtils.isNotBlank(request.Busnumber)) {
            criteria = criteria.and("BusinessNumber").is(request.Busnumber);
        }
        InvoiceConfig invoiceConfig = invoiceConfigRepository.get(criteria);
        if (invoiceConfig == null && request.BusinessType == 1 && StringUtils.isNotBlank(request.Busnumber)) {
            return BaseResultUtil.fail(1013, "该车场订单暂不支持开票");
        }
        if (invoiceConfig == null || StringUtils.isBlank(invoiceConfig.getSalesTaxName())
                || StringUtils.isBlank(invoiceConfig.getSalesTaxNo())) {
            return BaseResultUtil.fail(1005, "无效的开票配置");
        }
        InvoiceConfigModel invoiceConfigModel = new InvoiceConfigModel();
        invoiceConfigModel.Alipay = invoiceConfig.isAlipay();
        invoiceConfigModel.Email = invoiceConfig.isEmail();
        invoiceConfigModel.SMS = invoiceConfig.isSMS();
        invoiceConfigModel.WeChat = invoiceConfig.isWeChat();
        return BaseResultUtil.success(invoiceConfigModel);
    }

    public BaseResult<CreateInvoiceOrderModel> createInvoiceOrder(CreateInvoiceOrderRequest request) {
        if (request.ExpireMinutes <= 0) {
            return BaseResultUtil.fail(1015, "订单过期时间必须大于当前时间");
        }
        if (request.ProjectList == null || request.ProjectList.isEmpty()) {
            return BaseResultUtil.fail(1000, "无有效的开票项目");
        }
        if (request.OrderList == null || request.OrderList.isEmpty()) {
            return BaseResultUtil.fail(1001, "无有效的订单");
        }
        var invoiceConfig = getInvoiceConfig(request.getMallID(), request.Busnumber, request.BusinessType);
        if (invoiceConfig == null && request.BusinessType == 1 && StringUtils.isNotBlank(request.Busnumber)) {
            return BaseResultUtil.fail(1013, "该车场订单暂不支持开票");
        }
        if (invoiceConfig == null || StringUtils.isBlank(invoiceConfig.SalesTaxName)
                || StringUtils.isBlank(invoiceConfig.SalesTaxNo)) {
            return BaseResultUtil.fail(1005, "无效的开票配置");
        }
        // 发票单是否存在
        var returnUrl = invoiceCenter_WebSite;
        var existInvoice = invoiceOrderRepository.getPreInvoiceOrder(request.getMallID(), request.BusinessOrderNo);
        if (existInvoice != null) {
            if (existInvoice.getInvoiceStatus() == InvoiceStatusEnum.PreOrderSuccess) {
                returnUrl += String.format("%s/Invoice/Apply?orderno=%s", request.getMallID(), existInvoice.getInvoiceOrderNo());
            } else if (existInvoice.getInvoiceStatus() == InvoiceStatusEnum.InvoiceSuccess || existInvoice.getInvoiceStatus() == InvoiceStatusEnum.InvoiceOpening) {
                returnUrl += String.format("%s/Invoice/Detail?orderno=%s", request.getMallID(), existInvoice.getInvoiceOrderNo());
            } else if (existInvoice.getInvoiceStatus() == InvoiceStatusEnum.InvoiceTimeout) {
                return BaseResultUtil.fail(1003, "业务单号已存在");
            }
            CreateInvoiceOrderModel createInvoiceOrderModel = new CreateInvoiceOrderModel();
            createInvoiceOrderModel.invoiceOrderNo = existInvoice.getInvoiceOrderNo();
            createInvoiceOrderModel.businessOrderNo = existInvoice.getBusinessOrderNo();
            createInvoiceOrderModel.returnUrl = returnUrl;
            createInvoiceOrderModel.invoiceStatus = existInvoice.getInvoiceStatus().getCode();
            return BaseResultUtil.success(createInvoiceOrderModel);
        }
        // 4.创建开发票订单
        var invoiceOrder = new InvoiceOrder();
        invoiceOrder.setBusinessOrderNo(request.BusinessOrderNo);
        invoiceOrder.setBusinessType(request.BusinessType);
        invoiceOrder.setBusinessTypeName(invoiceConfig.BusinessTypeName);
        invoiceOrder.setPlatform(invoiceConfig.Platform);
        invoiceOrder.setPlatformName(invoiceConfig.PlatformName);
        invoiceOrder.setMallID(request.getMallID());
        invoiceOrder.setCreateTime(LocalDateTime.now());
        invoiceOrder.setEmailStatus(EmailStatusEnum.UnKnow);
        invoiceOrder.setInvoiceAmount(request.InvoiceAmount);
        invoiceOrder.setInvoiceStatus(InvoiceStatusEnum.PreOrderSuccess);
        invoiceOrder.setInvoiceType(InvoiceTypeEnum.UnKnow);
        invoiceOrder.setOrderNum(request.OrderNum);
        invoiceOrder.setReturnUrl(request.ReturnUrl);
        invoiceOrder.setLastUpdateTime(LocalDateTime.now());
        // 用户类型
        if (request.UID == 0)
            request.UID = LoginUtil.getUserId();
        invoiceOrder.setUserType(request.UserType == 1 ? UserTypeEnum.CUser : UserTypeEnum.MPUser);
        invoiceOrder.setUID(request.UID);
        invoiceOrder.setWxCardStatus(WeChatCardStatusEnum.UnAuth);
        invoiceOrder.setExpireTime(LocalDateTime.now().plusMinutes(request.ExpireMinutes));
        if (StringUtils.isNotBlank(request.OrderTime)) {
            var orderTime = MyStrUtil.parseDateTime(request.OrderTime);
            if (orderTime == null) {
                orderTime = LocalDateTime.now();
            }
            invoiceOrder.setOrderTime(orderTime);
        }
        if (StringUtils.isNotBlank(request.OrderEndTime)) {
            var orderEndTime = MyStrUtil.parseDateTime(request.OrderEndTime);
            if (orderEndTime == null) {
                orderEndTime = LocalDateTime.now();
            }
            invoiceOrder.setOrderEndTime(orderEndTime);
        }

        invoiceOrder.setInvoiceTime(LocalDateTime.now());
        invoiceOrder.setBusinessNumber(request.Busnumber);
        invoiceOrder.setRefId(request.RefID);
        invoiceOrder.setAliCardStatus(AliCardStatusEnum.UnAuth);
        invoiceOrder.setAliCardDetail(new AliCardDetailModel());
        invoiceOrder.setSMSStatus(SMSStatusEnum.UnKnow);
        invoiceOrder.setShopID(request.ShopID);

        // 发票订单号码
        var ion = autoIncrementedRepository.getTradeSerialNo(request.getMallID(), "InvoiceOrder", "InvoiceOrderNo");
        invoiceOrder.setInvoiceOrderNo(ion);
        // 订单
        var orderList = ModelConverterUtil.toVos(request.OrderList, BusinessOrder.class);
        invoiceOrder.setOrderList(orderList);
        // 开票项目处理
        BaseResult<List<InvoiceProject>> projectList = initInvoiceProject(request, invoiceConfig);
        if (projectList.getCode() != 1) {
            return BaseResultUtil.fail(projectList.getMessage());
        }
        invoiceOrder.setProjectList(projectList.getData());

        //超过限额
        if ((invoiceConfig.MaxInvoiceAmount * 100) < request.InvoiceAmount) {
            return BaseResultUtil.fail(1009, "申请开票超过限额，上限" + invoiceConfig.MaxInvoiceAmount + "元，请重新选择后提交。");
        }

        //校验开票时间
        if (invoiceConfig.IsTimeLimited && invoiceOrder.getOrderTime() != null) {
            var nowTime = LocalDateTime.now();
            if (invoiceConfig.TimeLimitedType == 1 && invoiceConfig.TimeLimitedValue != null) {
                long ts = ChronoUnit.DAYS.between(invoiceOrder.getOrderTime(), nowTime);
                if (ts > invoiceConfig.TimeLimitedValue) {
                    return BaseResultUtil.fail(1012, "仅支持为交易时间" + invoiceConfig.TimeLimitedValue + "天内的订单开具发票，请核对时间后重试。");
                }
            } else if (invoiceConfig.TimeLimitedType == 2 && invoiceConfig.TimeLimitedValue != null) {
                var lastMonth = LocalDate.now().minusMonths(1);
                if (lastMonth.lengthOfMonth() < invoiceConfig.TimeLimitedValue) {
                    invoiceConfig.TimeLimitedValue = lastMonth.lengthOfMonth();
                }
                var limitedTime = LocalDate.now().minusMonths(1)
                        .withDayOfMonth(invoiceConfig.TimeLimitedValue);
                if (invoiceOrder.getOrderTime().toLocalDate().compareTo(limitedTime) < 0) {
                    return BaseResultUtil.fail(1012, "仅支持为上月" + invoiceConfig.TimeLimitedValue + "号之后的订单开具发票，请核对时间后重试。");
                }
            }
        }
        invoiceOrder = invoiceOrderRepository.FindOneAndUpdate(invoiceOrder);
        // 此处发出事件
        rabbitMQClient.sendMessage("invoice.orderstatus.change", new InvoiceOrderStatusChangeModel(invoiceOrder));

        // 日志
        AddInvoiceOrderLog(invoiceOrder, OrderLogEventEnum.Create, "", "业务预下单");
        CreateInvoiceOrderModel createInvoiceOrderModel = new CreateInvoiceOrderModel();
        createInvoiceOrderModel.invoiceOrderNo = invoiceOrder.getInvoiceOrderNo();
        createInvoiceOrderModel.businessOrderNo = invoiceOrder.getBusinessOrderNo();
        createInvoiceOrderModel.invoiceStatus = invoiceOrder.getInvoiceStatus().getCode();
        createInvoiceOrderModel.returnUrl = returnUrl + request.getMallID() + "/Invoice/Apply?orderno=" + invoiceOrder.getInvoiceOrderNo();
        return BaseResultUtil.success(createInvoiceOrderModel);
    }

    private BaseResult<List<InvoiceProject>> initInvoiceProject(CreateInvoiceOrderRequest request, InvoiceConfig_CEModel invoiceConfig) {
        var projectList = ModelConverterUtil.toVos(request.ProjectList, InvoiceProject.class);
        if (projectList != null) {
            // 使用发票中心商品配置
            GoodsConfig goodsConfig = null;
            if (request.UseIncoiceCenterGoodsConfig) {
                InvoiceConfig _goodsConfig = invoiceConfigRepository.get(invoiceConfig.id);
                goodsConfig = _goodsConfig.getGoodsConfig();
                if (goodsConfig == null)
                    return BaseResultUtil.fail(0, "发票中心业务'" + invoiceConfig.BusinessTypeName + "'未配置开票商品");
            }
            for (InvoiceProject invProject : projectList) {
                if (goodsConfig != null) {
                    // 重新计算金额相关
                    invProject.setSpmc(goodsConfig.getGoodsName());
                    invProject.setSpbm(Long.parseLong(goodsConfig.getGoodsCode()));
                    invProject.setFlbm(goodsConfig.getClassificationCode());
                    invProject.setGgxh(goodsConfig.getSpecificationModel());
                    invProject.setDw(goodsConfig.getUnit());
                    invProject.setDj(invProject.getJe() / invProject.getSl());
                    invProject.setSlv(goodsConfig.getTaxRate()/100);
                    invProject.setZzslv(0);
                }
                if (invProject.getSe() == 0) {
                    invProject.setSe((invProject.getJe() / (1 + invProject.getSlv()) * invProject.getSlv()));
                }
            }
        }
        return BaseResultUtil.success(projectList);
    }

    /// <summary>
    /// 添加日志
    /// </summary>
    /// <param name="order"></param>
    /// <param name="evt"></param>
    /// <param name="thirdLog"></param>
    /// <returns></returns>
    public void AddInvoiceOrderLog(InvoiceOrder order, OrderLogEventEnum evt, String errLog, String op) {
        var log = new InvoiceOrderLog();
        log.setOrderID(order.getId());
        log.setMallID(order.getMallID());
        log.setOrderNo(order.getInvoiceOrderNo());
        log.setOrderTime(LocalDateTime.now());
        log.setLogEvent(evt);
        log.setInterfaceLog(errLog);
        log.setLogMsg(evt.getDesc());
        log.setLogTime(LocalDateTime.now());
        if (StringUtils.isNotBlank(op)) {
            log.setOperator(op + "(tsp)");
        }
        invoiceOrderLogRepository.save(log);
    }

    private InvoiceConfig_CEModel getInvoiceConfig(long mallID, String busnumber, Integer businessType) {
        if (StringUtils.isBlank(busnumber)) {
            busnumber = "";
        }
        var cache_key = String.format("InvoiceConfig:%s%s%s", mallID, businessType, busnumber);
        InvoiceConfig_CEModel invoiceConfig_ceModel = null;
        try {
            invoiceConfig_ceModel = (InvoiceConfig_CEModel) redisClient.get(cache_key);
        } catch (Exception ex) {
            invoiceConfig_ceModel = null;
        }
        if (invoiceConfig_ceModel != null) {
            return invoiceConfig_ceModel;
        }
        Criteria criteria = Criteria.where("IsDel").ne(true)
                .and("MallID").is(mallID).and("Status").is(1)
                .and("BusinessType").is(businessType);
        if (StringUtils.isNotBlank(busnumber)) {
            criteria = criteria.and("BusinessNumber").is(busnumber);
        }
        InvoiceConfig invoiceConfig = invoiceConfigRepository.get(criteria);
        if (invoiceConfig == null || StringUtils.isBlank(invoiceConfig.getSalesTaxNo())) {
            return null;
        }
        var company = invoiceConfig.getCompany();
        if (company == null) {
            company = new TaxCompany();
        }
        // InvoiceConfig_CEModel
        invoiceConfig_ceModel = new InvoiceConfig_CEModel();
        invoiceConfig_ceModel.id = invoiceConfig.getId();
        invoiceConfig_ceModel.Account = invoiceConfig.getAccount();
        invoiceConfig_ceModel.Secret = invoiceConfig.getSecret();
        invoiceConfig_ceModel.SaltValue = invoiceConfig.getSaltValue();
        invoiceConfig_ceModel.MallID = invoiceConfig.getMallID();
        invoiceConfig_ceModel.SalesTaxName = invoiceConfig.getSalesTaxName();
        invoiceConfig_ceModel.SalesTaxNo = invoiceConfig.getSalesTaxNo();
        invoiceConfig_ceModel.BusinessType = invoiceConfig.getBusinessType();
        invoiceConfig_ceModel.BusinessTypeName = invoiceConfig.getBusinessTypeName();
        invoiceConfig_ceModel.Platform = invoiceConfig.getPlatform();
        invoiceConfig_ceModel.PlatformName = invoiceConfig.getPlatformName();
        invoiceConfig_ceModel.MaxInvoiceAmount = invoiceConfig.getMaxInvoiceAmount();
        invoiceConfig_ceModel.Address = company.getAddress();
        invoiceConfig_ceModel.BankNo = company.getBankNo();
        invoiceConfig_ceModel.BankName = company.getBankName();
        invoiceConfig_ceModel.DeviceNo = company.getDeviceNo();
        invoiceConfig_ceModel.LinkMan = company.getLinkMan();
        invoiceConfig_ceModel.LinkMobile = company.getLinkMobile();
        invoiceConfig_ceModel.IsTimeLimited = invoiceConfig.isTimeLimited();
        invoiceConfig_ceModel.TimeLimitedType = invoiceConfig.getTimeLimitedType();
        invoiceConfig_ceModel.TimeLimitedValue = invoiceConfig.getTimeLimitedValue();
        invoiceConfig_ceModel.TaxControlType = company.getTaxControlType();
        invoiceConfig_ceModel.TaxControlUrl = company.getTaxControlUrl();
        invoiceConfig_ceModel.InvoiceDesc = invoiceConfig.getInvoiceDesc();
        invoiceConfig_ceModel.Busnumber = invoiceConfig.getBusinessNumber();
        invoiceConfig_ceModel.KprName = company.getKprName();
        invoiceConfig_ceModel.SkrName = company.getSkrName();
        invoiceConfig_ceModel.FhrName = company.getFhrName();
        invoiceConfig_ceModel.InvoiceDeviceType = company.getInvoiceDeviceType();
        invoiceConfig_ceModel.InvoiceTypeCode = company.getInvoiceTypeCode();
        invoiceConfig_ceModel.TaxDiskNo = company.getTaxDiskNo();
        invoiceConfig_ceModel.PreferentialMark = company.getPreferentialMark();
        invoiceConfig_ceModel.DevAppKey = company.getDevAppKey();
        invoiceConfig_ceModel.DevAppSecret = company.getDevAppSecret();
        invoiceConfig_ceModel.InvoiceTerminalCode = company.getInvoiceTerminalCode();
        invoiceConfig_ceModel.OpenRemark = invoiceConfig.isOpenRemark();
        invoiceConfig_ceModel.Remark = invoiceConfig.getRemark();
        invoiceConfig_ceModel.TaxVersion = invoiceConfig.getTaxVersion();
        invoiceConfig_ceModel.OrgCode = company.getOrgCode();
        invoiceConfig_ceModel.RegionCode = company.getRegionCode();
        invoiceConfig_ceModel.LegalName = company.getLegalName();
        invoiceConfig_ceModel.CityName = company.getCityName();
        invoiceConfig_ceModel.LinkEmail = company.getLinkEmail();
        invoiceConfig_ceModel.Photo = company.getPhoto();
        invoiceConfig_ceModel.PhotoBase64 = company.getPhotoBase64();
        ArrayList<Integer> invoicingTypes = new ArrayList<>();
        invoicingTypes.add(1);
        invoiceConfig_ceModel.InvoicingTypes = invoicingTypes;
        if (invoiceConfig.getCompany().getInvoicingTypes() != null
                && invoiceConfig.getCompany().getInvoicingTypes().size() > 0) {
            invoiceConfig_ceModel.InvoicingTypes = invoiceConfig.getCompany().getInvoicingTypes();
        }
        invoiceConfig_ceModel.realPropertyRentInfo = new RealPropertyRentInfoDto();
        if (invoiceConfig.getRealPropertyRentInfo() != null) {
            invoiceConfig_ceModel.realPropertyRentInfo = ModelConverterUtil.toVo(invoiceConfig.getRealPropertyRentInfo(), RealPropertyRentInfoDto.class);
        }
        redisClient.set(cache_key, invoiceConfig_ceModel, 180L);
        return invoiceConfig_ceModel;
    }

    /**
     * 查询发票单
     *
     * @param request
     * @return
     */
    public BaseResult<InvoiceOrderModel> queryInvoiceOrder(QueryInvoiceOrderRequest request) {
        try {
            var order = invoiceOrderRepository.getPrimary(Criteria.where("MallID")
                    .is(request.getMallID())
                    .and("InvoiceOrderNo").is(request.InvoiceOrderNo));
            if (order == null)
                return BaseResultUtil.fail(1001, "无有效的订单");
            InvoiceOrderModel invoiceOrderModel = new InvoiceOrderModel();
            invoiceOrderModel.InvoiceOrderNo = order.getInvoiceOrderNo();
            invoiceOrderModel.BusinessOrderNo = order.getBusinessOrderNo();
            invoiceOrderModel.BusinessType = order.getBusinessType();
            invoiceOrderModel.BusinessType_S = order.getBusinessTypeName();
            if (order.getPurchaser() != null)
                invoiceOrderModel.BuyerTaxName = order.getPurchaser().getInvoiceTitle();
            invoiceOrderModel.EmailStatus = order.getEmailStatus().getCode();
            invoiceOrderModel.EmailStatus_S = order.getEmailStatus().getDesc();
            invoiceOrderModel.InvoiceAmount = order.getInvoiceAmount();
            invoiceOrderModel.InvoiceAmount_S = convertToYuan(order.getInvoiceAmount());
            invoiceOrderModel.InvoiceStatus = order.getInvoiceStatus().getCode();
            invoiceOrderModel.InvoiceStatus_S = order.getInvoiceStatus().getDesc();
            invoiceOrderModel.InvoiceTime = order.getInvoiceTime();
            try {
                if (order.isHasInvoiceUrl())
                    invoiceOrderModel.InvoiceUrl = order.getPlatform() == 5 ? URLEncoder.encode(order.getInvoiceUrl(), "UTF-8") : order.getInvoiceUrl();
            } catch (Exception ex) {
            }
            invoiceOrderModel.OrderNum = order.getOrderNum();
            invoiceOrderModel.SalesTaxName = order.getSalesTaxName();
            invoiceOrderModel.WxCardStatus = order.getWxCardStatus().getCode();
            invoiceOrderModel.WxCardStatus_S = order.getWxCardStatus().getDesc();
            invoiceOrderModel.ReturnUrl = order.getReturnUrl();
            invoiceOrderModel.ExpiredHour = order.getExpireTime().getHour();
            invoiceOrderModel.ExpiredMin = order.getExpireTime().getMinute();
            invoiceOrderModel.HasInvoiceUrl = order.isHasInvoiceUrl();
            invoiceOrderModel.Email = order.getEmail();
            invoiceOrderModel.Platform = order.getPlatform();
            if (order.getInvoiceType() == InvoiceTypeEnum.UnKnow) {
                order.setInvoiceType(InvoiceTypeEnum.Enterprise);
            }
            invoiceOrderModel.InvoicingType = order.getInvoiceType().getCode();
            invoiceOrderModel.InvoicingType_S = order.getInvoiceType().getDesc();

            if (order.getInvoiceStatus() == InvoiceStatusEnum.PreOrderSuccess) {
                ArrayList<KeyValueModel<Integer, String>> invoicingTypes = new ArrayList<>();
                invoicingTypes.add(new KeyValueModel<>(InvoicingTypeEnum.VATEI.getCode(), InvoicingTypeEnum.VATEI.getDesc()));
                // 支持的开票类型
                var invoceConfig = getInvoiceConfig(order.getMallID(), order.getBusinessNumber(), order.getBusinessType());
                if (invoceConfig != null && invoceConfig.InvoicingTypes != null && invoceConfig.InvoicingTypes.size() > 0) {
                    invoicingTypes.clear();
                    for (Integer it : invoceConfig.InvoicingTypes) {
                        InvoicingTypeEnum anEnum = CommonEnum.getEnum(it, InvoicingTypeEnum.class);
                        invoicingTypes.add(new KeyValueModel<>(anEnum.getCode(), anEnum.getDesc()));
                    }
                }
                invoiceOrderModel.InvoicingTypes = invoicingTypes;
            }
            var projectList = new ArrayList<InvoiceProjectModel>();
            if (order.getProjectList() != null) {
                for (var item : order.getProjectList()) {
                    var p_model = ModelConverterUtil.toVo(item, InvoiceProjectModel.class);
                    p_model.setJe(p_model.getJe() / 100);
                    p_model.setSe(p_model.getSe() / 100);
                    projectList.add(p_model);
                }
            }
            invoiceOrderModel.ProjectList = projectList;
            return BaseResultUtil.success(invoiceOrderModel);
        } catch (Exception ex) {
            return BaseResultUtil.fail(ExptUtil.getStackTrace(ex));
        }
    }

    public String convertToYuan(int amountInFen) {
        double amountInYuan = amountInFen / 100.0; // 将分转换为元

        if (amountInFen % 100 == 0) {
            return String.format("%.0f", amountInYuan); // 整数部分不保留小数
        } else {
            return String.format("%.2f", amountInYuan); // 保留两位小数
        }
    }

    public String isNullOrDefault(String src, String def) {
        if (StringUtils.isBlank(src))
            return def;
        return src;
    }

    public String isNullUseEmpty(String src) {
        if (StringUtils.isBlank(src))
            return "";
        return src;
    }


    public BaseResult<ArrayList<InvoiceOrderListModel>> queryInvoiceOrderList(QueryInvoiceOrderListRequest request) {
        ArrayList<InvoiceOrderListModel> invoiceOrderListModels = new ArrayList<>();
        if (LoginUtil.getUserId() > 0)
            request.UID = LoginUtil.getUserId();
        if (request.UID != 0 && StringUtils.isNotBlank(request.RefId)) {
            Criteria criteria = Criteria.where("MallID").is(request.getMallID())
                    .and("RefId").is(request.RefId);
            var update = new Update();
            update.set("UID", request.UID);
            invoiceOrderRepository.updateMany(new Query(criteria), update);
        }

        Criteria criteria = Criteria.where("MallID").is(request.getMallID());
        // 1.查询
        var contStatus = Arrays.asList(InvoiceStatusEnum.PreOrderSuccess
                , InvoiceStatusEnum.InvoiceFail
                , InvoiceStatusEnum.InvoiceSuccess
                , InvoiceStatusEnum.InvoiceOpening);
        if (StringUtils.isNotBlank(request.RefId)) {
            criteria = criteria.and("InvoiceStatus").in(contStatus);
            if (request.UID == 0) {
                criteria = criteria.and("RefId").is(request.RefId);
            } else {
                criteria = criteria.orOperator(Criteria.where("RefId").is(request.RefId),
                        Criteria.where("UID").is(request.UID));
            }

        } else if (request.ShopID != null && request.ShopID > 0) {
            criteria = criteria.and("InvoiceStatus").in(contStatus)
                    .and("ShopID").is(request.ShopID);
        } else if (request.UID != 0) {
            criteria = criteria.and("InvoiceStatus").in(contStatus)
                    .and("UID").is(request.UID);
        } else {
            return BaseResultUtil.success(invoiceOrderListModels);
        }
        if (request.BusinessType != null) {
            criteria = criteria.and("BusinessType").is(request.BusinessType);
        }
        var query = new Query(criteria);
        query.with(Sort.by(Sort.Direction.DESC, DBConst.ID));
        Tuple2<Long, List<InvoiceOrder>> pageData = invoiceOrderRepository.getPageData(query, request.PageIndex, request.PageSize);

        for (InvoiceOrder order : pageData.getT2()) {
            InvoiceOrderListModel invoiceOrderListModel = new InvoiceOrderListModel();
            invoiceOrderListModel.BusinessOrderNo = order.getBusinessOrderNo();
            invoiceOrderListModel.BusinessType = order.getBusinessType();
            invoiceOrderListModel.BusinessType_S = order.getBusinessTypeName();
            if (order.getPurchaser() != null)
                invoiceOrderListModel.BuyerTaxName = order.getPurchaser().getInvoiceTitle();
            invoiceOrderListModel.CreateTime = order.getCreateTime();
            invoiceOrderListModel.InvoiceAmount = order.getInvoiceAmount();
            invoiceOrderListModel.InvoiceAmount_S = convertToYuan(order.getInvoiceAmount());
            invoiceOrderListModel.InvoiceOrderNo = order.getInvoiceOrderNo();
            invoiceOrderListModel.InvoiceStatus = order.getInvoiceStatus().getCode();
            invoiceOrderListModel.InvoiceStatus_S = order.getInvoiceStatus().getDesc();
            invoiceOrderListModel.OrderNum = order.getOrderNum();
            invoiceOrderListModel.SalesTaxName = order.getSalesTaxName();
            invoiceOrderListModels.add(invoiceOrderListModel);
        }
        return BaseResultUtil.success(invoiceOrderListModels);
    }

    /**
     * 开发票
     *
     * @param request
     * @return
     */
    public BaseResult<OpenInvoiceModel> openInvoice(OpenInvoiceRequest request) {
        // 增值税电子专用发票 校验 字段都是必传
        if (request.InvoicingType == 2) {
            if (request.InvoiceType != 1 || request.Purchaser == null) {
                return BaseResultUtil.fail(1008, "增值税专票不支持个人开票");
            }
            if (StringUtils.isBlank(request.Purchaser.getAddress())) {
                return BaseResultUtil.fail(1008, "开票地址不能为空");
            }
            if (StringUtils.isBlank(request.Purchaser.getPhone())) {
                return BaseResultUtil.fail(1008, "电话号码不能为空");
            }
            if (StringUtils.isBlank(request.Purchaser.getDepositBank())) {
                return BaseResultUtil.fail(1008, "开户银行不能为空");
            }
            if (StringUtils.isBlank(request.Purchaser.getBankAccount())) {
                return BaseResultUtil.fail(1008, "银行账号不能为空");
            }
        }
        // 用户类型
        if (request.UID == 0)
            request.UID = LoginUtil.getUserId();
        var order = invoiceOrderRepository.getPrimary(Criteria.where("MallID").is(request.getMallID())
                .and("InvoiceOrderNo").is(request.InvoiceOrderNo));
        if (order == null) {
            return BaseResultUtil.fail(1004, "无效的预开票订单");
        }
        if (order.getInvoiceStatus() != InvoiceStatusEnum.PreOrderSuccess) {
            var errCode = 1002;
            if (order.getInvoiceStatus() == InvoiceStatusEnum.PreOrderTimeout) {
                errCode = -3;
            }
            return BaseResultUtil.fail(errCode, "存在已下单、已开票或开票中的订单");
        }
        // 支持的开票类型
        var invoceConfig = getInvoiceConfig(order.getMallID(), order.getBusinessNumber(), order.getBusinessType());
        if (invoceConfig == null || StringUtils.isBlank(invoceConfig.SalesTaxName)
                || StringUtils.isBlank(invoceConfig.SalesTaxNo)) {
            return BaseResultUtil.fail(1005, "无效的开票配置");
        }
        // 是否支持增值税发票申请
        if (request.InvoicingType == InvoicingTypeEnum.VATESI.getCode()
                && (invoceConfig.InvoicingTypes == null || !invoceConfig.InvoicingTypes.contains(request.InvoicingType))) {
            return BaseResultUtil.fail(1005, "不支持增值税专用发票开具");
        }
        // 2.1 更新开票订单字段
        if (request.Purchaser == null || StringUtils.isBlank(request.Purchaser.getInvoiceTitle())) {
            return BaseResultUtil.fail(1006, "发票抬头名称不能为空");
        }
        if (request.Purchaser != null && StringUtils.isNotBlank(request.Purchaser.getTaxPayerNo())) {
            request.Purchaser.setTaxPayerNo(request.Purchaser.getTaxPayerNo().trim().toUpperCase());
        }

        var purchaser = ModelConverterUtil.toVo(request.Purchaser, TaxInfo.class);
        order.setPurchaser(purchaser);
        // 发票类型
        order.setInvoiceType(CommonEnum.getEnum(request.InvoiceType, InvoiceTypeEnum.class));
        // 销方信息
        order.setSalesTaxName(invoceConfig.SalesTaxName);
        order.setSalesTaxNo(invoceConfig.SalesTaxNo);
        order.setPlatform(invoceConfig.Platform);
        order.setPlatformName(invoceConfig.PlatformName);
        // 发票类型
        order.setInvoicingType(CommonEnum.getEnum(request.InvoicingType, InvoicingTypeEnum.class));
        order.getProjectList().stream().forEach(e -> {
            if (e.getJe() > 0) {
                e.setJe(e.getJe() / 100);
            }
            if (e.getSe() > 0) {
                e.setSe(e.getSe() / 100);
            }
            if (request.InvoicingType == 2) {
                e.setZzslv(e.getSlv());
            }
        });

        // 开票参数封装
        CreateBillRequest openParam = new CreateBillRequest();
        openParam.OrderNo = order.getInvoiceOrderNo();
        openParam.appId = invoceConfig.Account;
        openParam.appSecret = invoceConfig.Secret;
        openParam.saltValue = invoceConfig.SaltValue;
        openParam.devAppKey = invoceConfig.DevAppKey;
        openParam.devAppSecret = invoceConfig.DevAppSecret;
        openParam.mid = order.getMallID();
        openParam.email = "";
        if (order.getPurchaser() != null) {
            openParam.gfdzdh = isNullUseEmpty(order.getPurchaser().getAddress()) + " " + isNullUseEmpty(order.getPurchaser().getPhone());
            openParam.gfmc = order.getPurchaser().getInvoiceTitle();
            openParam.gfnsrsbh = isNullUseEmpty(order.getPurchaser().getTaxPayerNo());
            openParam.gfyhmc = isNullUseEmpty(order.getPurchaser().getDepositBank());
            openParam.gfyhzh = isNullUseEmpty(order.getPurchaser().getBankAccount());
            openParam.phone = isNullUseEmpty(order.getPurchaser().getPhone());
            openParam.gfyhmczh = isNullUseEmpty(order.getPurchaser().getDepositBank()) + " " + isNullUseEmpty(order.getPurchaser().getBankAccount());
        }

        openParam.jehj = ((double) order.getInvoiceAmount()) / 100;
        openParam.kpr = isNullOrDefault(invoceConfig.KprName, "");
        openParam.skr = isNullOrDefault(invoceConfig.SkrName, "");
        openParam.fhr = isNullOrDefault(invoceConfig.FhrName, "");
        openParam.memo = getRemark(invoceConfig, order.getPurchaser());
        openParam.taxType = 0;
        openParam.type = "00XX0200";
        openParam.spobjs = ModelConverterUtil.toVos(order.getProjectList(), GoodsItemModel.class);
        openParam.kprId = request.UID + "";
        openParam.sendUrl = invoiceCenter_WebSite + "/api/invoicecenter/weixin/openinvoicenotify";
        openParam.InvoiceDesc = invoceConfig.InvoiceDesc;
        openParam.TaxVersion = invoceConfig.TaxVersion;
        openParam.InvoiceType = order.getInvoiceType().getCode();
        openParam.InvoicingType = order.getInvoicingType().getCode();
        Pair<List<String>, List<String>> relatedOrderNos = getOfflineOrderNos(order);
        openParam.OfflineOrderNos = relatedOrderNos.getValue();
        openParam.McOrderNos = relatedOrderNos.getKey();
        openParam.Mobile = order.getMobile();
        openParam.OrderTime = order.getOrderTime();
        openParam.OrderEndTime = order.getOrderEndTime();
        openParam.Photo = invoceConfig.Photo;
        openParam.PhotoBase64 = invoceConfig.PhotoBase64;
        openParam.BusinessType = invoceConfig.BusinessType;
        openParam.SaleCompany = new SaleCompanyModel();
        openParam.SaleCompany.SalesTaxNo = invoceConfig.SalesTaxNo;
        openParam.SaleCompany.SalesTaxName = invoceConfig.SalesTaxName;
        openParam.SaleCompany.LinkMobile = invoceConfig.LinkMobile;
        openParam.SaleCompany.LinkMan = invoceConfig.LinkMan;
        openParam.SaleCompany.DeviceNo = invoceConfig.DeviceNo;
        openParam.SaleCompany.BankNo = invoceConfig.BankNo;
        openParam.SaleCompany.BankName = invoceConfig.BankName;
        openParam.SaleCompany.Address = invoceConfig.Address;
        openParam.SaleCompany.TaxControlType = invoceConfig.TaxControlType;
        openParam.SaleCompany.TaxControlUrl = invoceConfig.TaxControlUrl;
        openParam.SaleCompany.InvoiceDeviceType = invoceConfig.InvoiceDeviceType;
        openParam.SaleCompany.InvoiceTypeCode = invoceConfig.InvoiceTypeCode;
        openParam.SaleCompany.PreferentialMark = invoceConfig.PreferentialMark;
        openParam.SaleCompany.TaxDiskNo = invoceConfig.TaxDiskNo;
        openParam.SaleCompany.InvoiceTerminalCode = invoceConfig.InvoiceTerminalCode;
        openParam.SaleCompany.OrgCode = invoceConfig.OrgCode;
        openParam.SaleCompany.RegionCode = invoceConfig.RegionCode;
        openParam.SaleCompany.LegalName = invoceConfig.LegalName;
        openParam.SaleCompany.LinkEmail = invoceConfig.LinkEmail;
        openParam.SaleCompany.CityName = invoceConfig.CityName;
        // 不动产信息
        openParam.realPropertyRentInfo = invoceConfig.realPropertyRentInfo;

        var basicDataConfig = basicDataConfigRepository.get(new Query(Criteria.where("dataType").is(2)
                .and("dataValue").is(order.getPlatform())
                .and(DBConst.IS_DEL).ne(true)));
        if (basicDataConfig == null || basicDataConfig.getTrdMallID() == null) {
            return BaseResultUtil.fail(0, "未维护开票平台,请联系研发");
        }

        var lock_key = String.format("InvoiceOpening:%s%s", request.UID, order.getInvoiceOrderNo());
        Boolean lock = redisClient.getLock(lock_key, 1, 3000L);
        if (!lock) {
            return BaseResultUtil.fail(1002, "存在已下单、已开票或开票中的订单");
        }
        var errCode = 0;
        var errMessage = "";
        var invoiceStatus = InvoiceStatusEnum.InvoiceOpening;
        try {
            List<String> params = new ArrayList<>() {{
                add(JsonUtil.obj2String(openParam));
            }};

            AnyResponse openResult = trdMallcardClient.AnyMallCard(new AnyRequest("CreateNotifyBill", params, basicDataConfig.getTrdMallID()));
            errMessage = openResult.getMessage();

            if (openResult.getCode() == 1) {
                errCode = 1;
                var invoiceInfo = openResult.getFormatData(CreateInvoiceRetModel.class);
                if (invoiceInfo == null) {
                    order.setInvoiceID(openResult.getData());
                } else {
                    InvoiceDetailModel invoiceDetailModel = new InvoiceDetailModel();
                    invoiceDetailModel.setDrawer(invoceConfig.LinkMan);
                    invoiceDetailModel.setInvoiceNo(invoiceInfo.InvoiceNo);
                    invoiceDetailModel.setInvoiceCode(invoiceInfo.InvoiceCode);
                    invoiceDetailModel.setInvoiceCheckCode(invoiceInfo.InvoiceCheckCode);
                    order.setInvoiceDetail(invoiceDetailModel);
                    order.setInvoiceID(isNullOrDefault(invoiceInfo.InvoiceID, invoiceInfo.InvoiceNo));
                }
                order.setInvoiceTime(LocalDateTime.now());
                Update updateOrder = new Update();
                updateOrder.set("InvoiceID", order.getInvoiceID());
                updateOrder.set("InvoiceDetail", order.getInvoiceDetail());
                if (invoiceInfo != null && StringUtils.isNotBlank(invoiceInfo.InvoiceDate)) {
                    var invoiceDate = MyStrUtil.parseDateTime(invoiceInfo.InvoiceDate);
                    if (invoiceDate == null)
                        invoiceDate = LocalDateTime.now();
                    updateOrder.set("InvoiceTime", invoiceDate);
                    order.setInvoiceTime(invoiceDate);
                }
                if (StringUtils.isNotBlank(order.getInvoiceUrl()) && order.isHasInvoiceUrl()) {
                    updateOrder.set("HasInvoiceUrl", order.isHasInvoiceUrl());
                    updateOrder.set("InvoiceStatus", invoiceStatus);
                    updateOrder.set("InvoiceUrl", order.getInvoiceUrl());
                }
                // 立即更新开票ID
                invoiceOrderRepository.updateOne(new Query(Criteria.where(DBConst.ID).is(order.getId())),
                        updateOrder);
                AddInvoiceOrderLog(order, OrderLogEventEnum.OpenSuccess,
                        openResult.getData(), "开票申请");
            } else if (openResult.getCode() == -1)// 超时
            {
                errCode = -2;
                invoiceStatus = InvoiceStatusEnum.InvoiceTimeout;
                AddInvoiceOrderLog(order, OrderLogEventEnum.OpenTimeout,
                        openResult.getMessage(), "开票申请");
            } else {
                errCode = 1009;
                errMessage = String.format("%s/%s%s", "开票失败",
                        openResult.getMessage(),
                        order.getPlatformName());
                invoiceStatus = InvoiceStatusEnum.InvoiceApplyFail;
                AddInvoiceOrderLog(order, OrderLogEventEnum.OpenFail,
                        openResult.getMessage(), "开票申请");
            }
        } catch (Exception ex) {
            invoiceStatus = InvoiceStatusEnum.InvoiceFail;
            errCode = 1008;
            errMessage = "开票异常";
            AddInvoiceOrderLog(order, OrderLogEventEnum.OpenFail, ExptUtil.getStackTrace(ex), "开票申请");
        } finally {
            redisClient.releaseLock(lock_key);
        }

        //4. 更新订单
        Update update = new Update();
        update.set("InvoiceType", order.getInvoiceType());
        update.set("InvoicingType", order.getInvoicingType());
        update.set("Purchaser", order.getPurchaser());
        update.set("SalesTaxName", order.getSalesTaxName());
        update.set("SalesTaxNo", order.getSalesTaxNo());
        update.set("InvoiceTime", order.getInvoiceTime());
        update.set("Platform", order.getPlatform());
        update.set("PlatformName", order.getPlatformName());
        update.set("LastUpdateTime", LocalDateTime.now());
        update.set("UID", request.UID);
        // 邮箱
        if (StringUtils.isNotBlank(request.Email)) {
            update.set("Email", request.Email);
            update.set("EmailStatus", EmailStatusEnum.ToBeSent);
        }

        order = invoiceOrderRepository.findOneAndUpdate(new Query(Criteria.where(DBConst.ID).is(order.getId())), update);
        if (order.getInvoiceStatus() != InvoiceStatusEnum.InvoiceSuccess) {
            invoiceOrderRepository.updateInvoiceStatus(order.getId(), invoiceStatus);
            order.setInvoiceStatus(invoiceStatus);
        }
        // 此处发出事件
        rabbitMQClient.sendMessage("invoice.orderstatus.change",
                new InvoiceOrderStatusChangeModel(order));

        return new BaseResult(errCode, errMessage, new OpenInvoiceModel(order.getId(), order.getInvoiceID()));
    }

    private Pair<List<String>,List<String>> getOfflineOrderNos(InvoiceOrder order) {
        if (order == null || order.getOrderList() == null) {
            return Pair.of(new ArrayList<>(),new ArrayList<>());
        }
        List<String> list = new ArrayList<>();
        List<String> mcList = new ArrayList<>();
        for (var item : order.getOrderList()) {
            if (StringUtils.isNotBlank(item.getOfflineOrderNo())) {
                list.add(item.getOfflineOrderNo());
            }
            if (StringUtils.isNotBlank(item.getOrderNo())) {
                mcList.add(item.getOrderNo());
            }
        }
        return Pair.of(mcList,list);
    }

    private String getRemark(InvoiceConfig_CEModel invoiceConfig, TaxInfo taxInfo) {
        var remark = "";
        if (taxInfo != null) {
            remark = taxInfo.getRemark();
        }
        if (StringUtils.isBlank(remark)) {
            return isNullOrDefault(invoiceConfig.Remark, "");
        } else {
            if (invoiceConfig.OpenRemark && StringUtils.isNotBlank(invoiceConfig.Remark)) {
                return invoiceConfig.Remark + "  " + remark;
            } else {
                return remark;
            }
        }
    }

    public BaseResult<Integer> queryInvoiceStatus(QueryInvoiceStatusRequest request) {
        if (request.UID == 0)
            request.UID = LoginUtil.getUserId();
        var order = invoiceOrderRepository.get(Criteria.where("MallID")
                .is(request.MallID)
                .and("UID").is(request.UID)
                .and("InvoiceOrderNo").is(request.InvoiceOrderNo));
        if (order == null) {
            return BaseResultUtil.fail(1007, "开票订单无效");
        }
        return BaseResultUtil.fail(order.getInvoiceStatus().getCode(), order.getInvoiceStatus().getDesc());
    }

    public BaseResult<Integer> sendInvoiceEmail(SendEmailRequest request) {
        var order = invoiceOrderRepository.get(Criteria.where("MallID")
                .is(request.getMallID())
                .and("InvoiceOrderNo").is(request.getInvoiceOrderNo()));
        if (order == null) {
            return BaseResultUtil.fail(1007, "开票订单无效");
        }
        InvoiceConfig_CEModel invoiceConfig = getInvoiceConfig(order.getMallID(), order.getBusinessNumber(), order.getBusinessType());
        if (invoiceConfig == null) {
            return BaseResultUtil.fail(1005, "无效的开票配置");
        }
        if (invoiceConfig.Platform == 10 && StringUtils.isBlank(request.getMobile())) {
            return BaseResultUtil.fail(1015, "手机号不能为空");
        }
        var emailStatus = EmailStatusEnum.ToBeSent;
        if (StringUtils.isBlank(request.getEmail())) {
            emailStatus = EmailStatusEnum.NotInput;
        }
        var sMSStatus = SMSStatusEnum.ToBeSent;
        if (StringUtils.isBlank(request.getMobile())) {
            sMSStatus = SMSStatusEnum.NotInput;
        }
        Update update = new Update();
        update.set("Email", request.getEmail());
        update.set("EmailStatus", emailStatus);
        update.set("SMSStatus", sMSStatus);
        update.set("Mobile", request.getMobile());
        invoiceOrderRepository.findOneAndUpdate(new Query(Criteria.where(DBConst.ID).is(order.getId())), update);
        return BaseResultUtil.success();
    }

    public BaseResult refreshField(RefreshFieldRequest request) {
        var basicDataList = basicDataConfigRepository.getList(new Query(Criteria.where("dataType").is(1)
                .and(DBConst.IS_DEL).ne(true)));
        for (BasicDataConfig dataconfig : basicDataList) {
            Update update = new Update();
            update.set("BusinessTypeName", dataconfig.getDataName());
            Criteria criteria = Criteria.where(DBConst.ID).gte(request.StartId).lte(request.EndId)
                    .and("BusinessTypeName").isNull().and("BusinessType").is(dataconfig.getDataValue());
            invoiceOrderRepository.updateMany(new Query(criteria), update);
        }


        var basicDataList2 = basicDataConfigRepository.getList(new Query(Criteria.where("dataType").is(2)
                .and(DBConst.IS_DEL).ne(true)));
        for (BasicDataConfig dataconfig : basicDataList2) {
            Update update = new Update();
            update.set("PlatformName", dataconfig.getDataName());
            Criteria criteria = Criteria.where(DBConst.ID).gte(request.StartId).lte(request.EndId)
                    .and("PlatformName").isNull().and("Platform").is(dataconfig.getDataValue());
            invoiceOrderRepository.updateMany(new Query(criteria), update);
        }

        return BaseResultUtil.success();
    }
}
