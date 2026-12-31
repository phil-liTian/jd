import { baseUrl,baseUrl1} from './const.js'
const common = require('../../utils/common.js')

const obj = {
  mallId: getApp().globalData.mallId,
}

const Toast = (msg,type='error')=>{
  wx.showToast({
    title:msg || '请求异常',
    icon:type,
  })
}
const requestPostLostArticle = async (params) => {
  // 列表
  const {d:{data,bizCode,msg}} = await common.invokeAPI(`${baseUrl}/lostProperty/lostAndFoundList`,{...obj,...params} )
  if(bizCode && bizCode ===1){
    return data
  }else{
    Toast(msg)
    return Promise.reject(msg)
  }
}
// 失物登记
const requestPostLostProperty= async (params) => {
  const {d:{data,bizCode,msg}} = await common.invokeAPI(`${baseUrl}/lostProperty/registrationOfLostProperty`,{...obj,...params })
  if(bizCode && bizCode ===1){
    return data
  }else{
    Toast(msg)
    return Promise.reject(msg)
  }
}

// 获取服务区列表
const requestPostGetServiceAreaPage= async (serviceKey) => {
  const {d:{data,bizCode,msg}} = await common.invokeAPI(`${baseUrl}/area/getServiceAreaList`,{...obj,pageSize:20,pageIndex:1,serviceKey} )
  if(bizCode && bizCode ===1){
    return data
  }else{
    Toast(msg)
    return Promise.reject(msg)
  }
}

// 分类列表
const requestPostClassifyList= async () => {
  const {d:{data,bizCode,msg}} = await common.invokeAPI(`${baseUrl}/lostProperty/classifyList`,{...obj,pageSize:20,pageIndex:1,usePage:false} )
  if(bizCode && bizCode ===1){
    return data
  }else{
    Toast(msg)
    return Promise.reject(msg)
  }
}

// 获取认领详情
const requestPostGetLostAndFound= async (id) => {
  const {d:{data,bizCode,msg}} = await common.invokeAPI(`${baseUrl}/lostProperty/getLostAndFound`,{...obj,id} )
  if(bizCode && bizCode ===1){
    return data
  }else{
    Toast(msg)
    return Promise.reject(msg)
  }
}

// 我的失物
const requestPostMyLostItem = async (params) => {
  const {d:{data,bizCode,msg}} = await common.invokeAPI(`${baseUrl}/lostProperty/myLostItem`,{...obj,...params} )
  if(bizCode && bizCode ===1){
    return data
  }else{
    Toast(msg)
    return Promise.reject(msg)
  }
}
// 取消订单
const requestPostCancelOrder = async (params) => {
  const {d:{data,bizCode,msg}} = await common.invokeAPI(`${baseUrl}/lostProperty/cancelOrder`,{...obj,...params} )
  if(bizCode && bizCode ===1){
    return data
  }else{
    Toast(msg)
    return Promise.reject(msg)
  }
}

// 查看登记详情
const requestPostGetRegistration = async (params) => {
  const {d:{data,bizCode,msg}} = await common.invokeAPI(`${baseUrl}/lostProperty/getRegistration`,{...obj,...params} )
  if(bizCode && bizCode ===1){
    return data
  }else{
    Toast(msg)
    return Promise.reject(msg)
  }
}

// 安全校验 图片
const requestPostCheckImage= async (params,config,urlParams) => {
  try{
  const {d:{data,bizCode,msg}} = await common.invokeAPI(`${baseUrl}/lostProperty/checkImage?appID=${urlParams}`,{...obj,...params},config)
    if(bizCode && bizCode ===1){
      return data
    }else if(bizCode===87014){
      return Promise.reject({bizCode,msg})
    }else{
      Toast(msg)
      return Promise.reject(msg)
    }
  }catch(err){
    Toast('请求异常')
    return Promise.reject(err)
  }
}
// 安全校验 文字
const requestPostCheckContent = async (params,config,urlParams) => {
  try{
  const {d:{data,bizCode,msg}} = await common.invokeAPI(`${baseUrl}/lostProperty/checkContent?appID=${urlParams}`,{...obj,...params},config)
    if(bizCode && bizCode ===1 && data?.result?.label === 100){
      return data
    }else{
      Toast('描述有敏感信息')
      return Promise.reject({bizCode,msg:'描述有敏感信息'})
    }
  }catch(err){
    Toast('请求异常')
    return Promise.reject(err)
  }
}
// 车辆绑定
const requestPostCustomBindCar = async (params) => {
  try{
    const {d,e,m} = await common.invokeAPI(`${baseUrl1}/BindCar/CustomBindCar`,{...obj,...params} )
    if(m === 1){
      return d
    }else{
      // Toast(e)
      return Promise.reject(m)
    }
  }catch(err){
      // Toast(err.e)
      return Promise.reject(err)
  }

}
// 车辆绑定列表查询
const requestPostBindCarList = async (params) => {
  try{
    const {d,e,m} = await common.invokeAPI(`${baseUrl1}/BindCar/GetCustomBindCarManageInfo`,{...obj,...params} )
    if(m === 1){
      return d
    }else{
      Toast(e)
      return Promise.reject(e)
    }
  }catch(err){
      Toast(err.e)
      return Promise.reject(e)
  }
}

// 车辆解绑
const requestPostCustomUnbindCar = async (params) => {
  try{
    const {d,e,m} = await common.invokeAPI(`${baseUrl1}/BindCar/CustomUnBindCar`,{...obj,...params} )
    if(m === 1){
      return d
    }else{
      Toast(e)
      return Promise.reject(e)
    }
  }catch(err){
      Toast(err.e)
      return Promise.reject(e)
  }

}
// 立即领劵
const requestPostClaimCoupon = async ()=>{
  const {d:{data,bizCode,msg}} = await common.invokeAPI(`${baseUrl}/chargingCoupon/claimCoupon`,{...obj} )
  if(bizCode && bizCode ===1){
    return data
  }else{
    // Toast(msg,'none')
    return Promise.reject(msg)
  }
}
// 充电劵查询
const requestPostChargingCoupon= async ()=>{
  const {d:{data,bizCode,msg}} = await common.invokeAPI(`${baseUrl}/chargingCoupon/getChargingCoupon`,{...obj} )
  if(bizCode && bizCode ===1){
    return data
  }else{
    // Toast(msg,'none')
    return Promise.reject(msg)
  }
}
module.exports = {
  requestPostLostArticle,
  requestPostLostProperty,
  requestPostGetServiceAreaPage,
  requestPostClassifyList,
  requestPostGetLostAndFound,
  requestPostMyLostItem,
  requestPostCancelOrder,
  requestPostGetRegistration,
  requestPostCustomBindCar,
  requestPostBindCarList,
  requestPostCheckContent,
  requestPostCustomUnbindCar,
  requestPostCheckImage,
  requestPostClaimCoupon,
  requestPostChargingCoupon,
}