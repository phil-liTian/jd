package com.jd.mallcoo.sms.center.service.core.supplier;

import com.jd.mallcoo.sms.center.common.comparator.StringComparator;
import com.jd.mallcoo.sms.center.common.exception.AllowException;
import com.jd.mallcoo.sms.center.common.utils.DateTimeUtil;
import com.jd.mallcoo.sms.center.common.utils.ExtendHelper;
import com.jd.mallcoo.sms.center.common.utils.JsonUtil;
import com.jd.mallcoo.sms.center.common.utils.StringUtil;
import com.jd.mallcoo.sms.center.common.utils.encryptHelper.RSAHelper;
import com.jd.mallcoo.sms.center.pojo.mongo.SmsSetting.SmsSetting;
import com.jd.mallcoo.sms.center.service.core.Utils.HttpHelper;
import org.springframework.stereotype.Component;

import java.util.*;

/**
 * @author liuxiaoqing45
 * @date 2023-11-16
 */
@Component("nKBSupplier")
public class NKBSupplier extends DefaultSupplier{

    /**
     * 公钥
     */
    public static String NKBRSAPublicKey = "MIGfMA0GCSqGSIb3DQEBAQUAA4GNADCBiQKBgQCFj9AkMeeaToZbDxkk7SpECjbdRsXdQ6X5Dbw8+fyPbXU6nOTU9FMZzr/JI8nfiWbk0I0ayh5NmvF4DjPP8637korBv3N0m5Z+ImxleiUu+maucr/Tbrr2j0zCxc+jhZISvzZ7dd3v0FJp/s4/z3MswOzGFgJyVuXh00R2jJjGwwIDAQAB";
    /**
     * 私钥
     */
    private static String MCRSAPrivateKey="MIICdgIBADANBgkqhkiG9w0BAQEFAASCAmAwggJcAgEAAoGBALC1y64CEX0i5vm1\n" +
            "zfYd/y+mcmk3Q+cNcFhGfdvoVAQG+Ige/ILoBg2yZtoBB3puNP1QnfD5SILUVHaL\n" +
            "gFxecKFXDdMbaZ6wynjoEOJQCFeE1ySPYhK4yUVq9qqgDqaIbER5jV9dhix4i4bQ\n" +
            "0vt/NUrcyJ/yq18onpqbVTRK8prtAgMBAAECgYA2PrhVpEDmHw60XQDqqm6pm/jH\n" +
            "H7XyeYehMZJ1LS6NRe6JKqntLXieP8Oe7G31QVt234Z8cKm3r6J1+YDf2gXMnqhZ\n" +
            "E1tQAnJLJtSan1ljTb/dnic152LXKPiSJOp7MFNIWjWVTaXnnDrkDPyUtLDF1XGc\n" +
            "2qrnzwAb6DAXyKSAKQJBANhvNieF+TAXGqtJGsXoA3xEEFI8YwtQD/qZ+KTwVlf+\n" +
            "YXdHZBJGWoaixiqiVHihCFus+zPtvUpE+BUMxk+J//cCQQDRA4zy0L7NjiphvJam\n" +
            "p8obNuHflUH0rDQKpHmdtaL+ImTVwyz01Oor5yvLakZZ25BGu6saniUQTynWbKup\n" +
            "wws7AkBlcuOAbSTbbMj8ZpzdDR6tHb5EvbdzMwj6XzeUIG9oeX04CseWZVHDcALR\n" +
            "MxvDG0AusIti0Nn8OQ3L2BwQZlALAkBTtU9Sw+VWn7Q7lnLjZdmckptdlwJmQj1J\n" +
            "cdu/HMqdaxrlPZiYqVjrola4zeRFAplCqtB5BZMkd//yf200vQeXAkEAnHTluIJU\n" +
            "dpxHPWoKQulP6eTnJ2A2K21oDzNQDVFYFv2Ug97dEjku2g5wQnZc1eDhBTY+6XnI\n" +
            "dflY6qko/MO/kg==";
    @Override
    public void  connect(HttpHelper http, SmsSetting smsSetting, String content, String mobile){
        try {
            http.setParameter(getSendRequestParameter(smsSetting,mobile,content));
        }catch (Exception ex){
            throw new AllowException("解析返回值失败：" + ex.getMessage());
        }
    }
    private List<String> getSendRequestParameter(SmsSetting smsSetting, String mobile, String content) throws Exception {
        Date time = new Date();
        HashMap<String, Object> jsonData = new HashMap<String, Object>();
        jsonData.put("reqDate", DateTimeUtil.format(time,"yyyyMMdd"));
        jsonData.put("reqTime", DateTimeUtil.format(time,"HHmmss"));
        jsonData.put("traceNo", DateTimeUtil.format(time,"ssfff"));
        jsonData.put("userIdType", "1");
        jsonData.put("messageSource", "1788square_sms");
        jsonData.put("messageType", "1788_promontion");
        jsonData.put("userIdList", mobile.split(smsSetting.getSmsNonstandard().getMobileSpit()));
        jsonData.put("content", content);
        var timeStamp = DateTimeUtil.format(time,"yyyyMMddHHmmss") ;
        StringBuilder sb = new StringBuilder();
        String nonce = "", data = "", sign = "";
        HashMap<String, String> dicData = new HashMap<String, String>();
        dicData.put("appId", smsSetting.getUserId());
        dicData.put("appSecret", smsSetting.getPassword());
        dicData.put("timestamp", timeStamp);
        TreeMap<String, String> sortedData = new TreeMap<>(new StringComparator());
        sortedData.putAll(dicData);
        for (Map.Entry<String, String> entry : sortedData.entrySet()) {
            String key = entry.getKey();
            String value = entry.getValue();

            if (value != null && !value.trim().isEmpty()) {
                sb.append(key).append("=").append(value).append("&");
            }
        }
        nonce = Base64.getEncoder().encodeToString(ExtendHelper.ToMd532ToByte(StringUtil.TrimEnd(sb.toString(),"&"),"UTF-8"));
        data= RSAHelper.RSAEncryptEx(JsonUtil.obj2String(jsonData),NKBRSAPublicKey);
        sign = RSAHelper.RSASign(data, MCRSAPrivateKey);
        return new ArrayList<>(Arrays.asList(smsSetting.getUserId(), timeStamp, nonce, data, sign));
    }

}
