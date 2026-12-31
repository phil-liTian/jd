import instance from './instance'
import api from '../../utils/config/api'

export const getList = data => instance( `${api.ApiRootUrl_Hui_Promotion}GetList`, data)