<template>
  <div class="subscribePlan">
    <div class="item">
      <label><i>*</i>预警名称：</label>
      <div class="label-r">
        <el-input size="small" placeholder="不超过30个字" v-model="planModels.name" maxlength="30"></el-input>
      </div>
    </div>
    <div class="item">
      <label><i>*</i>事件类型：</label>
      <div class="label-r">
        <el-select
          size="small"
          v-model="planModels.eventType"
          filterable
          placeholder="请选择"
          :disabled="curDetail.id ? true : false"
          @change="dashboardSelected"
        >
          <el-option v-for="(item, index) in eventList" :key="index" :value="item.eventID" :label="item.nameCN"></el-option>
        </el-select>
      </div>
    </div>
    <div class="item">
      <label><i>*</i>开发者APP：</label>
      <div class="label-r">
        <el-input size="small" placeholder="不超过30个字" v-model="planModels.appID" maxlength="30" :disabled="curDetail.id ? true : false"></el-input>
      </div>
    </div>
    <div class="item">
      <label><i>*</i>项目名称：</label>
      <div class="label-r">
        <el-select
          size="small"
          v-model="planModels.channelMallID"
          :disabled="projectMalls && projectMalls.length > 1 && !curDetail.id ? false : true"
          filterable
          placeholder="请选择"
          @change="mallSelected"
        >
          <el-option v-for="(item, index) in projectMalls" :key="index" :value="item.id" :label="item.name"></el-option>
        </el-select>
      </div>
    </div>
    <div class="item">
      <label><i>*</i>预警规则：</label>
      <div class="label-r label-r-rule" v-if="planModels.rule">
        <span>API 接收数</span>
        <el-select size="small" v-model="planModels.rule.operator" @change="ruleSelected">
          <el-option v-for="(item, index) in warnrules" :key="index" :value="item.code" :label="item.name"></el-option>
        </el-select>
        <template v-if="planModels.rule.operator != 'neq'">
          <el-input size="small" placeholder="" v-model="planModels.rule.value" maxlength="30"></el-input>
          条
        </template>
      </div>
    </div>
    <div class="item">
      <label><i>*</i>预警渠道：</label>
      <div class="label-r">
        <div class="editconfig" v-if="curConfig && curConfig.length > 0">
          <span>每日数据更新通知</span>
          <i @click="editMessage" class="el-icon-edit"></i>
        </div>
        <el-button v-else :disabled="!(curMall && curMall.id)" size="small" type="text" @click="addMessage"><i class="plusicon">+</i>消息渠道</el-button>
      </div>
    </div>
    <div class="item">
      <label><i>*</i>预警对象：</label>
      <div class="label-r">
        <div>
          <!-- <div class="tips">若通过微信模板消息推送，则需要填写用户的商场微信OpenID；若通过邮件推送，则需要填写邮箱地址；若通过短信推送，则需要填写手机号。</div> -->
          <ul v-if="planModels.telModes && planModels.telModes.length > 0" class="plan-modes">
            <li class="plan-modes-item" v-for="(mode, index) in planModels.telModes" :key="mode">
              {{ mode }} <span @click="delMode(index, 'tel')" class="plan-modes-item-del">删除</span>
            </li>
          </ul>
          <div class="mode-input">
            <el-input size="small" v-model="telmodeval" placeholder="请输入手机号" @change="val => changeMode(val, 'tel')"></el-input>
            <el-tooltip content="若通过短信推送，则需要填写手机号" placement="top">
              <i class="wenhao iconfont iconwenhao4"></i>
            </el-tooltip>
          </div>
          <ul v-if="planModels.emailModes && planModels.emailModes.length > 0" class="plan-modes">
            <li class="plan-modes-item" v-for="(mode, index) in planModels.emailModes" :key="mode">
              {{ mode }} <span @click="delMode(index, 'email')" class="plan-modes-item-del">删除</span>
            </li>
          </ul>
          <div class="mode-input">
            <el-input size="small" v-model="emailmodeval" placeholder="请输入邮箱地址" @change="val => changeMode(val, 'email')"></el-input>
            <el-tooltip content="若通过邮件推送，则需要填写邮箱地址" placement="top">
              <i class="wenhao iconfont iconwenhao4"></i>
            </el-tooltip>
          </div>
          <ul v-if="planModels.weChatModes && planModels.weChatModes.length > 0" class="plan-modes">
            <li class="plan-modes-item" v-for="(mode, index) in planModels.weChatModes" :key="mode">
              {{ mode }} <span @click="delMode(index, 'weChat')" class="plan-modes-item-del">删除</span>
            </li>
          </ul>
          <div class="mode-input">
            <el-input size="small" v-model="weChatmodeval" placeholder="请输入微信OpenID" @change="val => changeMode(val, 'weChat')"></el-input>
            <el-tooltip content="若通过微信模板消息推送，则需要填写用户的商场微信OpenID" placement="top">
              <i class="wenhao iconfont iconwenhao4"></i>
            </el-tooltip>
          </div>
        </div>
      </div>
    </div>
    <div class="item">
      <label>预警时间：</label>
      <div class="label-r">
        <el-radio v-model="timeradio" label="1">数据更新后</el-radio>
      </div>
    </div>
    <div class="item">
      <label>有效期：</label>
      <div class="label-r">
        <ul class="validity">
          <li>
            <el-radio v-model="planModels.dateradio" label="short" @change="changeDate">短期有效</el-radio>
            <template v-if="planModels.dateradio === 'short'">
              <el-date-picker
                v-model="planModels.start"
                type="date"
                size="small"
                :clearable="false"
                placeholder="开始日期"
                format="yyyy-MM-dd"
                value-format="yyyy-MM-dd"
              >
              </el-date-picker>
              <span class="rule-tip">-</span>
              <el-date-picker
                v-model="planModels.end"
                type="date"
                size="small"
                :clearable="false"
                placeholder="结束日期"
                format="yyyy-MM-dd"
                value-format="yyyy-MM-dd"
              >
              </el-date-picker>
            </template>
          </li>
          <li>
            <el-radio v-model="planModels.dateradio" label="long" @change="changeDate">长期有效</el-radio>
            <el-date-picker
              v-if="planModels.dateradio === 'long'"
              v-model="planModels.start"
              type="date"
              size="small"
              placeholder="开始日期"
              format="yyyy-MM-dd"
            >
            </el-date-picker>
          </li>
        </ul>
      </div>
    </div>
    <el-drawer custom-class="subscribeDrawer" title="预警渠道" :visible.sync="msgdrawer" :modal="false" :wrapperClosable="false" direction="rtl" size="70%">
      <MsgComponent
        v-if="msgdrawer"
        class="subscribeMsg"
        :ispage="false"
        :iscross="true"
        @confirmhandler="confirmhandler"
        @cancelhandler="cancelhandler"
        :mallID="curMall.id"
        :mopts="mopts"
      />
    </el-drawer>
  </div>
