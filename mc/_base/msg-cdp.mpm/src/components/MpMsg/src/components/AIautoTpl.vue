<template>
  <div>
    <div v-if="isShowMsgEditTpl">
      <el-dialog
        title="AI外呼消息 模板配置"
        :visible.sync="isShowMsgEditTpl"
        append-to-body
        width="800px"
        top="50px"
        class="mp-tpl-dialog mp-msg-dialog no_footer"
        :close-on-click-modal="false"
        :before-close="closeDialogHandle"
      >
        <template v-if="isShowMsgEditTpl">
          <p slot="title" class="dialog-sub-title">
            <span class="el-dialog__title">AI外呼消息 模板配置</span>
          </p>
          <el-form
            ref="formRef"
            :model="formData"
            :rules="formRules"
            label-width="100px"
            size="small"
            class="mp-msg-form inner_form"
          >
            <el-row class="mg-b-40">
              <div class="">
                <el-card class="box-card">
                  <div class="drag-container ai_drag">
                    <div class="box-card-title">
                      <span>外呼模板配置</span>
                    </div>
                    <el-form-item label="模板标题" prop="name">
                      <el-input
                        v-model="formData.name"
                        placeholder="请输入模板标题"
                        maxlength="15"
                        show-word-limit
                        class="wd-450"
                      />
                    </el-form-item>
                    <el-form-item label="话术模板选择" prop="contextId">
                      <el-button type="primary" size="small" icon="el-icon-plus" plain @click="isShowAppletDialog = true;dialogTemplate = 1">添加话术模板</el-button>
                      <el-table
                        class="el-msg-table"
                        :data="talkTempList"
                        stripe
                        size="mini"
                        v-if="talkTempList.length"
                      >
                        <el-table-column prop="id" label="模板ID"></el-table-column>
                        <el-table-column prop="name" label="模板名称"></el-table-column>
                        <el-table-column prop="" label="操作">
                          <template slot-scope="{ $index }">
                            <el-button type="text" size="small" @click="removeTalkTpl($index)">移除</el-button>
                          </template>
                        </el-table-column>
                      </el-table>
                    </el-form-item>
                    <el-form-item label="外呼呼叫号码选择" prop="lineId">
                      <el-cascader
                        v-model="hotlines"
                        :options="hotlineOptions"
                        placeholder="选择呼叫线路/呼叫客户显示的号码"
                        @change="changeHotlines"
                        clearable
                        class="wd-300">
                      </el-cascader>
                    </el-form-item>
                    <el-form-item label="是否短信通知" prop="sendSmsStatus" class="inline-item">
                      <el-switch v-model="formData.sendSmsStatus" :active-value="1" :inactive-value="0"></el-switch>
                    </el-form-item>
                    <template v-if="formData.sendSmsStatus === 1">
                      <el-form-item label="接通挂机后短信通知" prop="" class="inline-item" label-width="140px" style="margin-top: -15px;">
                        <el-radio-group v-model="formData.sendSmsRuleConfig[0].isOpen">
                          <el-radio :label="1">开启</el-radio>
                          <el-radio :label="0">关闭</el-radio>
                        </el-radio-group>
                      </el-form-item>
                      <el-form-item label="" :prop="'sendSmsRuleConfig.0.templateConfig'" label-width="0px" style="margin-top: -15px;" v-if="formData.sendSmsRuleConfig[0].isOpen === 1">
                        <el-button type="primary" size="small" icon="el-icon-plus" plain @click="isShowAppletDialog = true;dialogTemplate = 2">添加短信模板</el-button>
                        <el-table
                          class="el-msg-table"
                          :data="formData.sendSmsRuleConfig[0].templateConfig"
                          stripe
                          size="mini"
                          v-if="formData.sendSmsRuleConfig[0].templateConfig.length"
                        >
                          <el-table-column prop="id" label="模板ID"></el-table-column>
                          <el-table-column prop="name" label="模板名称"></el-table-column>
                          <el-table-column prop="content" label="模板正文"></el-table-column>
                          <el-table-column prop="" label="操作">
                            <template slot-scope="{ $index }">
                              <el-button type="text" size="small" @click="removeMmsTpl($index, 0)">移除</el-button>
                            </template>
                          </el-table-column>
                        </el-table>
                      </el-form-item>
                      <el-form-item label="未接通短信通知" prop="" class="inline-item" label-width="116px">
                        <el-radio-group v-model="formData.sendSmsRuleConfig[1].isOpen">
                          <el-radio :label="1">开启</el-radio>
                          <el-radio :label="0">关闭</el-radio>
                        </el-radio-group>
                      </el-form-item>
                      <el-form-item label="" :prop="'sendSmsRuleConfig.1.templateConfig'" label-width="0px" style="margin-top: -15px;" v-if="formData.sendSmsRuleConfig[1].isOpen === 1">
                        <el-button type="primary" size="small" icon="el-icon-plus" plain @click="isShowAppletDialog = true;dialogTemplate = 3">添加短信模板</el-button>
                        <el-table
                          class="el-msg-table"
                          :data="formData.sendSmsRuleConfig[1].templateConfig"
                          stripe
                          size="mini"
                          v-if="formData.sendSmsRuleConfig[1].templateConfig.length"
                        >
                          <el-table-column prop="id" label="模板ID"></el-table-column>
                          <el-table-column prop="name" label="模板名称"></el-table-column>
                          <el-table-column prop="content" label="模板正文"></el-table-column>
                          <el-table-column prop="" label="操作">
                            <template slot-scope="{ $index }">
                              <el-button type="text" size="small" @click="removeMmsTpl($index, 1)">移除</el-button>
                            </template>
                          </el-table-column>
                        </el-table>
                      </el-form-item>
                    </template>
                    
                    <div class="box-card-title">
                      <span>外呼策略配置</span>
                    </div>
                    <el-form-item label="是否开启防骚扰" prop="isCallIntercept" class="inline-item" label-width="110px">
                      <el-switch v-model="formData.isCallIntercept" :active-value="true" :inactive-value="false"></el-switch>
                    </el-form-item>
                    <el-form-item label="" prop="callInterceptConfig" class="inline-item" label-width="0px" style="margin-top: -15px;" v-if="formData.isCallIntercept">
                      <p>
                        <el-checkbox v-model="formData.callInterceptConfig[0].isOpen">呼叫上限</el-checkbox>&nbsp;&nbsp;同一用户
                        <el-input-number v-model="formData.callInterceptConfig[0].days" :controls="false" :min="0" :max="60" style="width: 80px" placeholder="1 ~ 60"></el-input-number>天内，最多呼叫
                        <el-input-number v-model="formData.callInterceptConfig[0].maxNum" :controls="false" :min="0" :max="9" style="width: 80px" placeholder="1 ~ 9"></el-input-number>次外呼消息
                      </p>
                      <p>
                        <el-checkbox v-model="formData.callInterceptConfig[1].isOpen">接听上限</el-checkbox>&nbsp;&nbsp;同一用户
                        <el-input-number v-model="formData.callInterceptConfig[1].days" :controls="false" :min="0" :max="999" style="width: 80px" placeholder="1 ~ 60"></el-input-number>天内，最多接听
                        <el-input-number v-model="formData.callInterceptConfig[1].maxNum" :controls="false" :min="0" :max="999" style="width: 80px" placeholder="1 ~ 9"></el-input-number>次外呼消息
                      </p>
                    </el-form-item>
                    <el-form-item label="是否过滤黑名单" prop="isOpenBlackFilter" class="inline-item" label-width="110px">
                      <el-switch v-model="formData.isOpenBlackFilter" :active-value="true" :inactive-value="false"></el-switch>
                    </el-form-item>
                    <el-form-item label="" prop="blackGroupConfig" class="inline-item" label-width="0px" style="margin-top: -15px;" v-if="formData.isOpenBlackFilter">
                      <el-select v-model="formData.blackGroupConfig" placeholder="选择黑名单分类" class="wd-300" clearable @change="changeBlack">
                        <el-option
                          v-for="item in blackListOptions"
                          :key="item.id"
                          :label="item.name"
                          :value="item.id"
                        >
                        </el-option>
                      </el-select>
                    </el-form-item>
                    <el-form-item label="是否自动重拨" prop="isRedial" class="inline-item" label-width="100px">
                      <el-switch v-model="formData.isRedial" :active-value="true" :inactive-value="false"></el-switch>
                    </el-form-item>
                    <template v-if="formData.isRedial">
                      <el-form-item label="重拨策略" prop="redialInterval" label-width="100px" style="margin-top: -15px;">
                        每
                        <el-input-number v-model="formData.redialInterval" :controls="false" :min="0" :max="999" style="width: 80px"></el-input-number>分钟重拨一次，最多重拨
                        <el-input-number v-model="formData.redialTimes" :controls="false" :min="0" :max="999" style="width: 80px"></el-input-number>次
                      </el-form-item>
                      <el-form-item label="重拨条件" prop="" class="inline-item" label-width="70px" style="margin-top: -10px;">
                        <el-radio-group v-model="redialReasonType">
                          <el-radio :label="0">全部条件</el-radio>
                          <el-radio :label="1">指定条件重拨</el-radio>
                        </el-radio-group>
                      </el-form-item>
                      <el-form-item label="" prop="redialReason" label-width="0px" style="margin-top: -15px;" v-if="redialReasonType === 1">
                        <el-select v-model="redialReason" placeholder="选择" class="wd-300" clearable multiple>
                          <el-option
                            v-for="(item, index) in redialReasonOptions"
                            :key="index"
                            :label="item.label"
                            :value="item.value"
                          >
                          </el-option>
                        </el-select>
                      </el-form-item>
                    </template>
                  </div>
                </el-card>
              </div>
            </el-row>
          </el-form>
          <div class="dialog-footer_custom">
            <el-button @click="closeDialogHandle">取消</el-button>
            <el-button type="primary" @click="confirmHandle">确 定</el-button>
          </div>
        </template>
      </el-dialog>
    </div>
    <div v-if="isShowAppletDialog">
      <el-dialog
        append-to-body
        title="AI外呼消息 模板选择与配置"
        :visible.sync="isShowAppletDialog"
        width="1000px"
        top="50px"
        class="mp-tpl-dialog"
        :close-on-click-modal="false"
        :before-close="beforeClose"
      >
        <template v-if="dialogTemplate === 1">
          <div class="inline-item-bet">
            <div>我的话术模板库  <el-button type="primary" size="small" plain icon="el-icon-refresh" @click="getBaseMsg(2)">刷新</el-button>
            </div>
            <el-button type="primary" size="small" @click="goAddTemp()">去添加话术模板</el-button>
          </div>
          <div class="inline-item-bet">
            <div></div>
            <el-input placeholder="请输入模板名称搜索" v-model="talkTempData.searchText" @change="searchTempTable($event, 'talkTempData.talkTempList')" style="width: 300px">
              <el-button slot="append" icon="el-icon-search"></el-button>
            </el-input>
          </div>
          <el-table
            class="el-msg-table"
            :data="talkTempData.talkTempList"
            stripe
            size="mini"
            v-loading="refreshLoading"
            max-height="600"
          >
            <el-table-column prop="id" label="模板ID"></el-table-column>
            <el-table-column prop="name" label="模板名称"></el-table-column>
            <el-table-column prop="" label="操作">
              <template slot-scope="{ row }">
                <el-button type="text" size="small" @click="chooseTalkTpl(row)">选择</el-button>
              </template>
            </el-table-column>
          </el-table>
          <span slot="footer" class="dialog-footer"></span>
        </template>
        <template v-if="dialogTemplate === 2">
          <div class="inline-item-bet">
            <div>我的短信模板库  <el-button type="primary" size="small" plain icon="el-icon-refresh" @click="getBaseMsg(3)">刷新</el-button>
            </div>
            <el-button type="primary" size="small" @click="goAddTemp()">去添加短信模板</el-button>
          </div>
          <div class="inline-item-bet">
            <div></div>
            <div>
              <el-select v-model="mmsTempData.searchType" placeholder="请选择状态" clearable @change="searchTempTable($event, 'mmsTempData.mmsTempList')">
                <el-option v-for="item in statusOptions"
                  :key="item.value"
                  :label="item.label"
                  :value="item.value">
                </el-option>
              </el-select>
              <el-input placeholder="请输入模板名称搜索" v-model="mmsTempData.searchText" @change="searchTempTable($event, 'mmsTempData.mmsTempList')" style="width: 300px">
                <el-button slot="append" icon="el-icon-search"></el-button>
              </el-input>
            </div>
          </div>
          <el-table
            class="el-msg-table"
            :data="mmsTempData.mmsTempList"
            stripe
            size="mini"
            v-loading="refreshLoading"
            max-height="600"
          >
            <el-table-column prop="id" label="模板ID"></el-table-column>
            <el-table-column prop="name" label="模板名称"></el-table-column>
            <el-table-column prop="content" label="模板正文"></el-table-column>
            <el-table-column prop="checkStatus" label="状态">
              <template slot-scope="{ row }">
                <span>{{ statusOptionsText[row.checkStatus] }}</span>
              </template>
            </el-table-column>
            <el-table-column prop="" label="操作">
              <template slot-scope="{ row }">
                <el-button type="text" size="small" @click="chooseMmsTpl(row, 0)">选择</el-button>
              </template>
            </el-table-column>
          </el-table>
          <span slot="footer" class="dialog-footer"></span>
        </template>
        <template v-if="dialogTemplate === 3">
          <div class="inline-item-bet">
            <div>我的短信模板库  <el-button type="primary" size="small" plain icon="el-icon-refresh" @click="getBaseMsg(3)">刷新</el-button>
            </div>
            <el-button type="primary" size="small" @click="goAddTemp()">去添加短信模板</el-button>
          </div>
          <div class="inline-item-bet">
            <div></div>
            <div>
              <el-select v-model="mmsTempData.searchType" placeholder="请选择状态" clearable @change="searchTempTable($event, 'mmsTempData.mmsTempList')">
                <el-option v-for="item in statusOptions"
                  :key="item.value"
                  :label="item.label"
                  :value="item.value">
                </el-option>
              </el-select>
              <el-input placeholder="请输入模板名称搜索" v-model="mmsTempData.searchText" @change="searchTempTable($event, 'mmsTempData.mmsTempList')" style="width: 300px">
                <el-button slot="append" icon="el-icon-search"></el-button>
              </el-input>
            </div>
          </div>
          <el-table
            class="el-msg-table"
            :data="mmsTempData.mmsTempList"
            stripe
            size="mini"
            v-loading="refreshLoading"
            max-height="600"
          >
            <el-table-column prop="id" label="模板ID"></el-table-column>
            <el-table-column prop="name" label="模板名称"></el-table-column>
            <el-table-column prop="content" label="模板正文"></el-table-column>
            <el-table-column prop="checkStatus" label="状态">
              <template slot-scope="{ row }">
                <span>{{ statusOptionsText[row.checkStatus] }}</span>
              </template>
            </el-table-column>
            <el-table-column prop="" label="操作">
              <template slot-scope="{ row }">
                <el-button type="text" size="small" @click="chooseMmsTpl(row, 1)">选择</el-button>
              </template>
            </el-table-column>
          </el-table>
          <span slot="footer" class="dialog-footer"></span>
        </template>
      </el-dialog>
    </div>
  </div>
