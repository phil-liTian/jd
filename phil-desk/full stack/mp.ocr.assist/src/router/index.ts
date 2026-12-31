import { createRouter, createWebHistory } from 'vue-router'
import storGlobal from '@/stores/global'


const router = createRouter({
  history: createWebHistory(),
  routes: [
    // 有菜单的页面
    {
      path: '/a/console/ocrassist/',
      name: 'layout',
      component: () => import('@/views/Layout.vue'),
      children: [
        {
          path: '',
          name: 'home',
          component: () => import('@/views/Home.vue'),
          meta: { name: '小票识别 研发助手平台' }
        },
        {
          path: 'contract/list',
          name: 'contractList',
          component: () => import('@/views/contract/list.vue'),
          meta: { name: '第三方授权', permission: 'Mc_MallConfigList' }
        },
        {
          path: 'blacklist/list',
          name: 'receiptImageBlacklist',
          component: () => import('@/views/blacklist/list.vue'),
          meta: { name: '票据黑名单', permission: 'MC_RECEIPT_BLACKLIST_LIST' }
        },
        {
          path: 'contract/mall/list',
          name: 'contractMallList',
          component: () => import('@/views/contract/mall/list.vue'),
          meta: { name: '第三方授权商场', permission: 'Mc_MallConfigList' }
        },
        {
          path: 'contract/shop/list',
          name: 'contractShopList',
          component: () => import('@/views/contract/shop/list.vue'),
          meta: { name: '第三方授权商户', permission: 'Mc_MallConfigList' }
        },
        {
          path: 'contract/user/list',
          name: 'contractUserList',
          component: () => import('@/views/contract/user/list.vue'),
          meta: { name: '第三方授权用户', permission: 'Mc_MallConfigList' }
        },
        {
          path: 'markorder/discern/list',
          name: 'markorderDiscernList',
          component: () => import('@/views/markorder/discern/list.vue'),
          meta: { name: '标注识别单列表', permission: 'MC_MARK_DISCERN_ORDER_LIST' }
        },
        {
          path: 'receiptrecognition/online/list',
          name: 'receiptRecognitionList',
          component: () => import('@/views/receiptrecognition/online/list.vue'),
          meta: { name: '在线票据识别', permission: 'MC_ONLINE_IDENTIFY' }
        },
        {
          path: 'receiptrecognition/offline/list',
          name: 'offlineRecognize',
          component: () => import('@/views/receiptrecognition/offline/list.vue'),
          meta: { name: '离线票据识别', permission: 'MC_OFFLINE_IDENTIFY_FORM' }
        },
        {
          path: 'receiptrecognition/offline/detail',
          name: 'offlineDetail',
          component: () => import('@/views/receiptrecognition/offline/detail.vue'),
          meta: { name: '离线识别详情', permission: 'MC_OFFLINE_IDENTIFY_TASK' }
        },
        {
          path: 'dataset/receipt/list',
          name: 'datasetReceiptList',
          component: () => import('@/views/dataset/receipt/list.vue'),
          meta: { name: '识别数据集管理', permission: 'MC_RECEIPT_LIST' }
        },
        {
          path: 'dataset/receipt/recognize',
          name: 'datasetReceiptRecognize',
          component: () => import('@/views/dataset/receipt/recognize.vue'),
          props: true,
          meta: {
            name: '小票数据识别',
            permission1: 'MC_RECEIPT_ANNOTATE',  // 标注权限
            permission2: 'MC_RECEIPT_REVIEW'     // 复核权限
          }
        },
        {
          path: 'dataset/receipt/detail',
          name: 'datasetReceiptDetail',
          component: () => import('@/views/dataset/receipt/detail.vue'),
          props: true,
          meta: { name: '识别数据集详情', permission: 'MC_RECEIPT_DETAIL_LIST' }
        },
        {
          path: 'dataset/receipt/analysis',
          name: 'datasetReceiptAnalysis',
          component: () => import('@/views/dataset/receipt/analysis.vue'),
          props: true,
          meta: { name: '数据集数据分析', permission: 'MC_RECEIPT_ANALYSIS' }
        },
        {
          path: 'dataset/receipt/intervene',
          name: 'datasetReceiptIntervene',
          component: () => import('@/views/dataset/receipt/intervene.vue'),
          props: true,
          meta: {
            name: '数据介入处理',
            permission1: 'MC_RECEIPT_ANNOTATE',  // 标注权限
            permission2: 'MC_RECEIPT_REVIEW'     // 复核权限
          }
        },
        {
          path: 'model/list',
          name: 'modelList',
          component: () => import('@/views/model/list.vue'),
          meta: { name: '模型管理', permission: 'MC_DETECT_MODEL' }
        },
        {
          path: 'dataset/detect/list',
          name: 'datasetDetectList',
          component: () => import('@/views/dataset/detect/list.vue'),
          meta: { name: '检测数据集管理', permission: 'MC_DETECT_LIST' }
        },
        {
          path: 'dataset/detect/recognize',
          name: 'datasetDetectRecognize',
          component: () => import('@/views/dataset/detect/recognize.vue'),
          props: true,
          meta: {
            name: '检测数据集识别',
            permission1: 'MC_DETECT_ANNOTATE',  // 标注权限
            permission2: 'MC_DETECT_REVIEW',    // 复核权限
            permission3: 'MC_DETECT_CHECK'      // 重标权限
          }
        },
        {
          path: 'dataset/detect/detail',
          name: 'datasetDetectDetail',
          component: () => import('@/views/dataset/detect/detail.vue'),
          props: true,
          meta: { name: '检测数据集详情', permission: 'MC_DETECT_DETAIL_LIST' }
        },
        {
          path: 'dataset/detect/intervene',
          name: 'datasetDetectIntervene',
          component: () => import('@/views/dataset/detect/intervene.vue'),
          props: true,
          meta: {
            name: '数据介入处理',
            permission1: 'MC_DETECT_ANNOTATE',  // 标注权限
            permission2: 'MC_DETECT_REVIEW',    // 复核权限
            permission3: 'MC_DETECT_CHECK'      // 重标权限
          }
        },
        {
          path: 'dataset/goods/list',
          name: 'datasetGoodsList',
          component: () => import('@/views/dataset/goods/list.vue'),
          meta: { name: '商品明细数据集', permission: 'MC_GOODS_LIST' }
        },
        {
          path: 'dataset/goods/recognize',
          name: 'datasetGoodsRecognize',
          component: () => import('@/views/dataset/goods/recognize.vue'),
          props: true,
          meta: {
            name: '商品明细识别',
            permission1: 'MC_GOODS_ANNOTATE',  // 标注权限
            permission2: 'MC_GOODS_REVIEW'     // 复核权限
          }
        },
        {
          path: 'dataset/goods/detail',
          name: 'datasetGoodsDetail',
          component: () => import('@/views/dataset/goods/detail.vue'),
          props: true,
          meta: { name: '商品明细详情', permission: 'MC_GOODS_DETAIL_LIST' }
        },
        {
          path: 'dataset/goods/intervene',
          name: 'datasetGoodsIntervene',
          component: () => import('@/views/dataset/goods/intervene.vue'),
          props: true,
          meta: {
            name: '商品明细介入处理',
            permission1: 'MC_GOODS_ANNOTATE',  // 标注权限
            permission2: 'MC_GOODS_REVIEW'     // 复核权限
          }
        },
        {
          path: 'dataset/goods/analysis',
          name: 'datasetGoodsAnalysis',
          component: () => import('@/views/dataset/goods/analysis.vue'),
          props: true,
          meta: { name: '商品明细数据分析', permission: 'MC_GOODS_ANALYSIS' }
        },
        {
          path: 'blacklist/list',
          name: 'blacklistList',
          component: () => import('@/views/blacklist/list.vue'),
          meta: { name: '票据黑名单', permission: 'MC_RECEIPT_BLACKLIST_QUERY' }
        },
        {
          path: 'apollo/list',
          name: 'apolloList',
          component: () => import('@/views/apollo/list.vue'),
          meta: { name: 'Apollo配置', permission: 'UPDATE_APOLLO_CONFIG' }
        }
      ],
    },
    // 404
    {
      path: '/a/console/ocrassist/404',
      name: '404',
      component: () => import('@/views/error-page/404.vue'),
    },
  ],
})

