export const getBaseUrl = function (){
  const {domain, mallId} =getApp().globalData
  return  `${domain}a/custom/${mallId}/sns/`
}

