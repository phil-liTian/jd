添加appsetting配置
测试环境 <add key="3rdSms" value="http://sms.inner-t.mallcoo.cn/" />
预发布环境 <add key="3rdSms" value="http://sms.inner-p.mallcoo.cn/" />
正式环境 <add key="3rdSms" value="http://sms.inner.mallcoo.cn/" />


注意 http并发受限制
建议webconfig添加
  <system.net>
    <defaultProxy enabled="false">
      <proxy/>
      <bypasslist/>
      <module/>
    </defaultProxy>
    <connectionManagement>
      <add address="*" maxconnection="1024"/>
    </connectionManagement>
  </system.net>

System.Net.ServicePointManager.DefaultConnectionLimit = 1024;

http请求代码
request = (HttpWebRequest)WebRequest.Create(LoginUrl);
request.ServicePoint.ConnectionLimit = 1024;