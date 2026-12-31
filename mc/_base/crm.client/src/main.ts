// 动态 import 创建 Module Federation 所需的异步边界。
// publicPath 补丁须在加载 remote 之前生效。
import { installBadPublicPathRewrite } from './mf-fix-public-path'
import { installGroupChangeWatcher } from './utils/group'

installBadPublicPathRewrite()
// 集团切换监听：基座改写地址栏集团后整页刷新，须在应用启动前装好
installGroupChangeWatcher()
import('./bootstrap')
