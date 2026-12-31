package com.jd.mallcoo.custom.host.mp.web.controller;

import com.google.zxing.WriterException;
import com.jd.mallcoo.custom.common.annotations.IgnoreResponseBodyAdvice;
import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.common.utils.QRCodeUtil;
import com.jd.mallcoo.custom.host.mp.web.advice.FileType;
import com.jd.mallcoo.custom.host.mp.web.core.PermissionList;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.mp.contract.base.ChangeStatusRequest;
import com.jd.mallcoo.custom.mp.contract.base.IdRequest;
import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.dto.tianhuan.GreenActiveRewardlistRequest;
import com.jd.mallcoo.custom.mp.contract.dto.yidigang.*;
import com.jd.mallcoo.custom.mp.contract.dto.yidigang.greentask.*;
import com.jd.mallcoo.custom.mp.contract.request.yidigang.*;
import com.jd.mallcoo.custom.mp.contract.response.yidigang.QryConfigRes;
import com.jd.mallcoo.custom.mp.contract.response.yidigang.QryInvoicingConfigRes;
import com.jd.mallcoo.custom.mp.contract.response.yidigang.QryMonthCarInfoPageRes;
import com.jd.mallcoo.custom.mp.contract.response.yidigang.QryMonthCarUserPageRes;
import com.jd.mallcoo.custom.mp.contract.response.yidigang.QryPayOrderInfoPageRes;
import com.jd.mallcoo.custom.mpcore.service.custom.YiDiGangService;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.http.ResponseEntity;
import org.springframework.web.bind.annotation.*;
import org.springframework.web.multipart.MultipartFile;
import org.yaml.snakeyaml.events.Event;

import javax.imageio.ImageIO;
import javax.servlet.http.HttpServletResponse;
import javax.validation.Valid;
import java.awt.image.BufferedImage;
import java.io.ByteArrayOutputStream;
import java.io.IOException;
import java.io.InputStream;
import java.net.URLEncoder;
import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.ArrayList;
import java.util.List;
import java.util.zip.ZipEntry;
import java.util.zip.ZipOutputStream;


@RestController
@RequestMapping("/YiDiGangMp")
@Api(tags = "颐堤港月租车相关后台接口")
public class YiDiGangMpController extends BaseController {

    @Autowired
    private YiDiGangService yiDiGangService;

    @Value("${custom.api.url}")
    private String cUrl;

    @RequestMapping(value = "/queryUsergroup", method = RequestMethod.POST)
    @ApiOperation("查询停简单用户组")
    @CheckPermission(PermissionList.YDG_MP_GLOBAL_CONFIG)
    public BizResult<List<QueryUsergroupResponse.UserGroup>> queryUsergroup(@RequestBody BaseMallIDRequest request) {
        return getResult(x -> yiDiGangService.queryUsergroup(x), request);
    }

    @RequestMapping(value = "/getydgCompanys", method = RequestMethod.POST)
    @ApiOperation("查询颐堤港公司")
    public BizResult<List<CompanyResponse>> getydgCompanys(@RequestBody BaseMallIDRequest request) {
        return getResult(x -> yiDiGangService.getydgCompanys(x), request);
    }

    @RequestMapping(value = "/getYDGUserTypes", method = RequestMethod.POST)
    @ApiOperation("查询月租车分类列表")
    public BizResult<Pager<GetYDGUserTypeResponse>> getYDGUserTypes(@RequestBody GetYDGUserTypeRequest request) {
        return getResult(x -> yiDiGangService.getYDGUserTypes(x), request);
    }

    @RequestMapping(value = "/saveYDGUserType", method = RequestMethod.POST)
    @ApiOperation("保存月租车分类")
    public BizResult<Boolean> saveYDGUserType(@RequestBody SaveYDGUserTypeRequest request) {
        return getResult(x -> yiDiGangService.saveYDGUserType(x), request);
    }

    @RequestMapping(value = "/changeYDGUserTypeStatus", method = RequestMethod.POST)
    @ApiOperation("修改月租车分类状态")
    public BizResult<Boolean> changeYDGUserTypeStatus(@RequestBody ChangeYDGUserTypeStatusRequest request) {
        return getResult(x -> yiDiGangService.changeYDGUserTypeStatus(x), request);
    }


