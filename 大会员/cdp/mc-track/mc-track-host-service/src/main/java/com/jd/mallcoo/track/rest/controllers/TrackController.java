package com.jd.mallcoo.track.rest.controllers;

import com.jd.mallcoo.framework.utils.JsonUtil;
import com.jd.mallcoo.framework.utils.UrlUtil;
import com.jd.mallcoo.track.message.mq.enums.TrackMarkType;
import com.jd.mallcoo.track.message.mq.model.Loc;
import com.jd.mallcoo.track.message.mq.model.TrackEvent;
import com.jd.mallcoo.track.message.mq.model.TrackPage;
import com.jd.mallcoo.track.message.mq.model.TrackPageVisit;
import com.jd.mallcoo.track.rest.handlermethodargumentresolver.RequestParamRectifier;
import com.jd.mallcoo.track.service.pagevisit.PageVisitService;
import com.jd.mallcoo.track.service.sender.ISendMsgService;
import com.jd.mallcoo.track.vmModel.TrackModel;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.validation.annotation.Validated;
import org.springframework.web.bind.annotation.*;

import javax.validation.constraints.NotBlank;
import java.util.Date;
import java.util.List;
import java.util.Optional;

/**
 * 埋点数据采集控制器，提供页面浏览、事件追踪、页面访问等埋点数据上报接口。
 * <p>支持 GET 和 POST 两种请求方式，将埋点数据发送到 Kafka 消息队列。</p>
 *
 * @author gonghaimin
 */
@RestController
@RequestMapping("/api")
@Validated
public class TrackController {

    /**
     * 页面访问域名后缀配置
     */
    @Value("${page_visit_domain_suffix}")
    private String pageVisitDomainSuffix;

    /**
     * 消息发送服务
     */
    private ISendMsgService sendMsgService;

    /**
     * 页面访问服务
     */
    private PageVisitService pageVisitService;

    /**
     * 构造函数
     *
     * @param sendMsgService 消息发送服务
     * @param pageVisitService 页面访问服务
     */
    public TrackController(ISendMsgService sendMsgService, PageVisitService pageVisitService) {
        this.sendMsgService = sendMsgService;
        this.pageVisitService = pageVisitService;
    }

    /**
     * 标识验证正则表达式
     */
    private static String pattern = "^\\{.*\\}$";

    /**
     * 标识验证错误消息
     */
    private static String message = "mrk必填且不能为undefined和json字符串";


    /**
     * @param mid  : MallID
     * @param sid  : ShopID
     * @param csrc : 应用容器的来源
     * @param src  : 应用数据来源
     * @param psrc : 上一页应用数据来源
     * @param mrk  : 当前页标识
     * @param pmrk : 上一页标识
     * @param uuid : 用户标示
     * @param uid  : 登录用户ID
     * @param _r   : 绑定的ID
     * @param _rt  : 团购名称、促销名称、活动名称或者其他ID对应的名称
     * @param _pv  : 手机系统版本
     * @param _c   : 城市
     * @param _lo  : 百度地图经度
     * @param _la  : 百度地图维度
     * @param _mb  : 手机品牌
     * @param ss   : 推广渠道
     * @param an   : 渠道名称
     * @param path : 页面路径
     * @param sc   : 小程序场景值
     * @param pt   : 上一页访问时间
     * @param type : 标识类型 默认静态标识  1静态标识 2动态标识
     * @param _ad  : 应用ID
     * @param _an  : 应用名
     * @return
     * @author gonghaimin
     */
    @RequestMapping(value = "/trackPageview", method = {RequestMethod.GET, RequestMethod.POST})
    public void page(
            @RequestParamRectifier(defaultValue = "0") Long mid,
            @RequestParamRectifier(defaultValue = "0", required = false) Long sid,
            @RequestParamRectifier(defaultValue = "0", required = false) Long csrc,
            @RequestParamRectifier(defaultValue = "0", required = false) Long src,
            @RequestParamRectifier(defaultValue = "0", required = false) Long psrc,
            String mrk,
            String pmrk,
            String uuid,
            @RequestParamRectifier(defaultValue = "0", required = false) Long uid,
            String _r,
            String _rt,
            String _pv,
            String _c,
            Double _lo,
            Double _la,
            String _mb,
            String ss,
            String an,
            String path,
            Long sc,
            String pt,
            @RequestParamRectifier(defaultValue = "1") TrackMarkType type,
            String _ad,
            String _an) throws Exception {
        checkMark(mrk);
        TrackPage model = new TrackPage();
        model.setAppId(_ad);
        model.setAppsName(_an);
        model.setPath(path);
        model.setAppName(an);
        model.setPromotionChannel(ss);
        model.setMobileBrand(_mb);
        model.setType(type);
        model.setMallID(mid);
        model.setShopID(sid);
        model.setContainerSource(csrc);
        model.setSource(src);
        model.setPreSource(psrc);
        model.setPathScene(sc);
        model.setMark(mrk);
        model.setPreMark(pmrk);
        model.setUUID(uuid);
        model.setUserID(uid);
        model.setMobileSysVersion(_pv);
        model.setCity(_c);
        model.setRefID(_r);
        model.setPrePageVisitTime(pt);
        if (StringUtils.isNotBlank(_rt)) {
            model.setRefName(UrlUtil.urlDecode(_rt));
        }
        if (_lo != null && _la != null) {
            Loc loc = new Loc();
            loc.setLatitude(_la);
            loc.setLongitude(_lo);
            model.setLoc(loc);
        }
        model.setCreateTime(new Date());
        var json = JsonUtil.serialize(model);
        sendMsgService.sendPageLog(json);
    }

