<template>
  <div class="circle-start">
    <div v-if="!isStart" class="before-start">
      <img src="@/assets/images/track_start.png" alt="" />
      <div class="tips">
        <span>1）进入圈选页面后，点击【开始圈选】后在手机端应用（如微信小程序）进行操作；</span>
        <span>2）相应事件会在页面左侧部分按时间进行上报并展示；</span>
        <span>3）点击左侧要定义的事件即可进行圈选规则定义。</span>
      </div>
      <el-button type="primary" size="large" @click="startCricle">开始圈选</el-button>
    </div>
    <div v-if="isStart" class="circle-logs">
      <div class="circle-left">
        <div class="left-top">
          <el-button
            type="info"
            icon="el-icon-switch-button"
            size="large"
            style="background: #F4F6F9;border: #F2F2F2; color:#5F99FF;font-weight: bold;font-size: 16px;"
            @click="stopCricle"
          >
            结束圈选
          </el-button>
        </div>
        <div class="circle-list">
          <el-timeline>
            <el-timeline-item :ref="'timelineref' + itemidx" v-for="(item, itemidx) in logLines" :key="item.origin._track_id" placement="top">
              <div class="left">
                <span class="time">{{ item.createTime.split(' ')[1] }}</span>
                <span class="title">{{ categoryTypes[item.category] }}</span>
              </div>
              <div class="right">
                <el-button v-if="item.isConfigured" type="success" size="small" icon="el-icon-check" @click="el => checkItem(el, item, itemidx)"
                  >已有圈选规则</el-button
                >
                <el-button
                  v-if="!item.isConfigured"
                  type="info"
                  size="small"
                  icon="el-icon-warning-outline"
                  style="background: #D7D7D7;border: #D7D7D7; color:#fff;font-weight: bold;"
                  @click="el => checkItem(el, item, itemidx)"
                >
                  未圈选规则
                </el-button>
                <div class="right-content">
                  <p
                    v-if="
                      item.origin &&
                        item.origin.properties &&
                        item.origin.properties.app_id &&
                        thirdPartyAppsList.find(x => x.id == item.origin.properties.app_id)
                    "
                  >
                    应用名称：{{ thirdPartyAppsList.find(x => x.id == item.origin.properties.app_id).appName }}
                  </p>
                  <!-- <p v-if="item.category == 'page'">页面标识：{{ item.mark }}</p> -->
                  <p v-if="item.dataSource">埋点来源：{{ item.dataSource == 'web' ? 'Web页面' : item.dataSource == 'mini' ? '微信小程序' : 'APP应用' }}</p>
                  <p v-if="item.pageUrlPath">页面路径：{{ item.pageUrlPath }}</p>
                  <p v-if="item.rule && item.rule.name">{{ item.category == 'page' ? '页面名称：' : '点击事件：' }}{{ item.rule.name }}</p>
                  <p v-if="item.category == 'page' && item.rule && item.rule.firstModule">
                    一级功能模块：{{ firstModuleOptions.find(x => x.id == item.rule.firstModule).name }}
                  </p>
                  <!-- <p v-if="item.category == 'event'">点击标识：{{ item.mark }}</p> -->
                  <p v-if="item.category == 'event' && item.pageRule && item.pageRule.name">所在页面：{{ item.pageRule.name }}</p>
                  <p v-if="item.origin && item.origin.properties && item.origin.properties.$title">页面Title：{{ item.origin.properties.$title }}</p>
                  <p v-if="item.pageRefId">参考编号：{{ item.pageRefId }}</p>
                  <p v-if="item.pageRefName">参考名称：{{ item.pageRefName }}</p>
                  <el-popover placement="bottom-end" width="600" trigger="click">
                    <pre v-highlight style="max-height: 400px;overflow: auto;">
                      <code class="lang-javascript">{{ item.origin }}
                      </code>
                    </pre>
                    <span class="more-btn" slot="reference">更多 <i :class="'el-icon-arrow-down'" /> </span>
                  </el-popover>
                </div>
              </div>
            </el-timeline-item>
            <el-timeline-item>
              <div class="left">
                <span class="time">{{ startTime }}</span>
                <span class="title" style="opacity: 0;">开始圈选</span>
              </div>
              <div class="right">
                开始圈选
              </div>
            </el-timeline-item>
          </el-timeline>
        </div>
      </div>
      <div class="circle-right">
        <rightCricle
          :key="rightKey"
          v-if="curItem"
          :propdata="curItem"
          :firstModuleOptions="firstModuleOptions"
          :thirdPartyAppsList="thirdPartyAppsList"
          @cancel="curItem = ''"
          @submit="submit"
          @submitPageTrack="submitPageTrack"
        />
      </div>
    </div>
  </div>
