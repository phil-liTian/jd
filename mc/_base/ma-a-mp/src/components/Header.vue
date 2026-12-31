<template>
  <div class="header">
    <div class="head-l">
      <div class="item">
        <i
          class="iconfont sidebar-toggle-btn"
          v-if="!props.hideCollapseBtn"
          :class="{ 'icon-shouqicaidan': !isCollapse, 'icon-zhankaicaidan': isCollapse }"
          @click="toggleCollapse"
        />
        <template v-if="route.name !== 'list'">
          <div class="name" v-if="baseInfo">{{ baseInfo.project.name }}</div>
          <el-button class="switch-btn" type="primary" link @click="gotoLink(helpList.listLink)"
            ><el-icon><i-ep-Refresh /></el-icon>切换</el-button
          >
        </template>
        <img v-else src="@/assets/images/logo2.png" alt="" height="36" style="margin: 0 10px; object-fit: contain" />
      </div>
    </div>
    <div class="head-r">
      <ul class="head-r-small-menu">
        <template v-for="(item, index) in settingList" :key="index">
          <li v-if="!item.hideMenu">
            <el-dropdown
              v-if="item.children?.length"
              trigger="click"
              :popper-options="{
                modifiers: [
                  {
                    name: 'computeStyles',
                    options: { gpuAcceleration: false, adaptive: false },
                  },
                ],
              }"
            >
              <div class="el-dropdown-link dis_flex">
                <span :title="item.iconTitle" :class="'iconfont ' + item.iconName"></span>
              </div>
              <template #dropdown>
                <el-dropdown-menu>
                  <template v-for="(item2, index2) in item.children" :key="index2">
                    <el-dropdown-item @click="gotoLink(item2.iconLink)" v-if="item2.hasAuth">
                      <el-link :underline="false">{{ item2.iconTitle }}</el-link>
                    </el-dropdown-item>
                  </template>
                </el-dropdown-menu>
              </template>
            </el-dropdown>
            <el-link v-else :href="item.iconLink" target="blank" :underline="false"
              ><span :title="item.iconTitle" :class="'iconfont ' + item.iconName"></span
            ></el-link>
          </li>
        </template>
      </ul>
      <div class="item item_user">
        <el-dropdown
          trigger="click"
          :popper-options="{
            modifiers: [
              {
                name: 'computeStyles',
                options: { gpuAcceleration: false, adaptive: false },
              },
            ],
          }"
        >
          <div class="el-dropdown-link dis_flex" style="cursor: pointer">
            <img style="margin-right: 6px" :src="baseInfo?.user?.avatar || photoDefault" class="" width="22" />
            <el-link v-if="baseInfo" type="info" :underline="false">{{ baseInfo.user.name }}</el-link>
            <el-icon size="14" class="color_333"><ArrowDown /></el-icon>
          </div>
          <template #dropdown>
            <el-dropdown-menu>
              <el-dropdown-item><el-link :href="helpList.accountEditpwd" :underline="false">修改密码</el-link></el-dropdown-item>
              <el-dropdown-item v-if="checkPermission(8)"><el-link :href="helpList.baseConfigLink" :underline="false">基础配置</el-link></el-dropdown-item>
              <el-dropdown-item @click="signout"><el-link href="javascript:void(0);" :underline="false">退出</el-link></el-dropdown-item>
            </el-dropdown-menu>
          </template>
        </el-dropdown>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { removeToken } from '@/utils/auth'
import config from '@/utils/config'
import { storeToRefs } from 'pinia'
import useGlobalStore from '@/stores/global'
import Cookies from 'js-cookie'
import checkPermission from '@/utils/permission'

interface Props {
  hideCollapseBtn: boolean
}

const props = withDefaults(defineProps<Props>(), {
  hideCollapseBtn: false,
})

const instance = getCurrentInstance()
const { $commonJS } = instance?.appContext.config.globalProperties

const globalStore = useGlobalStore()
const { isCollapse, noticeInfo, baseInfo, photoDefault, mallID } = storeToRefs(globalStore)

const route = useRoute()
const projectID = ref(route.query.projectID || 0)

