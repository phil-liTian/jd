// 定制_消息订阅
const customMsgKey = [
  {
    key: 10011,
    value: {
      moduleLabel: 'custombusiness',
      nodeLabel: 'QTTGL_ScanAudit',
      desc: '定制渠道码审核',
    },
  },
  {
    key: 10012,
    value: {
      moduleLabel: 'custombusiness',
      nodeLabel: 'QTTGL_Runway',
      desc: '跑道运动通知',
    },
  },
]

module.exports = {
  customMsgKey,
}
