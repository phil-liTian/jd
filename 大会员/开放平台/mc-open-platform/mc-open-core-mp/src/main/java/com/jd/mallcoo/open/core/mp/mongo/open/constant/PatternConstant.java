package com.jd.mallcoo.open.core.mp.mongo.open.constant;

public final class PatternConstant {

    public static final String APINAME = "## %s";
    public static final String DESC = ">**API描述**：%s";

    public static final String BASIC = "### 基本信息";
    public static final String BASIC_HEADER = "|          | 说明                                              |";
    public static final String BASIC_COLUMN = "| %s | %s                                              |";
    public static final String BASIC_SEPARATOR = "| :------- | ------------------------------------------------- |";

    public static final String REQUEST = "### 接口调用参数";
    public static final String REQUEST_EMPTY = "无";
    public static final String REQUEST_STR = "#### 调用示例";

    public static final String RESPONSE = "### 接口返回参数";
    public static final String RESPONSE_STR = "#### 返回示例";

    public static final String INSERT_CODE = "``` ";

    public static final String PARAM_HEADER = "| 参数名称 | 数据类型 | 是否必填 | 参数说明           |";
    public static final String PARAM_COLUMN = "| %s | %s | %s | %s |";
    public static final String PARAM_SEPARATOR = "| -------- | -------- | -------- | -------- |";
    public static final String PARAM_REF = "[%s](#%d)";
    public static final String PARAM_REF_HEADER = "#### <span id=\"%d\">%s</span>";

    public static final String ENUM = "### 枚举";
    public static final String ENUM_REF = "#### <span id=\"%d\">%s %s</span>";
    public static final String ENUM_TITLE = "| 枚举名|枚举值|描述|";
    public static final String ENUM_SEPARATOR = "| :-------- | --------:| :--: |";
    public static final String ENUM_COLUMN = "|%s|%s|%s|";

    public static final String RETURNCODE_HEADER = "### <span id=\"%d\">Code 返回码</span>";
    public static final String RETURNCODE = "|返回码|说明|";
    public static final String RETURNCODE_SEPARATOR = "| :-------- |:-- |";
    public static final String RETURNCODE_COLUMN = "|%s|%s|";

    public static final String REMARK = "### 注意事项：";

    public static final String McShopID = "| McShopID | Long | 否 | 猫酷商家ID （与CrmShopID、DevShopID任其选一必填） |";
    public static final String CrmShopID = "| CrmShopID | String | 否 | 该商家在商场CRM系统中的唯一编号（与McShopID、DevShopID任其选一必填） |";
    public static final String DevShopID = "| DevShopID | String | 否 | 该商家在本开发者中的唯一编号，若使用此编号，则需提前将商家对应编号导入猫酷系统（与McShopID、CrmShopID任其选一必填） |";

    public static final String Version = "当前版本";
    public static final String ApiUrl = "接口地址";
    public static final String RequestType = "请求类型";
    public static final String ContentType = "数据格式";
    public static final String ParamType = "参数类型";


    public static final String LINE_SEPARATOR = "\r\n";

    public static final String JSON_Start = "```json";

    public static final String BIZ_NAME = "业务类别";
    public static final String NOTIFY_DESC = "### 通知说明";
    public static final String NOTIFY_DESC_1 = "#### 通知场景";
    public static final String NOTIFY_RULE = "#### 通知规则";
    public static final String NOTIFY_DATA = "#### 通知报文";
    public static final String NOTIFY_DECRYPT = "#### 参数解密";
    public static final String NOTIFY_SIGN = "#### 通知签名";
    public static final String NOTIFY_REQUEST = "#### 消息体成功通知参数";
    public static final String NOTIYFY_RESPONSE = "#### 通知应答";
    public static final String DECRYPT_DESC = "#### 消息体解密后示例";
    public static final String CALLBACK_TITLE = "### 回调说明";
    public static final String CALLBACK_DESC = "#### 回调场景";
    public static final String CALLBACK_RULE = "#### 回调规则";
    public static final String CALLBACK_RESPONSE = "#### 回调应答";
    public static final String NOTIFY_PARAM = "#### 通知参数";
    public static final String CALLBACK_DEMO = "#### 回调示例";
    public static final String NOTIFY_DEMO = "#### 通知示例";

