import { ApiRes } from '../../../@types/apiRes'

interface TagItem {
  Name: String
  ID: Number
}

import instance from '../instance'
const urls = {
  getCommentLabel: 'api/customv3/HJ/GetCommentLabel',
  submitComment: 'api/customv3/HJ/SubmitComment',
  getCommentRecordByDay: 'api/customv3/HJ/GetCommentRecordByDay',
}
/**
 * @describe: 获取评分标签列表
 * @user: holmes
 * @date: 2022/7/28
 * @return:
 * @param { Object } data requestBody
 */

export const getCommentLabel = function(data): Promise<ApiRes<[TagItem[]]>> {
  return instance(urls.getCommentLabel, data, false, { mallIdKey: 'MallID' })
}
export const submitComment = function(data): Promise<ApiRes<unknown>> {
  return instance(urls.submitComment, data, false, { mallIdKey: 'MallID' })
}
/**
 * @describe: 获取是否已经评论
 * @user: holmes
 * @date: 2022/7/29
 * @return:
 */
export const getCommentRecordByDay = function(data): Promise<ApiRes<{ Content: string; LabelId: string; LabelName: string; StarLevel: number }>> {
  return instance(urls.getCommentRecordByDay, data, false, { mallIdKey: 'MallID' })
}
