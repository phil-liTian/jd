const wxml = `
<view class="box">
  <text class="title">TimHortons 咖啡-销售</text>
  <text class="shopnumber">商铺编号：NLG9390001</text>
  <text class="money">-80.22</text>
  <text class="refund">已退款</text>
  <view class="detail">
    <image class="qrcode" src="https://ss0.bdstatic.com/70cFvHSh_Q1YnxGkpoWK1HF6hhy/it/u=3582589792,4046843010&fm=26&gp=0.jpg"></image>
    <text class="qrcodetips">商家扫码可退款</text>
    <view class="item">
      <text class="itemtit">会员号</text>
      <view class="itemright">
        <text class="itemrighttit">当前积分</text>
        <text class="itemrighttit">本次积分</text>
      </view>
    </view>
    <view class="item">
      <text class="itemcon">AA00000056</text>
      <view class="itemright">
        <text class="itemrightcon">654</text>
        <text class="itemrightconcol">8</text>
      </view>
    </view>
    <view class="line"></view>
    <view class="item">
      <text class="itemtit">商品</text>
      <view class="itemright">
        <text class="itemrighttit">数量</text>
        <text class="itemrighttit">价格</text>
      </view>
    </view>
    <view class="itemgoods">
      <view class="itemleft">
        <text class="itemcon">卡布奇洛咖啡weqweqweqweqweqweqweqweqweqweqwe</text>
        <text class="itemlefttip">商品编号：ASF99901</text>
      </view>
      <view class="itemright">
        <text class="itemrightcon">1</text>
        <text class="itemrightcon">299854.00</text>
      </view>
    </view>
    <view class="itemgoods">
      <view class="itemleft">
        <text class="itemcon">热咖啡</text>
        <text class="itemlefttip">商品编号：ASF99901</text>
      </view>
      <view class="itemright">
        <text class="itemrightcon">2</text>
        <text class="itemrightcon">52.22</text>
      </view>
    </view>
    <view class="doline"></view>
    <view class="item">
      <text class="allprice">商品总计</text>
      <text class="itemconsmall">￥80.22</text>
    </view>
    <view class="doline"></view>
    <view class="item">
      <text class="itemtitsmall">已付</text>
      <text class="itemconsmall">￥80.22</text>
    </view>
    <view class="item">
      <text class="itemtitsmall">找零</text>
      <text class="itemconsmall">-￥80.22</text>
    </view>
    <view class="total">
      <text class="totalpay">实付金额：￥</text>
      <text class="totalmoney">1850.21</text>
    </view>
    <view class="line"></view>
    <view class="itembottom">
      <text class="itembottomtit">销售单号</text>
      <text class="itembottomcon">S2030302</text>
    </view>
    <view class="itembottom">
      <text class="itembottomtit">交易时间</text>
      <text class="itembottomcon">2017-05-14 20:14:58</text>
    </view>
    <view class="doline"></view>
    <view class="itembottomlar">
      <text class="itembottomtit">付款明细</text>
      <view class="itembottomcolu">
        <text class="itembottomcon">现金：￥14.00</text>
        <text class="itembottomcon">离线内卡：￥15.00</text>
        <text class="itembottomcon">离线外卡：￥11.22</text>
        <text class="itembottomcon">微信：￥20.00</text>
        <text class="itembottomcon">支付宝：￥20.00</text>
      </view>
    </view>
    <view class="doline"></view>
    <view class="itembottom">
      <text class="itembottomtit">收音机编号</text>
      <text class="itembottomcon">01</text>
    </view>
    <view class="itembottom">
      <text class="itembottomtit">收银员编号</text>
      <text class="itembottomcon">JUI968541</text>
    </view>
  </view>
<view>
`

