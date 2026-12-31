package com.jd.paas.custom.host.mp.controller;

import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.paas.custom.common.Pager;
import com.jd.paas.custom.common.utils.ExcelUtil;
import com.jd.paas.custom.common.utils.ICustomValidate;
import com.jd.paas.custom.mp.contract.request.xadyc.BasePageRequest;
import com.jd.paas.custom.mp.core.service.BaseServiceInterface;
import org.apache.poi.util.IOUtils;
import org.springframework.http.HttpHeaders;
import org.springframework.http.HttpStatus;
import org.springframework.http.ResponseEntity;
import org.springframework.util.StringUtils;

import java.net.URLEncoder;
import java.text.SimpleDateFormat;
import java.util.Date;
import java.util.HashMap;
import java.util.List;
import java.util.Map;


public class BaseController {

    protected CMSUserDTO getCurrUser() {
        return AuthContextUtil.getCurrentUser();
    }

    protected <T, RequestT extends ICustomValidate> BizResult<T> getResult(BaseServiceInterface<RequestT, T> fun,
                                                                           RequestT request) {

        // if (request == null) {
        //     throw new BizException(0, "参数错误");
        // }
        // var errmsg = request.validate();
        // if (!StrUtil.isEmpty(errmsg)) {
        //     throw new BizException(0, errmsg);
        // }
        var result = fun.result(request);
        return new BizResult<>(result);
    }

    protected <T, RequestT extends BasePageRequest & ICustomValidate> ResponseEntity<byte[]> export(BaseServiceInterface<RequestT, T> fun, RequestT request, String fileName) throws Exception {
        request.cancelPage();
        var result = (Pager<T>) fun.result(request);
        Class c = null;
        if (!result.getData().isEmpty()) {
            c = result.getData().get(0).getClass();
        }
        return exportV2(result.getData(), c, fileName);
    }

    public <T> ResponseEntity<byte[]> exportV2(List<T> list, Class<T> clazz, String excelName)
            throws Exception {
        var steam = ExcelUtil.ExportV2(list, clazz);
        HttpHeaders header = new HttpHeaders();
        SimpleDateFormat format = new SimpleDateFormat("yyyyMMddHHmmss");
        var fileSuffix = excelName.concat(format.format(new Date()));
        var name = fileSuffix.concat(".xlsx");
        Map<String, String> arguments = new HashMap<String, String>();
        arguments.put("xlsx", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
        arguments.put("xlsx", "application/vnd.ms-excel");
        //
        String contentType = arguments.get(fileSuffix);
        header.add("Content-Type", (StringUtils.hasText(contentType) ? contentType : "application/x-download"));
        if (steam != null && steam.available() != 0) {
            header.add("Content-Length", String.valueOf(steam.available()));
            header.add("Content-Disposition", "attachment;filename*=utf-8'zh_cn'" + URLEncoder.encode(name, "UTF-8"));
            byte[] bs = IOUtils.toByteArray(steam);
            return new ResponseEntity<>(bs, header, HttpStatus.OK);
        } else {
            String string = "数据为空";
            header.add("Content-Length", "0");
            header.add("Content-Disposition", "attachment;filename*=utf-8'zh_cn'" + URLEncoder.encode(name, "UTF-8"));
            return new ResponseEntity<>(string.getBytes(), header, HttpStatus.OK);
        }
    }

}