router.beforeEach((to: any, from: any, next) => {
  const { query, meta, name } = to
  let p = ''
  if(query.mallID) {
    p = meta.mallPermission
  }else if(name === 'identify') {
    if(query.step == 2) {
      p = meta.permission2
    }else {
      p = meta.permission1
    }
  }else if(name === 'datasetReceiptRecognize' || name === 'datasetReceiptIntervene') {
    // receipt 相关页面根据 type 参数判断权限
    if(query.type == 2) {
      p = meta.permission2  // 复核权限
    }else {
      p = meta.permission1  // 标注权限
    }
  }else if(name === 'datasetDetectRecognize' || name === 'datasetDetectIntervene') {
    // detect 相关页面根据 type 参数判断权限
    if(query.type == 2) {
      p = meta.permission3  // 重标权限
    }else if(query.type == 1) {
      p = meta.permission2  // 复核权限
    }else {
      p = meta.permission1  // 标注权限
    }
  }else if(name === 'datasetGoodsRecognize' || name === 'datasetGoodsIntervene') {
    // goods 相关页面根据 type 参数判断权限
    if(query.type == 2) {
      p = meta.permission2  // 复核权限
    }else {
      p = meta.permission1  // 标注权限
    }
  }else {
    p = meta.permission
  }
  if(!p) {
    next()
    return
  }
  const globalStore = storGlobal()
  if(!globalStore.checkPermission(p)) {
    next({name: '404'})
    return
  }
  document.title = meta.name
  next()
})

router.afterEach((to) => {
  // 通知基座子应用路由已更新
  ;(window as any).eventCenterForPhotobonus?.dispatch({
    type: 'updateRoute',
    data: {
      path: to.fullPath,
    },
  })
})
export default router
