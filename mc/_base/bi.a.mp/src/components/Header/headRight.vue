<template>
  <div class="head-r">
    <ul class="dis_flex">
      <!-- <li>
        <el-tooltip class="item" content="工作台" placement="bottom">
          <i @click="toWorkbench" class="iconfont iconshouye"></i>
        </el-tooltip>
      </li> -->
      <template v-if="system != 'me'">
        <!-- <NewsIcon /> -->
        <li><dialogUser /></li>
        <li>
          <el-tooltip class="item" content="帮助中心" placement="bottom">
            <i @click="openHelp" class="iconfont iconwenhao4"></i>
          </el-tooltip>
        </li>
        <li>
          <el-dropdown>
            <span class="el-dropdown-link">
              <i class="iconfont iconguanli"></i>
            </span>
            <template #dropdown>
              <el-dropdown-menu class="common-el-dropdown">
                <!-- <el-dropdown-item v-if="commonJs._point('后台_权限管理_用户管理')">
                  <a :href="bigmanageurl1" target="_blank">用户管理</a>
                </el-dropdown-item>
                <el-dropdown-item v-if="commonJs._point('后台_权限管理_角色管理')">
                  <a :href="bigmanageurl2" target="_blank">角色管理</a>
                </el-dropdown-item>
                <el-dropdown-item v-if="commonJs._point('BI_M0108') && BI_config.tenantMode == 'Mallcoo'">
                  <a :href="subscribeurl" target="_blank">订阅管理</a>
                </el-dropdown-item>
                <el-dropdown-item v-if="commonJs._point('BI_M0111') && BI_config.tenantMode == 'Mallcoo'">
                  <a :href="earlywarnurl" target="_blank">预警管理</a>
                </el-dropdown-item> -->
                <el-dropdown-item>
                  <a :href="bigmanageurl3" target="_blank">下载中心</a>
                </el-dropdown-item>
                <el-dropdown-item v-if="BI_config.tenantMode == 'Mallcoo'">
                  <a :href="bigmanageurl5" target="_blank">操作日志</a>
                </el-dropdown-item>
                <dialogTheme v-if="commonJs._point('BI报表_全局配置_皮肤管理')" />
                <dialogUnit v-if="commonJs._point('BI报表_全局配置_计数单位')" />
                <dialogWatermark v-if="commonJs._point('BI_F0047')" />
              </el-dropdown-menu>
            </template>
          </el-dropdown>
        </li>
      </template>
      <li class="user">
        <el-dropdown trigger="click">
          <div class="el-dropdown-link dis_flex">
            <span>{{ basicInfo.user.name }}</span>
            <el-icon><ArrowDown /></el-icon>
          </div>
          <template #dropdown>
            <el-dropdown-menu class="common-el-dropdown">
              <el-dropdown-item>
                <a :href="changepwd">修改密码</a>
              </el-dropdown-item>
              <el-dropdown-item @click.native="signout">
                <a>退出登录</a>
              </el-dropdown-item>
            </el-dropdown-menu>
          </template>
        </el-dropdown>
      </li>
    </ul>
  </div>
</template>

<script setup lang="ts">
import { ref, computed, onMounted } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import { removeToken } from '@/utils/auth'
import dialogUser from './dialogUser.vue'
import dialogTheme from './dialogTheme.vue'
import dialogUnit from './dialogUnit.vue'
import dialogWatermark from './dialogWatermark.vue'
import NewsIcon from '@/components/newsIcon.vue'
import BI_config from '@/utils/config'
import commonJs from '@/script/common'
import storGlobal from '@/stores/global'
const globalStore = storGlobal()
const route = useRoute()

const system = computed(() => globalStore.system)
const basicInfo = computed(() => globalStore.basicInfo)

const itemKey = ref()
const bigmanageurl1 = `${BI_config.bigmanage}${BI_config.manageProxy}/manage/permissions/users`
const bigmanageurl2 = `${BI_config.bigmanage}${BI_config.manageProxy}/manage/permissions/roles`
const bigmanageurl3 = `${BI_config.bigmanage}${BI_config.manageProxy}/manage/downCenter`
const bigmanageurl5 = `${BI_config.analysisProxy}/bzlog/${route.query.projectID}`
const subscribeurl = `${BI_config.analysisProxy}/subscribe/${route.query.projectID}`
const earlywarnurl = `${BI_config.analysisProxy}/earlywarn/${route.query.projectID}`

const changepwd = BI_config.changePwd

const init = () => {}
const toWorkbench = () => {
  window.open(`${BI_config.mpUrl}`)
}
const openHelp = () => {
  window.open(`${BI_config.mpUrl}/a/mdocs/Support/Detail?docType=2&docID=247`)
}
const signout = () => {
  removeToken()
  location.reload()
}

onMounted(() => {
  init()
})
</script>

<style lang="scss" scoped>
.head-r {
  padding: 0 15px;
  display: flex;
  align-items: center;
  ul {
    li {
      margin: 0 8px;
      font-size: 14px;
      cursor: pointer;
      &.user {
        img {
          width: 24px;
          height: 24px;
          border-radius: 12px;
          background: #a6dbff;
          margin-right: 5px;
        }
        .el-dropdown-link {
          span {
            display: inline-block;
            max-width: 110px;
            overflow: hidden;
            text-overflow: ellipsis;
            white-space: nowrap;
          }
        }
      }
      .el-dropdown {
        @include theme_color2($theme-light);
      }
      > a {
        @include theme_color2($theme-light);
      }
      .iconfont {
        font-size: 18px;
        @include theme_color2($theme-light);
      }
    }
  }
}
</style>
