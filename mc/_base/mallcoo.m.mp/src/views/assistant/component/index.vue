<template>
  <div class="refresh-indicator-wrap">
    <div class="refresh-indicator" :style="refreshY * 0.2 > 14 ? 'font-size: ' + refreshY * 0.2 + 'px' : ''">
      <div class="spinner" v-if="isRefreshing"><vant-loading color="#333333" size="14px">加载中...</vant-loading></div>
      <div v-if="!isRefreshing">{{ refreshY == 50 ? "松开查看历史消息" : "下拉查看历史信息" }}</div>
    </div>
    <div
      @touchstart="handleTouchStart"
      @touchmove="handleTouchMove"
      @touchend="handleTouchEnd"
      :class="['main_view', type == 1 ? 'main_view_type1' : '']"
      ref="main_view"
      :style="refreshYStyle"
      @scroll="handleScroll"
      @click.stop="closeExtra"
    >
      <div class="chat-list" v-if="userChatList.length > 0 && type != 1">
        <div
          @click="changeChat(item)"
          :class="['chat-item', item.targetId == currentTargetId ? 'active' : '']"
          v-for="(item, index) in userChatList"
          :key="index"
        >
          <div class="chat-unread-count" v-if="item.targetId != currentTargetId">{{ item.unResponsiveCount }}</div>
          <div class="top">
            <div class="left">
              <img :src="item.headImg ? formatImgUrl(item.headImg) : 'https://i1.mallcoo.cn/sp_mall/73naod4d-2715-4f0d-87e2-9c3818677968.png'" alt="" />
            </div>
            <div class="right">
              <div class="name">{{ item.displayName }}</div>
              <span class="card_title card_title1" v-if="item.customerType == 1">@游客</span>
              <span class="card_title card_title3" v-if="item.customerType == 2">@普通会员</span>
              <span class="card_title card_title3" v-if="item.customerType == 3">@{{ item.mallCardName }}</span>
            </div>
          </div>
          <div class="bottom">
            <span v-if="!item.timeOutReminder">{{ item.lastMessage }}</span>
            <span class="tips" v-if="item.timeOutReminder">{{ item.timeOutReminder }}</span>
          </div>
        </div>
      </div>
      <div :style="iptHeight != 0 && type != 1 ? 'padding-bottom:' + iptHeight + 'px' : 'padding-bottom: 90px'">
        <div v-for="(item, index) in chatItems" :key="index" v-if="newMessageId() <= item.timeNum || showHistory || item.ui.isLoading || type == 2">
          <template>
            <div :data-item="item" style="width: 100%; flex-direction: column; align-items: center">
              <template
                v-if="item.ui.type !== 'notification' && ((item.messageContent.type == 1002 && item.ui.mcObj.status != 4) || item.messageContent.type != 1002)"
              >
                <div style="width: 100%; display: flex; flex-direction: column; align-items: center">
                  <template>
                    <span v-if="item.ui.showTime" :class="['chat-list-time-style', newMessageId() < item.timeNum ? '' : 'unable']">{{ item.ui.time }}</span>
                  </template>
                </div>
                <template name="chat-word">
                  <div :style="'width: 100%;display: flex;flex-direction: ' + (item.ui.isMy ? 'row-reverse' : 'row')" class="mbt20">
                    <img
                      class="header_img"
                      style=""
                      :src="item.ui.headUrl ? formatImgUrl(item.ui.headUrl) : 'https://i1.mallcoo.cn/sp_mall/73naod4d-2715-4f0d-87e2-9c3818677968.png'"
                    />
                    <!-- <img
                      v-if="item.ui.type === 'text' || item.ui.type === 'voice'"
                      class="chat-list-arrow-style"
                      :src="'./../../image/chat/popu_' + (item.ui.isMy ? 'blue' : 'white') + '/static/modules/chat-page/.png'"
                    /> -->
                    <template v-if="item.ui.type === 'text' && !item.ui.isLoading">
                      <div
                        v-if="item.ui.type === 'text'"
                        :class="[item.ui.isMy ? 'isMyWordStyle' : 'isOtherWordStyle', newMessageId() < item.timeNum ? '' : 'unable']"
                        @click="chatspanItemClickEvent"
                        :data-index="index"
                        v-html="item.ui.content"
                      ></div>
                    </template>
                    <template v-if="item.ui.type === 'text' && item.ui.isLoading">
                      <div
                        v-if="item.ui.type === 'text'"
                        :class="[item.ui.isMy ? 'isMyWordStyle' : 'isOtherWordStyle', newMessageId() < item.timeNum ? '' : 'unable']"
                        @click="chatspanItemClickEvent"
                        :data-index="index"
                      >
                        <div class="text_loading">
                          <img src="https://i1.mallcoo.cn/sp_mall/75k7h563-842d-4522-ba57-afde0ced6a11.gif" mode="scaleToFill" />
                        </div>
                      </div>
                    </template>
                    <template v-if="item.ui.type === 'image' || item.ui.mcType == 1300">
                      <img
                        v-if="item.ui.type === 'image' || (item.ui.mcType == 1300 && (item.content.mentionedType == 0 || item.content.mentionedType == 1))"
                        :class="['chat-list-pic-style', newMessageId() < item.timeNum ? '' : 'unable']"
                        :src="item.ui.content"
                        mode="aspectFill"
                        @click="imageClickEvent"
                        :data-url="item.ui.content"
                      />
                      <img
                        v-if="item.ui.mcType == 1300 && item.content.mentionedType == 3"
                        :class="['chat-list-pic-style', newMessageId() < item.timeNum ? '' : 'unable']"
                        :src="fileTypeObj[identifyFileFormat(item.ui.content)]"
                        mode="aspectFill"
                        @click="fileClickEvent(item.ui.content)"
                        :data-url="item.ui.content"
                      />
                      <video
                        controls
                        :class="['chat-list-pic-style', newMessageId() < item.timeNum ? '' : 'unable']"
                        :src="item.ui.content"
                        v-if="item.ui.mcType == 1300 && item.content.mentionedType == 2"
                      />
                    </template>
                    <template v-if="item.ui.type === 'voice'">
                      <div
                        :style="
                          'width: ' +
                            ((item.ui.voiceDuration - 1) * 0.6 + 10) +
                            '%;border-radius: 10px;padding: 20px;font-size: 30px;max-width: 60%;display: flex;justify-content: ' +
                            (item.ui.isMy ? 'flex-end' : 'flex-start')
                        "
                        :class="item.ui.isMy ? 'isMyWordStyle' : 'isOtherWordStyle'"
                        @click="chatVoiceItemClickEvent"
                        :data-voice-path="item.ui.content"
                        :data-voice-duration="item.ui.voiceDuration"
                        :data-is-my="item.ui.isMy"
                        :data-index="index"
                      >
                        <template name="voice-item">
                          <img
                            v-if="item.ui.isMy"
                            class="voice-play-size"
                            :src="
                              item.ui.isPlaying
                                ? 'data:image/gif;base64,R0lGODlhFgAgAIABAHenywAAACH/C05FVFNDQVBFMi4wAwEAAAAh/wtYTVAgRGF0YVhNUDw/eHBhY2tldCBiZWdpbj0i77u/IiBpZD0iVzVNME1wQ2VoaUh6cmVTek5UY3prYzlkIj8+IDx4OnhtcG1ldGEgeG1sbnM6eD0iYWRvYmU6bnM6bWV0YS8iIHg6eG1wdGs9IkFkb2JlIFhNUCBDb3JlIDUuNi1jMDY3IDc5LjE1Nzc0NywgMjAxNS8wMy8zMC0yMzo0MDo0MiAgICAgICAgIj4gPHJkZjpSREYgeG1sbnM6cmRmPSJodHRwOi8vd3d3LnczLm9yZy8xOTk5LzAyLzIyLXJkZi1zeW50YXgtbnMjIj4gPHJkZjpEZXNjcmlwdGlvbiByZGY6YWJvdXQ9IiIgeG1sbnM6eG1wPSJodHRwOi8vbnMuYWRvYmUuY29tL3hhcC8xLjAvIiB4bWxuczp4bXBNTT0iaHR0cDovL25zLmFkb2JlLmNvbS94YXAvMS4wL21tLyIgeG1sbnM6c3RSZWY9Imh0dHA6Ly9ucy5hZG9iZS5jb20veGFwLzEuMC9zVHlwZS9SZXNvdXJjZVJlZiMiIHhtcDpDcmVhdG9yVG9vbD0iQWRvYmUgUGhvdG9zaG9wIENDIDIwMTUgKFdpbmRvd3MpIiB4bXBNTTpJbnN0YW5jZUlEPSJ4bXAuaWlkOjVCODkzNTZBQTQxMTExRTdBMUU5RjQwNDFCQUNCRDgwIiB4bXBNTTpEb2N1bWVudElEPSJ4bXAuZGlkOjVCODkzNTZCQTQxMTExRTdBMUU5RjQwNDFCQUNCRDgwIj4gPHhtcE1NOkRlcml2ZWRGcm9tIHN0UmVmOmluc3RhbmNlSUQ9InhtcC5paWQ6NUI4OTM1NjhBNDExMTFFN0ExRTlGNDA0MUJBQ0JEODAiIHN0UmVmOmRvY3VtZW50SUQ9InhtcC5kaWQ6NUI4OTM1NjlBNDExMTFFN0ExRTlGNDA0MUJBQ0JEODAiLz4gPC9yZGY6RGVzY3JpcHRpb24+IDwvcmRmOlJERj4gPC94OnhtcG1ldGE+IDw/eHBhY2tldCBlbmQ9InIiPz4B//79/Pv6+fj39vX08/Lx8O/u7ezr6uno5+bl5OPi4eDf3t3c29rZ2NfW1dTT0tHQz87NzMvKycjHxsXEw8LBwL++vby7urm4t7a1tLOysbCvrq2sq6qpqKempaSjoqGgn56dnJuamZiXlpWUk5KRkI+OjYyLiomIh4aFhIOCgYB/fn18e3p5eHd2dXRzcnFwb25tbGtqaWhnZmVkY2JhYF9eXVxbWllYV1ZVVFNSUVBPTk1MS0pJSEdGRURDQkFAPz49PDs6OTg3NjU0MzIxMC8uLSwrKikoJyYlJCMiISAfHh0cGxoZGBcWFRQTEhEQDw4NDAsKCQgHBgUEAwIBAAAh+QQFIQABACwAAAAAFgAgAAACJYyPqcvtD6OctNqLs94IAOx9VuhRZDidZUpW6Chy8kzX9o3nUgEAIfkEBSEAAQAsCAAGAAYAFAAAAhaMARaI18tckrTCeVW0O+vnXVjHjEkBACH5BAklAAEALAAAAAAOACAAAAI1jA+nC73c0kNxmihttQHz7nCeGJLZNGqleqKr2z6b+YEx9OK3MrN16vsAYb8ebHcxynKySQEAIfkEBR4AAQAsAAAAABYAIAAAAhmMj6nL7Q+jnLTai7PevPsPhuJIluaJpkEBACH5BAUhAAEALAgABgAGABQAAAIWjAEWiNfLXJK0wnlVtDvr511Yx4xJAQAh+QQFJQABACwAAAAACAAgAAACKIwPh5DLyp6JbUp7Q4TbKZ1RXIV9nTeaGUiypJjGTnti9ArP491qQQEAOw=='
                                : '/static/image/chat/voice/voice_mine.png'
                            "
                          />
                          <img
                            v-if="!item.ui.isMy"
                            class="voice-play-size"
                            :src="
                              item.ui.isPlaying
                                ? 'data:image/gif;base64,R0lGODlhFgAgAIABAJmZmQAAACH/C05FVFNDQVBFMi4wAwEAAAAh/wtYTVAgRGF0YVhNUDw/eHBhY2tldCBiZWdpbj0i77u/IiBpZD0iVzVNME1wQ2VoaUh6cmVTek5UY3prYzlkIj8+IDx4OnhtcG1ldGEgeG1sbnM6eD0iYWRvYmU6bnM6bWV0YS8iIHg6eG1wdGs9IkFkb2JlIFhNUCBDb3JlIDUuNi1jMDY3IDc5LjE1Nzc0NywgMjAxNS8wMy8zMC0yMzo0MDo0MiAgICAgICAgIj4gPHJkZjpSREYgeG1sbnM6cmRmPSJodHRwOi8vd3d3LnczLm9yZy8xOTk5LzAyLzIyLXJkZi1zeW50YXgtbnMjIj4gPHJkZjpEZXNjcmlwdGlvbiByZGY6YWJvdXQ9IiIgeG1sbnM6eG1wPSJodHRwOi8vbnMuYWRvYmUuY29tL3hhcC8xLjAvIiB4bWxuczp4bXBNTT0iaHR0cDovL25zLmFkb2JlLmNvbS94YXAvMS4wL21tLyIgeG1sbnM6c3RSZWY9Imh0dHA6Ly9ucy5hZG9iZS5jb20veGFwLzEuMC9zVHlwZS9SZXNvdXJjZVJlZiMiIHhtcDpDcmVhdG9yVG9vbD0iQWRvYmUgUGhvdG9zaG9wIENDIDIwMTUgKFdpbmRvd3MpIiB4bXBNTTpJbnN0YW5jZUlEPSJ4bXAuaWlkOjZGRjUyRUJDQTQwNjExRTdCOENGRjgwODNFQUZERjc2IiB4bXBNTTpEb2N1bWVudElEPSJ4bXAuZGlkOjZGRjUyRUJEQTQwNjExRTdCOENGRjgwODNFQUZERjc2Ij4gPHhtcE1NOkRlcml2ZWRGcm9tIHN0UmVmOmluc3RhbmNlSUQ9InhtcC5paWQ6NkZGNTJFQkFBNDA2MTFFN0I4Q0ZGODA4M0VBRkRGNzYiIHN0UmVmOmRvY3VtZW50SUQ9InhtcC5kaWQ6NkZGNTJFQkJBNDA2MTFFN0I4Q0ZGODA4M0VBRkRGNzYiLz4gPC9yZGY6RGVzY3JpcHRpb24+IDwvcmRmOlJERj4gPC94OnhtcG1ldGE+IDw/eHBhY2tldCBlbmQ9InIiPz4B//79/Pv6+fj39vX08/Lx8O/u7ezr6uno5+bl5OPi4eDf3t3c29rZ2NfW1dTT0tHQz87NzMvKycjHxsXEw8LBwL++vby7urm4t7a1tLOysbCvrq2sq6qpqKempaSjoqGgn56dnJuamZiXlpWUk5KRkI+OjYyLiomIh4aFhIOCgYB/fn18e3p5eHd2dXRzcnFwb25tbGtqaWhnZmVkY2JhYF9eXVxbWllYV1ZVVFNSUVBPTk1MS0pJSEdGRURDQkFAPz49PDs6OTg3NjU0MzIxMC8uLSwrKikoJyYlJCMiISAfHh0cGxoZGBcWFRQTEhEQDw4NDAsKCQgHBgUEAwIBAAAh+QQFIQABACwAAAAAFgAgAAACJYyPqcvtD6OctNqLs54A3O5RYCeOpGSe6PiplbvF8kzX9o3nQQEAIfkEBSEAAQAsCAAGAAYAFAAAAhcMEHmXxrpahEg+V7HNU9P9hUs1jVZTAAAh+QQJIQABACwIAAAADgAgAAACN4wfgHvgvNyDRipaJc4X251MnraRY0d9pZiykNmir8vAsxzZOY3o+8prBDm43jA0VMWKQmaPUQAAIfkEBSEAAQAsAAAAABYAIAAAAhmMj6nL7Q+jnLTai7PevPsPhuJIluaJpkEBACH5BAUhAAEALAgABgAGABQAAAIXDBB5l8a6WoRIPlexzVPT/YVLNY1WUwAAIfkEBSEAAQAsDgAAAAgAIAAAAigMggmbuKxeM7LVCPF8x2b3UeEFdppnltv4cWhKii86n6XpYnBoTEEBADs='
                                : '/static/image/chat/voice/voice_other.png'
                            "
                          />
                        </template>
                      </div>
                      <div class="voice-duration-style">{{ item.ui.voiceDuration }}"</div>
                    </template>
                    <template v-if="item.ui.type === 'callStart'">
                      <div
                        v-if="item.ui.type === 'callStart'"
                        :class="item.ui.isMy ? 'isMyWordStyle' : 'isOtherWordStyle'"
                        style="border-radius: 10px; padding: 20px; font-size: 30px; max-width: 60%"
                        :data-message="item"
                        :data-index="index"
                      >
                        {{ item.ui.content }}
                      </div>
                    </template>
                    <template v-if="item.ui.type === 'conferenceInvite'">
                      <div
                        v-if="item.ui.type === 'conferenceInvite'"
                        :class="item.ui.isMy ? 'isMyWordStyle' : 'isOtherWordStyle'"
                        style="border-radius: 10px; padding: 20px; font-size: 30px; max-width: 60%"
                        @click="chatConferenceInviteItemClickEvent"
                        :data-message="item"
                        :data-index="index"
                      >
                        {{ item.ui.content }}
                      </div>
                    </template>
                    <!-- 猫酷自定义消息处理 -->
                    <template v-if="item.ui.type === 'mc' && item.ui.mcType != 1300">
                      <mc :targetId="currentTargetId" @gotoPage="gotoPage" :chatItem="item" :chatIndex="index" />
                    </template>

                    <!-- todo 更多消息类型处理 -->
                    <template v-if="item.ui.isMy">
                      <template name="chat-send-status">
                        <div class="sendStatusStyle" v-if="item.ui.sendStatus !== 'success'">
                          <template v-if="item.ui.sendStatus === 'sending'">
                            <loading />
                          </template>
                          <template v-if="item.ui.sendStatus === 'failed'">
                            <img
                              src="https://i1.mallcoo.cn/sp_mall/78o147f5-ee59-4a89-bdf3-1857921f03a8.png"
                              class="chat-loading-common"
                              @click="resendMsgEvent(index)"
                            />
                          </template>
                        </div>
                      </template>
                    </template>
                  </div>
                </template>
              </template>
              <template v-if="item.ui.type == 'notification' && item.messageContent.type != 105">
                <div style="width: 100%; display: flex; flex-direction: column; align-items: center">
                  <template name="chat-notification">
                    <span v-if="item.messageContent.type != 1204" :class="['chat-list-notification-style', newMessageId() < item.timeNum ? '' : 'unable']">{{
                      item.ui.notification
                    }}</span>
                    <span v-if="item.messageContent.type == 1204" :class="['chat-list-notification-style', newMessageId() < item.timeNum ? '' : 'unable']"
                      >以下为<span class="color_theme">新会话</span>，回答将不再参考历史对话内容</span
                    >
                  </template>
                </div>
              </template>
              <template v-if="item.messageContent.type == 1002 && item.ui.mcObj.status == 4">
                <div :class="['service_main', newMessageId() < item.timeNum ? '' : 'unable']">
                  <div class="li_type10">
                    <div class="head">
                      <img :src="item.ui.mcObj.kfHeadImg" mode="scaleToFill" />
                    </div>
                    <div class="service_text">
                      <div class="title">{{ item.ui.mcObj.kfName }}</div>
                      <div class="">人工客服</div>
                    </div>
                  </div>
                </div>
              </template>
            </div>
          </template>
        </div>
        <ipt
          @gotoFunction="gotoFunction"
          @gotoPage="gotoPage"
          ref="chat-input"
          :conversation="conversation"
          @sendMessageEvent="onSendMessageEvent"
          @showMessageList="showMessageList"
          @iptHeightChange="iptHeightChange"
        />
      </div>
      <!-- 二维码弹窗 -->
      <div class="code_pop" v-if="code_pop_status">
        <div class="code_pop_bg" @click="code_pop_status = false"></div>
        <div class="code_img">
          <div class="code_pop_title">扫码查看</div>
          <img :src="code_img" alt="" />
          <div class="code_pop_tips">请<span class="code_pop_tips_color">引导用户</span>使用手机扫码二维码查看</div>
          <div class="code_close_img" @click="code_pop_status = false">
            <img class="img" src="https://i1.mallcoo.cn/sp_mall/7ao393bd-375b-4237-9369-860e6597c7f3.png" />
          </div>
        </div>
      </div>
    </div>
  </div>
