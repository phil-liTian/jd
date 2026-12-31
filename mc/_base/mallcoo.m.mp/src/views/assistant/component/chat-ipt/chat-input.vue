<template>
  <div class="input-flex-column" ref="ipt_main_content">
    <!-- 输入框 -->
    <div class="ipt_main" id="ipt_main_content">
      <div class="ipt_close_btn" v-if="!isAi() && type == 1" @click="stopKfReception">
        <img class="ipt_close_img" src="https://i1.mallcoo.cn/sp_mall/7doe7485-4345-428e-b1c3-cdf6e23f9a91.png" />
        结束服务
      </div>
      <!-- 客服常用功能 -->
      <div class="service_function" v-if="type == 2">
        <template v-for="(item, index) in pluginList">
          <div :key="index" v-if="item.configType == 1" class="service_function_item service_function_item1" @click="gotoFunction(1)">
            <img class="service_function_item_img" :src="formatImgUrl(item.logo)" alt="" />客户详情
          </div>
          <div :key="index" v-if="item.configType == 2" @click="toolsShow = true" class="service_function_item service_function_item2">
            <img class="service_function_item_img" :src="formatImgUrl(item.logo)" alt="" />快捷回复
          </div>
          <div :key="index" v-if="item.configType == 3" class="service_function_item service_function_item3" @click="gotoFunction(3)">
            <img class="service_function_item_img" :src="formatImgUrl(item.logo)" alt="" />会话记录
          </div>
          <div :key="index" v-if="item.configType == 100" class="service_function_item service_function_item3" @click="gotoFunction(4, item.jumpLink)">
            <img class="service_function_item_img" :src="formatImgUrl(item.logo)" alt="" />{{ item.pageName }}
          </div>
        </template>
      </div>
      <div class="ipt_pop" id="ipt">
        <div class="add_image" @click.stop="showCommonFunction" v-if="type == 1">
          <img src="https://i1.mallcoo.cn/sp_mall/77k9e7d1-e22c-4c7f-b917-da6113c4d787.png" mode="scaleToFill" />
        </div>
        <div :class="'ipt_new_main ' + (isLoading() ? 'disable_bg' : '')" :style="type == 1 ? (isAi() ? 'width: 327px' : 'width: 277px') : ''">
          <input
            :focus="iptNewFocus"
            @confirm="chatInput$send$text$messageFun"
            :cursor="textMessage.length"
            :adjust-position="true"
            :disabled="isLoading()"
            cursor-spacing="10"
            auto-height
            fixed
            type="text"
            v-model="textMessage"
            placeholder-style="color:#BBB"
            @input="chatInput$getValue$eventFun"
            always-embed
            @blur="chatInput$bind$blur$eventFun"
            @focus="chatInput$bind$focus$eventFun"
            :class="'ipt ' + (isLoading() ? 'disable_bg' : '')"
            placeholder="请输入您要咨询的内容…"
          />
          <div class="btn1" v-if="!isLoading() && textMessage.length > 0" @click="chatInput$send$text$message02Fun">发送</div>
          <div class="btn1 disable_bg" v-if="isLoading() || textMessage.length < 1">发送</div>
        </div>
        <div class="add_image" @click.stop="showImg" v-if="!isAi()">
          <img src="https://i1.mallcoo.cn/sp_mall/75ncq517-e8ff-4ca0-b176-ee1f00a1bbd4.png" mode="scaleToFill" />
        </div>
      </div>
    </div>
    <div v-show="showImgStatus">
      <div class="list-divide-line"></div>
      <template>
        <div class="extra-super">
          <div
            class="flex-column"
            style="width: 25%"
            @click="chatInput$extra$item$click$eventFun"
            :data-index="index"
            v-for="(item, index) in uploadImgArr"
            :key="index"
          >
            <uploader
              v-if="item.text == '图片'"
              v-model="uploadImgArrFileList"
              :after-read="handleFileChange"
              :preview-image="false"
              ResultType="file"
              accept="image/jpeg, image/png, image/jpg,image/gif"
            >
              <div class="flex-column-d">
                <img class="extra-image-size" :src="item.img" />
              </div>
              <div class="textcenter">
                <span class="extra-text-size">{{ item.text }}</span>
              </div>
            </uploader>
            <uploader v-if="item.text == '拍照'" :preview-image="false" :after-read="handleFileChange" capture="camera">
              <div class="flex-column-d" v-if="item.text == '拍照'">
                <img class="extra-image-size" @click="clickUpload(index)" :src="item.img" />
              </div>
              <div class="textcenter">
                <span class="extra-text-size">{{ item.text }}</span>
              </div>
            </uploader>
            <uploader
              v-if="item.text == '视频'"
              :preview-image="false"
              :after-read="handleVideoOrFileChange"
              @click-upload="handleclickUpload(2)"
              accept="video/mp4"
            >
              <div class="flex-column-d" v-if="item.text == '视频'">
                <img class="extra-image-size" @click="clickUpload(index)" :src="item.img" />
              </div>
              <div class="textcenter">
                <span class="extra-text-size">{{ item.text }}</span>
              </div>
            </uploader>
            <uploader
              v-if="item.text == '文件'"
              :preview-image="false"
              :after-read="handleVideoOrFileChange"
              @click-upload="handleclickUpload(3)"
              accept=".doc,.ppt,.xls,.zip,.docx,.xlsx,.pptx"
            >
              <div class="flex-column-d" v-if="item.text == '文件'">
                <img style="width: 50px; height: 50px;" class="extra-image-size" @click="clickUpload(index)" :src="item.img" />
              </div>
              <div class="textcenter">
                <span class="extra-text-size">{{ item.text }}</span>
              </div>
            </uploader>
          </div>
        </div>
      </template>
    </div>
    <template>
      <!-- 常用功能 -->
      <div class="common_functions" v-if="commonFunctionArr.length > 0 && showCommonStatus">
        <div class="func_main">
          <img src="https://i1.mallcoo.cn/sp_mall/7bkff8e9-9e86-4a0f-963f-ed64762cd08e.png" />
        </div>
        <div v-for="(item, index) in commonFunctionArr" :key="index">
          <div class="fun_li" @click="gotoPage(item.interactionRefer)" v-if="item.interactionType == 1" :data-url="item.interactionRefer">
            <img class="img" :src="formatImgUrl(item.logo)" mode="scaleToFill" />
            <div class="text">{{ item.pageName }}</div>
          </div>
          <div class="fun_li" @click="shopNav" v-if="item.interactionType == 2" :data-text="item.interactionRefer">
            <img class="img" :src="formatImgUrl(item.logo)" />
            <div class="text">{{ item.pageName }}</div>
          </div>
        </div>
      </div>
    </template>
    <mc-video @close="showVideo = false" @approve="approve" v-if="showVideo" />
    <van-pop v-model="toolsShow" closeable close-icon-position="top-left" duration="0.2" position="bottom" :style="{ height: '100%' }">
      <quick-replay :isComponent="true" @selectClick="selectQuickReply"></quick-replay>
    </van-pop>
  </div>
