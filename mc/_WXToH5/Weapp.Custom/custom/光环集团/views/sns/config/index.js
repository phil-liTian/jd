export const getBaseUrl = function (){
  const {domain, mallId} =getApp().globalData
  return  `${domain}a/custom/${mallId}/sns/`
}

export const headerTabList = [{
  key: 'my',
  name: '我的',
},{
  key: 'index?type=recommend',
  name: '推荐',
}, {
  key: 'index?type=follow',
  name: '关注',
}]
