import { request } from '@/utils/request'

const baseUrl = process.env.VUE_APP_CustomV3

// 宠物列表
export function queryPetList(data) {
  return request({
    url: baseUrl + '/GHPet/QueryPetList',
    method: 'post',
    data
  })
}

// 导出宠物列表
export function exportPetList(data) {
  return request({
    url: baseUrl + '/GHPet/ExportPetList',
    method: 'post',
    data
  })
}

// 品种列表
export function getBreedList(data) {
  return request({
    url: baseUrl + '/GHPet/GetBreedList',
    method: 'post',
    data
  })
}

// 保存品种
export function saveBreed(data) {
  return request({
    url: baseUrl + '/GHPet/SaveBreed',
    method: 'post',
    data
  })
}

// 删除品种
export function deleteBreed(data) {
  return request({
    url: baseUrl + '/GHPet/DeleteBreed',
    method: 'post',
    data
  })
}

// 批量导入品种（文件上传）
export function importBreeds(file) {
  const store = require('@/store').default
  const mallID = store.getters.mallInfo ? store.getters.mallInfo.MallID : ''
  const formData = new FormData()
  formData.append('file', file)
  formData.append('mallID', mallID)
  return request({
    url: baseUrl + '/GHPet/ImportBreeds',
    method: 'post',
    data: formData,
    headers: { 'Content-Type': 'multipart/form-data' }
  })
}

// 获取标签列表
export function getPetTagList(data) {
  return request({
    url: baseUrl + '/GHPet/GetTagList',
    method: 'post',
    data
  })
}

// 保存标签
export function savePetTag(data) {
  return request({
    url: baseUrl + '/GHPet/SaveTag',
    method: 'post',
    data
  })
}

// 删除标签
export function deletePetTag(data) {
  return request({
    url: baseUrl + '/GHPet/DeleteTag',
    method: 'post',
    data
  })
}

// 宠物详情
export function getPetDetail(data) {
  return request({
    url: baseUrl + '/GHPet/GetPetDetail',
    method: 'post',
    data
  })
}

// 获取协议
export function getAgreement(data) {
  return request({
    url: baseUrl + '/GHPet/GetAgreement',
    method: 'post',
    data
  })
}

// 保存协议
export function saveAgreement(data) {
  return request({
    url: baseUrl + '/GHPet/SaveAgreement',
    method: 'post',
    data
  })
}
