
import instance from './instance'
/**
 * @describe: 获取未读信息 messsage2.o
 * @user: holmes
 * @date: 2023/7/24
 * @params:
 * @return:
 */
export const getUnReadMessageCount = function (data) {
  return instance('api/msg2/notifyMessage/getUnReadMessageCount', data, false, {
    isSavePromise: true,
    apiName: 'getUnReadMessageCount',
  } )
}
