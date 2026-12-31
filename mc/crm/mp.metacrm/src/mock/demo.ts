/*
 * @Author: phil
 * @Date: 2025-10-22 19:53:08
 */
import type { MockMethod } from 'vite-plugin-mock'
import Mock from 'mockjs'

const demoMock: MockMethod[] = [
  // 示例API - 获取用户列表
  {
    url: '/api/demo/list',
    method: 'get',
    timeout: 1000,
    response: () => {
      return {
        code: 200,
        message: 'success',
        data: {
          list: Mock.mock({
            'list|10': [
              {
                'id|+1': 1,
                name: '@cname',
                email: '@email',
                phone: /^1[34578]\d{9}$/,
                avatar: '@image("100x100")',
                createTime: '@datetime'
              }
            ]
          }).list
        }
      }
    }
  }
]

export default demoMock