</template>
<script>
import { mapState } from 'vuex'
import moment from 'moment'
import rightCricle from './rightCricle.vue'
import { postTrackRollingLogs, getModuleoptions } from '@/api/trackApi'
import { getThirdPartyApps } from '@/api/thirdPartyApi'

export default {
  name: 'start',
  data() {
    return {
      isStart: false,
      trackParam: {
        pageSize: 3,
        userID: '',
        dataSource: 'web', //数据源:web 页面、mini 小程序
        //lastSortValues: [], // 第一次请求没有 lastSortValues 后续每次请求都带上返回结果的 lastSortValues
      },

      logLines: [],
      categoryTypes: {
        page: '页面浏览',
        event: '元素点击',
      },
      startTime: '',

      curItem: '',
      rightKey: 0,
      firstModuleOptions: [],

      thirdPartyAppsList: [],

      rightTop: 50,
    }
  },
  computed: {
    ...mapState({
      trackUsrInfo: state => state.trackUsrInfo,
    }),
  },
  components: { rightCricle },
  async created() {
    this.loadUserIdentityTypes()
  },
  methods: {
    startCricle() {
      this.logLines = []
      this.isStart = true
      this.rollingTrack()
    },
    stopCricle() {
      this.$confirm(`确定结束圈选？`, '提示', {
        confirmButtonText: '确定',
        cancelButtonText: '取消',
        showClose: false,
        closeOnClickModal: false,
        type: 'warning',
      })
        .then(async () => {
          this.isStart = false
        })
        .catch(() => {})
    },
    rollingTrack() {
      if (!this.isStart) return
      this.trackParam.userID = this.trackUsrInfo.userID
      this.trackParam.dataSource = this.trackUsrInfo.dataSource

      this.startTime = this.startTime || moment().format('HH:mm:ss')
      postTrackRollingLogs(this.trackParam).then(res => {
        const newArr = (res.data && res.data.results) || []
        if (newArr.length) {
          this.logLines = newArr.reverse().concat(this.logLines)
        }
        if (res.data && res.data.lastSortValues) {
          this.trackParam.lastSortValues = res.data && res.data.lastSortValues
        }
        setTimeout(() => {
          this.rollingTrack()
        }, 4000)
      })
    },
    checkItem(el, item, idx) {
      this.curItem = item
      // const el = this.$refs['timelineref' + idx]
      // 获取元素的位置信息
      // const rect = el[0].getBoundingClientRect()
      // this.rightTop = el.pageY - 200 > 60 ? el.pageY - 200 : 60
      this.rightKey++
    },

    async loadUserIdentityTypes() {
      try {
        let param = {
          keyword: '',
          pageIndex: 1,
          pageSize: 10000,
        }
        const res = await getThirdPartyApps(param)
        this.thirdPartyAppsList = res.data.list || []
      } catch (error) {
        console.error('加载用户标识类型失败', error)
      }
    },

    submit({ trackid, rule }) {
      this.logLines.forEach(x => {
        if (x.mark == this.curItem.mark) {
          x.isConfigured = true
          if (trackid) {
            x.pageRuleID = trackid
            x.rule = rule
          }
        }
        // 如果是元素点击 则匹配元素点击 mark根据 ' $ ' 截取的第一个字段
        if (x.category == 'event') {
          const eventmark = x.mark.split(' $ ')[0]
          if (eventmark == this.curItem.mark) {
            if (trackid) {
              x.pageRuleID = trackid
              x.rule = rule
            }
          }
        }
      })
    },
    // 点击事件 设置所在页面
    submitPageTrack({ trackid, pageRule }) {
      this.logLines.forEach(x => {
        if (x.mark == this.curItem.mark) {
          if (trackid) {
            x.pageRule = pageRule
          }
        }
        // 如果是元素点击 则匹配元素点击 mark根据 ' $ ' 截取的第一个字段
        if (x.category == 'event') {
          const eventmark = x.mark.split(' $ ')[0]
          if (eventmark == this.curItem.mark) {
            if (trackid) {
              x.pageRule = pageRule
            }
          }
        }
      })
    },
  },
  mounted() {
    getModuleoptions(0).then(v => {
      this.firstModuleOptions = v.data || []
    })
  },
  destroyed() {
    this.isStart = false
  },
}
</script>
<style lang="scss" scoped>
.circle-start {
  height: calc(100% - 45px);
}
.before-start {
  display: flex;
  flex-direction: column;
  align-items: center;
  justify-content: center;
  padding: 50px 0;
  img {
    width: 250px;
  }
  .tips {
    margin-top: 30px;
    span {
      display: block;
      color: #7b829e;
    }
  }
  .el-button {
    margin-top: 20px;
  }
}
.circle-logs {
  height: 100%;
  display: flex;
  position: relative;
  .circle-left {
    flex: 1;
    padding-right: 10px;
    padding-bottom: 20px;
    border-right: 1px solid #eee;
    overflow-y: scroll;
    .left-top {
      text-align: right;
      position: absolute;
      top: 0;
      right: 520px;
      z-index: 999;
    }
    .circle-list {
      padding-right: 10px;
    }
  }
  .circle-right {
    height: 100%;
    flex-shrink: 0;
    width: 30%;
    padding: 0 20px;
    position: relative;
    margin-bottom: 100px;
  }
}
::v-deep .el-timeline {
  padding-top: 40px;
  .el-timeline-item {
    padding-top: 15px;
    padding-bottom: 10px;
    padding-left: 230px;
    padding-right: 10px;
    z-index: 2;
    &:hover {
      z-index: 1;
      background: #fafafa;
    }
    .el-timeline-item__tail {
      left: 234px;
    }
    .el-timeline-item__node--normal {
      left: 229px;
    }
  }
  .el-timeline-item__wrapper {
    padding-top: 0;
    .el-timeline-item__timestamp {
      display: none;
    }
    .el-timeline-item__content {
      .left {
        width: 230px;
        position: absolute;
        left: -230px;
        top: 0;
        text-align: right;
        padding-right: 20px;
        .time {
          color: #7b829e;
          margin-right: 6px;
        }
        .title {
          color: #244159;
        }
      }
      .right {
        .el-button {
          border: none;
          border-radius: 6px !important;
        }
        .right-content {
          padding: 10px 0;
          line-height: 24px;
          p {
            display: -webkit-box;
            color: #244159;
            -webkit-box-orient: vertical;
            -webkit-line-clamp: 2; /* 显示的行数 */
            overflow: hidden;
            text-overflow: ellipsis;
            word-wrap: break-word;
          }
          .more-btn {
            position: absolute;
            right: 0;
            bottom: 0;
            font-size: 12px;
            color: #7b829e;
            cursor: pointer;
            &:hover {
              color: #5f99ff;
            }
          }
        }
        // position: absolute;
        // top: -5px;
      }
    }
  }
}
</style>