    @RequestMapping(value = "/qryGlobalConfig", method = RequestMethod.POST)
    @ApiOperation("全局配置查询")
    @CheckPermission(PermissionList.YDG_MP_GLOBAL_CONFIG)
    public BizResult<QryConfigRes> qryGlobalConfig(@RequestBody QryConfigRequest request) {
        return yiDiGangService.qryGlobalConfig(request);
    }

    @RequestMapping(value = "/saveGlobalConfig", method = RequestMethod.POST)
    @ApiOperation("全局配置保存")
    @CheckPermission(PermissionList.YDG_MP_GLOBAL_CONFIG)
    public BizResult<Boolean> saveGlobalConfig(@RequestBody SaveConfigRequest request) {
        return yiDiGangService.SaveConfig(request);
    }

    @RequestMapping(value = "/qryMonthCarUserPage", method = RequestMethod.POST)
    @ApiOperation("月租车用户列表分页查询")
    @CheckPermission(PermissionList.YDG_MP_CAR_USER)
    public BizResult<Pager<QryMonthCarUserPageRes>> qryMonthCarUserPage(@RequestBody QryMonthCarUserPageReq req) {
        return yiDiGangService.qryMonthCarUserPage(req);
    }

    @ApiOperation("月租车用户列表导出")
    @GetMapping("/qryMonthCarUserPageExport")
    @IgnoreResponseBodyAdvice
    @CheckPermission(PermissionList.YDG_MP_CAR_USER)
    public ResponseEntity<byte[]> qryMonthCarUserPageExport(QryMonthCarUserPageReq req) throws Exception {
        req.setPageIndex(0);
        Pager<QryMonthCarUserPageRes> data = yiDiGangService.qryMonthCarUserPage(req).getData();
        return export(data.getData(), QryMonthCarUserPageRes.class, "月租车用户信息");
    }

    @RequestMapping(value = "/qryMonthCarUserDetial", method = RequestMethod.POST)
    @ApiOperation("月租车用户详情")
    @CheckPermission(PermissionList.YDG_MP_CAR_USER)
    public BizResult<QryMonthCarUserPageRes> qryMonthCarUserDetial(@RequestBody QryMonthCarUserReq req) {
        return yiDiGangService.qryMonthCarUserDetial(req);
    }

    @RequestMapping(value = "/updateMonthCarUser", method = RequestMethod.POST)
    @ApiOperation("冻结、解冻/解绑月租车用户")
    @CheckPermission(PermissionList.YDG_MP_CAR_USER)
    public BizResult<Boolean> updateMonthCarUser(@RequestBody @Valid UpdateMonthCarUserReq req) {
        return yiDiGangService.updateMonthCarUser(req);
    }

    @RequestMapping(value = "/qryMonthCarInfoPage", method = RequestMethod.POST)
    @ApiOperation("月租车辆列表分页查询")
    @CheckPermission(PermissionList.YDG_MP_CAR_INFO)
    public BizResult<Pager<QryMonthCarInfoPageRes>> qryMonthCarInfoPage(@RequestBody QryMonthCarInfoPageReq req) {
        return yiDiGangService.qryMonthCarInfoPage(req);
    }

    @ApiOperation("月租车辆列表导出")
    @GetMapping("/downloadMonthCarInfo")
    @IgnoreResponseBodyAdvice
    @CheckPermission(PermissionList.YDG_MP_CAR_INFO)
    public ResponseEntity<byte[]> downloadMonthCarInfo(QryMonthCarInfoPageReq req) throws Exception {
        req.setPageIndex(0);
        Pager<QryMonthCarInfoPageRes> data = yiDiGangService.qryMonthCarInfoPage(req).getData();
        return export(data.getData(), QryMonthCarInfoPageRes.class, "月租车车辆信息");
    }

    @RequestMapping(value = "/qryPayOrderInfoPage", method = RequestMethod.POST)
    @ApiOperation("缴费订单列表分页查询")
    @CheckPermission(PermissionList.YDG_MP_PAY_ORDER)
    public BizResult<Pager<QryPayOrderInfoPageRes>> qryPayOrderInfoPage(@RequestBody QryPayOrderInfoPageReq req) {
        return yiDiGangService.qryPayOrderInfoPage(req);
    }

