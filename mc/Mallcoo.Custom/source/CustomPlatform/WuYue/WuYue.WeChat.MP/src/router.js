import Vue from "vue";
import Router from "vue-router";
import Layout from "./layout/index.vue";

Vue.use(Router);

export const constantRoutes = [
  {
    path: "/",
    component: Layout,
    redirect: "/index",
    children: [
      {
        path: "index",
        component: () => import("@/views/AppList")
      },
    ]
  },
  {
    path: "/baseset",
    component: Layout,
    children: [{
      path: "malllist",
      component: () => import('@/views/baseset/MallList'),
      meta: { title: '商场列表', icon: 'documentation', affix: true }
    },
    {
      path: "addmall/:id",
      component: () => import('@/views/baseset/AddMall'),
      meta: { title: '添加商场', icon: 'documentation', affix: true }
    },
    {
      path: 'downloadcenter',
      component: () => import('@/views/baseset/DownloadCenter'),
      name: 'downloadcenter',
      meta: { title: '下载中心', icon: 'documentation', affix: true }
    }],
    
  },
  {
    path: "/applist",
    component: Layout,
    name: "applist",
    children:[{
      path: "/",
      component: () => import('@/views/AppList'),
      meta: { title: '公众号列表', icon: 'documentation' }
    }],
  },
  {
    path: "/userlist",
    component: Layout,
    name: "userlist",
    children:[{
      path: "/",
      component: () => import('@/views/UserList'),
      meta: { title: '用户', icon: 'documentation' }
    }],
  },
  {
    path: "/usersourcelist",
    component: Layout,
    name: "usersourcelist",
    children:[{
      path: "/",
      component: () => import('@/views/UserSourceList'),
      meta: { title: '关注来源', icon: 'documentation' }
    }],
  },
  {
    path: "/wechatarticlelist",
    component: Layout,
    name: "wechatarticlelist",
    children:[{
      path: "/",
      component: () => import('@/views/WeChatArticleList'),
      meta: { title: '图文', icon: 'documentation' }
    }],
  },
  {
    path: "/test",
    name: "test",
    component: () =>
      import("./views/Test.vue")
  },
  {
    path: "/404",
    component: () => import("@/views/error-page/404"),
    hidden: true
  },
  // 404 page must be placed at the end !!!
  { path: "*", redirect: "/404", hidden: true }
];

const createRouter = () =>
  new Router({
    //mode: 'history', // require service support
    scrollBehavior: () => ({ y: 0 }),
    routes: constantRoutes
  });

const router = createRouter();

// Detail see: https://github.com/vuejs/vue-router/issues/1234#issuecomment-357941465
export function resetRouter() {
  const newRouter = createRouter();
  router.matcher = newRouter.matcher; // reset router
}

export default router;
