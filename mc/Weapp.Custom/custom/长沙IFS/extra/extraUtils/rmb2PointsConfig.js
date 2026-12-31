import {getMallExtentionConfig} from '../apis/common'

export default async function () {
  const {rmb2PointsRatio} = getApp().globalData
  if(rmb2PointsRatio) {
    return rmb2PointsRatio
  }
  try{
    const res = await getMallExtentionConfig({
      ConfigKey: 'IFS_rmb2PointsRatio',
    })
    if(!res.d) {
      return 100
    }
    const resRatio = JSON.parse(res.d.ConfigValue || '{}')

    getApp().globalData.rmb2PointsRatio = resRatio
    return resRatio
  }catch (err) {
    return 100
  }


}
