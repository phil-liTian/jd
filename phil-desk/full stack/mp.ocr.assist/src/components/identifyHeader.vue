<template>
  <div class="header" :class="{'gray_bg': isPlatform}">
    <div class="in_head">
      <div class="head-l">
        <div class="item colored">
          <img class="i-icon" src="@/assets/images/l.png" alt="">
          <template v-if="identifyType === 'audit'">
            <div class="t-name">票据审计系统</div>
            <div class="t-name-l" v-if="missionName">任务名称：{{missionName}}</div>
          </template>
          <div class="t-name" v-else>小票审核系统</div>
        </div>
      </div>
      <div class="head-r">

        <div class="item">
          <template v-if="identifyType !== 'shop' && !id">
            <div class="t-span" v-if="step === '2'">还有 <span class="t_num">{{ identifyCount }}</span> 笔单待复核</div>
            <div class="t-span" v-else>今日已审核<span class="t_num">{{ identifyCount }}</span>单</div>
          </template>
          <div class="t-span"><el-icon size="14"><UserFilled /></el-icon><span>{{ globalStore.userInfos?.Name }}</span></div>
          <div class="t-span" v-if="!id"><el-button type="primary" round @click="closeHandle">退出审核</el-button></div>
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
  identifyType: String,
  missionName: String,
  isPlatform: Boolean,
})
</script>

<style lang="scss" scoped>
.header {
  background: var(--el-bg-color-overlay);
  border-bottom: 1px solid var(--el-border-color-lighter);
  padding: 0 148px;
  &.gray_bg {
    background-color: #F2F2F2;
    padding: 0;
    border-bottom-color: #E4E4E6;
    .in_head {
      width: 1392px;
    }
  }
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
      .t-name-l {
        font-size: 14px;
        color: #000000;
        margin-left: 20px;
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
