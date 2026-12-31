<!--
 * @Descripttion: 
 * @Author: yangbinbin
 * @Date: 2023-07-31 15:44:06
 * @LastEditors: yangbinbin
 * @LastEditTime: 2023-09-07 11:32:29
-->
<template>
  <div class="ai_main">
    <div
      class="ai_content"
      :style="{
        'padding-bottom': type2Obj && arrayEventIDs && arrayEventIDs.length ? '95px' : '50px',
      }"
    >
      <ul class="ai_content_ul" ref="ai_ul">
        <template v-for="(item, index) in chatLog">
          <li class="ai_li li_left" v-if="item.role == 'assistant'" :key="index">
            <div class="left_chat_main">
              <!-- <div class="head_img">
                <img :src="aiImg" alt="" />
              </div> -->
              <div class="chat_content" v-if="!item.isLoading && !item.isError && item.content">
                <template v-if="index === 0">
                  <span :style="{ lineHeight: '24px' }"
                    ><span :style="{ fontWeight: 500, fontSize: '16px', lineHeight: '30px' }">{{ item.content.split('\n')[0] }}</span
                    ><br />
                    {{ item.content.split('\n')[1] }}<br />&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;{{ item.content.split('\n')[2] }}
                  </span>
                </template>
                <template v-else>
                  {{ item.content }}
                </template>
              </div>
              <!-- 接口返回错误 -->
              <div class="chat_content" v-if="!item.isLoading && item.isError">
                <div class="loading_main">
                  <img class="loading_img" src="https://i1.mallcoo.cn/sp_mall/7aifm138-e856-4f38-8c79-0ef6366db3b1.png" alt="" />{{
                    item.content ? item.content : '很抱歉，暂时无法为您搭建数据图表…'
                  }}
                  <div>
                    <el-button size="mini" round @click="retry">点击重试</el-button>
                  </div>
                </div>
              </div>
              <!-- loading样式 -->
              <div class="chat_content" v-if="item.isLoading">
                <div class="loading_main">
                  <img
                    v-if="isLoading && index == chatLog.length - 1"
                    class="loading_img"
                    src="https://i1.mallcoo.cn/sp_mall/70i2h312-dde8-4b61-8e4a-194cbae69a09.gif"
                    alt=""
                  />正在思考如何为您搭建数据图表
                </div>
              </div>
            </div>
            <!-- 选择图表 -->
            <div class="select_img" v-if="item.showChart && type2Obj">
              <div class="title">您希望使用哪种图表？</div>
              <div class="img_list">
                <ul>
                  <li
                    class="dis_flex_center"
                    :class="{ selected: t.selected }"
                    v-for="(t, tidx) in showChartTypes"
                    :key="tidx"
                    @click="changeType(t)"
                    :style="{
                      backgroundImage: `url(${require('@/assets/images/spirits/spirit' + basicInfo.project.mainColor + '.png')})`,
                      backgroundSize: `90px 1200px`,
                      backgroundPositionX: 0,
                      backgroundPositionY: -50.5 * (t.iconindex - 1) + 'px',
                    }"
                  ></li>
                </ul>
              </div>
            </div>
          </li>
          <li class="ai_li li_right" v-if="item.role != 'assistant'" :key="index">
            <div class="chat_content">{{ item.content }}</div>
          </li>
        </template>
      </ul>
      <div class="ipt" v-show="!disabled">
        <div class="ipt_sign" v-show="type2Obj && arrayEventIDs && arrayEventIDs.length > 0">
          <div class="sign_text">正在使用的数据集</div>
          <el-tag v-for="(item, index) in arrayEventIDs" class="sign_left" :key="index" @close="handleClose(index)" closable>{{
            item.name || item.nameCN
          }}</el-tag>
        </div>
        <div :class="['iptbox', ipt ? 'pr90' : 'pr20']">
          <el-input
            v-model="ipt"
            type="textarea"
            autosize
            @keydown.enter.native="send"
            :disabled="aiLimitInfo ? aiLimitInfo.isExceeded : true"
            resize="none"
            maxlength="100"
            :placeholder="
              aiLimitInfo
                ? aiLimitInfo.isExceeded
                  ? `对话次数已达上限（每${aiLimitInfo.timeWinodw}小时可进行${aiLimitInfo.maxTimes}次对话）请稍后再试…`
                  : `请描述需要搭建的图表（每${aiLimitInfo.timeWinodw}小时可进行${aiLimitInfo.maxTimes}次对话）`
                : ''
            "
          ></el-input>
          <div class="wordsinfo" v-if="ipt">{{ ipt.length }}/100</div>
          <div class="btn">
            <!-- <el-button
              :class="{ cannot: !ipt }"
              size="mini"
              v-if="!isLoading"
              type="primary"
              :disabled="aiLimitInfo ? aiLimitInfo.isExceeded : true"
              @click="send()"
              round
              >发送</el-button
            > -->

            <div :class="['send-btn', { cannot: !ipt }]" @click="send">
              <i class="iconfont iconfasongjiantou" :style="{ fontSize: '24px' }"></i>
            </div>

            <!-- <el-button size="mini" v-if="isLoading" type="primary" @click="isLoading = false" round icon="el-icon-video-pause">停止</el-button> -->
            <!-- <el-button size="mini" v-if="isLoading" type="primary" round>响应中...</el-button> -->
          </div>
          <!-- <span class="clearbtn" @click="cleardata"><i class="iconfont iconshuaxin1"></i>重置</span> -->
        </div>
      </div>
    </div>
  </div>
