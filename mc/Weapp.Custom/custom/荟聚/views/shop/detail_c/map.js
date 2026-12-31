export default function (floorID, shopId){
  const {domain,mallId} = getApp().globalData
  return `${domain}a/map/${mallId}/shop/p0#p=p1&mode=shop&fid=${floorID}&searchType=3&searchVal=${shopId}`
}
