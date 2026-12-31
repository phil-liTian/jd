<!--
 * @Descripttion: 
 * @Author: yangbinbin
 * @Date: 2024-03-06 14:38:04
 * @LastEditors: yangbinbin
 * @LastEditTime: 2024-03-21 15:29:28
-->
<template>
  <div class="box-main">
    <!-- 收起 -->
    <div class="fold" v-if="true">
      <img class="fold_img" src="https://i1.mallcoo.cn/sp_mall/7amem089-d109-4dcf-8069-e2fd244d3646.png" mode="widthFix" />
      <div class="dot" v-if="messageObj.type"></div>
    </div>
    <!-- 展开 -->
    <div class="unfold" v-if="messageObj.internalMessage && false">
      <div class="time">13:15</div>
      <div class="title">
        <img src="https://i1.mallcoo.cn/sp_mall/7amem089-d109-4dcf-8069-e2fd244d3646.png" mode="scaleToFill" />
        任务奖励提醒
      </div>
      <div class="type2" v-if="messageObj.type == 1 && messageObj.internalMessage && messageObj.internalMessage.messageType == 1">
        {{ messageObj.internalMessage.content }}
      </div>
      <div class="type1" v-if="messageObj.type == 2 && messageObj.missionMessage">
        <div class="name">{{ messageObj.missionMessage.missionName }}</div>
        <div class="task_name">{{ messageObj.missionMessage.missionDesc }}</div>
        <div class="process">
          <div class="process_main">
            <div class="process_w" :style="'width:' + (messageObj.missionMessage.progressCount * 100) / messageObj.missionMessage.limitCount + '%'"></div>
          </div>
          <div class="text">
            <span class="current_text">{{ messageObj.missionMessage.progressCount }}</span>
            /{{ messageObj.missionMessage.limitCount }}{{ messageObj.missionMessage.unit }}
            <img class="process_img" mode="scaleToFill" src="https://i1.mallcoo.cn/sp_mall/75m0k589-5680-4414-bf6a-fa1d17e2106f.png" />
          </div>
        </div>
      </div>
    </div>
  </div>
</template>

<script>
import common from "../../../../../utils/common"
export default {
  data() {
    return {
      messageObj: {
        type: "",

        internalMessage: {
          messageType: 0,
          content: "",
        },

        missionMessage: {
          missionName: "",
          missionDesc: "",
          progressCount: 0,
          limitCount: 0,
        },
      },
    }
  },
  /**
   * 组件的属性列表
   */
  props: {},
  mounted() {
    // 处理小程序 ready 生命周期
    this.init()
  },
  /**
   * 组件的方法列表
   */
  methods: {
    init() {
      // this.timer = setTimeout(() => {
      this.getList()
      // }, 10000)
    },

    getList() {},

    handData(data) {
      let obj = {
        ...data,
      }
      const time = new Date(obj.produceTime)
      const hour = ("0" + time.getHours()).slice(-2)
      const minute = ("0" + time.getMinutes()).slice(-2)
      obj.time = hour + ":" + minute
      return obj
    },
  },
  destroyed() {
    clearTimeout(this.timer)
  },
  created: function() {},
}
</script>
<style lang="scss">
@import "./mc-main.scss";
</style>
