<template>
  <div class="ai-temp">
    <template v-if="!isError">
      <div class="content" ref="contentRef">
        <div class="citem" v-for="(item, index) in chatLog">
          <div class="item-left" v-if="item.type == 'assistant' && item.reasoningContent">
            <!-- <div class="think-title">思考中...</div>
            <div class="think-title" v-if="false">已深度思考 (用时 15 秒)</div> -->
            <!-- <div class="think-content">{{ item.reasoningContent }}</div> -->
            <el-collapse v-model="item.activeNames">
              <el-collapse-item :title="item.thinkEndTime ? `已深度思考 (用时 ${item.thinkEndTime - item.thinkStartTime} 秒)` : `思考中...`" name="1">
                <div class="think-content">{{ item.reasoningContent }}</div>
              </el-collapse-item>
            </el-collapse>
          </div>
          <div class="item-left" v-if="item.type == 'assistant'">
            <v-md-editor v-if="item.content && !item.isLoading" ref="previewref" v-model="item.content" mode="preview" />
            <div v-if="item.isLoading" class="loading-box"><el-skeleton animated /><el-skeleton animated /></div>
          </div>
          <div class="item-right" v-if="item.type != 'assistant'">
            <div class="chat_content">{{ item.content }}</div>
          </div>
          <div v-if="isLoadEnd && item.type == 'assistant'">
            <reportActionBars :key="actionKey" :propItem="item" @action-change="v => actionChange(index, v)" />
          </div>
        </div>

        <div class="openDirections-list" v-if="openDirectionList.length">
          <p>请选择或输入您的决策期望目标：</p>
          <ul>
            <li v-for="item in openDirectionList">
              <el-button size="mini" @click="changeDirection(item)">{{ item }}</el-button>
            </li>
          </ul>
        </div>
      </div>
    </template>
    <!-- <template v-if="isError">
      <div style="color: #909399;">服务器繁忙，请稍后重试。<el-button round size="small" @click="refresh">刷新</el-button></div>
    </template> -->
    <!-- <div class="ai-input" v-if="!chatLog.find(x => x.isLoading) && isLoadEnd"> -->
    <div class="ai-input">
      <div :class="['iptbox', ipt ? 'pr90' : 'pr20']">
        <el-input
          v-model="ipt"
          type="textarea"
          autosize
          @keydown.enter.native="sendAi"
          resize="none"
          maxlength="100"
          :placeholder="'请输入您的要求'"
        ></el-input>
      </div>
      <div class="direction-btn">
        <el-button
          v-if="!isOpenLoading"
          :class="isOpenDirection ? 'open' : 'close'"
          type="primary"
          size="mini"
          round
          icon="iconfont iconzhinengjueceyinqingpingtai"
          :disabled="!isLoadEnd"
          @click="checkDirection"
        >
          决策模型
        </el-button>
        <el-button v-if="isOpenLoading" :class="'close'" type="primary" size="mini" round :loading="true">开启中</el-button>
      </div>
      <div class="wordsinfo" v-if="ipt">{{ ipt.length }}/100</div>
      <div class="btn">
        <div :class="['send-btn', { cannot: !ipt || !isLoadEnd }]" @click="sendAi">
          <i class="iconfont iconfasongjiantou" :style="{ fontSize: '24px' }"></i>
        </div>
      </div>
    </div>
    <span v-show="!isError" class="assist-ai-tip">以上回答由 DeepSeek 生成，内容仅供参考</span>
  </div>
</template>

<script>
import { mapState } from 'vuex'
import _ from 'lodash'
import { getGenerate, postDecisionDirectionGenerate } from '../aiapi'
import reportActionBars from '@/components2/AI/components/reportActionBars.vue'
import aiCommonJs from '@/script/aiCommon'

