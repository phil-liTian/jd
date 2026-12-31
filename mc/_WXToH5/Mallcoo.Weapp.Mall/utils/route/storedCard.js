//储值卡
module.exports = [
  {
    //商店首页
    rule: '/a\\/storedCard\\/\\d*\\/index',
    path: '/views/storedCard/index/index',
    meta: {
      mrk: 'wsk_home/storedCard/index',
      businessSrc: 39,
    },
  },
  {
    //购买储值卡
    rule: '/a\\/storedCard\\/\\d*\\/buy',
    path: '/views/storedCard/buy/index',
    meta: {
      mrk: 'wsk_home/storedCard/buy/index',
      businessSrc: 39,
    },
  },
  //我的储值卡
  {
    rule: '/a\\/storedCard\\/\\d*\\/storedlist',
    path: '/views/storedCard/storedlist/index',
    meta: {
      mrk: 'wsk_home/storedCard/storedlist/index',
      businessSrc: 39,
    },
  },
  //我的钱包
  {
    rule: '/a\\/storedCard\\/\\d*\\/mywallet',
    path: '/views/storedCard/mywallet/index',
    meta: {
      mrk: 'wsk_home/storedCard/mywallet/index',
      businessSrc: 39,
    },
  },
  //储值卡订单
  {
    rule: '/a\\/storedCard\\/\\d*\\/order',
    path: '/views/storedCard/order/index',
    meta: {
      mrk: 'wsk_home/storedCard/order/index',
      businessSrc: 39,
    },
  },
  //消费记录
  {
    rule: '/a\\/storedCard\\/\\d*\\/consumerecord',
    path: '/views/storedCard/consumeRecord/index',
    meta: {
      mrk: 'wsk_home/storedCard/consumeRecord/index',
      businessSrc: 39,
    },
  },
  //转增记录
  {
    rule: '/a\\/storedCard\\/\\d*\\/transferrecord',
    path: '/views/storedCard/transferRecord/index',
    meta: {
      mrk: 'wsk_home/storedCard/transferRecord/index',
      businessSrc: 39,
    },
  },
  //储值卡转增
  {
    rule: '/a\\/storedCard\\/\\d*\\/cardTransfer',
    path: '/views/storedCard/cardTransfer/index',
    meta: {
      mrk: 'wsk_home/storedCard/cardTransfer/index',
      businessSrc: 39,
    },
  },
  //隐私协议
  {
    rule: '/a\\/storedCard\\/\\d*\\/agreement',
    path: '/views/storedCard/agreement/index',
    meta: {
      businessSrc: 39,
    },
  },
  //支付结果
  {
    rule: '/a\\/prevaluecard\\/\\d*\\/order\\/payresult',
    path: '/views/storedCard/payresult/result',
    meta: {
      mrk: 'wsk_home/storedCard/payresult/result',
      businessSrc: 39,
    },
  },
  //储值卡支付
  {
    rule: '/a\\/storedCard\\/\\d*\\/payment',
    path: '/views/storedCard/payment/payment',
    meta: {
      mrk: 'wsk_home/storedCard/payment/payment',
      businessSrc: 39,
    },
  },
]