    public static final String TEXT1 = "我方在五秒内收不到响应会断掉连接，并且重新发起请求，总共重试三次；当接收成功后，http头部返回200表示接收ok，其他错误码我方后台会一律当做失败并发起重试。";
    public static final String TEXT2 = "通知是以POST方法访问开发者传输的CallbackUrl，通知的数据以JSON格式通过请求主体（BODY）传输。通知的数据包括了加密的消息体详情。";
    public static final String TEXT3 = "消息体采用AEAD_AES_256_GCM加密方式。下面详细描述对通知数据进行解密的流程：\n" +
            "1.用应用对应的消息体密钥，记为key。\n" +
            "2.取得消息体参数nonce。\n" +
            "3.使用key和nonce，对数据密文ciphertext进行解密，得到JSON形式的资源对象。";
    public static final String TEXT4 = "加密不能保证通知请求来自我方。我方会对发送给开发者的通知进行签名，并将签名值放在通知的HTTP头部。开发者应当验证签名，以确认请求来自我方，而不是其他的第三方。";
    public static final String TEXT5 = "http应答码为200且返回状态码为1才会当做接收成功，否则会重试。\n" +
            "|参数名|类型|必填|描述|\n" +
            "|-|-|-|-|\n" +
            "|code|int|是|错误码，1为接收成功，其他错误码为失败|\n" +
            "|message|String|否|返回信息，如非空，为错误原因|\n" +
            "\n" +
            "示例值\n" +
            "```json\n" +
            "{\n" +
            "  \"code\": 1,\n" +
            "  \"message\": \"SUCCESS\"\n" +
            "}\n" +
            "```";
    public static final String TEXT5_MALLCUBE = "http应答码为200且返回状态码为1才会当做接收成功，否则会重试。\n" +
            "|参数名|类型|必填|描述|\n" +
            "|-|-|-|-|\n" +
            "|code|int|是|错误码，0为接收成功，其他错误码为失败|\n" +
            "|result_code|int|是|错误码，0为接收成功，其他错误码为失败|\n" +
            "|result_msg|String|否|返回信息，如非空，为错误原因|\n" +
            "\n" +
            "示例值\n" +
            "```json\n" +
            "{\n" +
            "  \"code\": 0,\n" +
            "  \"result_code\": 0,\n" +
            "}\n" +
            "```";
    public static final String TEXT6 = "|参数名|类型|必填|描述|\n" +
            "|-|-|-|-|\n" +
            "|id|String|是|通知的唯一ID，示例值：0e84e8fa-707a-4b32-b9a7-70ec20183d8c|\n" +
            "|requestTime|String|是|通知创建时间，格式为yyyy-MM-dd HH:mm:ss.SS，示例值：2022-07-15 12:02:57.34|\n" +
            "|nonce|String|是|随机串，Base64编码后的加密使用的随机串，示例值：/irWbD1dvu78+1Ro|\n" +
            "|ciphertext|String|是|数据密文，Base64编码后的数据密文，示例值：F9rCWUK1ePtvLdvCMWDtn/spa0M4YCTX+pTAeEDa2pf0a0c=\n" +
            "|";
    public static final String TEXT7 = "```json\n" +
            "{\n" +
            "  \"id\": \"0e84e8fa-707a-4b32-b9a7-70ec20183d8c\",\n" +
            "  \"requestTime\": \"2022-07-15 12:02:57.34\",\n" +
            "  \"nonce\": \"/irWbD1dvu78+1Ro\",\n" +
            "  \"ciphertext\": \"F9rCWUK1ePtvLdvCMWDtn/spa0M4YCTX+pTAeEDa2pf0a0c=\"\n" +
            "}\n" +
            "```";
    public static final String TEXT8 = "通知是以POST方法访问开发者设置的通知url，通知的数据以JSON 格式通过请求主体（BODY）传输。通知的数据包括了加密的消息体详情。";

}