    @PostMapping("/trackPage")
    public void trackPage(@RequestBody List<TrackModel> trackModels) {
        if (trackModels == null || trackModels.isEmpty()) {
            return;
        }
        for (var x : trackModels) {
            var pageInfo = x.getPageInfo();
            if (pageInfo == null || StringUtils.isBlank(pageInfo.getMark())) {
                continue;
            }

            var model = new TrackPage();
            model.setAppName(x.getAppName());
            model.setPromotionChannel(x.getPromotionChannel());
            model.setMobileBrand(x.getMobileBrand());
            model.setMobileSysVersion(x.getMobileSysVersion());
            model.setMallID(Optional.ofNullable(x.getMallID()).orElse(0L));
            model.setShopID(Optional.ofNullable(x.getShopID()).orElse(0L));
            model.setUUID(x.getUUID());
            model.setUserID(Optional.ofNullable(x.getUserID()).orElse(0L));
            model.setRefName(x.getRefName());
            model.setRefID(x.getRefID());
            model.setType(Optional.ofNullable(pageInfo.getType()).orElse(TrackMarkType.Static));
            model.setMark(pageInfo.getMark());
            model.setPreMark(pageInfo.getPreMark());
            model.setContainerSource(pageInfo.getContainerSource());
            model.setSource(pageInfo.getSource());
            model.setPreSource(pageInfo.getPreSource());
            var location = x.getLocation();
            if (location != null) {
                model.setCity(location.getCity());
                if (location.getLatitude() != null && location.getLongitude() != null) {
                    Loc loc = new Loc();
                    loc.setLatitude(location.getLatitude());
                    loc.setLongitude(location.getLongitude());
                    model.setLoc(loc);
                }
            }
            model.setCreateTime(new Date());
            var json = JsonUtil.serialize(model);
            sendMsgService.sendPageLog(json);
        }
    }

