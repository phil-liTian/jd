import { defHttp } from '../index'

export const requestGetDemo = () => {
  return defHttp.get({
    url: '/api/demo/list'
  })
}
