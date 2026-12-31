<template>
  <div class="header" style="padding: 0;">
    <div class="in_head" style="width: 1264px;">
      <div class="head-l">
        <div class="item colored">
          <img class="i-icon" src="@/assets/images/l.png" alt="">
          <div class="t-name">风险筛查</div>
        </div>
      </div>
      <div class="head-r">

        <div class="item">
          <div class="t-span">今日已筛查<span class="t_num">{{ identifyCount }}</span>单</div>
          <div class="t-span"><el-icon size="14"><UserFilled /></el-icon><span>{{ globalStore.userInfos?.Name }}</span></div>
          <div class="t-span"><el-button type="primary" round @click="closeHandle">退出筛查</el-button></div>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { useRouter, useRoute } from 'vue-router'
import storGlobal from '@/stores/global'
import { Box, UserFilled } from '@element-plus/icons-vue'
const globalStore = storGlobal()
const route = useRoute()
const step = route.query.step
const id = route.query.id
const closeHandle = () => {
  window.close()
}
const props = defineProps({
  identifyCount: Number,
  identifyType: String
})
</script>

<style lang="scss" scoped>
.header {
  background: var(--el-bg-color-overlay);
  border-bottom: 1px solid var(--el-border-color-lighter);
  padding: 0 148px;
  .in_head {
    height: 60px;
    display: flex;
    align-items: center;
    width: 1090px;
    margin: 0 auto;
    padding: 0;
  }
  .head-l {
    flex: 1;
    .item {
      display: flex;
      align-items: center;
      &.colored {
        color: var(--el-color-primary);
      }
      i {
        margin: 0 10px;
        font-size: 24px;
        cursor: pointer;
      }
      .t-name {
        font-size: 16px;
      }
      .i-icon {
        width: 18px;
        margin-right: 6px;
      }
    }
  }
  .head-r {
    display: flex;
    align-items: center;
    .item {
      display: flex;
      align-items: center;
      margin-left: 20px;
      .t-span {
        font-size: 14px;
        margin-left: 8px;
      }
      .t_num {
        color: var(--el-color-primary);
        margin: 0 4px;
      }
    }
  }
}
</style>