    /**
     * 上报事件埋点数据
     * <p>支持 GET 和 POST 两种请求方式，用于记录用户行为事件信息。</p>
     *
     * @param mid    : MallID，商城 ID
     * @param sid    : ShopID，店铺 ID
     * @param csrc   : 应用容器的来源
     * @param src    : 应用数据来源
     * @param premrk : 上一动作标识
     * @param mrk    : 当前动作标识
     * @param uuid   : 用户标识
     * @param uid    : 登录用户ID
     * @param _r     : 绑定的ID
     * @param _rt    : 团购名称、促销名称、活动名称或者其他ID对应的名称
     * @param _c     : 城市
     * @param _lo    : 百度地图经度
     * @param _la    : 百度地图维度
     * @param _mb    : 手机品牌
     * @param ss     : 推广渠道
     * @param an     : 渠道名称
     * @param _pv    : 手机系统版本
     * @param _in    : 用户点击图标地址
     * @param _iu    : 用户点击图标名称
     * @param cmrk   : 所属页面标识
     * @param sc     : 小程序场景值
     * @param type   : 标识类型，默认静态标识  1-静态标识 2-动态标识
     * @param _ad    : 应用ID
     * @param _an    : 应用名
     * @throws Exception 参数验证异常
     */
    @RequestMapping(value = "/trackEvent", method = {RequestMethod.GET, RequestMethod.POST})
    public void trackEvent(
            @RequestParamRectifier(defaultValue = "0") Long mid,
            @RequestParamRectifier(defaultValue = "0", required = false) Long sid,
            @RequestParamRectifier(defaultValue = "0", required = false) Long csrc,
            @RequestParamRectifier(defaultValue = "0", required = false) Long src,
            String premrk,
            String mrk,
            String uuid,
            @RequestParamRectifier(defaultValue = "0", required = false) Long uid,
            String _r,
            String _rt,
            String _c,
            Double _lo,
            Double _la,
            String _mb,
            String ss,
            String an,
            String _pv,
            String _iu,
            String _in,
            String cmrk,
            Long sc,
            @RequestParamRectifier(defaultValue = "1") TrackMarkType type,
            String _ad,
            String _an) throws Exception {
        checkMark(mrk);
        TrackEvent model = new TrackEvent();
        model.setAppId(_ad);
        model.setAppsName(_an);
        model.setCmrk(cmrk);
        model.setAppName(an);
        model.setPromotionChannel(ss);
        model.setMobileBrand(_mb);
        model.setType(type);
        model.setMallID(mid);
        model.setShopID(sid);
        model.setContainerSource(csrc);
        model.setSource(src);
        model.setMark(mrk);
        model.setPreMark(premrk);
        model.setUUID(uuid);
        model.setUserID(uid);
        model.setCity(_c);
        model.setRefID(_r);
        model.setMobileSysVersion(_pv);
        model.setIconName(_in);
        model.setIconUrl(_iu);
        model.setPathScene(sc);
        if (StringUtils.isNotBlank(_rt)) {
            model.setRefName(UrlUtil.urlDecode(_rt));
        }
        if (_lo != null && _la != null) {
            Loc loc = new Loc();
            loc.setLatitude(_la);
            loc.setLongitude(_lo);
            model.setLoc(loc);
        }
        model.setCreateTime(new Date());
        var json = JsonUtil.serialize(model);
        sendMsgService.sendEventLog(json);
    }

    @GetMapping("/health")
    public String health() {
        return "track";
    }

    /*
     *
     * @author gonghaimin
     * @param vt : 页面访问开始时间
     * @param lt : 页面访问离开时间
     * @param uid : 登录用户ID
     * @param url : 页面地址
     */
    @RequestMapping(value = "/track/pageVisit", method = {RequestMethod.GET, RequestMethod.POST})
    public void trackPageVisit(
            @NotBlank(message = "参数不能为空") String vt,
            @NotBlank(message = "参数不能为空") String lt,
            @NotBlank(message = "参数不能为空") String uid,
            @NotBlank(message = "参数不能为空") String url) {
        if (StringUtils.isBlank(url) || !url.contains(pageVisitDomainSuffix))
            return;

        var pageVisit = new TrackPageVisit();
        pageVisit.leaveTime = lt;
        pageVisit.visitTime = vt;
        pageVisit.userID = uid;
        pageVisit.url = url;
        pageVisitService.process(pageVisit);
        pageVisit.setCreateTime(new Date());
        pageVisit.url = url;
        var json = JsonUtil.serialize(pageVisit);
        sendMsgService.sendPageVisitLog(json);
    }

    @GetMapping("/page/visit/mark")
    public Object generateMark(String url) {
        if (StringUtils.isBlank(url) || !url.contains(pageVisitDomainSuffix))
            return null;

        return pageVisitService.process(url);
    }

    private void checkMark(String mrk) throws Exception {
        if (StringUtils.isBlank(mrk)) {
            throw new IllegalArgumentException(message);
        }
        if (mrk.matches(pattern)) {
            throw new IllegalArgumentException(message);
        }
    }
}
