import instance from './instance'
/**
 * @describe: 是否已经打了某个标签
 * @user: holmes
 * @date: 2024/1/10
 * @params:
 *   "tagGroup":"不联系",
 *   "tagName":"短信",
 * @return:
 */
export const isTagMatch= data => instance('api/customv3/Common/IsTagMatch', data, false,{ mallIdKey: 'MallID' })
/**
 * @describe: 删除标签
 * @user: holmes
 * @date: 2024/1/10
 * @params:
 *   "tagGroup":"不联系",
 *   "tagName":"短信",
 * @return:
 */
export const userTagDelete= data => instance('api/customv3/Common/UserTag_Delete', data, false,{ mallIdKey: 'MallID' })
/**
 * @describe: 打标签
 * @user: holmes
 * @date: 2024/1/10
 * @params:
 *   "tagGroup":"不联系",
 *   "tagName":"短信",
 * @return:
 */
export const userTagImport= data => instance('api/customv3/Common/UserTag_Import', data, false,{ mallIdKey: 'MallID' })