    @ApiOperation("缴费订单列表导出")
    @GetMapping("/downloadPayOrderInfo")
    @IgnoreResponseBodyAdvice
    @CheckPermission(PermissionList.YDG_MP_PAY_ORDER)
    public ResponseEntity<byte[]> downloadPayOrderInfo(QryPayOrderInfoPageReq req) throws Exception {
        req.setPageIndex(0);
        Pager<QryPayOrderInfoPageRes> data = yiDiGangService.qryPayOrderInfoPage(req).getData();
        return export(data.getData(), QryPayOrderInfoPageRes.class, "缴费订单记录");
    }

    @RequestMapping(value = "/changeOrderTime", method = RequestMethod.POST)
    @CheckPermission(PermissionList.YDG_MP_PAY_ORDER)
    public BizResult<Boolean> changeOrderTime(@RequestBody ChangeOrderTimeRequest req) {
        return getResult(x -> yiDiGangService.changeOrderTime(x), req);
    }


    @RequestMapping(value = "/qryInvoicingConfig", method = RequestMethod.POST)
    @ApiOperation("查询开票配置")
    @CheckPermission(PermissionList.YDG_MP_PAY_ORDER)
    public BizResult<QryInvoicingConfigRes> qryInvoicingConfig(@RequestBody QryInvoicingConfigReq request) {
        return yiDiGangService.qryInvoicingConfig(request);
    }

    @RequestMapping(value = "/saveInvoicingConfig", method = RequestMethod.POST)
    @ApiOperation("开票配置保存")
    @CheckPermission(PermissionList.YDG_MP_PAY_ORDER)
    public BizResult<Boolean> saveInvoicingConfig(@RequestBody @Valid SaveInvoicingConfigReq request) {
        return yiDiGangService.saveInvoicingConfig(request);
    }

    //region 白名单
    @RequestMapping(value = "/getWhiteList", method = RequestMethod.POST)
    @ApiOperation("白名单列表")
    @CheckPermission(PermissionList.YDG_MP_WhiteUser)
    public BizResult<Pager<GetWhiteListResponse>> getWhiteList(@RequestBody GetWhiteListRequest request) {
        return getResult(x -> yiDiGangService.getWhiteList(x), request);
    }

    @RequestMapping(value = "/saveWhiteUser", method = RequestMethod.POST)
    @ApiOperation("保存白名单")
    @CheckPermission(PermissionList.YDG_MP_WhiteUser)
    public BizResult<Boolean> saveWhiteUser(@RequestBody SaveWhiteUserRequest request) {
        return getResult(x -> yiDiGangService.saveWhiteUser(x), request);
    }

    @RequestMapping(value = "/delWhiteUser", method = RequestMethod.POST)
    @ApiOperation("删除白名单用户")
    @CheckPermission(PermissionList.YDG_MP_WhiteUser)
    public BizResult<Boolean> delWhiteUser(@RequestBody IdRequest request) {
        return getResult(x -> yiDiGangService.delWhiteUser(x), request);
    }

    @RequestMapping(value = "/changeWhiteUserStauts", method = RequestMethod.POST)
    @ApiOperation("更新白名单状态")
    @CheckPermission(PermissionList.YDG_MP_WhiteUser)
    public BizResult<Boolean> changeWhiteUserStauts(@RequestBody ChangeStatusRequest request) {
        return getResult(x -> yiDiGangService.changeWhiteUserStauts(x), request);
    }

    @ApiOperation("导出白名单")
    @GetMapping("/downloadWhiteUser")
    @IgnoreResponseBodyAdvice
    public ResponseEntity<byte[]> downloadPayOrderInfo(GetWhiteListRequest request) throws Exception {
        request.cancelPage();
        Pager<GetWhiteListResponse> data = yiDiGangService.getWhiteList(request);
        return export(data.getData(), GetWhiteListResponse.class, "白名单列表");
    }

    @PostMapping("/importWhiteUser")
    @FileType({"xlsx", "xls"})
    @ApiOperation("导入白名单")
    public BizResult<Boolean> importWhiteUser(MultipartFile file, @RequestParam Long mallID) throws IOException {
        if (file == null) {
            throw new BizException(0, "请上传文件");
        }
        InputStream inputStream = file.getInputStream();
        var val = yiDiGangService.importWhiteUser(inputStream, mallID);
        return new BizResult(val);
    }


