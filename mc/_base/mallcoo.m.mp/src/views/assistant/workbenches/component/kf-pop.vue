<template>
  <div class="kf_status_main" v-click-outside="closePop">
    <div class="kf_status_main_display" @click.stop="showPop">
      <template v-if="userInfo.status == 1">
        <div class="dot dot1"></div>
        <div class="kf_status_main_display_text">在线</div>
      </template>
      <template v-if="userInfo.status == 2">
        <div class="dot dot2"></div>
        <div class="kf_status_main_display_text">暂停接待</div>
      </template>
      <template v-if="userInfo.status == 3">
        <div class="dot dot3"></div>
        <div class="kf_status_main_display_text">停止接待</div>
      </template>
      <i class="el-icon-arrow-down"></i>
    </div>
    <div class="kf_status_main_pop" v-if="popStatus">
      <div class="status_li" @click="changeKfStatus(1)">
        <div class="status_li_left" :class="[userInfo.status == 1 ? '' : 'hidden']">✓</div>
        <div class="status_li_right">
          <div class="dot dot1"></div>
          <div class="status_text">
            <div class="status_text1">在线</div>
          </div>
        </div>
      </div>
      <div class="status_li" @click="changeKfStatus(2)">
        <div class="status_li_left" :class="[userInfo.status == 2 ? '' : 'hidden']">✓</div>
        <div class="status_li_right">
          <div class="dot dot2"></div>
          <div class="status_text">
            <div class="status_text1">暂停接待</div>
            <div class="status_text2">停止分配新的客服，已经接待的客户还可以进行接待</div>
          </div>
        </div>
      </div>
      <div class="status_li" @click="changeKfStatus(3)">
        <div class="status_li_left" :class="[userInfo.status == 3 ? '' : 'hidden']">✓</div>
        <div class="status_li_right" style="border: none">
          <div class="dot dot3"></div>
          <div class="status_text">
            <div class="status_text1">停止接待</div>
          </div>
        </div>
      </div>
    </div>
  </div>
</template>
<script>
import mixin from "../mixins"
export default {
  mixins: [mixin],
  props: {
    userInfo: {
      type: Object,
      default: () => {
        return {
          status: 3,
        }
      },
    },
  },
  data() {
    return {
      popStatus: false,
    }
  },
  methods: {
    closePop() {
      this.popStatus = false
    },
    showPop() {
      this.popStatus = !this.popStatus
    },
    changeKfStatus(status) {
      console.log(status)
      this.popStatus = false
      this.$emit("changeKfStatus", status)
    },
  },
  mounted() {
    document.body.onclick = () => {
      this.popStatus = false
    }
  },
}
</script>
<style lang="scss" scoped>
.kf_status_main {
  position: relative;
  .dot {
    width: 6px;
    height: 6px;
    border-radius: 50%;
    margin-right: 4px;
    &1 {
      background: #52c41a;
    }
    &2 {
      background: #c0c4cc;
    }
    &3 {
      background: #ff4d4f;
    }
  }
  &_pop {
    position: absolute;
    top: 30px;
    width: 342px;
    height: 152px;
    background: #ffffff;
    box-shadow: 0 2px 32px 0 rgba(0, 0, 0, 0.08);
    border-radius: 8px;
    padding: 12px;
    z-index: 2;
    .status_li {
      display: flex;
      align-items: center;
      .status_li_left {
        color: #3aa0ff;
        flex: 0 0 auto;
      }
      .status_li_right {
        margin-left: 13px;
        display: flex;
        align-items: center;
        flex: 1;
        border-bottom: 0.5px solid #e4e7ed;
        padding: 12px 0;
        .dot {
          margin-right: 8px;
        }
        // padding-bottom: 12px;
        .status_text2 {
          font-family: PingFangSC-Regular;
          font-size: 12px;
          color: #909399;
          text-align: left;
          line-height: 20px;
          font-weight: 400;
        }
      }
      &:nth-child(2) {
        .status_li_right {
          padding: 8px 0;
        }
      }
    }
  }
  &_display {
    display: flex;
    position: relative;
    align-items: center;
    font-family: PingFangSC-Regular;
    font-size: 12px;
    cursor: pointer;
    color: #909399;
    text-align: left;
    line-height: 20px;
    font-weight: 400;
    &_text {
      margin-right: 3px;
    }
  }
}
</style>