</template>

<script>
import MsgComponent from 'mp.msg'
import _ from 'lodash'
import commJS from './common'
import { getApiWarningChannelConfig } from '@/api/subscrip.js'

export default {
  props: ['currow', 'projectMalls', 'warnEvents', 'dashboardinfo'],
  data() {
    return {
      planModels: {},
      telmodeval: '',
      emailmodeval: '',
      weChatmodeval: '',

      eventList: [],
      curMall: '', // 当前商场
      curDetail: '', // 当前订阅详情
      curConfig: '', // 当前订阅渠道信息
      msgdrawer: false,
      mopts: {},

      timeradio: '1',
    }
  },
  components: { MsgComponent },
  async created() {
    this.eventList = this.warnEvents

    await this.initdata()
    await this.init()
    await this.getConfig()
  },
  computed: {},
  methods: {
    confirmhandler(res) {
      this.msgdrawer = false
    },
    cancelhandler() {
      this.msgdrawer = false
    },
    async initdata() {
      // 初始获取 订阅详情
      if (this.currow) {
        this.curDetail = _.cloneDeep(this.currow)
      }
    },
    async init() {
      this.warnrules = [
        {
          name: '小于',
          code: 'lt',
        },
        {
          name: '小于等于',
          code: 'lte',
        },
        {
          name: '大于',
          code: 'gt',
        },
        {
          name: '大于等于',
          code: 'gte',
        },
        {
          name: '等于',
          code: 'eq',
        },
        {
          name: '与通知条数不一致',
          code: 'neq',
        },
      ]
      if (this.curDetail) {
        this.curMall = this.projectMalls.find(x => x.id == this.curDetail.mallID)
        if (!this.curMall) {
          this.$alert('当前项目未绑定商场，无法使用该功能!', '提示', {
            confirmButtonText: '确定',
          })
          return
        }
        this.$store.commit('setMallId', this.curMall.id)

        const mobile = this.curDetail.accountGroups.find(x => x.accountType == 'Mobile')
        const email = this.curDetail.accountGroups.find(x => x.accountType == 'Email')
        const weChat = this.curDetail.accountGroups.find(x => x.accountType == 'WeChat')
        this.planModels = {
          id: this.curDetail.id,
          planID: this.curDetail.planID,
          name: this.curDetail.name,
          appID: this.curDetail.appID,
          eventType: this.curDetail.eventType,
          channelMallID: this.curMall && this.curMall.id,
          mallID: this.curDetail.mallID,
          rule: this.curDetail.rule,
          telModes: (mobile && mobile.accounts) || [],
          emailModes: (email && email.accounts) || [],
          weChatModes: (weChat && weChat.accounts) || [],
          dateradio: this.curDetail.end ? 'short' : 'long',
          start: this.curDetail.start,
          end: this.curDetail.end,
        }
      } else {
        this.curMall = this.projectMalls[0]
        if (!this.curMall) {
          this.$alert('当前项目未绑定商场，无法使用该功能!', '提示', {
            confirmButtonText: '确定',
          })
          return
        }
        this.$store.commit('setMallId', this.curMall.id)
        if (this.dashboardinfo) {
          this.planModels = {
            name: this.dashboardinfo.nameCN,
            appID: '',
            eventType: this.dashboardinfo.eventType,
            channelMallID: this.curMall && this.curMall.id,
            mallID: this.curMall && this.curMall.id,
            rule: {
              operator: 'lt',
              value: 2,
            },
            telModes: [],
            emailModes: [],
            weChatModes: [],
            dateradio: 'short',
          }
        } else {
          this.planModels = {
            name: '',
            appID: '',
            eventType: '',
            channelMallID: this.curMall && this.curMall.id,
            mallID: this.curMall && this.curMall.id,
            rule: {
              operator: 'lt',
              value: 2,
            },
            telModes: [],
            emailModes: [],
            weChatModes: [],
            dateradio: 'short',
          }
        }
      }
    },
    async getConfig() {
      if (this.planModels.channelMallID) {
        const param = {
          mallID: this.planModels.channelMallID,
        }
        const res = await getApiWarningChannelConfig(param)
        this.curConfig = (res && res.data && res.data.eventSendConfigList) || ''
        this.mopts = {
          moduleId: (res && res.data && res.data.moduleId) || '',
          eventId: (res && res.data && res.data.eventId) || '',
        }
      } else {
        this.curConfig = ''
        this.mopts = {
          moduleId: '',
          eventId: '',
        }
      }
    },
    dashboardSelected() {},
    mallSelected(item) {
      this.curMall = this.projectMalls.find(x => x.id == item)
      this.$store.commit('setMallId', item)
      this.getConfig()
    },
    ruleSelected() {},
    addMessage() {
      this.msgdrawer = true
    },
    editMessage() {
      this.msgdrawer = true
    },
    changeMode(item, type) {
      if (this.checkMode(item, type)) {
        // 校验格式
        if (!commJS.formatCheck(type, item)) {
          this.$message.error('格式错误！')
          return
        }
        this.planModels[type + 'Modes'].push(item)
        this[type + 'modeval'] = ''
      }
    },
    checkMode(val, type) {
      if (!val) return false
      if (val && this.planModels[type + 'Modes'].includes(val)) {
        this.$message.error('不能重复添加！')
        return false
      }
      return true
    },
    delMode(idx, type) {
      this.planModels[type + 'Modes'].splice(idx, 1)
    },
    changeDate(item) {
      if (item === 'long') {
        this.planModels.end = null
      }
    },

    exportParam() {
      // 是否有订阅渠道
      if (!(this.curConfig && this.curConfig.length > 0)) {
        this.$message.error('预警渠道未配置！')
        return
      }
      let accountGroups = []
      if (this.planModels.telModes.length > 0) {
        const list = {
          accountType: 'Mobile',
          accounts: this.planModels.telModes,
        }
        accountGroups.push(list)
      }
      if (this.planModels.emailModes.length > 0) {
        const list = {
          accountType: 'Email',
          accounts: this.planModels.emailModes,
        }
        accountGroups.push(list)
      }
      if (this.planModels.weChatModes.length > 0) {
        const list = {
          accountType: 'WeChat',
          accounts: this.planModels.weChatModes,
        }
        accountGroups.push(list)
      }
      let param = {
        name: this.planModels.name,
        appID: this.planModels.appID,
        channelMallID: this.planModels.channelMallID,
        mallID: this.planModels.mallID,
        eventType: this.planModels.eventType,
        rule: this.planModels.rule,
        start: this.planModels.start,
        end: this.planModels.end,
        accountGroups,
      }
      if (this.planModels.id) {
        param.id = this.planModels.id
      }
      if (this.planModels.planID) {
        param.planID = this.planModels.planID
      }

      let isok = true
      if (isok && !param.name) {
        this.$message.error('预警名称不能为空！')
        isok = false
      }
      if (isok && !param.eventType) {
        this.$message.error('事件类型不能为空！')
        isok = false
      }
      if (isok && !param.appID) {
        this.$message.error('开发者APP不能为空！')
        isok = false
      }
      if (isok && param.rule.value !== 0 && !param.rule.value) {
        this.$message.error('预警规则不能为空！')
        isok = false
      }
      if (isok && param.accountGroups.length == 0) {
        this.$message.error('预警对象不能为空！')
        isok = false
      }
      if (
        isok &&
        ((this.planModels.dateradio == 'short' && (!this.planModels.start || !this.planModels.end)) ||
          (this.planModels.dateradio == 'long' && !this.planModels.start))
      ) {
        this.$message.error('有效期不能为空！')
        isok = false
      }
      return isok ? param : null
    },
  },
  mounted() {},
}
</script>