const helpList = reactive({
  listLink: `${config.appBase}/v2/list`,
  errorCheckLink: `${config.appBase}/v2/helpCenter/errorCheck?projectID=${projectID.value}`,
  reissueLink: `${config.appBase}/v2/helpCenter/resendMaterials?projectID=${projectID.value}`,
  consumeLink: `${config.appBase}/v2/helpCenter/purchaseTraceability?projectID=${projectID.value}`,
  ecommerceLink: `${config.appBase}/v2/helpCenter/shoppingTraceability?projectID=${projectID.value}`,
  tuanLink: `${config.appBase}/v2/helpCenter/tuanTraceability?projectID=${projectID.value}`,
  baseConfigLink: `${config.appBase}/v2/eventConfig/list?projectID=${projectID.value}`,
  accountEditpwd: `${config.local}/a/pmsn/account/editpwd`,
  useageLink: `${config.local}/a/mdocs/Support/Detail?docType=2&docID=1706`,
  userLink: `${config.bim}/v2/manage/permissions/users`,
  downloadUrl: $commonJS.getDownLoadUrl(),
  imsOldUrl: `${config.ims_old}`,
})

const noticeUrl = computed(() => {
  return noticeInfo?.value?.detailUrl || ''
})

const settingList: any = ref([
  {
    iconName: 'icon-home',
    iconLink: `${config.local}`,
    iconTitle: '工作台',
  },
  {
    iconName: 'icon-xiaoxi',
    iconLink: noticeUrl,
    iconTitle: '公告',
  },
  {
    iconName: 'icon-info',
    iconLink: '',
    iconTitle: '帮助中心',
    children: [
      {
        iconLink: helpList.useageLink,
        iconTitle: '产品使用指南',
        hasAuth: true,
      },
      {
        iconLink: helpList.errorCheckLink,
        iconTitle: '异常排查指引',
        hasAuth: route.name === 'list' ? false : true,
      },
      {
        iconLink: helpList.reissueLink,
        iconTitle: '营销资源补发',
        hasAuth: checkPermission(15),
      },
      {
        iconLink: helpList.consumeLink,
        iconTitle: '消费满赠追溯',
        hasAuth: checkPermission(5),
      },
      {
        iconLink: helpList.ecommerceLink,
        iconTitle: '电商营销追溯',
        hasAuth: checkPermission(5),
      },
      {
        iconLink: helpList.tuanLink,
        iconTitle: '团购营销追溯',
        hasAuth: checkPermission(5),
      },
    ],
  },
  {
    iconName: 'icon-download',
    iconLink: helpList.downloadUrl,
    iconTitle: '下载中心',
    hideMenu: route.name === 'list',
  },
  {
    iconName: 'icon-setting2',
    iconLink: helpList.userLink,
    iconTitle: '用户管理',
    hideMenu: !checkPermission(24),
  },
])

const signout = () => {
  removeToken()
  location.reload()
}

const toggleCollapse = () => {
  Cookies.set('sidebar-iscollapse', !isCollapse.value, { expires: 30, domain: config.cookie })
  globalStore.$patch({
    isCollapse: !isCollapse.value,
  })
}

const gotoLink = (url, target = '_blank') => {
  window.open(url, target)
}
</script>

<style lang="scss" scoped>
.header {
  height: 60px;
  display: flex;
  align-items: center;
  background: var(--el-bg-color-overlay);
  border-bottom: 1px solid var(--el-border-color-lighter);
  min-width: 500px;
  max-width: 100%;
  .head-l {
    flex: 1;
    display: flex;
    align-items: center;
    min-width: 0;
    .item {
      display: flex;
      align-items: center;
      max-width: 70%;
      .sidebar-toggle-btn {
        margin-left: 10px;
        font-size: 24px;
        cursor: pointer;
      }
      .name {
        color: #303133;
        font-size: 20px;
        font-weight: 500;
        margin-left: 20px;
        white-space: nowrap;
        overflow: hidden;
        text-overflow: ellipsis;
      }
      .switch-btn {
        font-size: 12px;
        color: var(--el-color-primary);
        font-weight: 400;
        margin-left: 10px;
        margin-top: 4px;
        cursor: pointer;
      }
    }
  }
  .head-r {
    display: flex;
    align-items: center;
    padding-right: 10px;
    .ims-home-link {
      margin-right: 20px;
      font-size: 14px;
      color: #666;
      cursor: pointer;
    }
    .head-r-small-menu {
      display: flex;
      align-items: center;
      li {
        display: inline-flex;
        align-items: center;
        cursor: pointer;
        .iconfont {
          font-size: 18px;
          color: #666;
        }
        &:not(:last-child) {
          margin-right: 15px;
        }
      }
    }
    .item {
      display: flex;
      align-items: center;
      margin-left: 30px;
      &.item_user {
        > .el-dropdown {
          margin-left: 0;
        }
      }
      > .el-link {
        margin-left: 20px;
      }
      > .el-dropdown {
        margin-left: 20px;
      }
      .el-dropdown-link {
        .el-link--info {
          color: var(--el-text-color-regular);
          margin-right: 2px;
        }
        .el-link {
          display: block;
          width: 100%;
          text-align: left;
        }
      }
    }
  }
}
</style>
