/*
 * @Author: phil
 * @Date: 2025-10-22 19:51:09
 */
/*
 * @Author: phil
 * @Date: 2025-10-22 19:51:09
 */
import type { MockMethod } from 'vite-plugin-mock'
import demoMock from './demo'

// 合并所有mock配置
const mockModules: MockMethod[] = [...demoMock]

export default mockModules
