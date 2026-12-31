// 定制_消息订阅
const customMsgKey = [
  {
    key: 4002,
    value: {
      moduleLabel: 'shoppingmall',
      nodeLabel: 'custom_order_pay',
      desc: '寄存单下单',
    },
  },
  {
    key: 4003,
    value: {
      moduleLabel: 'shoppingmall',
      nodeLabel: 'warehouser_transfer',
      desc: '转库',
    },
  },
]

module.exports = {
  customMsgKey,
}
