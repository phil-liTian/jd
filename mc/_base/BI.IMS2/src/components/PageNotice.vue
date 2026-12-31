<template>
  <div class="notice" v-if="noticeInfo?.isShow">
    <div class="left">
      <span>
        <i class="iconfont icon-notice" />
        <p>{{ noticeInfo.majorType }}</p>
        ：
      </span>
      <p>{{ noticeInfo.title }}</p>
      <a :href="noticeInfo.detailUrl" target="_blank">查看详情</a>
    </div>
    <el-icon><Close @click="closeNews" /></el-icon>
  </div>
</template>
<script setup lang="ts">
import config from '@/utils/config'
import Cookies from 'js-cookie'
import { storeToRefs } from 'pinia'
import useGlobalStore from '@/stores/global'
const globalStore = useGlobalStore()
const { noticeInfo } = storeToRefs(globalStore)

const closeNews = () => {
  Cookies.set('ims_notice_id', noticeInfo.value.id, { expires: 30, domain: config.cookie }) // 关闭消息标识， 30天缓存
  globalStore.$patch({
    noticeInfo: { ...noticeInfo, isShow: false },
  })
}
</script>

<style lang="scss" scoped>
.notice {
  width: calc(100% - 20px);
  margin-top: 10px;
  margin-left: 10px;
  margin-bottom: 0;
  border: 1px solid #f1924e;
  border-radius: 2px;
  background: #fef5ee;
  height: 38px;
  padding: 9px;
  font-size: 14px;
  color: var(--el-text-color-primary);
  transition: 0.3s ease-in-out;
  display: flex;
  align-items: center;
  .left {
    flex: 1;
    display: flex;
    align-items: center;
    span {
      display: flex;
      align-items: center;
      img {
        margin-right: 5px;
      }
    }
    a {
      margin-left: 10px;
      color: var(--el-color-primary);
      text-decoration: none;
      cursor: pointer;
    }
  }
  i {
    font-size: 20px;
    color: #e16531;
  }
}
</style>
