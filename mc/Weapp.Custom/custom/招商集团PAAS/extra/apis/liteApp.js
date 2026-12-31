import instance from './instance'
import api from '../../utils/config/api'


export const liteAppCheckIsUserAuthored =  data => instance(api.LiteAppCheckIsUserAuthored, data, false, {
  mallIdKey: 'MallID',
})
export const liteAppOAuthGetTicket =  data => instance(api.LiteAppOAuthGetTicket, data, false,{
  mallIdKey: 'MallID',
})
