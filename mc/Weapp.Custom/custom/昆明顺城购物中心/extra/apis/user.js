import instance from './instance'
import api from '../../utils/config/api.js'

export const getUnReadMessageCount = data => instance(`${api.ApiRoutUrl_Msg2}notifyMessage/getUnReadMessageCount`, data, false, {
  apiName: 'getUnReadMessageCount',
  isSavePromise: true,
})
