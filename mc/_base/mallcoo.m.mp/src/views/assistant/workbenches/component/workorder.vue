<template>
  <div>
    <div class="tracing-box">
      <div class="title">
        已为您生成追踪档案
      </div>
      <div class="item-content">
        <div class="item">
          <div class="label" style="width: auto">
            单号：
            <div style="max-width:175px">{{ info.workOrderNo }}</div>
          </div>
          <div class="content">
            <div class="fuzhi" @click="copy(info.workOrderNo)">复制</div>
          </div>
        </div>
        <div class="item">
          <div class="label">问题类型</div>
          <div class="content">
            {{ info.complaintType }}
          </div>
        </div>
        <div class="item">
          <div class="label">问题描述</div>
          <div class="content">
            {{ info.description }}
          </div>
        </div>
        <div class="item">
          <div class="label">附件</div>
          <div class="content">
            <div class="image-list">
              <img v-for="(item, index) in info.attachments" :key="index" :src="item" />
            </div>
          </div>
        </div>
        <div class="bottom-update" @click="onUpdate" v-if="info.workOrderStatus !== 0">编辑</div>
      </div>
      <div class="item-content" style="margin-top:8px" v-if="info.workOrderStatus !== 0">
        <div class="result-title">我们将在{{ info.expectedResponseTime }}小时内处理完成后告知您处理结果，请选择您的信息接收方式</div>
        <div class="tag-list">
          <div
            :class="['tag', info.supportFeedbackChannel == item.value ? 'selected-tag' : '']"
            v-for="(item, index) in tagsList"
            :key="index"
            @click="selectTag(item)"
          >
            {{ item.label }}
          </div>
        </div>
        <div class="email" v-if="info.supportFeedbackChannel == '2' || info.supportFeedbackChannel == '1' || info.supportFeedbackChannel == '3'">
          <input
            :placeholder="
              formatCN[info.supportFeedbackChannel] == '电话' || formatCN[info.supportFeedbackChannel] == '短信'
                ? '手机号码'
                : formatCN[info.supportFeedbackChannel]
            "
            style="font-size: 15px;padding: 0; border: none; outline: none; width: 100%;"
            @input="selectType"
            v-model="info.supportFeedbackContact"
          />
        </div>
        <div class="bottom-submit" @click="onSubmit">确认</div>
      </div>

      <div class="item-content" style="margin-top:8px" v-else>
        <div class="complete-title">接收方式</div>
        <div class="complete-info">
          <div class="complete-info-left">{{ formatCN[info.supportFeedbackChannel] || "" }}</div>
          <div
            class="complete-info-right"
            v-if="info.supportFeedbackChannel == '2' || info.supportFeedbackChannel == '1' || info.supportFeedbackChannel == '3'"
          >
            {{ info.supportFeedbackContact }}
          </div>
        </div>
      </div>
    </div>
    <div class="feedback-complete" v-if="info.workOrderStatus == 0">
      您的反馈已进入处理流程，我们将通过预留方式{{ info.expectedResponseTime }}小时内同步进展。
    </div>
  </div>
</template>

<script>
// import common from '../../../../utils/common.js' // 需要根据实际项目路径调整

const formatCN = {
  0: "无需反馈",
  1: "电话",
  2: "邮件",
  3: "短信",
  4: "微信小程序消息",
  5: "微信公众号消息",
}

