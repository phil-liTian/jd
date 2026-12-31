const assistant = [
  {
    path: "/m/assistant/index",
    component: () => import("@/views/assistant/index"),
    meta: { title: "消费助手", icon: "list", auth: true, keepAlive: false },
  },
  {
    path: "/m/assistant/home",
    component: () => import("@/views/assistant/home"),
    meta: { title: "客服工作台", icon: "list", auth: true, keepAlive: false },
  },
  {
    path: "/m/assistant/list",
    component: () => import("@/views/assistant/list"),
    meta: { title: "客服接待", icon: "list", auth: true, keepAlive: false },
  },
  {
    path: "/m/assistant/service",
    component: () => import("@/views/assistant/service"),
    meta: { title: "客服助理", icon: "list", auth: true, keepAlive: false },
  },
  {
    path: "/m/assistant/chatlist",
    component: () => import("@/views/assistant/pages/chat/list"),
    meta: { title: "会话记录", icon: "list", auth: true, keepAlive: true },
  },
  {
    path: "/m/assistant/chathistory",
    component: () => import("@/views/assistant/pages/chat/history"),
    meta: { title: "聊天记录", icon: "list", auth: true, keepAlive: false },
  },
  {
    path: "/m/assistant/userInfo",
    component: () => import("@/views/assistant/pages/chat/userInfo"),
    meta: { title: "客户详情", icon: "list", auth: true, keepAlive: false },
  },
  {
    path: "/m/assistant/configuration",
    component: () => import("@/views/assistant/configuration"),
    meta: { title: "客服配置", icon: "list", auth: true, keepAlive: false },
  },
  {
    path: "/m/assistant/configset",
    component: () => import("@/views/assistant/configset"),
    meta: { title: "客服名称", icon: "list", auth: true, keepAlive: false },
  },
  {
    path: "/m/assistant/quickReplay",
    component: () => import("@/views/assistant/quickReplay"),
    meta: { title: "快捷回复", icon: "list", auth: true, keepAlive: false },
  },
  {
    path: "/m/assistant/quickReplayEidtor",
    component: () => import("@/views/assistant/quickReplayEidtor"),
    meta: { title: "快捷回复编辑", icon: "list", auth: true, keepAlive: false },
  },
  {
    path: "/m/assistant/tools",
    component: () => import("@/views/assistant/pages/chat/tools"),
    meta: { title: "聊天工具栏", icon: "list", auth: true, keepAlive: false },
  },
  {
    path: "/m/assistant/workbenches",
    component: () => import("@/views/assistant/workbenches/index"),
    meta: { title: "客服工作台", icon: "list", auth: true, keepAlive: false },
  },
  {
    path: "/m/assistant/workbenchesDemo",
    component: () => import("@/views/assistant/workbenches/demoV3"),
    meta: { title: "客服工作台2", icon: "list", auth: true, keepAlive: false },
  },
  {
    path: "/m/assistant/workbenches2",
    component: () => import("@/views/assistant/workbenches/index2"),
    meta: { title: "客服工作台2", icon: "list", auth: true, keepAlive: false },
  },
  {
    path: "/m/assistant/chatPCHistory",
    component: () => import("@/views/assistant/workbenches/chat-history"),
    meta: { title: "聊天记录", icon: "list", auth: true, keepAlive: false },
  },
]
export default assistant
