/*
 * @Author: phil
 * @Date: 2025-05-28 10:17:10
 */
import type { IApiConfig } from '../types'

export const GetAreaConfig: IApiConfig = {
  author: 'liupeng335',
  url: '/area/getAreaList',
  method: 'post',
}

export const PostExportAreaConfig: IApiConfig = {
  author: 'liupeng335',
  url: '/area/exportAreaList',
  method: 'post',
}

export const PostSaveAreaConfig: IApiConfig = {
  author: 'liupeng335',
  url: '/area/createSave',
  method: 'post',
}

export const PostUpdateAreaStatusConfig: IApiConfig = {
  author: 'liupeng335',
  url: '/area/changeAreaStatus',
  method: 'post',
}

export const PostGetAreaDetailConfig: IApiConfig = {
  author: 'liupeng335',
  url: '/area/getAreaDetail',
  method: 'post',
}

export const PostSynchronizeArea: IApiConfig = {
  author: 'liupeng335',
  url: '/area/synchronize',
  method: 'post',
}