export default {
  name: "TracingFile",
  props: {
    message: {
      type: Object,
      default: () => ({}),
    },
    newMessageId: {
      type: [String, Number],
      default: 0,
    },
  },
  data() {
    return {
      formatCN,
      emailOrPhone: "",
      mcObj: {},
      currentCode: null,
      showUpdateImage: false,
      showUpdate: false,
      info: {},
      tagsList: [],
    }
  },
  watch: {
    message: {
      handler(newVal, oldVal) {
        if (newVal && newVal.ui && newVal.ui.mcObj) {
          const arr = []
          const obj = newVal.ui.mcObj
          // obj.supportFeedbackChannels = [1,2,3,4,5]
          if (obj.supportFeedbackChannels) {
            obj.supportFeedbackChannels.forEach(i => {
              arr.push({
                label: formatCN[i],
                value: i,
              })
            })
          }
          this.info = obj
          this.tagsList = arr
        }
      },
      deep: true,
      immediate: true,
    },
  },
  methods: {
    copy(code) {
      // 使用现代浏览器的Clipboard API
      if (navigator.clipboard) {
        navigator.clipboard
          .writeText(code)
          .then(() => {
            this.$emit("showToast", { title: "复制成功", type: "success" })
          })
          .catch(() => {
            this.$emit("showToast", { title: "复制失败", type: "error" })
          })
      } else {
        // 降级方案
        const textArea = document.createElement("textarea")
        textArea.value = code
        document.body.appendChild(textArea)
        textArea.select()
        try {
          document.execCommand("copy")
          this.$emit("showToast", { title: "复制成功", type: "success" })
        } catch (err) {
          this.$emit("showToast", { title: "复制失败", type: "error" })
        }
        document.body.removeChild(textArea)
      }
    },
    selectTag(item) {
      console.log(item.value)
      this.$set(this.info, "supportFeedbackChannel", item.value)
    },
    onUpdate() {
      const info = JSON.parse(JSON.stringify(this.info))
      this.$emit("onUpdate", {
        info,
        cb: v => {
          const obj = { ...this.info, ...v }
          this.info = obj
        },
      })
    },
    selectType(e) {
      this.$set(this.info, "supportFeedbackContact", e.target.value)
    },
    endMessage() {
      let conversation = JSON.parse(localStorage.getItem("conversation") || "{}")
      // 需要根据实际项目调整API调用方式
      // common.invokeAPI(`${this.$globalData.domain}api/assistantstd/robot/endMessage`, {targetId: conversation.target}, {
      //   successCallback: res => {},
      //   errorCallback: () => {}
      // })

      // 示例：使用axios或fetch
      this.$http
        .post(`${this.$globalData.domain}api/assistantstd/robot/endMessage`, {
          targetId: conversation.target,
        })
        .then(res => {
          // 处理成功
        })
        .catch(error => {
          // 处理错误
        })
    },
    onSubmit() {
      if (!this.info.supportFeedbackChannel && this.info.supportFeedbackChannel !== 0) {
        this.$emit("showToast", { title: "请选择接收方式", type: "error" })
        return
      }
      if (
        (this.info.supportFeedbackChannel == "2" || this.info.supportFeedbackChannel == "3" || this.info.supportFeedbackChannel == "1") &&
        !this.info.supportFeedbackContact
      ) {
        this.$emit("showToast", { title: "请输入" + formatCN[this.info.supportFeedbackChannel], type: "error" })
        return
      }

      let conversation = JSON.parse(localStorage.getItem("conversation") || "{}")
      const { complaintType, attachments, complaintTypeId, description, workOrderNo } = this.info
      const params = {
        complaintType,
        attachments,
        complaintTypeId,
        description,
        workOrderNo,
        messageId: this.message.muid,
        supportFeedbackChannels: this.info.supportFeedbackChannel,
        supportFeedbackContact: this.info.supportFeedbackContact,
        mallId: this.$globalData.mallId,
        targetId: conversation.target,
      }

      // 需要根据实际项目调整API调用方式
      // common.invokeAPI(`${this.$globalData.domain}api/assistantstd/workOrder/update`, params, {
      //   successCallback: res => {
      //     if (res.m == 1 && res.d && res.d.bizCode == 1) {
      //       this.$set(this.info, 'workOrderStatus', 0)
      //       this.endMessage()
      //     } else {
      //       this.$emit('showToast', { title: res?.d?.msg, type: 'error' })
      //     }
      //   },
      //   errorCallback: error => {
      //     console.log('error', error)
      //   }
      // })

      // 示例：使用axios或fetch
      this.$http
        .post(`${this.$globalData.domain}api/assistantstd/workOrder/update`, params)
        .then(res => {
          if (res.data.m == 1 && res.data.d && res.data.d.bizCode == 1) {
            this.$set(this.info, "workOrderStatus", 0)
            this.endMessage()
          } else {
            this.$emit("showToast", { title: res.data?.d?.msg || "提交失败", type: "error" })
          }
        })
        .catch(error => {
          console.log("error", error)
          this.$emit("showToast", { title: "网络错误", type: "error" })
        })
    },
  },
}
</script>