export default {
  name: 'aiTemp',
  props: ['showAIPop', 'pageitem'],
  components: { reportActionBars },
  data() {
    return {
      chatLog: [],

      aiContent: '',
      aiContentList: [],
      aiContentIndex: 0,
      isLoading: false,
      isLoadEnd: false,
      isError: false,

      ipt: '',
      isOpenDirection: false,
      isOpenLoading: false,
      openDirections: '',
      openDirectionList: [],

      actionKey: 0,
      buffer: '',
    }
  },
  watch: {
    showAIPop: function() {
      if (this.showAIPop && !this.chatLog.length) {
        this.callGetGenerate({})
      }
      this.vueScrollTop()
    },
  },
  created() {
    if (this.showAIPop) {
      this.callGetGenerate({})
    }
  },
  computed: {
    ...mapState({
      projectID: state => state.projectID,
    }),
  },
  methods: {
    callGetGenerate({ ipt = '', sessionID = '', isRetry = false }) {
      const filterCharts = this.pageitem.elements.filter(x => x.elementType == 'Chart' && x.chartdata)
      const datasets = filterCharts.map(x => {
        const { analyses, injection } = aiCommonJs.getCardDatasets({ chartd: x.chartdata })

        return {
          id: x.chartdata.id,
          name: x.definition.name || x.definition.nameCN,
          category: x.definition.category,
          definition: x.definition.definition,
          analyses,
          injection,
        }
      })

      const req = {
        dataSource: 'PowerPointSlide',
        sourceID: String(this.pageitem.id),
        isRetry: isRetry ? true : false,
        datasets,
        sessionID: sessionID,
        content: ipt || '',
      }
      this.chatLog.push({
        content: '',
        reasoningContent: '',
        activeNames: ['1'],
        type: 'assistant',
        index: this.chatLog.length - 1,
        isLoading: true,
      })
      this.isLoadEnd = false
      getGenerate(req, this.projectID, this.handleGenerateResponse)
    },
    handleGenerateResponse({ isLoading, isLoadEnd, chunk, error, headers }) {
      if (isLoading !== undefined) this.chatLog[this.chatLog.length - 1].isLoading = isLoading
      if (isLoadEnd !== undefined) {
        this.isLoadEnd = isLoadEnd
        // 请求完成后把内容和头里返回的 r-reportid 放到数组里
        if (isLoadEnd) {
          const findReportid = this.aiContentList.find(x => x.reportid == headers['r-reportid'])
          if (!findReportid) {
            const newItem = {
              reportid: headers['r-reportid'],
              sessionID: headers['r-sessionid'],
              content: _.cloneDeep(this.chatLog[this.chatLog.length - 1].content),
              reasoningContent: _.cloneDeep(this.chatLog[this.chatLog.length - 1].reasoningContent),
              status: headers['r-reportvote'] || '',
            }
            this.aiContentList.push(newItem)

            this.chatLog[this.chatLog.length - 1].sessionID = headers['r-sessionid']
            this.chatLog[this.chatLog.length - 1].status = headers['r-reportvote'] || ''
            this.vueScrollTop()
          }
        }
      }
      if (chunk) this.processStream(chunk)
      if (error) console.log('Error:', error)
    },
    processStream(chunk) {
      try {
        this.buffer += chunk
        let objEnd = this.buffer.indexOf('}\n')

        while (objEnd !== -1) {
          const jsonStr = this.buffer.substring(0, objEnd + 1)
          const item = JSON.parse(jsonStr)

          // 如果code == -1 ，调用失败，
          if (item.code == -1) {
            this.vueScrollTop()
          }
          // 如果 code 429 提问上限
          else if (item.code == 429) {
            this.aiLimitInfo.isExceeded = true
            this.aiContent = `对话次数已达上限（每${this.aiLimitInfo.timeWinodw}小时可进行${this.aiLimitInfo.maxTimes}次对话）请稍后再试…`
          }
          // 如果 code != 1 接口异常
          else if (item.code != 1) {
            this.isError = true
          } else {
            const chunkdata = item.data.data
            const choice = chunkdata.choices[0]
            const functionCall = choice.functionCall

            // 如果 functionCall 为空且 choice.text 有值则拼起来显示
            if (!(functionCall && functionCall.name) && choice.text) {
              // 记录思考结束时间
              if (this.chatLog[this.chatLog.length - 1].thinkStartTime && !this.chatLog[this.chatLog.length - 1].thinkEndTime) {
                this.chatLog[this.chatLog.length - 1].thinkEndTime = this.moment().unix()
              }

              this.chatLog[this.chatLog.length - 1].activeNames = []
              this.chatLog[this.chatLog.length - 1].isLoading = false
              this.chatLog[this.chatLog.length - 1].content = this.chatLog[this.chatLog.length - 1].content + choice.text
              this.vueScrollTop()
            }
            // 如果 functionCall 为空且 choice.reasoningContent 有值则拼起来显示
            if (!(functionCall && functionCall.name) && choice.reasoningContent) {
              // 记录思考开始时间
              if (!this.chatLog[this.chatLog.length - 1].thinkStartTime) {
                this.chatLog[this.chatLog.length - 1].thinkStartTime = this.moment().unix()
              }

              this.chatLog[this.chatLog.length - 1].isLoading = false
              this.chatLog[this.chatLog.length - 1].reasoningContent = this.chatLog[this.chatLog.length - 1].reasoningContent + choice.reasoningContent
              this.vueScrollTop()
            }
          }

          // 从buffer中移除已处理的JSON对象
          this.buffer = this.buffer.substring(objEnd + 2)
          objEnd = this.buffer.indexOf('}\n')
        }
      } catch (error) {
        console.error('解析JSON时出错:', error)
      }
    },
    vueScrollTop() {
      this.$nextTick(() => {
        this.$refs['contentRef'].scrollTop = 100000000
      })
    },
    actionChange(idx, item) {
      if (item.type == 'vote') {
        this.chatLog[idx].status = item.status
        this.actionKey++
      }
      if (item.type == 'input') {
        this.ipt = item.value
        this.sendAi()
      }
    },
    sendAi(event) {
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
      if (!this.ipt || this.chatLog[this.chatLog.length - 1].isLoading || !this.isLoadEnd) return
      this.chatLog.push({
        content: this.ipt,
        type: 'test',
        index: this.chatLog.length - 1,
      })
      if (this.isOpenDirection) {
        this.callDirectionGetGenerate({ ipt: this.ipt, sessionID: this.chatLog[this.chatLog.length - 2].sessionID })
      } else {
        this.callGetGenerate({ ipt: this.ipt, sessionID: this.chatLog[this.chatLog.length - 2].sessionID })
      }
      this.ipt = ''
      this.vueScrollTop()
    },

    // 开启决策模型
    checkDirection() {
      this.isOpenDirection = !this.isOpenDirection
      if (!this.isOpenDirection) {
        this.openDirections = ''
        this.openDirectionList = []
        return
      }
      this.isOpenLoading = true
      this.reportID = this.aiContentList.slice(-1)[0].reportid
      postDecisionDirectionGenerate({ reportID: this.reportID }, this.projectID, this.handleDecisionDirectionResponse)
    },
    handleDecisionDirectionResponse({ isLoading, isLoadEnd, chunk, error, headers }) {
      if (isLoadEnd !== undefined) {
        if (isLoadEnd) {
          const findReportid = this.aiContentList.find(x => x.reportid == headers['r-reportid'])
          if (!findReportid) {
            this.openDirectionList = Object.values(JSON.parse(this.openDirections))
            this.isOpenLoading = false
            this.vueScrollTop()
          }
        }
      }
      if (chunk) this.processDecisionDirection(chunk)
      if (error) console.log('Error:', error)
    },
    processDecisionDirection(chunk) {
      try {
        const chunkList = eval(`([${chunk.replace(/\n/g, ',')}])`)
        chunkList.forEach(item => {
          // 如果code == -1 ，调用失败，
          if (item.code == -1) {
            return
          }
          // 如果 code != 1 接口异常
          else if (item.code != 1) {
            this.isError = true
            return
          } else {
            const chunkdata = item.data.data
            const choice = chunkdata.choices[0]
            const functionCall = choice.functionCall
            // 如果 functionCall 为空且 choice.text 有值则拼起来显示
            if (!(functionCall && functionCall.name) && choice.text) {
              this.openDirections += choice.text
            }
          }
        })
      } catch (error) {
        console.error(error)
      }
    },

    changeDirection(item) {
      this.ipt = item
      this.sendAi()
    },
    callDirectionGetGenerate({ ipt = '', sessionID = '', isRetry = false }) {
      const req = {
        reportID: this.reportID,
        content: ipt || '',
      }
      this.chatLog.push({
        content: '',
        reasoningContent: '',
        activeNames: ['1'],
        type: 'assistant',
        index: this.chatLog.length - 1,
        isLoading: true,
      })
      this.isLoadEnd = false
      getGenerate(req, this.projectID, this.handleGenerateResponse, this.isOpenDirection)
    },
  },
  mounted() {},
}
</script>

