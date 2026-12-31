请求方式
JSON方式，通过POST传输
请求头参数
参数名称	参数类型	是否必填	参数说明
content-type	String	是	固定传值：application/json;charset=UTF-8
DATA_SOURCE	String	否	数据源
AUTH_APPID
	String	是	appId-公钥，请找客服或销售索取
AUTH_TIMESTAMP	String	是	当前时间（时间戳）例如：1687140000000此时间应该传递60秒之内的时间，超过60秒，平台将不接收此请求
AUTH_SIGN	String	是	sign=md5(AUTH_APPID+appSecret+AUTH_TIMESTAMP)，
数据签名，AUTH_APPID+appSecret+AUTH_TIMESTAMP组成的字符串经过MD5加密后的32位字符串，大小写均可。appSecret为秘钥，请找客服或销售索取
API_METHOD	String	是	消息类型，根据发送的消息类型，固定填写以下值：
SMS （短信），
VMS（富媒体），
RCS（5G消息），
IMS（国际短信）
请求参数
参数名称	参数类型	是否必填	参数说明
extendedCode	String	否	扩展码，用于显示码号的最后数字
templateNumber	String	是（二选一）	模板编号。（与content二者必填一，都填templateNumber优先）
content	String	是（二选一）	当消息类型为短信类型时，可以直接发送文本内容，最大长度500字符，
例如：【中国银行】您本次消费金额{#cost#},余额是{#balance#}
smses	JSONArray	是	手机号定义对象，每次提交最多1000个手机号

smses参数说明：
参数名称	参数类型	是否必填	参数说明
customSmsId	String	是	客户自定义编号，长度不超过32位。
可用于状态报告回执匹配或其他自定义用途
mobile	String	是	手机号码
params	Map<String,String>	否	个性参数map对象，内容中有个性参数时必填，例如：短信内容为
【中国银行】您本次消费金额{#cost#},余额是{#balance#}
则此值应为：{"cost":"98.00","balance":"10980.00"}
上述是短信对接文档
在D:\liuxiaoqing45\code\mc-sms-center\mc-sms-center-api\mc-sms-center-service-core\src\main\java\com\jd\mallcoo\sms\center\service\core\supplier\XiAnSupplier.java 文件中帮我对接
重写父级DefaultSupplier中connect方法，
http.setParameter 添加参数，
http.headers是请求头，参考http.headers=Arrays.asList("AppID:"+smsSetting.getCompanyId(),"PublicKey:"+smsSetting.getUserId(),"TimeStamp:"+ timeStamp,"Sign:"+getSign(smsSetting.getUserId(),smsSetting.getPassword(),http.data,timeStamp));