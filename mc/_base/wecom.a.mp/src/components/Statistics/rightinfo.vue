<template>
  <div class="app-box app-notice-box">
    <div class="box-tp">
      <span class="notice-title">{{ settingData.title }}</span>
      <a class="notice-more" :href="settingData.url" target="_blank">更多</a>
    </div>
    <div class="rig-item-list">
      <template v-if="settingData.list.length">
        <div class="rig-item" v-for="(item, index) in settingData.list" :key="index">
          <div class="rig-item-tp">
            <div class="dot" v-if="settingData.type === 1"></div>
            <div class="rig-item-tit">{{ item.title }}</div>
          </div>
          <div class="rig-item-tp">
            <el-icon v-if="settingData.type === 2" style="font-size: 14px; color: #999; margin-right: 5px">
              <User />
            </el-icon>
            <span class="rig-item-sub sub1">{{ item.desc }} </span>
            <span class="rig-item-sub sub2">{{ item.time }} </span>
          </div>
        </div>
      </template>
      <template v-else>
        <div class="rig-nodata">
          <span>暂无数据</span>
        </div>
      </template>
    </div>
  </div>
</template>
<script lang="ts" setup>
import { computed } from 'vue'
import { User } from '@element-plus/icons-vue'

interface Props {
  modelValue: any
}

const props = withDefaults(defineProps<Props>(), {
  modelValue: {},
})

const settingData = computed({
  get() {
    return props.modelValue
  },
  set() {},
})
</script>
<style lang="scss">
@import '@/styles/statistics.scss';

.app-notice-box {
  position: relative;
  background: #fff;
  border-radius: 4px;
  padding: 20px 14px;
  margin-bottom: 10px;

  .box-tp {
    display: flex;
    justify-content: space-between;
    border-bottom: 1px solid rgba(228, 231, 237, 1);
    padding-bottom: 12px;

    .notice-title {
      font-size: 18px;
      font-weight: bold;
    }

    .notice-more {
      font-size: 14px;
      color: #409eff;
      cursor: pointer;

      &:hover {
        text-decoration: underline;
      }
    }
  }
}

.rig-nodata {
  text-align: center;
  color: #909399;

  span {
    margin-top: 100px;
    display: inline-block;
    padding-top: 65px;
    background: transparent url(/@pic/sp_mall/66x32f60-0cc7-44f0-84a7-abecd5897233.png) no-repeat center top;
    background-size: 80px auto;
    width: 80px;
    height: 80px;
  }
}

.rig-item-list {
  height: 323px;
  overflow-y: auto;
  padding-top: 14px;
  .rig-item {
    & + .rig-item {
      margin-top: 14px;
    }
    .rig-item-tp {
      display: flex;
      line-height: 1.2;
      margin-bottom: 6px;
      .dot {
        width: 13px;
        height: 13px;
        border-radius: 50%;
        margin: 2px 6px 0 0;
        background: #409eff;
        border: 4px solid #b3d8ff;
      }

      .rig-item-tit {
        font-size: 16px;
        color: #333;
      }

      .rig-item-sub {
        font-size: 14px;
        color: #999;

        &.sub2 {
          flex: 1;
          min-width: 0;
          text-align: right;
          white-space: nowrap;
          overflow: hidden;
          text-overflow: ellipsis;
        }

        &.sub1 {
          width: 70px;
          white-space: nowrap;
          overflow: hidden;
          text-overflow: ellipsis;
        }
      }
    }
  }
}
</style>