</template>

<script>
import ipt from "./chat-ipt/chat-input.vue"
import mc from "./modules/chat-page/mc.vue"
import loading from "./modules/loading/common.vue"
import { formatImgUrl } from "@/utils/img"
import { getMiniProgramQrCodeUrl } from "@/api/assistant"
import common_ad from "../../../utils/common_ad"
import { ImagePreview, Loading as vantLoading } from "vant"
export default {
  props: {
    chatItems: Array,
    conversation: Object,
    userChatList: Array,
    currentTargetId: String,
  },
  inject: ["type", "newMessageId"],
  components: {
    ipt,
    mc,
    loading,
    vantLoading,
  },
  data() {
    return {
      pageHeight: 10,
      code_img: "",
      code_pop_status: false,
      domain: process.env.VUE_APP_WEIXIN_DOMAIN,
      isRefreshing: false,
      refreshThreshold: 200,
      refreshY: 0,
      showHistory: false,
      iptHeight: 0,
      fileTypeObj: {
        zip: "https://i1.mallcoo.cn/sp_mall/70q88c4d-317b-45ee-8e40-fb3aefb72313.png",
        xlsx: "https://i1.mallcoo.cn/sp_mall/7fq389a8-5774-45c4-a773-a59a892d0840.png",
        xls: "https://i1.mallcoo.cn/sp_mall/7fq389a8-5774-45c4-a773-a59a892d0840.png",
        mp: "https://i1.mallcoo.cn/sp_mall/76q484ff-2467-490e-974f-5136c07219e2.png",
        pdf: "https://i1.mallcoo.cn/sp_mall/75q18af3-3b26-4526-ba73-e5dff3e43e04.png",
        ppt: "https://i1.mallcoo.cn/sp_mall/75q38e3f-c554-4ae4-b815-9d4a88f9c6c8.png",
        pptx: "https://i1.mallcoo.cn/sp_mall/75q38e3f-c554-4ae4-b815-9d4a88f9c6c8.png",
        txt: "https://i1.mallcoo.cn/sp_mall/75q286f1-a7b1-4892-bd07-99b5401287c9.png",
        docx: "https://i1.mallcoo.cn/sp_mall/7fq48e24-f6d2-4f59-b5ca-0a42ff7c36ad.png",
        doc: "https://i1.mallcoo.cn/sp_mall/7fq48e24-f6d2-4f59-b5ca-0a42ff7c36ad.png",
      },
    }
  },
  computed: {
    refreshYStyle() {
      return this.refreshY > 0 ? "transform: translateY(" + this.refreshY + "px)" : ""
    },
  },
  created() {},
  mounted() {
    this.refMainView = this.$refs["main_view"]
  },
  methods: {
    identifyFileFormat(fileName) {
      // 使用正则表达式提取文件名中的后缀名
      const extension = fileName
        .split(".")
        .pop()
        .toLowerCase()
      // 这里可以定义一个映射表来精确匹配常见的文件类型，为了简化示例，直接返回提取的后缀名
      return extension
    },
    gotoFunction({ type, url }) {
      let currentUser = this.userChatList.find(item => {
        return item.targetId == this.currentTargetId
      })
      if (type == 1) {
        this.$router.push({
          path: "/m/assistant/userInfo",
          query: {
            uid: currentUser.uid,
          },
        })
      } else if (type == 2) {
        window.location.href = `/m/assistant/userInfo?uid=${currentUser.uid}`
      } else if (type == 3) {
        this.$router.push({
          path: "/m/assistant/chatlist",
          query: {
            uid: currentUser.uid,
            mallId: this.$route.query.mallId,
            kfId: this.$route.query.kfId,
          },
        })
      } else if (type == 4) {
        window.location.href = url
      }
    },
    handleTouchStart(event) {
      this.initialTouchY = event.touches[0].clientY
    },
    fileClickEvent(fileUrl) {
      window.location.href = fileUrl
    },
    handleTouchMove(event) {
      if (this.showHistory || this.refMainView.scrollTop > 0) return
      if (!this.isRefreshing && this.initialTouchY > 0) {
        this.currentTouchY = event.touches[0].clientY
        const pullDistance = this.initialTouchY - this.currentTouchY
        this.refreshY =
          this.currentTouchY - this.initialTouchY > 0
            ? (this.currentTouchY - this.initialTouchY) * 0.25 > 50
              ? 50
              : (this.currentTouchY - this.initialTouchY) * 0.25
            : 0
        if (pullDistance > this.refreshThreshold) {
          console.log("阻止默认滚动行为")
          event.preventDefault() // 阻止默认滚动行为
        }
      }
    },
    iptHeightChange(row) {
      this.iptHeight = row
      this.$nextTick(() => {
        this.setScrollTop()
      })
    },
    handleTouchEnd() {
      if (this.initialTouchY > 0 && this.currentTouchY - this.initialTouchY > this.refreshThreshold) {
        this.refreshData()
      } else {
        this.refreshY = 0
        this.isRefreshing = false
      }

      // 重置触摸坐标
      this.initialTouchY = 0
      this.currentTouchY = 0
    },
    refreshData() {
      this.isRefreshing = true
      setTimeout(() => {
        this.isRefreshing = false
        this.refreshY = 0
        this.showHistory = true
        this.$nextTick(() => {
          this.setScrollTop()
        })
      }, 1000)
      console.log("refreshData")
    },
    async gotoPage(url) {
      let data = {
        mallId: this.$route.query.mallId,
        url: encodeURIComponent(url),
      }
      let { d, m } = await getMiniProgramQrCodeUrl(data)
      if (m == 1 && d.bizCode == 1) {
        this.code_pop_status = true
        this.code_img = `${this.domain}a/home/service/CreateQrCode?code=${encodeURIComponent(d.data.url)}&w=440&h=440`
      } else {
        common_ad.showToast({ title: d.msg })
      }
    },
    getMiniProgramQrCodeUrl() {},
    formatImgUrl(path, type = 0) {
      // type == 0 活动 1 商户 2 团购 3 优惠
      let noImage = [
        "sp_mall/79/od/3a/3b-bf26-4748-b95c-60d6f0e98992.png",
        "sp_mall/71/oa/33/7e-ad08-4fc7-8174-b8b70f34d9e8.png",
        "sp_mall/7f/o6/33/72-66c5-4b85-9626-4c6e47cacae3.png",
        "sp_mall/77/o5/3e/72-0785-4734-b55c-83b38a7acbb9.png",
      ]
      if (!path) {
        return formatImgUrl(noImage[type])
      } else {
        return path.includes("http") ? path : formatImgUrl(path)
      }
    },
    getChatList() {},
    imageClickEvent(e) {
      console.log(e)
      let url = e.target.dataset.url
      ImagePreview([url])
    },
    handleScroll() {
      const container = this.$refs["main_view"]
      if (container.scrollTop === 0 && this.showHistory) {
        console.log(container.scrollHeight)
        this.$emit("showMoreList", container.scrollHeight)
      } else if (container.scrollTop === 0 && !this.showHistory) {
        this.showHistory = true
        this.setScrollTop(container.scrollHeight)
      }
    },
    setScrollTop(row) {
      const container = this.$refs["main_view"]
      if (row && container) {
        container.scrollTop = container.scrollHeight - row
      } else if (container) {
        container.scrollTop = 10000000
      }
    },
    onSendMessageEvent(e) {
      let content = e.detail.value
      this.$emit("sendMessageEvent", content)
    },
    closeExtra() {
      this.$refs["chat-input"].closeExtra()
    },
    resendMsgEvent(e) {
      let content = e.detail.value
      this.$emit("resendMsgEvent", content)
    },
    showMessageList() {
      this.$emit("showMessageList")
    },
    changeChat(item) {
      this.$emit("changeChat", item)
    },
    endChat() {},
    chatspanItemClickEvent() {},
  },
}
</script>