</template>

<script>
const MIN_VOICE_TIME = 1
const MAX_VOICE_TIME = 60
const START_TIME_DOWN = 54
const status = {
  START: 1,
  SUCCESS: 2,
  CANCEL: 3,
  SHORT: 4,
  FAIL: 5,
  UNAUTH: 6,
}
const EVENT = {
  EXTRA_CLICK: "extraClickEvent",
  EXTRA_ITEM_CLICK: "extraItemClickEvent",
  VOICE_RECORD: "voiceRecordEvent",
  SEND_MESSAGE: "sendMessageEvent",
}
import common_ad from "@/utils/common_ad"
import wfc from "../../wfc/client/wfc"
import mcImageMessageContent from "../../wfc/messages/mcImageMessageContent"
import Message from "../../wfc/messages/message"
import { getFunctionConfig, stopKfReception, getKfPluginList } from "../../../../api/assistant"
import mcVideo from "./video.vue"
import { formatImgUrl, uploadBase64 } from "../../../../utils/img"
import { Dialog, Popup as vanPop } from "vant"
import { UpFile } from "@/api/upload"
import quickReplay from "@/views/assistant/quickReplay"
import { uploader } from "vant"
import Compressor from "compressorjs"
export default {
  components: {
    mcVideo,
    vanPop,
    quickReplay,
    uploader,
  },
  data() {
    return {
      uploadImgArrFileList: [],
      pluginList: [],
      windowHeight: 0,
      windowWidth: 0,
      cancelLineYPosition: 0,
      startTimeDown_var: START_TIME_DOWN,
      timer: -1,
      singleVoiceTimeCount: 0,
      textMessage: "",
      voiceObj: {
        moveToCancel: false,
        showCancelSendVoicePart: false,
        timeDownNum: "",
        status: "",
        startStatus: 0,
        voicePartWidth: "",
        voicePartPositionToBottom: "",
        voicePartPositionToLeft: "",
      },
      showVideo: false,
      extraObj: {
        chatInputShowExtra: false,
        chatInputExtraArr: [],
      },

      inputStatus: "text",
      inputValueEventTemp: "",
      commonFunctionArr: [],
      showCommonStatus: false,
      inputType: "",
      showVoicePart: false,
      iptNewFocus: [],
      showImgStatus: false,
      uploadImgArr: [
        {
          text: "拍照",
          img: "https://i1.mallcoo.cn/sp_mall/70n0qf78-631f-4cda-9e8c-aa08acfb8e8f.png",
        },
        {
          text: "图片",
          img: "https://i1.mallcoo.cn/sp_mall/74n5q322-a2da-4040-8ba9-8a667e8546f3.png",
        },
        {
          text: "视频",
          img: "https://i1.mallcoo.cn/sp_mall/7bqds0bf-2963-49d9-ba27-f37791dd09e2.png",
        },
        {
          text: "文件",
          img: "https://i1.mallcoo.cn/sp_mall/7eo2v3ea-4b40-4cfe-bd37-18cf6beec48a.png",
        },
      ],
      toolsShow: false,
    }
  },
  inject: ["type", "isLoading", "isAi"],

  props: {
    minVoiceTime: {
      type: Number,
      default: MIN_VOICE_TIME,
    },
    conversation: {
      type: Object,
      default() {
        return {}
      },
    },
    maxVoiceTime: {
      type: Number,
      default: MAX_VOICE_TIME,
    },
    startTimeDown: {
      type: Number,
      default: START_TIME_DOWN,
    },
    tabBarHeight: {
      type: Number,
      default: 0,
    },
    format: {
      type: String,
      default: "mp3",
    },
    extraArray: {
      type: Array,
      default: () => [],
    },
  },
  watch: {
    extraArray: function(value) {
      this.extraObj.chatInputExtraArr = value || []
    },

    startTimeDown: function(startTimeDown) {
      const data = this
      data._startTimeDown = startTimeDown && startTimeDown < data.maxVoiceTime && startTimeDown > 0 ? startTimeDown : START_TIME_DOWN
    },
  },
  methods: {
    formatImgUrl,
    selectQuickReply(item) {
      this.toolsShow = false
      console.log(item)
      // 发送文本消息
      if (item && item.content) {
        this.sendTextMessage(item.content)
      }
      // 发送图片消息
      if (item && Array.isArray(item.attachments)) {
        item.attachments.forEach(item => {
          switch (item.type) {
            case 1:
              this.sendImageMessage(item.fileUrl, this.conversation)
              break
          }
        })
      }
    },
    sendTextMessage(text) {
      this.$emit(EVENT.SEND_MESSAGE, {
        detail: {
          value: text,
        },
      })
    },
    approve(file) {
      this.showVideo = false
      this.sendFile(this.conversation, file)
    },
    async stopKfReception() {
      let data = {
        targetId: this.conversation.target,
      }
      Dialog.confirm({
        title: "提示",
        message: "确定要结束会话吗？",
        confirmButtonText: "确定",
        cancelButtonText: "取消",
      })
        .then(async () => {
          let { d, m } = await stopKfReception(data)
          if (m == 1 && d.bizCode == 1) {
            common_ad.showToast({ title: "操作成功" })
          } else {
            common_ad.showToast({ title: d.msg || "操作失败" })
          }
        })
        .catch(() => {
          common_ad.showToast({ title: "取消" })
        })
    },
    async sendFile(conversation, file) {
      let base64Data = file
      let msg = new Message()
      msg.conversation = conversation
      // console.log("image file", file, base64Data)
      const fileMcPath = await this.uploadMcImage(base64Data)
      console.log(fileMcPath)

      this.sendImageMessage(fileMcPath, conversation, 1)
      this.closeExtra()
    },
    sendImageMessage(fileMcPath, conversation, type = 1) {
      let msg = new Message()
      msg.conversation = conversation
      let messageContent = new mcImageMessageContent(fileMcPath, type)
      msg.messageContent = messageContent
      wfc.sendMessage(
        msg,
        messageId => {
          msg.messageId = messageId
          console.log("sf, pr", messageId)
          this.$emit("showMessageList")
        },
        (progress, total) => {
          console.log("sf p", msg.messageId, Math.ceil((progress / total) * 100))
          this.$emit("showMessageList")
        },
        messageUid => {
          console.log(messageUid)
          this.$emit("showMessageList")
        },
        error => {
          console.log(error)
        },
      )
    },
    async uploadMcImage(data) {
      let loading = this.$toast.loading({
        message: "上传中...",
        forbidClick: true,
      })
      return new Promise(async (resolve, reject) => {
        try {
          let { fullPath } = await uploadBase64({ data })
          resolve(fullPath)
          loading.clear()
        } catch (error) {
          loading.clear()
          console.log(error)
        }
      })
    },
    gotoFunction(type, url) {
      this.$emit("gotoFunction", { type, url })
    },
    clickUpload(index) {
      // if (index == 1) {
      //   this.$refs["input" + index][0].click()
      // } else {
      //   // this.showVideo = true
      //   this.$refs["camera"].click()
      // }
    },
    async handleFileChange(file) {
      let that = this
      new Compressor(file.file, {
        quality: 0.6,
        convertSize: 5000,
        success(result) {
          var reader = new FileReader()
          reader.readAsDataURL(result)
          reader.onload = function(e) {
            let base64 = e.target.result
            that.uploadImgArrFileList = []
            that.sendFile(that.conversation, base64)
          }
        },
        error(err) {
          console.log(err.message)
        },
      })
    },
    handleclickUpload(type) {
      this.fileType = type
    },
    async handleVideoOrFileChange(file) {
      const param = new FormData()
      param.append("file", file.file)
      this.closeExtra()
      let res = await UpFile(param)
      if (res.m == 1 && res.d) {
        console.log(this.fileType, "fileType")
        this.sendImageMessage(res.d, this.conversation, this.fileType)
      }
    },
    getLocalImgData(localId) {},
    chooseImage() {},
    attached() {
      this.initVoiceDataFun()
    },
    getRecordStatus() {
      return {
        ...status,
      }
    },
    closeExtra() {
      this.showImgStatus = false
      this.showCommonStatus = false
    },
    showImg() {
      this.showImgStatus = !this.showImgStatus
      this.showCommonStatus = false
    },
    showCommonFunction() {
      this.showCommonStatus = !this.showCommonStatus
    },

    closeExtraView() {
      this.extraObj.chatInputShowExtra = false
    },

    chatInput$extra$click$eventFun() {
      const isShow = !this.extraObj.chatInputShowExtra
      this.extraObj.chatInputShowExtra = isShow
      Promise.resolve(() => {
        this.$emit(
          EVENT.EXTRA_CLICK,
          {
            detail: {
              isShow,
            },
          },
          {},
        )
      })
    },

    change$input$way$eventFun() {},

    triggerVoiceRecordEventFun({ status, dataset }) {
      this.$emit(
        EVENT.VOICE_RECORD,
        {
          detail: {
            recordStatus: status,
            ...dataset,
          },
        },
        {},
      )
    },

    long$click$voice$btnFun() {},

    dealVoiceLongClickEventWithHighVersionFun() {},

    send$voice$move$eventFun() {},

    send$voice$move$end$eventFun() {},

    initVoiceDataFun() {},

    delayDismissCancelViewFun() {},

    endRecordFun() {},

    chatInput$bind$focus$eventFun() {
      this.inputType = "text"
    },

    chatInput$send$text$messageFun(e) {
      console.log(e)
    },

    chatInput$bind$blur$eventFun() {},

    chatInput$send$text$message02Fun() {
      this.textMessage = ""
      if (this.inputValueEventTemp) {
        this.sendTextMessage(this.inputValueEventTemp)
        this.inputValueEventTemp = ""
      }
    },

    chatInput$getValue$eventFun(e) {
      this.inputValueEventTemp = this.textMessage
    },

    chatInput$extra$item$click$eventFun(e) {
      const {
        currentTarget: { dataset },
      } = e
    },

    setVoiceListenerFun() {},

    checkRecordAuthFun(cbOk, cbError) {},

    async getFunctionConfig() {
      let data = {
        mallId: this.$route.query.mallId,
      }
      let { d, m } = await getFunctionConfig(data)
      if (m == 1 && d && d.data) {
        this.commonFunctionArr = d.data.commonFunctions
      }
    },

    shopNav(e) {
      this.inputValueEventTemp = e.currentTarget.dataset.text
      this.textMessage = e.currentTarget.dataset.text
    },

    gotoPage(url) {
      console.log(url)
      this.$emit("gotoPage", url)
    },
    async getKfPluginList() {
      let data = {
        mallId: this.$route.query.mallId,
      }
      let { d, e, m } = await getKfPluginList(data)
      if (d && m == 1 && d.bizCode == 1) {
        this.pluginList = d.data
        this.$nextTick(() => {
          this.$emit("iptHeightChange", this.$refs["ipt_main_content"].clientHeight)
        })
      }
    },
  },
  created() {
    const { windowHeight, windowWidth } = { windowHeight: 900, windowWidth: 375 }
    if (!windowHeight || !windowWidth) {
      console.error("没有获取到手机的屏幕尺寸：windowWidth", windowWidth, "windowHeight", windowHeight)
      return
    }
    // if (store.getters.isInsideWechat) {
    //   store.dispatch("wx/initWxConfig", { mallId: this.$route.query.mallId })
    // }
    this.windowHeight = windowHeight
    this.windowWidth = windowWidth
    this.cancelLineYPosition = windowHeight * 0.12
    this.dealVoiceLongClickEventWithHighVersionFun()
    this.setVoiceListenerFun()
    this.getFunctionConfig()
    this.getKfPluginList()
  },
  mounted() {
    // 处理小程序 attached 生命周期
    this.attached()
  },
  destroyed() {
    clearInterval(this.timer)
  },
}
</script>
<style lang="scss" scoped>
@function r2p($args) {
  @return ($args/2);
}
input {
  padding-top: r2p(10px);
  padding-bottom: r2p(10px);
  width: 100%;
}
.upload_file {
  &::before {
    content: "";
    display: block;
    width: 25px;
    height: 25px;
    background: red;
  }
}