<style lang="scss" scoped>
.ai-temp {
  .content {
    height: calc(100vh - 300px);
    min-height: 350px;
    overflow-y: auto;
    ::v-deep .v-md-editor {
      background: none;
      @include theme_color2($theme-light);
      .v-md-editor-preview {
        .vuepress-markdown-body {
          padding: 0 0.5rem 0 0;
          background: none;
          @include theme_color2($theme-light);
        }
      }
    }
    .item-left {
      ::v-deep .el-collapse {
        border-top: none;
        border-bottom: none;
        .el-collapse-item__header {
          display: inline-block;
          border-bottom: none;
          font-size: 14px;
          color: #909399;
        }
        .el-collapse-item__wrap {
          border-bottom: none;
        }
      }
      .think-title {
        font-size: 14px;
        color: #909399;
        margin-bottom: 10px;
      }
      .think-content {
        font-size: 14px;
        color: #909399;
        padding-left: 10px;
        border-left: 2px solid #f2f2f2;
        margin-bottom: 20px;
      }
    }
  }
  .ai-card-btn {
    text-align: right;
    margin-top: 20px;
  }
}
.openDirections-list {
  margin-top: 10px;
  margin-bottom: 10px;
  p {
    line-height: 32px;
  }
  ul {
    li {
      margin-bottom: 5px;
    }
  }
}
.direction-btn {
  ::v-deep .el-button {
    position: absolute;
    left: 10px;
    bottom: 8px;
    display: flex;
    align-items: center;
    &.open {
      @include high_bg2($highcolor-cheng2);
      @include high_color1($highcolor-cheng);
    }
    &.close {
      background: #fff;
      color: #999;
      border: 1px solid #ddd;
    }
    i {
      margin-right: 3px;
      font-size: 12px;
    }
  }
}
.assist-ai-tip {
  display: inline-flex;
  justify-content: center;
  width: 100%;
  color: #c0c4cc;
  font-size: 12px;
}