    //endregion


    //region 精选商户、人气新品
    @RequestMapping(value = "/GetShopList", method = RequestMethod.POST)
    @ApiOperation("商户列表")
    public BizResult<List<GetShopInfoModel>> getShopList(@RequestBody GetShopListRequest request) {
        return getResult(x -> yiDiGangService.getShopList(x), request);
    }

    @RequestMapping(value = "/GetProductList", method = RequestMethod.POST)
    @ApiOperation("商品列表")
    public BizResult<List<GetProductInfoModel>> getProductList(@RequestBody GetProductRequest request) {
        return getResult(x -> yiDiGangService.getProductList(x), request);
    }

    @RequestMapping(value = "/GetSelectShopList", method = RequestMethod.POST)
    @ApiOperation("精选商户列表")
    @CheckPermission(PermissionList.YDG_MP_SelectShop)
    public BizResult<Pager<SelectShopDto>> getSelectShopList(@RequestBody GetSelectShopListRequest request) {
        return getResult(x -> yiDiGangService.getSelectShopList(x), request);
    }

    @RequestMapping(value = "/GetSelectProductList", method = RequestMethod.POST)
    @ApiOperation("精选商品列表")
    @CheckPermission(PermissionList.YDG_MP_SelectProduct)
    public BizResult<Pager<SelectProductDto>> getSelectProductList(@RequestBody GetSelectProductRequest request) {
        return getResult(x -> yiDiGangService.getSelectProductList(x), request);
    }

    @RequestMapping(value = "/UpdateSelectShop", method = RequestMethod.POST)
    @ApiOperation("编辑精选商户")
    @CheckPermission(PermissionList.YDG_MP_SelectShop)
    public BizResult<Boolean> updateSelectShop(@RequestBody UpdateShopInfoRequest request) {
        return getResult(x -> yiDiGangService.updateSelectShop(x), request);
    }

    @RequestMapping(value = "/UpdateSelectProduct", method = RequestMethod.POST)
    @ApiOperation("编辑精选商品")
    @CheckPermission(PermissionList.YDG_MP_SelectProduct)
    public BizResult<Boolean> updateSelectProduct(@RequestBody UpdateProductInfoRequest request) {
        return getResult(x -> yiDiGangService.updateSelectProduct(x), request);
    }

    @RequestMapping(value = "/DeleteShopOrProduct", method = RequestMethod.POST)
    @ApiOperation("删除商户或商品")
    public BizResult<Boolean> deleteShopOrProduct(@RequestBody DeleteShopOrProductRequest request) {
        return getResult(x -> yiDiGangService.deleteShopOrProduct(x), request);
    }

    @ApiOperation("精选商户导出")
    @CheckPermission(PermissionList.YDG_MP_SelectShop_Export)
    @RequestMapping(value = "/DownloadSelectShopList", method = RequestMethod.GET)
    @IgnoreResponseBodyAdvice
    public ResponseEntity<byte[]> downloadSelectShopList(
            GetSelectShopListRequest request) throws Exception {
        request.setPageIndex(0);
        var data = yiDiGangService.getSelectShopList(request).getData();
        String fileName = "精选商户列表-" + LocalDateTime.now().format(DateTimeFormatter.ofPattern("yyyyMMddHHmmssSSS")) + ".xlsx";
        return easyExcelExport(data, SelectShopDto.class, fileName);
    }

    @ApiOperation("精选商品导出")
    @CheckPermission(PermissionList.YDG_MP_SelectProduct_Export)
    @RequestMapping(value = "/DownloadSelectProductList", method = RequestMethod.GET)
    @IgnoreResponseBodyAdvice
    public ResponseEntity<byte[]> downloadSelectProductList(
            GetSelectProductRequest request) throws Exception {
        request.setPageIndex(0);
        var data = yiDiGangService.getSelectProductList(request).getData();
        String fileName = "精选商品列表-" + LocalDateTime.now().format(DateTimeFormatter.ofPattern("yyyyMMddHHmmssSSS")) + ".xlsx";
        return easyExcelExport(data, SelectProductDto.class, fileName);
    }

    //endregion 精选商户、人气新品


