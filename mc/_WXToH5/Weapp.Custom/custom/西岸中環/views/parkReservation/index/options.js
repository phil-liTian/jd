export const getBottomMenu = () => { 
  const { domain, mallId} = getApp().globalData
  return [{
    isCurrent: false,
    name: '返回',
    photo: 'https://i1.mallcoo.cn/sp_mall/74y4r385-f584-4a4d-9064-3f7f13825d52.png',
    photoHighlight: 'https://i1.mallcoo.cn/sp_mall/74y4r385-f584-4a4d-9064-3f7f13825d52.png',
    url: `${domain}#goBack`,
  },{
    isCurrent: false,
    name: '我的预定',
    photo: 'https://i1.mallcoo.cn/sp_mall/74y2rf4a-0720-4868-a2fa-480d00e9d889.png',
    photoHighlight: 'https://i1.mallcoo.cn/sp_mall/74y2rf4a-0720-4868-a2fa-480d00e9d889.png',
    url: `${domain}a/custom/${mallId}/parkReservation/orderList`,
  }]
}