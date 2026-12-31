// 项目管理
export const projectRouter = [
  {
    path: 'project/list',
    name: 'projects',
    component: () => import('@/views/Projects/list.vue'),
    meta: { name: '项目列表', points: 'BIM_M0001' },
  },
  {
    path: 'project/groups',
    name: 'groups',
    component: () => import('@/views/Projects/groups.vue'),
    meta: { name: '集团列表', points: 'BIM_M0008' },
  },
  {
    path: 'project/resetLogs',
    name: 'resetLogs',
    component: () => import('@/views/Projects/resets/index.vue'),
    meta: { name: '项目重置', points: 'BIM_M0010' },
  },
  {
    path: 'project/reset',
    name: 'reset',
    component: () => import('@/views/Projects/resets/reset.vue'),
    meta: { name: '项目重置', points: 'BIM_M0010' },
  },
  {
    path: 'project/edit/:projectID',
    name: 'editProject',
    component: () => import('@/views/Projects/newedit/'),
    meta: { name: '编辑项目', points: 'BIM_F0002' },
  },
  {
    path: 'project/add',
    name: 'addProject',
    component: () => import('@/views/Projects/newedit/'),
    meta: { name: '新增项目', points: 'BIM_F0001' },
  },
]
// 权限管理
export const permissionsRouter = [
  {
    path: 'permissions/users',
    name: 'users',
    component: () => import('@/views/Permissions/users.vue'),
    meta: { name: '用户管理', points: '后台_权限管理_用户管理' },
  },
  {
    path: 'permissions/roles',
    name: 'roles',
    component: () => import('@/views/Permissions/roles.vue'),
    meta: { name: '角色管理', points: '后台_权限管理_角色管理' },
  },
  {
    path: 'permissions/users/add',
    name: 'addUser',
    component: () => import('@/views/Permissions/editUser.vue'),
    meta: { name: '新增用户', points: '后台_用户管理_新增' },
  },
  {
    path: 'permissions/users/edit/:userID',
    name: 'editUser',
    component: () => import('@/views/Permissions/editUser.vue'),
    meta: { name: '编辑用户', points: '后台_用户管理_编辑' },
  },
  {
    path: 'permissions/roles/add',
    name: 'addRole',
    component: () => import('@/views/Permissions/editRole.vue'),
    meta: { name: '新增角色', points: '后台_角色管理_新增' },
  },
  {
    path: 'permissions/roles/edit/:roleId',
    name: 'editRole',
    component: () => import('@/views/Permissions/editRole.vue'),
    meta: { name: '编辑角色' },
  },
]

// 下载管理
export const downCenterRouter = [
  {
    path: 'downCenter/:projectID?',
    name: 'downCenter',
    component: () => import('@/views/DownCenter/index.vue'),
    meta: { name: '下载列表', points: '后台_下载中心_下载中心' },
  },
  {
    path: 'downCenter/list/:projectID?',
    name: 'downCenterlist',
    component: () => import('@/views/DownCenter/index.vue'),
    meta: { name: '下载列表', points: '后台_下载中心_下载中心' },
  },
  {
    path: 'downCenter/file/audit',
    name: 'downCenterAudit',
    component: () => import('@/views/DownCenter/audit.vue'),
    meta: { name: '下载审核', points: 'BIM_M0021' },
  },
]
