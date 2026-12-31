<template>
  <div class="header">
    <div class="head-l">
      <div class="item">
        <i class="iconfont" :class="{ 'icon-shouqicaidan': !isCollapse, 'icon-zhankaicaidan': isCollapse }" @click="check" />
        <div class="name">{{ globalStore.baseInfo && globalStore.baseInfo.project.name }}</div>
      </div>
    </div>
    <div class="head-r">
      <!-- <el-button @click="changebg()">切换皮肤</el-button> -->
      <!-- <el-button @click="changeHign()">切换主题</el-button> -->

      <div class="item">
        <el-link :href="noticeUrl" target="_blank" :underline="false">公告</el-link>
        <el-link :href="downloadUrl" target="_blank" :underline="false">下载中心</el-link>
        <!-- <el-link :href="config.bimurl + '/manage/permissions/users'" target="_blank" :underline="false">用户管理</el-link> -->
      </div>
      <div class="item item_user">
        <el-dropdown trigger="click">
          <div class="el-dropdown-link dis_flex">
            <el-link v-if="globalStore.baseInfo" type="info" :underline="false">{{ globalStore.baseInfo.user.name }}</el-link>
            <el-icon size="14" class="color_333"><ArrowDown /></el-icon>
          </div>
          <template #dropdown>
            <el-dropdown-menu>
              <el-dropdown-item><el-link :href="config.accountEditpwd" :underline="false">修改密码</el-link></el-dropdown-item>
              <el-dropdown-item><el-link :href="config.baseUrl" :underline="false">切换项目</el-link></el-dropdown-item>
              <!-- <el-dropdown-item><el-link :href="helpList.baseConfigLink" :underline="false">基础配置</el-link></el-dropdown-item> -->
              <el-dropdown-item @click="signout"><el-link :underline="false">退出</el-link></el-dropdown-item>
            </el-dropdown-menu>
          </template>
        </el-dropdown>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, reactive, computed } from 'vue'
import { useToggle } from '@vueuse/shared'
import { useDark } from '@vueuse/core'
import { useRouter, useRoute } from 'vue-router'
import { removeToken } from '@/utils/auth'
import config from '@/utils/config'
import { storeToRefs } from 'pinia'
import storGlobal from '@/stores/global'
const globalStore = storGlobal()
const { isCollapse } = storeToRefs(globalStore)
const check = () => {
  globalStore.$patch({
    isCollapse: !isCollapse.value,
  })
}
const route = useRoute()
const projID = Number(route.query.projID) || 0

// defineProps<{}>()
const downloadUrl = `${config.bimurl}/manage/downCenter/${projID}`

const isDark = useDark({
  // 存储到localStorage/sessionStorage中的Key 根据自己的需求更改
  storageKey: 'useDarkoaKEY',
  // 暗黑class名字
  valueDark: 'dark',
  // 高亮class名字
  valueLight: 'light',
})
const changebg = useToggle(isDark)

const theme = useDark({
  // 存储到localStorage/sessionStorage中的Key 根据自己的需求更改
  storageKey: 'highLightKEY',
  // 橘黄色高亮class名字
  valueDark: 'blue',
  // 蓝色高亮class名字
  valueLight: 'blue',
})
const changeHign = useToggle(theme)
const signout = () => {
  removeToken()
  location.reload()
}

const noticeUrl = computed(() => {
  return globalStore.noticeInfo && globalStore.noticeInfo.detailUrl
})
</script>

<style lang="scss" scoped>
.header {
  height: 60px;
  display: flex;
  align-items: center;
  background: var(--el-bg-color-overlay);
  border-bottom: 1px solid var(--el-border-color-lighter);
  .head-l {
    flex: 1;
    .item {
      display: flex;
      align-items: center;
      i {
        margin: 0 10px;
        font-size: 24px;
        cursor: pointer;
      }
      .name {
        font-size: 20px;
        color: var(--el-text-color-primary);
      }
    }
  }
  .head-r {
    display: flex;
    align-items: center;
    padding-right: 10px;
    .item {
      display: flex;
      align-items: center;
      margin-left: 20px;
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