.extra-btn-style {
  width: r2p(50px);
  height: r2p(50px);
  padding: r2p(25px) r2p(15px);
  display: flex;
  flex-shrink: 0;
}
.input-text-voice-super {
  display: flex;
  flex-direction: row;
  background-color: white;
  width: 100%;
  align-items: center;
  height: r2p(100px);
}
.input-flex-column {
  width: 100%;
  display: flex;
  flex-direction: column;
  position: fixed;
  left: 0;
  bottom: 0;
  z-index: 91;
  padding-bottom: calc(env(safe-area-inset-bottom) + 10px);
  background: #f3f4f4;
}

.list-divide-line {
  width: 100%;
  height: r2p(1px);
  background-color: #dddddd;
}

.chat-input-style {
  border-radius: r2p(10px);
  border: r2p(1px) solid gainsboro;
  margin-top: r2p(14px);
  margin-bottom: r2p(13px);
  padding: r2p(10px);
  min-height: r2p(51px);
  background-color: #efefef;
}

.chat-input-send-button-style {
  width: r2p(100px);
  padding: r2p(15px) 0;
  font-size: r2p(30px);
  text-align: center;
  margin: 0 r2p(10px);
  border-radius: r2p(10px);
  background-color: mediumseagreen;
  color: white;
}
.common_functions {
  width: r2p(246px);
  /* height: r2p(387px); */
  background: #ffffff;
  border-radius: r2p(16px);
  position: absolute;
  /* top: -r2p(404px); */
  bottom: r2p(150px);
  left: r2p(24px);
  padding: r2p(22px) r2p(31px);
  padding-top: r2p(68px);
}
.common_functions:before {
  content: "";
  width: 0px;
  height: 0px;
  border-bottom: r2p(10px) solid transparent;
  border-left: r2p(10px) solid transparent;
  border-right: r2p(10px) solid transparent;
  border-top: r2p(10px) solid #fff;
  position: absolute;
  bottom: -r2p(18px);
  left: r2p(34px);
}
.common_functions .func_main {
  width: r2p(246px);
  height: r2p(94px);
  position: absolute;
  left: 0;
  top: 0;
}
.common_functions .func_main image {
  width: 100%;
  height: 100%;
}
.common_functions .fun_li {
  display: flex;
  align-items: center;
  padding: r2p(20px) 0;
  border-bottom: r2p(1px) solid #e0e0e0;
  position: relative;
  z-index: 2;
}
.common_functions .fun_li:last-child {
  border: none;
}
.common_functions .fun_li .img {
  width: r2p(28px);
  height: r2p(28px);
  margin-right: r2p(9px);
  flex: 0 0 14px;
}
.common_functions .fun_li .text {
  font-family: PingFangSC-Regular;
  font-size: r2p(28px);
  color: #333333;
  letter-spacing: 0;
  font-weight: 400;
  line-height: r2p(40px);
  height: r2p(40px);
  white-space: nowrap;
  overflow: hidden;
  text-overflow: ellipsis;
}

