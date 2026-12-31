<template>
  <div class="circle-select app-main" v-loading.fullscreen.lock="loading" :element-loading-text="loadingText" element-loading-background="rgba(0, 0, 0, 0.8)">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>可视化圈选</h1>
      </div>
      <div class="page-main">
        <div class="head-m">
          <div class="item active">
            <span class="numidx">1</span>
            <span class="label" :class="{ canclick: selectType == 'start' }" @click="linkto('complexreport')">
              圈选准备
            </span>
            <span class="line"></span>
          </div>
          <div class="item" :class="{ active: selectType == 'start' }">
            <span class="line"></span>
            <span class="numidx">2</span>
            <span class="label">开始圈选</span>
          </div>
        </div>
        <prepare v-if="selectType == 'prepare'" @next="next" />
        <start v-if="selectType == 'start'" />
      </div>
    </div>
  </div>
</template>
<script>
import prepare from './prepare.vue'
import start from './start.vue'

export default {
  name: 'CircleSelect',
  components: { prepare, start },
  data() {
    return {
      selectType: 'prepare',
      loading: false,
      loadingText: '',

      mallList: [],
    }
  },
  async created() {},
  methods: {
    linkto() {
      this.selectType = 'prepare'
    },
    next() {
      this.selectType = 'start'
    },
  },
}
</script>
<style lang="scss" scoped>
.circle-select {
  height: 100%;
  .head-m {
    margin: 0 auto;
    display: flex;
    justify-content: center;
    border-bottom: 1px solid #ecf0f9;
    padding-bottom: 20px;
    margin-bottom: 20px;
    .item {
      display: flex;
      align-items: center;
      &.active {
        .line,
        .numidx {
          background: #5f99ff;
          color: #fff;
        }
        .label {
          color: #5f99ff;
        }
        &.uncurrent {
          .numidx {
            background: #fff;
            border: 1px solid #5f99ff;
            color: #5f99ff;
          }
        }
      }

      .line {
        display: inline-block;
        width: 60px;
        height: 2px;
        background: #ecf0f8;
      }
      .label {
        margin: 0 5px;
        color: #909399;
        &.canclick {
          cursor: pointer;
        }
      }
      .numidx {
        display: inline-block;
        width: 24px;
        height: 24px;
        margin-left: 4px;
        border-radius: 24px;
        display: flex;
        align-items: center;
        justify-content: center;
        color: #909399;
        border: 1px solid #ddd;
      }
    }
  }
  .page-main {
    height: calc(100% - 20px);
  }
  ::v-deep .el-button {
    height: fit-content;
  }
}
.mg-box {
  height: calc(100% - 32px);
}
</style>
