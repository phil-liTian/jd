
转化文件：/Users/limin599/Documents/代码/翻Net/Content/Mc.Content.MP.ClientApp.WebSite/Areas/Recommend/Views/Recommend/CommonEdit.cshtml

依据规范：根据base.md和page2.md规则、syntax-examples.md
注意事项：原文件引用的js不要遗漏，不要写多余的js，不要用val()的方式填充数据，要用njk方式渲染填充数据。页面头部有引用权限控制的地方记得要处理


当前页面调用接口：1、获取遮罩广告配置，/api/content/advers/adsmask/config，get请求，入参：mallID，返回：{
	"bizCode": 0,
	"msg": "",
	"data": {
		"openAdsMask": true
	}
}。2、点击开关调用/api/content/advers/adsmask/isOpenAdsMask，post请求，入参：{
  "mallID": 0,
  "isOpenAdsMask": true
}，返回：{
	"bizCode": 0,
	"msg": "",
	"data": {}
} 3、分页获取获取遮罩广告列表，/api/content/advers/adsmask/list，入参：{
  "pageIndex": 0,
  "pageSize": 0,
  "mallID": 0,
  "title": "",
  "refPageId": 0,
  "userGroup": 0,
  "startTime": "",
  "endTime": "",
  "jsFunc": "",
  "sortBy": "",
  "sortDirection": ""
}，返回
接口调用方式：ajax请求，参数：{
                    type: "POST",
                    contentType: "application/json",
                    url: "",
                    data: JSON.stringify({
                        mallId: Menu.mallID,
                        id: inviteID,
                        status: intStatus
                    }),}