</template>
<script>
import { mapGetters } from "vuex";
import { inputTransText, labelTransKeyWords, getFieldsHandle } from "@/components/MpMsgShared/utils/message";
import System from "mp.sys";
import { getSysfunctionUrlByObj, GetShortUrl, getBizEventConfig, getBaseMsg } from "../api/message";

const originkeylist = [
  {
    label: "模板标题",
    value: ""
  },
  {
    label: "模板内容",
    enteredlength: 0,
    value: ""
  }
];
const sysOption = [
  { value: 0, text: "无", show: false },
  { value: 1, text: "系统功能页面选择", show: true },
  { value: 2, text: "自定义地址输入（仅限场内域名页面）", show: true },
  { value: 3, text: "小程序跳转", show: false }
];
export default {
  props: {
    iscross: {
      type: Boolean,
      default: false
    },
    appletoptions: {
      type: Array,
      default: () => []
    },
    eventargs: {
      type: Array,
      default: () => []
    },
    baseargs: {
      type: Array,
      default: () => []
    },
    mallID: {
      type: String | Number,
      default: ""
    },
    isAioutcallChannel: {
      type: Boolean,
      default: false
    },
    channelId: {
      type: String | Number,
      default: ""
    },
  },
  components: { System },
  computed: {
    ...mapGetters(["mallId"])
  },
  data() {
    return {
      sysOption: [],
      showDefaultOption: { isShow: true, text: "默认详情" },
      isShowMsgEditTpl: false,
      h5form: {
        CmsType: ""
      },
      h5rules: {
        CmsType: [{ required: true, trigger: "change", message: "请选择跳转地址" }]
      },
      appletform: {
        CmsType: "",
        wxMiniAppId: ""
      },
      appletrules: {
        wxMiniAppId: [{ required: true, trigger: "change", message: "请选择小程序" }],
        CmsType: [{ required: true, trigger: "change", message: "请选择跳转地址" }]
      },
      subform: {
        keylist: _.cloneDeep(originkeylist)
      },
      subrules: {
        "keylist.0.value": [
          { required: true, trigger: "change", message: "请输入模板标题" },
          { max: 15, message: "模板标题不能超过15个字符", trigger: "blur" }
        ]
      },
      //光标位置
      cursorindex: 0,
      enteredlength: 0,
      channelindex: "",
      templateConfigsindex: "",
      //哪个关键字
      keyindex: 0,
      businessfield: [],
      basefield: [],
      isShowH5Dialog: false,
      isShowAppletDialog: false,
      fields: {},
      labels: {},
      redirectUrl: "",
      labelfields: {},
      resIDList: ["0"],
      resList: [],
      dataitem: "",
      formData: {
        "name": "",
        "templateId": "",
        "templateName": "",
        "userName": "",
        "version": null,
        "contextId": '',
        "contextName": '',
        "description": "",
        "lineId": '',
        "displayNumbers": [],
        "sendSmsStatus": 0,
        "sendSmsRuleConfig": [{
            "isOpen": 0,
            "templateConfig": [],
            "type": 1,
            "callStatus": 1
          },
          {
            "isOpen": 0,
            "templateConfig": [],
            "type": 1,
            "callStatus": 2
          }
        ],
        "isCallIntercept": false,
        "isOpenBlackFilter": false,
        "isRedial": false,
        "blackGroupConfig": null,
        "callInterceptConfig": [
          {
            callInterceptType: 1,
            days: 0,
            isOpen: false,
            maxNum: 0
          },{
            callInterceptType: 2,
            days: 0,
            isOpen: false,
            maxNum: 0
          }
        ],
        "dialTimeStyle": 1,
        "redialInterval": 0,
        "redialReason": "",
        "redialTimes": 0,
      },
      formRules: {
        name: [
          { required: true, trigger: "blur", message: "请输入模板标题" }
        ],
        contextId: [
          { required: true, trigger: "change", message: "请添加话术模板" }
        ],
        lineId: [
          { required: true, trigger: "change", message: "请选择呼叫线路/呼叫客户显示的号码" }
        ],
        'sendSmsRuleConfig.0.templateConfig': [
          { validator: (rule, value, callback) => {
            if(this.formData.sendSmsRuleConfig[0].isOpen === 1 && !this.formData.sendSmsRuleConfig[0].templateConfig.length) {
              callback(new Error('请添加短信模板'))
            }
            callback()
          } }
        ],
        'sendSmsRuleConfig.1.templateConfig': [
          { validator: (rule, value, callback) => {
            if(this.formData.sendSmsRuleConfig[1].isOpen === 1 && !this.formData.sendSmsRuleConfig[1].templateConfig.length) {
              callback(new Error('请添加短信模板'))
            }
            callback()
          } }
        ],
        callInterceptConfig: [
          { validator: (rule, value, callback) => {
            if(!this.formData.isCallIntercept) {
              callback()
            }
            const callInterceptConfig = this.formData.callInterceptConfig
            if(callInterceptConfig[0].isOpen) {
              if(callInterceptConfig[0].days <= 0 || callInterceptConfig[0].maxNum <= 0) {
                callback(new Error('请添加外呼拦截配置'))
              }
            }
            if(callInterceptConfig[1].isOpen) {
              if(callInterceptConfig[1].days <= 0 || callInterceptConfig[1].maxNum <= 0) {
                callback(new Error('请添加外呼拦截配置'))
              }
            }
            if(!callInterceptConfig[0].isOpen && !callInterceptConfig[1].isOpen) {
              callback(new Error('请添加外呼拦截配置'))
            }
            callback()
          } }
        ],
        blackGroupConfig: [
          { validator: (rule, value, callback) => {
            if(!this.formData.isOpenBlackFilter) {
              callback()
            }
            if(!value) {
              callback(new Error('请选择黑名单分类'))
            }
            callback()
          } }
        ],
        redialInterval: [
          { validator: (rule, value, callback) => {
            if(!this.formData.isRedial) {
              callback()
            }
            if(!value || !this.formData.redialTimes) {
              callback(new Error('请配置重拨策略'))
            }
            callback()
          } }
        ],
        redialReason: [
          { validator: (rule, value, callback) => {
            if(!this.formData.isRedial && !this.redialReasonType === 1) {
              callback()
            }
            if(!this.redialReason.length) {
              callback(new Error('请选择重拨条件'))
            }
            callback()
          } }
        ],
      },
      hotnumberOptions: [],
      hotlineOptions: [],
      talkTempData: {
        searchType: '',
        searchText: '',
        talkTempList: [],
        talkTempListOrigin: [],
      },
      talkTempList: [],
      hotlines: [],
      dialogTemplate: '',
      mmsTempData: {
        searchType: '',
        searchText: '',
        mmsTempList: [],
        mmsTempListOrigin: [],
      },
      statusOptions: [
        { value: 1, label: '通过' },
        { value: 2, label: '审核中' },
        { value: 3, label: '失败' },
      ],
      statusOptionsText: {
        1: '通过',
        2: '审核中',
        3: '失败'
      },
      blackListOptions: [],
      redialReasonType: 0,
      redialReason: [],
      redialReasonOptions: [
        { value: 'NeedRedial', label: '意向标签-需重拨' },
        { value: 'Closed', label: '关机' },
        { value: 'Busy', label: '占线' },
        { value: 'Missed', label: '未接/无人接听' },
        { value: 'Stopped', label: '停机' },
        { value: 'Unavailabe', label: '无法接通' },
        { value: 'Dead', label: '空号' },
        { value: 'ConcurrentCallLoss', label: '并发呼损' },
        { value: 'NoAvailableLine', label: '无可用线路' },
        { value: 'Reject', label: '拒接' },
        { value: 'CallLimit', label: '呼叫受限' },
        { value: 'CallerArrears', label: '主叫欠费' },
        { value: 'OutboundFail', label: '外呼失败' },
        { value: 'Intercepted', label: '呼出拦截' },
      ],
      blackGroupConfig: [],
      hasBaseMsg: false,
      refreshLoading: false,
    };
  },
  created() {
    // this.getBaseMsg()
  },
  watch: {
    isAioutcallChannel: {
      handler(val) {
        if(val && !this.hasBaseMsg) {
          this.getBaseMsg()
        }
      },
      immediate: true
    }
  },
  mounted() {},
  methods: {
    searchTempTable(val, propList) {
      const [prop1, prop2] = propList.split('.')
      this[prop1][prop2] = this[prop1][prop2 + 'Origin'].filter(f => {
        let flag1 = true, flag2 = true
        if(this[prop1].searchText) {
          flag1 = f.name.toLowerCase().includes(this[prop1].searchText.toLowerCase())
        }
        if(this[prop1].searchType) {
          flag2 = f.checkStatus == this[prop1].searchType
        }
        return flag1 && flag2
      })
    },
    goAddTemp() {
      window.open('https://yanxi-aicall.jd.com/')
    },
    changeBlack(val) {
      if(!val) return
      const { id, type } = this.blackListOptions.find(f => f.id === val)
      this.blackGroupConfig = [{ id, type }]
    },
    async getBaseMsg(refreshType) {
      this.refreshLoading = true
      if(refreshType === 1 || !refreshType) {
        const lines = await getBaseMsg({type: 1, mallId: this.mallID, channelId: 12})
        if(lines.m === 1 && lines.d) {
          const list = JSON.parse(lines.d.dataMap)?.telLineModule?.telLineList || []
          this.hotlineOptions = list.map(m => {
            const obj = {
              label: m.lineName,
              value: m.lineId,
              children: m.displayNumbers.map(f => ({value: f, label: f}))
            }
            return obj
          })
        }
      }
      if(refreshType === 2 || !refreshType) {
        const talktpls = await getBaseMsg({type: 2, mallId: this.mallID, channelId: 12})
        if(talktpls.m === 1 && talktpls.d) {
          const list = JSON.parse(talktpls.d.dataMap)?.contextModule?.contextList || []
          this.talkTempData.talkTempList = list
          this.talkTempData.talkTempListOrigin = JSON.parse(JSON.stringify(list))
        }
      }
      if(refreshType === 3 || !refreshType) {
        const mmstpls = await getBaseMsg({type: 3, mallId: this.mallID, channelId: 12})
        if(mmstpls.m === 1 && mmstpls.d) {
          const list = JSON.parse(mmstpls.d.dataMap)?.smsTemplateModule?.smsTemplateList || []
          this.mmsTempData.mmsTempList = list
          this.mmsTempData.mmsTempListOrigin = JSON.parse(JSON.stringify(list))
        }
      }
      if(refreshType === 4 || !refreshType) {
        const blacklist = await getBaseMsg({type: 4, mallId: this.mallID, channelId: 12})
        if(blacklist.m === 1 && blacklist.d) {
          const list = JSON.parse(blacklist.d.dataMap)?.blackGroupModule?.blackGroupList || []
          this.blackListOptions = list
        }
      }
      this.hasBaseMsg = true
      this.refreshLoading = false
    },
    chooseTalkTpl(row) {
      this.removeTalkTpl(0)
      this.talkTempList[0] = row
      this.formData.contextId = row.id
      this.formData.contextName = row.name
      this.$refs.formRef.clearValidate('contextId')
      this.beforeClose()
    },
    chooseMmsTpl(row, i) {
      this.formData.sendSmsRuleConfig[i].templateConfig = []
      this.formData.sendSmsRuleConfig[i].templateConfig[0] = row
      this.$refs.formRef.clearValidate(`sendSmsRuleConfig.${i}.templateConfig`)
      this.beforeClose()
    },
    beforeClose() {
      this.talkTempData.searchText = ''
      this.mmsTempData.searchText = ''
      this.talkTempData.talkTempList = this.talkTempData.talkTempListOrigin
      this.mmsTempData.mmsTempList = this.mmsTempData.mmsTempListOrigin
      this.isShowAppletDialog = false
    },
    removeMmsTpl(index, i) {
      this.formData.sendSmsRuleConfig[i].templateConfig.splice(index, 1)
    },
    removeTalkTpl(index) {
      this.talkTempList.splice(index, 1)
      this.formData.contextId = ''
      this.formData.contextName = ''
    },
    changeHotlines(val) {
      if(val?.length) {
        const [lineId, displayNumbers] = val
        this.formData.lineId = lineId
        this.formData.displayNumbers = [displayNumbers]
      }else {
        this.formData.lineId = ''
        this.formData.displayNumbers = []
      }
    },
    inputTransText,
    //添加H5
    addH5Handle() {
      this.isShowH5Dialog = true;
    },
    cancelH5Handle() {
      this.isShowH5Dialog = false;
      this.$nextTick(() => {
        this.isShowMsgEditTpl = true;
      });
    },
    confirmH5Handle() {
      let { mallId: MallId, mallID } = this;
      MallId = mallID ? mallID : MallId;
      this.$refs.h5form.validate((valid, error) => {
        this.$refs.editSys.getRefForm().validate((svalid, error) => {
          if (!svalid || !valid) {
            return false;
          }
          let data = this.$refs.editSys.getData(),
            that = this;
          let { CmsType } = data;

          if (CmsType == -1) {
            this.insertShortUrlHandle(that.redirectUrl);
            this.h5form.CmsType = "";
            this.isShowH5Dialog = false;
            return;
          }
          data = { ...data, MallID: MallId };
          getSysfunctionUrlByObj(data).then(async res => {
            let { Url: OrignUrl, CmsType } = res.data || {};
            let shortdata = { MallId, OrignUrl, Type: 1 };
            let result = await GetShortUrl(shortdata);
            let { LiteAppUrl, SchemaUrl } = result.d || {};

            that.redirectUrl = LiteAppUrl;
            this.insertShortUrlHandle(LiteAppUrl);

            that.h5form.CmsType = "";
            that.isShowH5Dialog = false;
          });
        });
      });
    },
    insertShortUrlHandle(shorturl = "") {
      let { cursorindex } = this;
      let keyindex = 1;

      let { keylist } = this.subform;

      let value = keylist[keyindex].value;

      let newvalue1 = value.substr(0, cursorindex) + shorturl;
      let newvalue2 = value.substr(cursorindex);
      let newvalue = newvalue1 + newvalue2;

      keylist[keyindex].value = newvalue;

      this.cursorindex = newvalue1.length;

      this.transHandle(newvalue);

      this.subform = { keylist };
      this.$refs[`keyinput${keyindex}`][0].focus();
    },
    addAppletHandle() {
      this.isShowAppletDialog = true;
    },
    cancelAppletHandle() {
      this.isShowAppletDialog = false;
    },
    confirmAppletHandle() {
      let { mallId: MallId, mallID } = this;
      MallId = mallID ? mallID : MallId;
      this.$refs.appletform.validate((valid, error) => {
        this.$refs.appleteditSys.getRefForm().validate((svalid, error) => {
          if (!svalid || !valid) {
            return false;
          }
          let data = this.$refs.appleteditSys.getData(),
            that = this;
          let { CmsType } = data;

          if (CmsType == -1) {
            this.insertShortUrlHandle(that.redirectUrl);
            this.appletform.CmsType = "";
            this.isShowAppletDialog = false;
            return;
          }
          data = { ...data, MallID: MallId };
          getSysfunctionUrlByObj(data).then(async res => {
            let { Url: OrignUrl } = res.data || {};
            let shortdata = { MallId, OrignUrl, Type: 2, AppId: this.appletform.wxMiniAppId };
            let result = await GetShortUrl(shortdata);
            let { LiteAppUrl, SchemaUrl } = result.d || {};
            that.redirectUrl = LiteAppUrl;
            this.insertShortUrlHandle(LiteAppUrl);
            that.appletform.CmsType = "";
            that.appletform.wxMiniAppId = "";
            that.isShowAppletDialog = false;
          });
        });
      });
    },
    typeAppletHandle(CmsType) {
      this.appletform.CmsType = CmsType;
      this.$refs.appletform.clearValidate("CmsType");
    },
    typeH5Handle(CmsType) {
      this.h5form.CmsType = CmsType;
      this.$refs.h5form.clearValidate("CmsType");
    },
    getFields() {
      let { eventargs, baseargs } = this;
      let {
        eventarr: businessfield,
        baseargs: basefield,
        fields,
        labels,
        labelfields
      } = getFieldsHandle(eventargs, baseargs);

      this.businessfield = businessfield;
      this.basefield = basefield;

      this.fields = fields;
      this.labels = labels;
      this.labelfields = labelfields;
    },
    getBizEventConfig(eventId, channelId) {
      let { mallId, mallID } = this;
      mallId = mallID ? mallID : mallId;
      getBizEventConfig({ eventId, channelId, mallId }).then(res => {
        let { m, d } = res;
        if (m == 1) {
          let { title = "", redirectUrl = "" } = d;
          if (title) {
            this.redirectUrl = redirectUrl;
            title = `默认(${title})`;
            this.sysOption = [{ value: -1, text: title, show: true }, ...sysOption];
          } else {
            this.sysOption = [...sysOption];
          }
        }
      });
    },
    initEnteredLength() {
      let { keyindex } = this;
      let { keylist } = this.subform;
      keylist.forEach(item => {
        var val = item.value.replace(/{{[^}{]*}}/gi, "");
        item.enteredlength = val.length;
      });
    },
    //关键字文本框失焦事件
    blurHandle($event, index) {
      // let { keylist } = this.subform;
      // let { keyindex } = this;
      // let value = keylist[keyindex].value || "";
      // let kincludes = keylist[keyindex].inclues;
      // let text = this.inputHasText(keylist[keyindex]);
      // if (text) {
      //   return;
      // }
      // let newshowtext = this.inputTransText(value);
      // keylist[keyindex].example = newshowtext;
      // this.subform = { keylist };
      // console.log($event, index, "blur");
    },
    //关键字文本框聚焦事件
    focusHandle($event, index) {
      this.keyindex = index;
      this.$nextTick(() => {
        $event.target.selectionStart = this.cursorindex;
        $event.target.selectionEnd = this.cursorindex;
      });
    },
    //关键字文本框输入事件
    inputHandle($event, index) {
      let { keyindex } = this;
      let { keylist } = this.subform;
      this.cursorindex = $event.length;

      this.transHandle($event);

      if (index == 1) {
        let val = $event.replace(/{{[^}{]*}}/gi, "");
        keylist[keyindex].enteredlength = val.length;
      }
    },
    //关键字文本框点击事件
    clickHandle($event, index) {
      this.cursorindex = $event.target.selectionStart;
      let { keylist } = this.subform;
    },
    //关键字文本选项判断是否能填充有些字段
    inputHasText(item) {
      let { value: newvalue, label, inclues } = item;
      let fields = this.businessfield.concat(this.basefield);
      let arr = newvalue.match(/{{[^}{]*}}/gi),
        inputarr = [];
      arr = arr ? arr : [];
      arr.forEach(item => {
        let name = item.match(/{{(.*)}}/)[1],
          field = fields.filter(item => item.text == name);
        inputarr.push(...field);
      });
      let textarr = inputarr.filter(item => !inclues.includes(item.ident));
      textarr.forEach(item => {
        let keyword = `{{${item.text}}}`;
        newvalue = newvalue.replace(new RegExp(keyword, "gi"), "");
      });
      let text = textarr.reduce((total, item) => (total ? total + "," + item.text : item.text), "");
      text &&
        this.$message({
          message: `关键字'${label}'不可以填充${text}`,
          type: "warning",
          offset: 350,
          duration: 3000,
          onClose: () => {
            item.value = newvalue;
          }
        });
      return text;
    },
    // //关键字文本选项转换成显示内容(业务字段转换成要显示的文案)
    // inputTransText(newvalue) {
    //   let { fields } = this;
    //   let arr = newvalue.match(/{{[^}{]*}}/gi);
    //   arr = arr ? arr : [];
    //   arr.forEach(item => {
    //     let name = item.match(/{{(.*)}}/)[1],
    //       val = fields[name] || "";
    //     newvalue = newvalue.replace(new RegExp(item, "gi"), val);
    //   });
    //   return newvalue;
    // },
    //关键字文本选项转换成大括号label显示内容(业务字段转换成label,比如'{{商品名称}}->{{ProductName}}')
    inputTransLabel(newvalue) {
      let { labels } = this;
      let arr = newvalue.match(/{{[^}{]*}}/gi);
      arr = arr ? arr : [];
      arr.forEach(item => {
        let name = item.match(/{{(.*)}}/)[1],
          label = labels[name] || "";
        newvalue = newvalue.replace(new RegExp(item, "gi"), `{{${label}}}`);
      });
      return newvalue;
    },
    //可选字段点击事件
    selectFieldHandle(item) {
      let { name } = item;

      let { keyindex, cursorindex } = this;

      let { keylist } = this.subform;

      let value = keylist[keyindex].value;

      let newvalue1 = value.substr(0, cursorindex) + `{{${name}}}`;
      let newvalue2 = value.substr(cursorindex);
      let newvalue = newvalue1 + newvalue2;

      keylist[keyindex].value = newvalue;

      this.cursorindex = newvalue1.length;

      this.transHandle(newvalue);

      this.subform = { keylist };
      this.$refs[`keyinput${keyindex}`][0].focus();
    },
    //文本框输入东西转换成左边显示的内容和提交给后台的内容，两个不一样
    transHandle(newvalue) {
      let { keyindex, fields } = this;
      let { keylist } = this.subform;

      let newshowtext = this.inputTransText(newvalue, fields);
      let newlabeltext = this.inputTransLabel(newvalue);

      keylist[keyindex].example = newshowtext;
      keylist[keyindex].labeltext = newlabeltext;
    },
    //确定按钮操作
    confirmHandle() {
      this.$refs.formRef.validate((val) => {
        if(val) {
          const _data = JSON.parse(JSON.stringify(this.formData))
          _data.smsTemplateName = []
          _data.sendSmsRuleConfig = []
          if(_data.sendSmsStatus === 1) {
            if(this.formData.sendSmsRuleConfig[0].isOpen === 1) {
              const { templateConfig, type, callStatus } = this.formData.sendSmsRuleConfig[0]
              _data.smsTemplateName.push(templateConfig[0].name)
              _data.sendSmsRuleConfig.push({
                templateConfig: templateConfig.map(m => ({id: m.id, smsTitle: m.name, smsContent: m.content})),
                type,
                callStatus,
              })
            }
            if(this.formData.sendSmsRuleConfig[1].isOpen === 1) {
              const { templateConfig, type, callStatus } = this.formData.sendSmsRuleConfig[1]
              _data.smsTemplateName.push(templateConfig[0].name)
              _data.sendSmsRuleConfig.push({
                templateConfig: templateConfig.map(m => ({id: m.id, smsTitle: m.name, smsContent: m.content})),
                type,
                callStatus,
              })
            }
          }
          
          if(_data.isRedial) {
            if(this.redialReasonType === 1) {
              _data.redialReason = this.redialReason.join('|')
            }else {
              _data.redialReason = this.redialReasonOptions.map(m => m.value).join('|')
            }
          }
          if(_data.isOpenBlackFilter) {
            _data.blackGroupConfig = this.blackGroupConfig
          }
          const dataMap = JSON.stringify(_data)
          let { keylist } = this.subform;
          let { fields, channelindex, templateConfigsindex, dataitem } = this;
          let [a, b] = keylist;
          let { redirectUrl, wxMiniAppId } = this.appletform;
          const { name, contextName, smsTemplateName } = _data
          let result = {
            ...dataitem,
            title: name,
            dataMap,
            redirectUrl,
            wxMiniAppId,
            channelindex,
            templateConfigsindex,
            keywords: `${contextName}##${smsTemplateName.join(',')}`
          };

          this.$emit("getInfo", result);
          this.subform = _.assign(this.subform, { keylist: originkeylist });
          this.closeDialogHandle()
        }
      })
      
    },
    show(isEditTem, { dataitem, channelindex, templateConfigsindex, eventId, channelId } = {}) {
      this.getFields();
      this.dataitem = _.cloneDeep(dataitem);
      let originlist = _.cloneDeep(originkeylist);
      if (isEditTem) {
        this.channelindex = channelindex;
        this.templateConfigsindex = templateConfigsindex;
        this.initTpl([...originlist], dataitem);
        this.initEnteredLength();
      } else {
        this.channelindex = "";
        this.templateConfigsindex = "";
        this.subform.keylist = [...originlist];
      }
      this.isShowMsgEditTpl = true;
      this.getBizEventConfig(eventId, channelId);
    },
    closeDialogHandle() {
      Object.assign(this.formData, this.$options.data().formData)
      this.talkTempList = []
      this.hotlines = null
      this.isShowMsgEditTpl = false;
      this.$emit('closeDialog')
    },
    //初始化单个模板内容
    initTpl(originkeylist, dataitem) {
      let { dataMap } = dataitem
      const _data = JSON.parse(dataMap)
      let sendSmsRuleConfig = [
        {
          "isOpen": 0,
          "templateConfig": [],
          "type": 1,
          "callStatus": 1
        },
        {
          "isOpen": 0,
          "templateConfig": [],
          "type": 1,
          "callStatus": 2
        }
      ]
      _data.sendSmsRuleConfig.forEach(f => {
        if(f.callStatus == '1') {
          const id = f.templateConfig[0].id
          sendSmsRuleConfig[0].templateConfig = [this.mmsTempData.mmsTempList.find(f => f.id === id)]
          sendSmsRuleConfig[0].isOpen = 1
        }
        if(f.callStatus == '2') {
          const id = f.templateConfig[0].id
          sendSmsRuleConfig[1].templateConfig = [this.mmsTempData.mmsTempList.find(f => f.id === id)]
          sendSmsRuleConfig[1].isOpen = 1
        }
      })
      _data.sendSmsRuleConfig = sendSmsRuleConfig
      Object.assign(this.formData, _data)
      if(_data.contextId) {
        this.talkTempList = [this.talkTempData.talkTempList.find(f => f.id === _data.contextId)]
      }
      if(_data.lineId && _data.displayNumbers?.length) {
        this.hotlines = [_data.lineId, _data.displayNumbers[0]]
      }
      if(_data.blackGroupConfig?.length) {
        this.blackGroupConfig = JSON.parse(JSON.stringify(_data.blackGroupConfig))
        this.formData.blackGroupConfig = this.blackGroupConfig[0].id
      }
      if(_data.redialReason?.length) {
        this.redialReason = _data.redialReason.split('|')
        this.redialReasonType = this.redialReason.length === this.redialReasonOptions.length ? 0 : 1
      }
    },
  }
};
</script>
<style scoped lang="scss">
.tem-detailinfo {
  border: 1px solid #ddd;
  border-radius: 5px;
  .detailinfo-top {
    display: flex;
    align-items: center;
    padding: 15px;
    .detailinfo-imgout {
      width: 40px;
    }
    .detailinfo-img {
      width: 40px;
      height: 40px;
      border-radius: 50%;
    }
    .detailinfo-name {
      color: #000;
    }
  }
  .detailinfo-context {
    padding: 0px 15px;
  }
  .detailinfo-title {
    padding: 10px 0px;
    color: #000;
  }
  .detailinfo-bot {
    padding: 5px 10px;
    border-top: 1px solid #ddd;
    .view-detail {
      display: flex;
      align-items: center;
      justify-content: space-between;
    }
  }
  .detailinfo-item {
    display: flex;
    justify-content: space-between;
    font-size: 15px;
    .item-tit {
      color: #7f7f7f;
    }
    .item-text {
      color: #000;
    }
  }
}
.box-field-op {
  .el-color-picker {
    top: 8px;
  }
}
.back-btn {
  cursor: pointer;
}
::v-deep .box-card {
  position: relative;
  overflow: visible;
  background: #f6f8f9;
  box-shadow: none;
  border-radius: 5px;
  .el-card__body {
    padding: 8px;
  }
  .box-card-title {
    font-size: 15px;
  }
}
.keywords-tip {
  color: #707979;
  line-height: normal;
}
.drag-container {
  max-height: 360px;
  min-height: 360px;
  overflow-y: auto;
  &.ai_drag {
    min-height: 560px;
  }
}
::v-deep .mp-msg-form {
  .el-form-item__label {
    float: none;
  }
  .el-form-item__content {
    margin-left: 0px !important;
  }
  .box-card-container {
    .box-keycard {
      min-width: 480px;
    }
  }
}
::v-deep .mp-msg-dialog {
  .el-card__header {
    padding: 18px 20px 0px;
  }
}
.drag-context::-webkit-scrollbar-thumb,
.box-field-con::-webkit-scrollbar-thumb {
  background: #e8e9ea; //滚动条颜色
  border-radius: 4px;
}
.drag-context::-webkit-scrollbar-track,
.drag-context::-webkit-scrollbar-track-piece,
.box-field-con::-webkit-scrollbar-track,
.box-field-con::-webkit-scrollbar-track-piece {
  background-color: #f6f8f9;
} /* 滚动条的滑轨背景颜色 */
.inline-item {
  display: flex;
}
.box-card-title {
  margin: 20px 0;
}
.inline-item-bet {
  display: flex;
  justify-content: space-between;
  margin-bottom: 10px;
}
</style>