    //region 售票活动 绑定
    @RequestMapping(value = "/GetActivityTicketList", method = RequestMethod.POST)
    @ApiOperation("活动绑定列表")
    @CheckPermission(PermissionList.YDG_MP_ActivityTicket)
    public BizResult<Pager<GetActivityTicketResponse>> GetActivityTicketList(@RequestBody GetActivityTicketListRequest request) {
        return getResult(x -> yiDiGangService.getActivityTicketList(x), request);
    }

    @RequestMapping(value = "/GetActivityTicketConfig", method = RequestMethod.POST)
    @ApiOperation("活动绑定配置")
    @CheckPermission(PermissionList.YDG_MP_ActivityTicket)
    public BizResult<GetActivityTicketResponse> GetActivityTicketConfig(@RequestBody IdRequest request) {
        return getResult(x -> yiDiGangService.getActivityTicketConfig(x), request);
    }


    @RequestMapping(value = "/SaveActivityTicketConfig", method = RequestMethod.POST)
    @ApiOperation("保存活动绑定配置")
    @CheckPermission(PermissionList.YDG_MP_ActivityTicket)
    public BizResult<Boolean> SaveActivityTicketConfig(@RequestBody SaveActivityTicketRequest request) {
        return getResult(x -> yiDiGangService.saveActivityTicketConfig(x), request);
    }

    @RequestMapping(value = "/DeleteActivityTicketConfig", method = RequestMethod.POST)
    @ApiOperation("删除绑定配置")
    public BizResult<Boolean> deleteActivityTicketConfig(@RequestBody IdRequest request) {
        return getResult(x -> yiDiGangService.deleteActivityTicketConfig(x), request);
    }


    //endregion

    //region 绿意值
    @RequestMapping(value = "/SaveGlobalGreenValue", method = RequestMethod.POST)
    @CheckPermission(PermissionList.YDG_MP_GlobalGreenValue)
    public BizResult<Boolean> SaveGlobalGreenValue(@RequestBody SaveGlobalGreenValueRequest request) {
        return getResult(x -> yiDiGangService.SaveGlobalGreenValue(x), request);
    }

    @RequestMapping(value = "/getGlobalGreenValue", method = RequestMethod.POST)
    @CheckPermission(PermissionList.YDG_MP_GlobalGreenValue)
    public BizResult<GlobalGreenValueResponse> getGlobalGreenValue(@RequestBody BaseMallIDRequest request) {
        return getResult(x -> yiDiGangService.getGlobalGreenValue(x), request);
    }

    @RequestMapping(value = "/greenTasks", method = RequestMethod.POST)
    @CheckPermission(PermissionList.YDG_MP_Task)
    public BizResult<com.jd.mallcoo.contract.Pager<GreenValueTaskRespose>> greenTasks(@RequestBody GreenTasksRequest request) {
        return getResult(x -> yiDiGangService.greenTasks(x), request);
    }

    @RequestMapping(value = "/getGreenTask", method = RequestMethod.POST)
    @CheckPermission(PermissionList.YDG_MP_Task)
    public BizResult<GreenValueTaskRespose> getGreenTask(@RequestBody IdRequest request) {
        return getResult(x -> yiDiGangService.getGreenTask(x), request);
    }

    @GetMapping("/downloadPoint")
    public void downloadImagesAsZip(HttpServletResponse response, IdRequest request) throws IOException, WriterException {
        var task = yiDiGangService.getGreenTask(request);
        if (task.getTaskType() != 5) {
            throw new BizException(0, "该任务类型不支持导出打卡点");
        }
        response.setStatus(HttpServletResponse.SC_OK);
        response.setContentType("application/zip");
        response.setHeader("Content-Disposition", String.format("attachment; filename=\"%s.zip\"", URLEncoder.encode(task.getName() + "(打卡点)", "UTF-8").replace("+", "%20")));
        ZipOutputStream zipOutputStream = new ZipOutputStream(response.getOutputStream());
        List<BufferedImage> images = new ArrayList<>();
        List<String> fileNames = new ArrayList<>();
        try {
            for (Checkpoint checkpoint : task.getClockTask().getCheckpoints()) {
                var href = String.format("%sa/custom/%d/ydg/greenlife/index?taskId=%d&pointId=%s", cUrl, request.getMallID(), task.getId(), checkpoint.getPointId());
                images.add(QRCodeUtil.getBufferedImage(href));
                fileNames.add(checkpoint.getPointName() + ".png");
            }
            for (int i = 0; i < images.size(); i++) {
                ByteArrayOutputStream baos = new ByteArrayOutputStream();
                ImageIO.write(images.get(i), "png", baos);
                baos.flush();
                byte[] imageInByte = baos.toByteArray();
                baos.close();

                // 添加一个新的Zip条目
                zipOutputStream.putNextEntry(new ZipEntry(fileNames.get(i)));

                // 写入图片字节到ZIP
                zipOutputStream.write(imageInByte);

                // 关闭当前Zip条目
                zipOutputStream.closeEntry();
            }
        } finally {
            zipOutputStream.close();
        }
    }