.item-right {
  display: flex;
  justify-content: flex-end;
  padding-left: 48px;
  margin-bottom: 20px;
  .chat_content {
    background: #f2f2f2;
    border-radius: 6px;
    white-space: pre-line;
    padding: 6px 8px;
  }
}
.ai-input {
  background: #f8f8f8;
  border: 1px solid #e4e7ed;
  border-radius: 12px;
  margin-top: 5px;
  margin-bottom: 5px;
  height: auto;
  min-height: 44px;
  padding-bottom: 30px;
  position: relative;
  .iptbox {
    width: calc(100% - 0px);
    height: auto;
    display: flex;
    align-items: center;
    justify-content: left;
    position: relative;

    &.pr90 {
      ::v-deep .el-textarea {
        textarea {
          // padding-right: 90px;
        }
      }
    }
    &.pr20 {
      ::v-deep .el-textarea {
        textarea {
          padding-right: 20px;
        }
      }
    }
    .clearbtn {
      position: absolute;
      right: -36px;
      flex-shrink: 0;
      width: 38px;
      @include high_color1($highcolor-cheng);
      cursor: pointer;
      display: flex;
      flex-direction: column;
      align-items: center;
      font-size: 12px;
      transform: scale(0.8);
      i {
        font-size: 20px;
      }
    }
    ::v-deep .el-textarea {
      min-height: 44px;

      textarea {
        min-height: 40px !important;
        max-height: 90px !important;
        line-height: 20px;
        padding: 8px 7px 8px 7px;
        background: none !important;
        border: none !important;

        &::placeholder {
          font-size: 14px;
          color: #c0c4cc;
          font-weight: 500;
        }
      }
    }
  }
  .ipt_sign {
    display: inline-flex;
    align-items: center;
    background-color: #fff;
    flex-wrap: wrap;
    margin: 4px 0;
    padding-top: 4px;
    .sign_text {
      margin-right: 10px;
    }

    .sign_left {
      margin-bottom: 2px;
    }
  }
  .wordsinfo {
    display: block;
    position: absolute;
    right: 40px;
    bottom: 5px;
    line-height: 28px;
    color: #ccc;
  }
  .btn {
    position: absolute;
    right: 10px;
    bottom: 8px;
    // .el-button {
    //   width: 60px;
    //   padding: 7px 0;
    // }
    // .cannot {
    //   background: #ddd;
    //   border: 1px solid #ddd;
    //   color: #fff;
    // }

    .send-btn {
      width: 24px;
      height: 24px;
      // background-color: #D8D8D8;
      @include high_bg1($highcolor-cheng);
      border-radius: 50%;
      text-align: center;
      line-height: 24px;
      color: #f2f2f2;
      font-weight: 500;
      &.cannot {
        background-color: #d8d8d8;
      }
    }
  }
}
[data-theme='dark'] .ai-temp .loading-box {
  ::v-deep .el-skeleton {
    .el-skeleton__item {
      background: #666;
    }
  }
}
</style>
