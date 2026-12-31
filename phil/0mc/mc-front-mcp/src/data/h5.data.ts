import { H5Info } from "../types/h5.js";

// H5应用页面信息
export const h5DataList: H5Info[] = [
  {
    name: "商户列表",
    url: "https://m.mallcoo.cn/a/home/{MID}/shop/list",
    备注: "",
  },
  {
    name: "商户某一业态列表",
    url: "https://m.mallcoo.cn/a/home/{MID}/shop/list?cid={业态代码}",
    备注: "业态代码在业态列表中获取",
  },
  {
    name: "优惠列表",
    url: "http://m.mallcoo.cn/a/hui/{MID}/promotion/index?t=2&orderF=5&IsNew=true",
    备注: "",
  },
  {
    name: "优惠详情",
    url: "http://m.mallcoo.cn/a/home/{MID}/promotion/detail?id={优惠ID}",
    备注: "优惠ID获取：推广运营-优惠-优惠列表-复制优惠ID",
  },
  {
    name: "团购列表-全部",
    url: "https://m.mallcoo.cn/a/tuan/{MID}/tuan/index",
    备注: "",
  },
  {
    name: "团购详情",
    url: "https://m.mallcoo.cn/a/tuan/{MID}/tuan/detail?tid={团购ID}",
    备注: "团购ID获取位置：线上交易-团购列表-复制团购ID",
  },
  {
    name: "团购列表-指定分类",
    url: "https://m.mallcoo.cn/a/tuan/{MID}/tuan/index?cid={分类id}",
    备注: "分类ID获取位置：线上交易-团购分类",
  },
  {
    name: "团购订单",
    url: "https://m.mallcoo.cn/a/tuan/{MID}/order/index",
    备注: "",
  },
  {
    name: "活动列表",
    url: "https://m.mallcoo.cn/a/hui/{MID}/promotion/index?t=1&orderF=5&IsNew=true",
    备注: "",
  },
  {
    name: "活动详情",
    url: "http://m.mallcoo.cn/a/hui/{MID}/activity/detailV2?id={活动ID}",
    备注: "活动ID获取位置：推广运营-活动-活动列表-复制活动ID",
  },
  {
    name: "活动报名记录",
    url: "http://m.mallcoo.cn/a/hui/{MID}/activity/SignUpRecord",
    备注: "",
  },
  {
    name: "礼品列表",
    url: "http://m.mallcoo.cn/a/gift/{MID}",
    备注: "",
  },
  {
    name: "礼品详情",
    url: "http://m.mallcoo.cn/a/gift/{MID}/detail?gid={礼品编号}",
    备注: "礼品编号获取：商场服务-积分换礼-礼品列表-复制编号",
  },
  {
    name: "礼品分类",
    url: "https://m.mallcoo.cn/a/gift/{MID}?cid={礼品分类编号}",
    备注: "礼品分类编号获取：商场服务-积分换礼-礼品分类-复制分类编号",
  },
  {
    name: "兑换记录",
    url: "https://m.mallcoo.cn/a/gift//{MID}/record",
    备注: "",
  },
  {
    name: "车场首页",
    url: "https://m.mallcoo.cn/a/parking/{MID}/home/index",
    备注: "",
  },
  {
    name: "车场缴费记录",
    url: "https://m.mallcoo.cn/a/parking/{MID}/Order/List?pid=车场ID",
    备注: "可以通过商场服务-停车场-编辑信息-下拉后开启对应功能，然后复制链接即可",
  },
  {
    name: "注册",
    url: "https://m.mallcoo.cn/a/user/{MID}/register",
    备注: "不建议直接使用此链接，如果顾客在已是会员的微信上注册，不会注册成功",
  },
  {
    name: "登录",
    url: "https://m.mallcoo.cn/a/user/{MID}/login",
    备注: "",
  },
  {
    name: "积分查询",
    url: "https://m.mallcoo.cn/a/user/{MID}/Point/List",
    备注: "",
  },
  {
    name: "个人中心",
    url: "https://m.mallcoo.cn/a/user/{MID}/Center",
    备注: "",
  },
  {
    name: "完善资料",
    url: "https://m.mallcoo.cn/a/user/{MID}/CardInfo",
    备注: "",
  },
  {
    name: "券包",
    url: "https://m.mallcoo.cn/a/coupon/{MID}",
    备注: "",
  },
  {
    name: "自助积分（拍照、扫码）",
    url: "http://user.m.mallcoo.cn/{MID}/selfintegral",
    备注: "",
  },
  {
    name: "签到",
    url: "https://m.mallcoo.cn/a/user/{MID}/Checkin/Detail",
    备注: "",
  },
  {
    name: "意见反馈",
    url: "https://m.mallcoo.cn/a/home/{MID}/Feedback/List",
    备注: "",
  },
  {
    name: "餐饮排号",
    url: "https://m.mallcoo.cn/a/catering/{MID}/food/list",
    备注: "",
  },
  {
    name: "满赠列表",
    url: "http://m.mallcoo.cn/a/incentive/{MID}",
    备注: "",
  },
  {
    name: "满赠详情",
    url: "http://m.mallcoo.cn/a/incentive/{MID}/incentiveInfo/detail?ibrID={满赠活动ID}",
    备注: "满赠活动ID获取位置：推广运营-满赠活动-编辑后，浏览器地址栏可以查看到对应满赠活动ID",
  },
  {
    name: "兑换页面",
    url: "http://m.mallcoo.cn/a/gift/{MID}/redeemcode",
    备注: "",
  },
  {
    name: "付费会员",
    url: "https://m.mallcoo.cn/a/vip/{MID}/order/confirm",
    备注: "",
  },
  {
    name: "首页",
    url: "http://m.mallcoo.cn/a/home/{MID}/",
    备注: "",
  },
  {
    name: "带判断的流程链接（H5）",
    url: "http://m.mallcoo.cn/a/user/{MID}/Identity/MemberUser?callbackurl={URL编码后的跳转地址}",
    备注: "编码地址：http://tool.chinaz.com/tools/urlencode.aspx",
  },
  {
    name: "物品租赁",
    url: "https://m.mallcoo.cn/a/custom/{MID}/Lease/Index",
    备注: "",
  },
  {
    name: "电商首页",
    url: "https://m.mallcoo.cn/a/shopping/{MID}",
    备注: "",
  },
  {
    name: "待付款",
    url: "https://m.mallcoo.cn/a/shopping/{mallid}/order/list?_mnot=1",
    备注: "",
  },
  {
    name: "待收货",
    url: "https://m.mallcoo.cn/a/shopping/{mallid}/order/list?_mnot=2",
    备注: "",
  },
  {
    name: "售后",
    url: "https://m.mallcoo.cn/a/shopping/{mallid}/order/list?_mnot=3",
    备注: "",
  },
  {
    name: "已收货",
    url: "https://m.mallcoo.cn/a/shopping/{mallid}/order/list?_mnot=4",
    备注: "",
  },
  {
    name: "待评价",
    url: "https://m.mallcoo.cn/a/shopping/{mallid}/order/list?_mnot=5",
    备注: "",
  },
  {
    name: "全部订单",
    url: "https://m.mallcoo.cn/a/shopping/{mallid}/order/list",
    备注: "",
  },
  {
    name: "电商商户列表",
    url: "https://m.mallcoo.cn/a/shopping/{MID}/product/shoplist",
    备注: "",
  },
  {
    name: "电商秒杀",
    url: "https://m.mallcoo.cn/a/shopping/{MID}/seckill/aggregation",
    备注: "",
  },
  {
    name: "电商秒杀分类（普通秒杀）",
    url: "https://m.mallcoo.cn/a/shopping/{MID}/seckill/activity?id=分类ID&skillType=1",
    备注: "",
  },
  {
    name: "电商秒杀分类（限时秒杀）",
    url: "https://m.mallcoo.cn/a/shopping/{MID}/seckill/activity?id=分类ID&skillType=2",
    备注: "",
  },
  {
    name: "直播间列表及回放",
    url: "https://m.mallcoo.cn/a/home/{MID}/general/liveRoomList",
    备注: "",
  },
  {
    name: "直播间链接",
    url: "https://m.mallcoo.cn/a/liteapp/{MID}/live?roomId={房间号}",
    备注: "",
  },
  {
    name: "微信自动积分",
    url: "https://m.mallcoo.cn/a/home/{MID}/general/wxBusinessCircle",
    备注: "",
  },
  {
    name: "带判断的小程序首页",
    url: "https://m.mallcoo.cn/a/user/mid/Login",
    备注: "",
  },
];