<style lang="scss" scoped>
@import "./index.scss";
.refresh-indicator-wrap {
  background: #edeff1;
}
.chat-list-notification-style {
  margin-top: 15px;
  background: rgba(255, 255, 255, 0.5);
  border-radius: 11px;
  padding: 3px 10px;
  font-family: PingFangSC-Regular;
  font-size: 12px;
  color: #666666;
  text-align: center;
  font-weight: 400;
  line-height: 16px;
  max-width: 262px;
}
.main_view {
  width: 100%;
  display: flex;
  flex-direction: column;
  margin-top: 0px;
  height: 100vh;
  overflow: auto;
  background: #edeff1;
  padding-top: 60px;
  position: relative;
}
.main_view_type1 {
  padding: 0;
}
.mbt150 {
  margin-bottom: 105px;
  margin-top: 10px;
}
.mbt20 {
  margin-bottom: 10px;
  margin-top: 10px;
}
.chat-list {
  display: flex;
  width: 100%;
  overflow: auto;
  background: #fff;
  position: fixed;
  left: 0;
  top: 0;
  z-index: 9;
  .chat-item {
    position: relative;
    &.active {
      border: 1px solid rgba(103, 194, 58, 0.4);
    }
    width: 110px;
    height: 60px;
    flex: 0 0 110px;
    padding: 10px 12px;
    border-right: 1px solid rgba(221, 221, 221, 1);
    .top {
      display: flex;
      align-items: center;
      .left {
        width: 26px;
        height: 26px;
        margin-right: 7px;
        border-radius: 6px;
        overflow: hidden;
        img {
          width: 100%;
          height: 100%;
        }
      }

      .right {
        .name {
          font-family: PingFangSC-Medium;
          font-size: 10px;
          color: #333333;
          letter-spacing: 0;
          font-weight: 500;
          line-height: 14px;
        }
        .card_title {
          font-family: PingFangSC-Medium;
          font-size: 9px;
          color: #67c23a;
          font-weight: 500;
          line-height: 13px;
        }
        .card_title1 {
          font-family: PingFangSC-Medium;
          font-size: 9px;
          color: #67c23a;
          font-weight: 500;
          line-height: 13px;
        }
        .card_title2 {
          color: #67c23a;
        }
        .card_title3 {
          color: #e6a23c;
        }
      }
    }
    .bottom {
      font-family: PingFangSC-Regular;
      font-size: 8px;
      color: #999999;
      letter-spacing: 0;
      font-weight: 400;
      line-height: 14px;
      margin-top: 3px;
      .tips {
        color: #f56c6c;
      }
    }
  }
}
.code_pop {
  width: 100%;
  height: 100%;
  position: fixed;
  left: 0;
  top: 0;
  z-index: 120;
  .code_pop_title {
    font-family: PingFangSC-Medium;
    font-size: 20px;
    color: #303133;
    font-weight: 500;
    margin-bottom: 10px;
  }
  .code_pop_tips {
    font-family: PingFangSC-Regular;
    font-size: 15px;
    color: #303133;
    line-height: 22px;
    font-weight: 400;
    margin-top: 25px;
    .code_pop_tips_color {
      color: #e6a23c;
    }
  }
  .code_pop_bg {
    width: 100%;
    height: 100%;
    background: rgba(0, 0, 0, 0.5);
  }
  .code_img {
    width: 325px;
    height: 325px;
    box-sizing: border-box;
    position: absolute;
    left: 50%;
    top: 45%;
    background: #fff;
    border-radius: 8px;
    padding: 40px;
    transform: translate(-50%, -50%);
    display: flex;
    align-items: center;
    justify-content: center;
    flex-direction: column;
    img {
      width: 190px;
      height: 190px;
    }
  }
  .code_close_img {
    width: 40px;
    height: 40px;
    position: absolute;
    bottom: -90px;
    left: 50%;
    transform: translateX(-50%);
    .img {
      width: 100%;
      height: 100%;
    }
  }
}
.refresh-indicator {
  position: fixed;
  top: 0;
  left: 0;
  width: 100vw;
  display: flex;
  justify-content: center;
  padding: 10px;
  height: 50px;
  align-items: center;
}
.color_theme {
  color: #f5a623;
}
.chat-unread-count {
  position: absolute;
  right: 2px;
  top: 2px;
  width: 16px;
  height: 16px;
  background: red;
  color: #fff;
  font-size: 10px;
  display: flex;
  border-radius: 50%;
  align-items: center;
  justify-content: center;
}
</style>
