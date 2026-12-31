package com.jd.mallcoo.custom.host.open.web.controller;

import com.google.common.base.Splitter;
import com.google.common.base.Strings;
import com.google.common.primitives.Longs;
import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import com.jd.mallcoo.custom.contract.base.ICustomValidate;
import com.jd.mallcoo.custom.core.service.BaseServiceInterface;
import com.jd.mallcoo.custom.core.service.BaseServiceInterfaceV2;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jdd.mallcoo.user.login.BaseRequest;
import com.jdd.mallcoo.user.login.LoginCore;
import com.jdd.mallcoo.user.login.LoginUtil;
import com.jdd.mallcoo.user.login.UserTokenEntity;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

import java.util.List;


@RestController
@RequestMapping("Base")
public class BaseController {

    @Autowired
    private LoginCore loginCore;

    private void initUserId(BaseRequest request) {
        if (request.Header != null && !Strings.isNullOrEmpty(request.Header.Token)) {
            List<String> list = Splitter.on(",").omitEmptyStrings().trimResults().splitToList(request.Header.Token);
            if (list.size() >= 2) {
                String userToken = list.get(0);
                Long projectType = Longs.tryParse(list.get(1));
                UserTokenEntity entity = loginCore.getUserToken(userToken);
                if (entity != null && projectType != null && entity.ProjectType == projectType.longValue()) {
                    LoginUtil.setUserId(entity.UID);
                }
            }
        }
    }


    protected <T, RequestT extends ICustomValidate> BizResult<T> getResult(BaseServiceInterface<RequestT, T> fun,
                                                                           RequestT request) {

        // Thread abc = new Thread(() -> {
        //     int count = 1;
        //     while (count < 5) {
        //         System.out.println("anonymousFunction:" + count);
        //         count++;
        //         try {
        //             Thread.sleep(100);
        //         } catch (InterruptedException e) {
        //         }
        //     }
        // });
        // abc.start();

        // if (request == null) {
        //     throw new BizException(0, "参数错误");
        // }
        // var errmsg = request.validate();
        // if (!StrUtil.isEmpty(errmsg)) {
        //     throw new BizException(0, errmsg);
        // }
        if(request instanceof  BaseRequest){
            initUserId((BaseRequest)request);
        }
        if(request instanceof BaseUserIdRequest) {
            ((BaseUserIdRequest) request).setUserId(LoginUtil.getUserId());
        }
        var result = fun.result(request);
        return new BizResult<>(result);
    }

    protected <T> BizResult<T> getResult(BaseServiceInterfaceV2<T> fun){
        var result = fun.result();
        return new BizResult<>(result);
    }

//    @ApiOperation("生成二维码")
//    @GetMapping("/qrCode")
//    public void getQRCode(String codeContent, HttpServletResponse response) throws IOException {
//        System.out.println("codeContent=" + codeContent);
//        try {
//            /*
//             * 调用工具类生成二维码并输出到输出流中
//             */
//            QRCodeUtil.createCodeToOutputStream(codeContent, response.getOutputStream());
////            log.info("成功生成二维码!");
//        } catch (IOException e) {
////            log.warn("发生错误， 错误信息是：{}！", e.getMessage());
//            throw e;
//        }
//    }

}
