<template>
  <!-- 左侧菜单和logo -->
  <div class="leftnav">
    <div class="logo">
      
    </div>
    <el-scrollbar>
      <el-menu :default-active="defaultActive" :default-openeds="defaultopeneds">
        <el-sub-menu :index="itemidx + 1" v-for="(item, itemidx) in menuList" :key="itemidx">
          <template #title>
            <el-icon class="icon-caret"><CaretRight /></el-icon>
            <h4>{{ item.name }}</h4>
          </template>
          <template v-for="(sub, subidx) in item.children" :key="subidx">
            <el-menu-item :index="itemidx + 1 + '-' + (subidx + 1)">
              <h4 @click="toPath(sub)">{{ sub.name }}</h4>
            </el-menu-item>
          </template>
        </el-sub-menu>
      </el-menu>
    </el-scrollbar>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted, computed, watch, getCurrentInstance } from 'vue'
import _ from 'lodash'
import { useRouter, useRoute } from 'vue-router'
import storGlobal from '@/stores/global'
import config from '@/utils/config'
const globalStore = storGlobal()
const isGroup = computed(() => !!globalStore.baseInfo?.groupModel)
const instance = getCurrentInstance()
const { $commonJS } = instance?.appContext.config.globalProperties

const router = useRouter()
const route = useRoute()
let projID = Number(route.query.projID) || 0

let defaultopeneds = ref([1, 2, 3, 4, 5, 6, 7, 8, 9, 10])
let defaultActive = ref('')
let menuList: any = ref([])
const getMenu = () => {
  let menu = [
    {
      name: 'AI小票识别',
      icon: 'icon-mknav2',
      children: [
        {
          name: '项目开通列表',
          route: '/projectOpen/list',
          code: 'projectOpenList',
        },
        {
          name: '消费票据识别单列表',
          route: '/identify/list',
          code: 'identifyList',
        },
        {
          name: '小票消费单列表',
          route: '/consum/list',
          code: 'consumList',
        },
        {
          name: 'AI识别单列表',
          route: '/aiidentify/list',
          code: 'aiidentifyList',
        },
        {
          name: '人工识别单管理',
          route: '/aridentify/list',
          code: 'aridentifyList',
        },
        {
          name: '平台工单管理',
          route: '/worklist/list',
          code: 'worklistList',
        },
        {
          name: '规则分发',
          route: '/rules/list',
          code: 'rulesList',
        },
      ],
    },
    {
      name: '项目层-AI小票识别',
      icon: 'icon-mknav2',
      children: [
        {
          name: '识别数据看板',
          route: '/databoard',
          code: 'databoard',
          query: { mallID: 12376 }
        },
        {
          name: '项目全局配置',
          route: '/configs',
          code: 'configs',
          query: { mallID: 12376 }
        },
        {
          name: '商户列表',
          route: '/shop/list',
          code: 'shopList',
          query: { mallID: 12376 }
        },
        {
          name: '消费票据识别单列表',
          route: '/identify/list',
          code: 'identifyList',
          query: { mallID: 12376 }
        },
        {
          name: '小票消费单列表',
          route: '/consum/list',
          code: 'consumList',
          query: { mallID: 12376 }
        },
        {
          name: 'AI识别单列表',
          route: '/aiidentify/list',
          code: 'aiidentifyList',
          query: { mallID: 12376 }
        },
        {
          name: '人工识别单管理',
          route: '/aridentify/list',
          code: 'aridentifyList',
          query: { mallID: 12376 }
        },
        {
          name: '风险票据筛查',
          route: '/riskscreen/list',
          code: 'riskscreenList',
          query: { mallID: 12376 }
        },
        {
          name: '审计任务管理',
          route: '/mission/list',
          code: 'missionList',
          query: { mallID: 12376 }
        },
        {
          name: '审计明细列表',
          route: '/mission/detaillist',
          code: 'missionDetailList',
          query: { mallID: 12376 }
        },
        {
          name: '票据补拍基础配置',
          route: '/replenish/configs',
          code: 'configsReplenish',
          query: { mallID: 12376 }
        },
        {
          name: '票据补拍审核列表',
          route: '/replenish/list',
          code: 'replenishList',
          query: { mallID: 12376 }
        },
        {
          name: '修订记录列表',
          route: '/revise/list',
          code: 'reviseList',
          query: { mallID: 12376 }
        },
      ],
    },
  ]
  if(isGroup.value) {
    menu = menu.filter(f => !f.isMall)
  }
  //权限判断 authKey为空 不判断
 for (var j = 0; j < menu.length; j++) {
      var m = menu[j];
      var itemChildren = [];
      for(var k = 0; k< m.children.length;k++){
        if(m.children[k].authKey){
          var checkAuth = $commonJS._point(m.children[k].authKey);
          if(checkAuth){
            itemChildren.push(m.children[k])
          }
        }else{
          itemChildren.push(m.children[k])
        }
      }
      m.children = itemChildren;
  }
  menu = menu.filter(f => f.children.length > 0)

  menuList.value = menu
  initHight()
}

const init = () => {
  getMenu()
}
const initHight = () => {
  //
}

const toPath = (item) => {
  router.push({ path: '/a/console/ocrassist' + item.route, query: item.query })
}
// 路由改动 重新计算高亮
const routeValue = computed(() => {
  return route.path
})
watch(routeValue, () => {
  initHight()
})
watch(isGroup, () => {
  getMenu()
})
onMounted(() => {
  init()
})
</script>

<style lang="scss">
.leftnav {
  background: var(--el-bg-color-overlay);
  .el-menu--vertical {
    padding-top: 10px;
  }
  .el-menu {
    &.el-menu--collapse {
      h4 {
        width: 100%;
        opacity: 0;
      }
    }
    .el-sub-menu {
      &.is-opened {
        .icon-caret {
          transform: rotateZ(90deg);
        }
      }
      .el-sub-menu__title {
        height: 34px;
        line-height: 34px;
        padding: 0 15px !important;
        i {
          height: 34px;
          font-weight: bold;
          font-size: 14px;
          color: #ccc;
          margin-right: 2px;
          top: 0;
          right: 0;
          margin-top: 0;
        }
        .el-sub-menu__icon-arrow {
          display: none !important;
        }
        h4 {
          font-weight: 700;
        }
      }
      .el-menu {
        .el-menu-item {
          height: 34px;
          line-height: 34px;
          padding: 0;
          padding-left: 10px;
          h4 {
            width: 100%;
            // font-weight: 700;
            padding-left: 45px;
          }
        }
      }
    }
  }
}
.el-menu--vertical {
  &.el-menu--popup-container {
    .el-menu--popup {
      .el-menu-item {
        height: 42px;
        line-height: 42px;
      }
    }
  }
}
</style>
<style lang="scss" scoped>
.leftnav {
  height: 100%;
  .logo {
    width: 100%;
    height: 60px;
    border-right: 1px solid var(--el-border-color-lighter);
    border-bottom: 1px solid var(--el-border-color-lighter);
    background: var(--el-color-primary);
    a {
      width: 100%;
      height: 100%;
      display: flex;
      align-items: center;
      justify-content: center;
      img {
        display: block;
        width: 70%;
      }
    }
  }
  .el-scrollbar {
    height: calc(100% - 61px);
    border-right: solid 1px var(--el-border-color-lighter);
  }
  .el-menu {
    border-right: none;
    .el-sub-menu {
    }
  }
}
</style>