</template>
<script>
import { mapState } from 'vuex'
import $axios from '@/utils/request'
import { getToken } from '@/utils/auth'
import Vue from 'vue'
import config from '@/utils/config'
/**
 * eventIDs 数据集id Array[]
 *
 * chartTypes 支持图表类型
 *

@changeStatus 各个场景完成以后触发事件

 *
 */
export default {
  props: ['eventIDs', 'chartTypes', 'setting'],
  watch: {
    chartTypes(chartArray) {
      if (Array.isArray(chartArray) && chartArray.length > 0) {
        let len = this.chatLog.length
        this.chatLog = this.chatLog.map((item, index) => {
          if (len - 1 == index && !item.isError) {
            item.showChart = true
          } else {
            item.showChart = false
          }
          return item
        })
        this.initChartTypes()
        this.vueScrollTop()
      }
    },
    eventIDs(newEventIDs) {
      if (Array.isArray(newEventIDs)) {
        if (newEventIDs.length > 3) {
          this.arrayEventIDs = newEventIDs.slice(0, 3)
        } else {
          this.arrayEventIDs = newEventIDs.slice()
        }
        if (!this.arrayEventIDs.length) {
          this.clearHistory()
        }
      }
    },
    'setting.type': function() {
      this.initChartTypes()
    },
  },
  data() {
    return {
      settings: {
        type: 1,
      },
      ipt: '',
      aiImg: require('@/assets/images/ai/AIicon.png'),
      iptDisabled: false,
      chatLog: [
        {
          content: '嗨！请告诉我您想要搭建的图表要求。\n例如：去年会员消费月度分析。\n上个月车场缴费情况。',
          role: 'assistant',
        },
      ],
      isLoading: false,
      type2Obj: '',
      disabled: false,
      mainColor: '',
      arrayEventIDs: [],
      isFirst: true,

      sessionID: null, // 会话id
      searchQuery: {}, // 请求参数
      isRebuild: false,
      showChartTypes: [],
      aiLimitInfo: null,
    }
  },
  computed: {
    ...mapState({
      basicInfo: state => state.basicInfo,
    }),
  },
  created() {
    this.getAILimit()
    this.sessionID = this.getSessionID()
  },
  methods: {
    // 发送问题，
    // 前端生成 sessionID ：时间戳+3位随机数，触发清空操作，才会修改会话 sessionID
    send(event) {
      if (event && event.keyCode === 13) {
        // 按下Ctrl+ Enter 键 换行
        if (event.ctrlKey || event.metaKey) {
          this.ipt += '\n'
          this.vueScrollTop()
          return
        } else if ((!event.ctrlKey && !event.metaKey) || event.target.composing) {
          // 阻止默认行为
          event.preventDefault()
        }
      }
      if (!this.ipt || this.aiLimitInfo.isExceeded || this.isLoading) return
      this.chatLog.push({
        content: this.ipt,
        role: 'user',
        index: this.chatLog.length - 1,
      })
      this.searchQuery = {
        sessionID: this.sessionID ? this.sessionID : '',
        content: this.ipt,
      }
      this.getGenerate()
      this.ipt = ''
      this.vueScrollTop()
    },
    getGenerate(isRetry) {
      this.chatLog.push({
        content: '',
        role: 'assistant',
        index: this.chatLog.length - 1,
        isLoading: true,
      })
      this.isLoading = true

      const eventIDs = this.arrayEventIDs.map(x => x.id)
      let q = {
        sessionID: this.searchQuery.sessionID,
        content: this.searchQuery.content,
        isRetry: isRetry ? true : false,
        eventIDs,
        isRebuild: this.isRebuild,
      }
      var url = location.href.includes('mp-p') ? `${config.baseApi}/aigc/definition/generate` : `${config.aiApi}/aigc/definition/generate`
      fetch(url, {
        method: 'POST',
        headers: {
          'Content-Type': 'application/json',
          'Mallcoo-BI-Source': 'BI2.0',
          'Mallcoo-BI-Authorization': 'mp_session=' + getToken() || '',
          'Mallcoo-BI-ProjectID': Vue.headers && Vue.headers['Mallcoo-BI-ProjectID'],
        },
        body: JSON.stringify(q),
      })
        .then(response => {
          if (!response.body) {
            throw new Error('ReadableStream not supported in this browser.')
          }
          const reader = response.body.getReader()
          // 定义处理数据的逻辑
          const processChunk = ({ done, value }) => {
            if (done) {
              this.isLoading = false
              return
            }
            if (!this.isLoading) {
              return
            }
            // 将收到的数据块转为字符串并处理
            const chunk = new TextDecoder('utf-8').decode(value)
            // 在这里处理数据块
            this.processStream(chunk)
            // 继续处理下一个数据块
            return reader.read().then(processChunk)
          }
          // 开始处理第一个数据块
          return reader.read().then(processChunk)
        })
        .catch(error => {
          console.log('Error:', error)
          this.isLoading = false
        })
    },
    getSessionID() {
      return Date.now() + '' + Math.floor(Math.random() * 1000)
    },
    processStream(chunk) {
      try {
        const chunkList = eval(`([${chunk.replace(/\n/g, ',')}])`)
        chunkList.forEach(item => {
          // 如果code == -1 ，调用失败，
          if (item.code == -1) {
            this.chatLog.pop()
            this.chatLog.push({
              content: '',
              role: 'assistant',
              index: this.chatLog.length,
              isError: true,
            })
            this.vueScrollTop()
            return
          }
          // 如果 code 429 提问上限
          else if (item.code == 429) {
            this.aiLimitInfo.isExceeded = true
            this.chatLog[this.chatLog.length - 1].isLoading = false
            this.chatLog[
              this.chatLog.length - 1
            ].content = `对话次数已达上限（每${this.aiLimitInfo.timeWinodw}小时可进行${this.aiLimitInfo.maxTimes}次对话）请稍后再试…`
            return
          }
          // 如果 bizCode == 1001 接口异常
          else if (item.data.bizCode == 1001) {
            this.chatLog.pop()
            this.chatLog.push({
              content: '',
              role: 'assistant',
              index: this.chatLog.length,
              isError: true,
            })
            this.vueScrollTop()
            return
          } else {
            const chunkdata = item.data.data
            const choice = chunkdata.choices[0]
            const functionCall = choice.functionCall

            if (choice.finishReason == 'stop') return

            // 四种情况
            // 如果 functionCall 为空且 choice.text 有值则拼起来显示
            if (!(functionCall && functionCall.name) && choice.text) {
              this.chatLog[this.chatLog.length - 1].isLoading = false
              this.chatLog[this.chatLog.length - 1].content = this.handleEventIdsData(this.chatLog[this.chatLog.length - 1].content + choice.text)
            } else if (functionCall.name == 'get_datasets_list') {
              // 暂不处理
            } else if (functionCall.name == 'clear_history') {
              // 清空

              this.Event.$emit('ai-clear-history')
              // this.clearHistory()
              this.isRebuild = false
            } else if (functionCall.name == 'get_datasets_fields') {
              // 数据集
              const argument = functionCall.arguments
              this.arrayEventIDs = argument && JSON.parse(argument)
            } else if (functionCall.name == 'get_bookmark_definition') {
              // 卡片定义
              const argument = functionCall.arguments
              this.type2Obj = argument
              const definition = argument && JSON.parse(argument)
              this.$emit('changeStatus', {
                name: 'type2',
                data: definition,
              })
              this.chatLog[this.chatLog.length - 1].isLoading = false
              this.chatLog[this.chatLog.length - 1].content =
                '已根据您的描述搭建数据图表。如需调整可直接向我提出修改要求。对于选用数据集的调整，您可直接在左侧更改，或点击重新搭建后要求我搭建新的图表。'
              this.isRebuild = true
              this.createTitle()
            }
          }
        })
      } catch (error) {
        console.error(error)
      }
    },
    // 重试 如果有数据集参数要带上
    retry() {
      this.chatLog.pop()
      const eventIDs = this.arrayEventIDs.map(x => x.id)
      this.searchQuery = {
        sessionID: this.searchQuery.sessionID,
        content: this.searchQuery.content,
        eventIDs,
      }
      this.getGenerate('isRetry')
    },
    // 清空时 sessionID重新生成
    clearHistory() {
      this.sessionID = this.getSessionID()
      this.searchQuery.content = ''
      this.searchQuery.sessionID = this.sessionID
      this.type2Obj = ''
      this.chatLog = [
        {
          content: '嗨！请告诉我您想要搭建的图表要求。\n例如：去年会员消费月度分析。\n上个月车场缴费情况。',
          role: 'assistant',
        },
      ]
    },
    cleardata() {
      this.Event.$emit('ai-clear-history')
      this.isRebuild = false
    },
    initChartTypes() {
      this.showChartTypes = this.chartTypes.map(x => {
        x.selected = x.type == this.setting.type
        return x
      })
    },

    handleClose(index) {
      this.arrayEventIDs.splice(index, 1)
      this.$emit('changeStatus', { name: 'eventIDs', data: this.arrayEventIDs })
      // 如果数据集删空
      if (this.arrayEventIDs && !this.arrayEventIDs.length) {
        this.sessionID = this.getSessionID()
        this.searchQuery.sessionID = this.sessionID
        this.isRebuild = false
      }
    },
    changeType(t) {
      this.settings.type = t.iconindex
      this.$emit('changeStatus', { name: 'chartFormat', data: t.type })
    },
    unique(arr) {
      return Array.from(new Set(arr))
    },
    //处理文字中包含的{eventIDs}等字段
    handleEventIdsData(str) {
      let regbtn = /\{([^}]+)\}/g
      let btnList = str.match(regbtn)
      if (btnList) {
        for (let i = 0; i < btnList.length; i++) {
          let match = btnList[i]
          let characters = match.slice(1, match.length - 1)
          this.arrayEventIDs.push(characters)
        }
      }
      return str.replace(/\{[^{}]+\}/g, '')
    },
    //生成标题
    async createTitle() {
      let { code, data } = await $axios({
        url: '/aigc/title/generate',
        data: {
          sessionID: this.sessionID ? this.sessionID : '',
          definition: this.type2Obj,
        },
      })
      if (code == 200) {
        this.sessionID = data.sessionID
        this.$emit('changeStatus', { name: 'title', data: data.titles })
      }
    },
    // 初始获取ai使用状态 内部账号不限制
    async getAILimit() {
      let { code, data } = await $axios({
        method: 'get',
        url: '/aigc/exceed/rate/limit',
      })
      if (code == 200) {
        this.aiLimitInfo = data
        this.$emit('emitratelimit', data)
      }
    },
    vueScrollTop() {
      this.$nextTick(() => {
        this.$refs['ai_ul'].scrollTop = 100000000
      })
    },
  },
}
</script>
<style lang="scss" scoped>
@import './ai.scss';
</style>
