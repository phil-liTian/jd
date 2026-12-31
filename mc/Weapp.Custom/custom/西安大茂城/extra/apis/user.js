import instance from './instance'
const uris = {
  getIsUpGrade: 'api/customv2/XADMC/IsUpGrade',
  getUpGradeCardList: 'api/customv2/XADMC/GetLevelInfo',
  // 升级的uri
  modifyGrade: 'api/customv2/XADMC/ModifyMemberGrade',
}

// 是否达到升级标准  v2
export const getIsUpGrade = function(postData) {
  return instance(uris.getIsUpGrade, postData, true)
}

/*
 * @describe: 获取升级卡片list
 * @user: holmes
 * @date: 2021/9/17
 * @params: postData
 * @return：Promise
 */
export const getUpGradeCardList = function(postData) {
  return instance(uris.getUpGradeCardList, postData)
}

/*
 * @describe: 升级卡片接口
 * @user: holmes
 * @date: 2021/9/17
 * @params: postData
 * @return：Promise
 */

export const modifyGrade = function(postData) {
  return instance(uris.modifyGrade, postData)
}