<style lang="scss" scoped>
.subscribePlan {
  .item {
    display: flex;
    margin-bottom: 15px;
    > label {
      flex-shrink: 0;
      width: 100px;
      line-height: 32px;
      text-align: right;
      i {
        color: red;
        margin-right: 3px;
      }
    }
    .label-r {
      display: flex;
      align-items: center;
      .el-input {
        width: 350px;
      }
      .el-select {
        width: 350px;
        .is-disabled {
          .el-input__inner {
            color: #e4e7ed;
          }
        }
      }
      .plan-modes {
        display: flex;
        align-items: center;
        flex-wrap: wrap;
        .plan-modes-item {
          align-items: center;
          justify-content: center;
          min-width: 90px;
          border-radius: 20px;
          background: #e9f3ff;
          border: 1px solid #cdd6e1;
          font-size: 14px;
          color: #666;
          position: relative;
          margin-right: 5px;
          margin-bottom: 5px;
          padding: 0 8px;
          overflow: hidden;
          text-overflow: ellipsis;
          white-space: nowrap;
          cursor: pointer;
          text-align: center;
          line-height: 32px;
          .plan-modes-item-del {
            display: none;
            position: absolute;
            top: 0;
            left: 0;
            width: 100%;
            height: 100%;
            border-radius: 30px;
            background: #929daa;
            border: 1px solid #929daa;
            color: #fff;
          }
          &:hover {
            span {
              display: block;
            }
          }
        }
      }
      .plan-modes {
        margin-bottom: 10px;
      }
      .mode-input {
        margin-bottom: 10px;
        .el-tooltip {
          font-size: 14px;
          margin-left: 5px;
        }
      }
      .trigger {
        display: flex;
        > .el-select {
          flex-shrink: 0;
          width: 100px;
          margin-right: 10px;
        }
      }
      .editconfig {
        line-height: 32px;
        margin-left: 8px;
        i {
          color: #1676cd;
          margin-left: 10px;
          cursor: pointer;
        }
      }
      &.label-r-rule {
        .el-select {
          width: 182px;
          margin: 0 10px;
        }
        .el-input {
          width: 80px;
          margin-right: 10px;
        }
      }
      .validity {
        li {
          display: flex;
          align-items: center;
          height: 32px;
          line-height: 32px;
          ::v-deep .el-date-editor {
            width: 120px;
            > .el-input__inner {
              padding: 0 10px;
            }
            .el-input__prefix,
            .el-input__suffix {
              display: none;
            }
          }
          .rule-tip {
            margin: 0 5px;
          }
        }
      }
      ::v-deep .el-radio {
        .el-radio__label {
          color: #606266;
        }
      }
    }
  }
}
</style>
<style lang="scss">
.subscribeDrawer {
  height: 100%;
  .el-drawer__header {
    margin-bottom: 10px;
  }
  .el-drawer__body {
    height: calc(100% - 60px);
    flex: inherit;
  }
}
.subscribeMsg {
  height: calc(100% - 10px);
  .page-op-btn {
    text-align: right;
    padding: 0 !important;
    .el-button {
      width: 80px;
      border-radius: 20px;
    }
  }
  .mg-box {
    height: 100%;
    min-height: 100%;
    padding: 0;
    margin: 0;
    .mg-tit-bar {
      display: none;
    }
  }
  .mg-b-20 {
    margin-bottom: 20px;
  }
}
.mp-tpl-dialog {
  .el-dialog {
    .el-dialog__body {
      padding-left: 20px;
      padding-right: 20px;
      margin-bottom: 15px;
    }
  }
}
</style>
