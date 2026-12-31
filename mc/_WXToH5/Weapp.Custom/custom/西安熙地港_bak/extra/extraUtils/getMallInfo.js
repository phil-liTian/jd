import {getMall} from '../apis/common'
export default async function getMallInfo () {
  const globalData = getApp().globalData
  const {mallInfo, mallId} = globalData
  if(mallInfo?.[mallId]) {
    return mallInfo?.[mallId]
  }
  try {
    const res = await getMall()
    if(!globalData.mallInfo) {
      globalData.mallInfo = {}
    }
    globalData.mallInfo[mallId] = res.d
    return  res.d
  }catch (e) {
    throw e
  }


  // res.d.Name : self.data.mallName,
}
