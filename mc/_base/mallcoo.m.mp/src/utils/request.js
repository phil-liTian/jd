/**
 * 拆分fn 和 auth 背景：
 *
 * 1. 业务api走后端本机iis(前端可以在.env.development.local 把代理路径配置成测试环境)
 * 2. 获取菜单权限api 走 测试环境
 */

import request from './request_fn'
import request_auth from './request_auth'
import request_ad from './request_ad'
import request_base from './request_base'

export { request, request_auth , request_ad, request_base }