    @RequestMapping(value = "/saveGreenTask", method = RequestMethod.POST)
    @CheckPermission(PermissionList.YDG_MP_Task)
    public BizResult<Boolean> saveGreenTask(@RequestBody SaveGreenTaskRequest request) {
        return getResult(x -> yiDiGangService.saveGreenTask(x), request);
    }

    @RequestMapping(value = "/changeStatus", method = RequestMethod.POST)
    @CheckPermission(PermissionList.YDG_MP_Task)
    public BizResult<Boolean> changeStatus(@RequestBody ChangeStatusRequest request) {
        return getResult(x -> yiDiGangService.changeStatus(x), request);
    }

    @RequestMapping(value = "/getGreenValueRecord", method = RequestMethod.POST)
    @CheckPermission(PermissionList.YDG_MP_GreenValueRecord)
    public BizResult<com.jd.mallcoo.contract.Pager<getGreenValueRecordResponse>> getGreenValueRecord(@RequestBody getGreenValueRecordRequest request) {
        return getResult(x -> yiDiGangService.getGreenValueRecord(x), request);
    }


    @GetMapping(value = "/DownloadgetGreenValueRecord")
    @IgnoreResponseBodyAdvice
    public ResponseEntity<byte[]> DownloadGreenActiveRewardlist(getGreenValueRecordRequest request) throws Exception {
        request.cancelPage();
        var list = yiDiGangService.getGreenValueRecord(request);
        for (getGreenValueRecordResponse datum : list.getData()) {
            datum.getGreenDetail();
        }
        return easyExcelExport(list.getData(), getGreenValueRecordResponse.class, "绿意值明细"+LocalDateTime.now().format(DateTimeFormatter.ofPattern("yyyyMMddHHmmssSSS")) + ".xlsx");
    }

    @RequestMapping(value = "/getUserGreenValue", method = RequestMethod.POST)
    @CheckPermission(PermissionList.YDG_MP_UserGreenValue)
    public BizResult<com.jd.mallcoo.contract.Pager<getUserGreenValueResponse>> getUserGreenValue(@RequestBody getUserGreenValueRequest request) {
        return getResult(x -> yiDiGangService.getUserGreenValue(x), request);
    }

    @GetMapping(value = "/DownloadGetUserGreenValue")
    @IgnoreResponseBodyAdvice
    public ResponseEntity<byte[]> DownloadGetUserGreenValue(getUserGreenValueRequest request) throws Exception {
        return easyExcelexport(x -> yiDiGangService.getUserGreenValue(x), request, "用户绿意值");
    }


    @RequestMapping(value = "/getUserTaskRecord", method = RequestMethod.POST)
    @CheckPermission(PermissionList.YDG_MP_UserTaskRecord)
    public BizResult<com.jd.mallcoo.contract.Pager<getUserTaskRecordResponse>> getUserTaskRecord(@RequestBody getUserTaskRecordRequest request) {
        return getResult(x -> yiDiGangService.getUserTaskRecord(x), request);
    }
    @GetMapping(value = "/DownloadGetUserTaskRecorde")
    @IgnoreResponseBodyAdvice
    public ResponseEntity<byte[]> DownloadGetUserTaskRecorde(getUserTaskRecordRequest request) throws Exception {
        return easyExcelexport(x -> yiDiGangService.getUserTaskRecord(x), request, "任务完成情况");
    }

    //endregion
}