<style scoped>
.tracing-box {
  background: #fff5ea;
  border-radius: 16px;
  padding: 10.5px 16px 16px 16px;
}
.tracing-box .title {
  font-size: 16px;
  color: #462f13;
  font-weight: 400;
  position: relative;
}
.tracing-box .title::after {
  content: "";
  display: block;
  width: 100%;
  height: 1px;
  background-color: #ede1d4;
  margin: 12px 0;
}
.item-content {
  background: #ffffff;
  box-shadow: 0 1px 4px 0 rgba(245, 166, 35, 0.08);
  border-radius: 12px;
  padding: 12px;
}
.item-content .item {
  margin-bottom: 16px;
  display: flex;
  font-size: 16px;
  text-align: left;
  font-weight: 400;
  align-items: flex-start;
}
.item-content .item .label {
  color: #957043;
  flex-shrink: 0;
  width: 70px;
  display: flex;
}
.item-content .item .label div {
  overflow: hidden;
  text-overflow: ellipsis;
  word-break: normal;
}
.item-content .item .content {
  color: #462f13;
  margin-left: 12px;
  flex: 1;
}
.item-content .item .content .fuzhi {
  border: 1px solid rgba(70, 47, 19, 0.2);
  border-radius: 8.5px;
  width: 38px;
  height: 17px;
  line-height: 16px;
  text-align: center;
  font-size: 11px;
  color: #462f13;
  cursor: pointer;
}
.item-content .item .content .image-list {
  display: flex;
  gap: 8px;
  flex-wrap: wrap;
}
.item-content .item .content .image-list img {
  width: 48px;
  height: 48px;
  border: 0.6px solid rgba(25, 25, 25, 0.04);
  border-radius: 8px;
}
.item-content .bottom-update {
  height: 28px;
  width: 60px;
  position: relative;
  font-size: 12px;
  color: #462f13;
  text-align: center;
  font-weight: 500;
  margin: 0 auto;
  line-height: 28px;
  border: 1px solid rgba(70, 47, 19, 0.2);
  border-radius: 32px;
  cursor: pointer;
}
.item-content .result-title {
  font-size: 16px;
  color: #462f13;
  text-align: justify;
  line-height: 23px;
  font-weight: 400;
}
.item-content .tag-list {
  display: flex;
  flex-wrap: wrap;
  margin-top: 12px;
  gap: 8px;
}
.item-content .email {
  margin-top: 12px;
  position: relative;
  border-bottom: 1px solid #ede1d4;
  padding-bottom: 4px;
}
.item-content .tag-list .tag {
  text-align: center;
  padding: 6.5px 16px;
  position: relative;
  border: 1px solid #f1d5b2;
  border-radius: 32px;
  cursor: pointer;
}
.item-content .tag-list .selected-tag {
  background: #fff9e6;
  color: #f5a623;
  font-weight: 500;
  border-radius: 32px;
  border-color: rgba(245, 166, 35, 0.5);
}
.item-content .bottom-submit {
  background: rgba(249, 228, 204, 0.5);
  border: 0.5px solid #f1d5b2;
  border-radius: 20px;
  margin-top: 12px;
  height: 40px;
  font-size: 15px;
  color: #462f13;
  text-align: center;
  font-weight: 500;
  line-height: 40px;
  cursor: pointer;
}
.item-content .complete-title {
  font-size: 16px;
  color: #462f13;
  text-align: justify;
  line-height: 23px;
  font-weight: 400;
  margin-bottom: 12px;
}
.item-content .complete-info {
  display: flex;
  font-size: 16px;
  text-align: left;
  line-height: 23px;
  font-weight: 400;
}
.item-content .complete-info .complete-info-left {
  color: #957043;
  width: 115px;
  flex-shrink: 0;
}
.item-content .complete-info .complete-info-right {
  flex: 1;
  color: #462f13;
}
.feedback-complete {
  background: #fff5ea;
  border-radius: 16px;
  padding: 10.5px 16px;
  font-size: 16px;
  color: #462f13;
  line-height: 23px;
  font-weight: 400;
  margin-top: 8px;
}
</style>
