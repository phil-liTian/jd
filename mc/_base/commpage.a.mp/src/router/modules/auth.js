const auth = [
  {
    path: "/a/commpage/nopurchased",
    component: () => import("@/views/auth/nopurchased"),
    meta: { title: "温馨提示", remark: "您还未开通此服务", isSetTitle: true }
  },
  {
    path: "/a/commpage/noauth",
    component: () => import("@/views/auth/noauth"),
    meta: { title: "温馨提示", remark: "抱歉，您无权访问该页面", isSetTitle: true }
  },
  {
    path: "/a/commpage/nosafe",
    component: () => import("@/views/auth/nosafe"),
    meta: { title: "温馨提示", remark: "", isSetTitle: true }
  },
  {
    path: "/a/commpage/nonet",
    component: () => import("@/views/auth/nonet"),
    meta: { title: "温馨提示", remark: "抱歉，服务器出错了", isSetTitle: true }
  },
  {
    path: "/a/commpage/offline",
    component: () => import("@/views/auth/offline"),
    meta: { title: "温馨提示", remark: "抱歉，该功能已下线", isSetTitle: true }
  },
  {
    path: "/a/commpage/systempro",
    component: () => import("@/views/auth/systempro"),
    meta: { title: "温馨提示", remark: "系统错误", isSetTitle: true }
  },
  {
    path: "/a/commpage/abnormal",
    component: () => import("@/views/auth/abnormal"),
    meta: { title: "温馨提示", remark: "异常页面", isSetTitle: true }
  },
  {
    path: "/a/commpage/gologin",
    component: () => import("@/views/auth/gologin"),
    meta: { title: "温馨提示", remark: "去登录", isSetTitle: true }
  }
];
export default auth;