.ipt_main {
  // position: fixed;
  width: 100%;
  left: 0;
  bottom: 0;
  background: #f3f4f4;
  border-top: 1px solid #dfdfe0;
  padding-top: 9px;
}
.ipt_main .ipt_pop {
  background: #f3f4f4;
  padding: r2p(19px) r2p(32px);
  padding-top: 0;
  display: flex;
  align-items: center;
  justify-content: space-between;
}
.ipt_main .ipt_pop .ipt_new_main {
  position: relative;
  width: r2p(620px);
  background: #ffffff;
  border-radius: r2p(40px);
  display: flex;
  align-items: center;
  overflow: hidden;
}
.ipt_main .ipt_pop .ipt_new_main .btn1 {
  position: absolute;
  z-index: 8;
  right: r2p(10px);
  bottom: r2p(10px);
  width: r2p(104px);
  height: r2p(60px);
  display: flex;
  justify-content: center;
  align-items: center;
  font-size: r2p(28px);
  color: #ffffff;
  letter-spacing: 0;
  line-height: r2p(28px);
  font-weight: 600;
  background-image: linear-gradient(90deg, #f5a623 0%, #ff722b 100%);
  border-radius: r2p(40px);
}
.textcenter {
  text-align: center;
}
.ipt_main .ipt_pop .btn2 {
  width: r2p(208px);
  height: r2p(80px);
  margin-left: r2p(10px);
  display: flex;
  justify-content: center;
  align-items: center;
  background: #dddddd;
  border-radius: r2p(40px);
  color: #d4380d;
  font-size: r2p(28px);
  font-weight: 500;
}
.ipt_main .ipt_pop .btn2 image {
  width: r2p(48px);
  height: r2p(48px);
  margin-right: r2p(5px);
}
.ipt_main .ipt_pop .ipt {
  height: r2p(80px);
  padding: 0 r2p(32px);
  padding-right: 0;
  font-size: r2p(28px);
  color: #2b2f32;
  width: r2p(500px);
  border: none;
}
.add_image {
  width: r2p(52px);
  height: r2p(52px);
  flex: 0 0 r2p(52px);
  position: relative;
  z-index: 9;
}
.add_image img {
  width: 100%;
  height: 100%;
}

.upload_img {
  display: flex;
  margin-top: r2p(40px);
  align-items: center;
  padding-bottom: r2p(40px);
}
.upload_img .img_item {
  margin-left: r2p(47px);
}
.upload_img .top_img {
  width: r2p(124px);
  height: r2p(124px);
  background: #ffffff;
  border-radius: r2p(24px);
  display: flex;
  align-items: center;
  justify-content: center;
}
.upload_img .top_img image {
  width: r2p(50px);
  height: r2p(40px);
}
.upload_img .bottom_text {
  font-size: r2p(24px);
  color: #666666;
  letter-spacing: 0;
  line-height: r2p(24px);
  margin-top: r2p(16px);
  text-align: center;
}

.nav_center_text {
  display: flex;
  align-items: center;
}
.nav_center_text image {
  width: r2p(32px);
  height: r2p(32px);
  margin-right: r2p(4px);
}
.disable_bg {
  background: #dddddd !important;
}
.press-style {
  background-color: rgba(0, 0, 0, 0.1);
}

.press-style-opacity {
  opacity: 0.5;
}

.extra-super {
  display: flex;
  padding-top: r2p(25px);
  // height: r2p(234px);
  width: 100%;
  background-color: #f3f4f4;
}
.extra-image-size {
  width: r2p(114px);
  height: r2p(114px);
}
.extra-text-size {
  color: #666666;
  font-size: r2p(24px);
  margin-top: r2p(10px);
}

.flex-column {
  display: flex;
  flex-direction: column;
  align-items: center;
}
.flex-column-d {
  display: flex;
  justify-content: center;
  align-items: center;
  width: 50px;
  height: 50px;
  background: #e5e5e5;
  border-radius: 10px;
  margin-bottom: 4px;
}
.flex-column-d img {
  width: 25px;
  height: 25px;
}
.flex-row {
  display: flex;
}
.ipt_close_btn {
  padding: 6px 10px;
  font-family: PingFangSC-Regular;
  font-size: 12px;
  color: #333333;
  letter-spacing: 0;
  text-align: center;
  line-height: 14px;
  font-weight: 400;
  display: inline-flex;
  align-items: center;
  background: #ffffff;
  border-radius: 13px;
  margin-left: 13px;
  margin-bottom: 8px;
}
.ipt_close_img {
  width: 13px;
  height: 11px;
  margin-right: 4px;
}
.service_function {
  display: flex;
  align-items: center;
  width: 100%;
  flex-wrap: wrap;
  &_item {
    font-family: PingFangSC-Medium;
    font-size: 12px;
    text-align: center;
    flex: 0 0 auto;
    font-weight: 500;
    line-height: 16px;
    padding: 3px 6px;
    background: #ffffff;
    border-radius: 12px;
    margin-left: 10px;
    margin-bottom: 10px;
    display: flex;
    align-items: center;
    overflow: hidden;
    white-space: nowrap;
    text-overflow: ellipsis;
    max-width: 200px;
    &_img {
      width: 10px;
      height: 10px;
      margin-right: 2px;
    }
  }
  &_item1 {
    color: #e6a23c;
  }
  &_item2 {
    color: #67c23a;
  }
  &_item3 {
    color: #38adff;
  }
}
</style>
