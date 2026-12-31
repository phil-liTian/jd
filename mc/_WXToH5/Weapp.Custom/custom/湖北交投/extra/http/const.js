const globalData = getApp()?.globalData || {}

export const baseUrl = `${globalData?.domain}api/hbci`
export const baseUrl1 = `${globalData?.domain}api/park`  

// 'https://m-t.mallcoo.cn/'

export const MallID = globalData.MallID || globalData.mallId