const style = {
  box:{
    width: getApp().globalData.windowWidth,
    height: 200,
    flexDirection: 'column',
  },
  title:{
    width: getApp().globalData.windowWidth,
    height: 17,
    fontSize: 17,
    color: "#000",
    textAlign: 'center',
    marginTop: 40
  },
  shopnumber:{
    width: getApp().globalData.windowWidth,
    height: 11,
    fontSize: 11,
    color: "#999",
    marginTop: 10,
    textAlign: 'center'
  },
  money:{
    width: getApp().globalData.windowWidth,
    height: 36,
    fontSize: 36,
    color: "#444",
    marginTop: 20,
    textAlign: 'center',
  },
  refund:{
    width: getApp().globalData.windowWidth,
    height: 13,
    fontSize: 13,
    color: '#F76A49',
    textAlign: 'center',
    marginTop: 8,
  },
  detail:{
    width: getApp().globalData.windowWidth,
    height: 100,
    backgroundColor: '#ffffff',
    marginTop: 40,
    paddingTop: 20,
    paddingBottom: 30,
    flexDirection: 'column',
  },
  qrcode: {
    width: 406,
    height: 120,
    textAlign: 'center',
  },
  qrcodetips:{
    width: getApp().globalData.windowWidth,
    height: 14,
    fontSize: 14,
    color: '#444',
    textAlign: 'center',
    marginBottom: 30,
  },
  item:{
    width: getApp().globalData.windowWidth,
    height: 14,
    flexDirection: 'row',
    marginTop: 8,
    marginLeft: 20,
    marginRight: 20
  },
  itemtit:{
    width:(getApp().globalData.windowWidth - 40) * 0.5,
    height: 14,
    fontSize: 14,
    color: '#999',
  },
  itemright:{
    width:(getApp().globalData.windowWidth - 40) * 0.5,
    height: 14,
    flexDirection: 'row',
  },
  itemrighttit:{
    width:(getApp().globalData.windowWidth - 40) * 0.25,
    height: 14,
    fontSize: 14,
    color: '#999',
    textAlign: 'right',
  },
  itemcon:{
    width:(getApp().globalData.windowWidth - 40) * 0.5,
    height: 15,
    fontSize: 15,
    color: '#444',
  },
  itemrightcon:{
    width:(getApp().globalData.windowWidth - 40) * 0.25,
    height: 15,
    fontSize: 15,
    color: '#444',
    textAlign: 'right',
  },
  itemrightconcol:{
    width:(getApp().globalData.windowWidth - 40) * 0.25,
    height: 15,
    fontSize: 15,
    color: '#C49C54',
    textAlign: 'right',
  },
  itemgoods:{
    width: getApp().globalData.windowWidth,
    height: 34,
    flexDirection: 'row',
    marginTop: 12,
    marginLeft: 20,
    marginRight: 20
  },
  itemleft:{
    width:(getApp().globalData.windowWidth - 40) * 0.5,
    height: 34,
    flexDirection: 'column',
  },
  itemlefttip:{
    width:(getApp().globalData.windowWidth - 40) * 0.5,
    height: 11,
    fontSize: 11,
    color: '#999',
    marginTop: 4,
  },
  line:{
    width: getApp().globalData.windowWidth,
    height: 1,
    backgroundColor: "#ddd",
    marginTop: 24,
    marginBottom: 16
  },
  doline:{
    width: getApp().globalData.windowWidth - 40,
    height: 1,
    backgroundColor: "#D0D3D6",
    marginTop: 24,
    marginBottom: 16,
    marginLeft: 20
  },
  allprice:{
    width:(getApp().globalData.windowWidth - 40) * 0.5,
    height: 13,
    fontSize: 13,
    color: '#444',
  },
  itemtitsmall:{
    width:(getApp().globalData.windowWidth - 40) * 0.5,
    height: 13,
    fontSize: 13,
    color: '#999',
  },
  itemconsmall:{
    width:(getApp().globalData.windowWidth - 40) * 0.5,
    height: 10,
    fontSize: 10,
    color: '#444',
    textAlign: 'right',
  },
  total:{
    width: getApp().globalData.windowWidth - 20,
    height: 20,
    marginTop: 8,
    marginBottom:20,
    flexDirection: "row",
    alignItems: "flex-end",
  },
  totalpay:{
    width: getApp().globalData.windowWidth * 0.75,
    height: 12,
    fontSize: 12,
    color: '#444',
    textAlign: 'right',
  },
  totalmoney:{
    width: getApp().globalData.windowWidth * 0.25,
    height: 20,
    fontSize: 20,
    color: '#444',
    textAlign: 'right',
  },
  itembottom:{
    width: getApp().globalData.windowWidth - 40,
    height: 20,
    marginTop: 8,
    marginLeft: 20,
    marginRight: 20,
    flexDirection: "row",
  },
  itembottomlar:{
    width: getApp().globalData.windowWidth - 40,
    height: 100,
    marginTop: 8,
    marginLeft: 20,
    marginRight: 20,
    flexDirection: "row",
  },
  itembootomcolu:{
    width:(getApp().globalData.windowWidth - 40) * 0.25,
    height: 100,
    flexDirection: "column",
  },
  itembottomtit:{
    width:(getApp().globalData.windowWidth - 40) * 0.25,
    height: 14,
    fontSize: 14,
    color: '#999',
  },
  itembottomcon:{
    width:(getApp().globalData.windowWidth - 40) * 0.75,
    height: 14,
    fontSize: 14,
    color: '#444',
    marginBottom: 8
  },

}

module.exports = {
  wxml,
  style
}
