<template>
  <div>
    <div v-if="isShowMsgEditTpl">
      <el-dialog
        append-to-body
        title="短信消息 模板配置"
        :visible.sync="isShowMsgEditTpl"
        width="1160px"
        top="50px"
        class="mp-tpl-dialog mp-msg-dialog no_footer"
        :before-close="beforeClose"
        :close-on-click-modal="false"
      >
        <template v-if="isShowMsgEditTpl">
          <p slot="title" class="dialog-sub-title">
            <span class="el-dialog__title">短信消息 模板配置</span>
          </p>
          <el-form
            ref="form"
            :model="subform"
            :rules="subrules"
            label-width="100px"
            size="large"
            class="mp-msg-form inner_form"
          >
            <el-row class="mg-b-20">
              <div class="box-card-container">
                <el-card class="box-card box-keycard">
                  <div slot="header" class="box-card-title">
                    <span>模板内容配置</span>
                  </div>
                  <div class="drag-container">
                    <div
                      class="drag-item mg-b-10"
                      v-for="(item, index) in subform.keylist"
                      :key="index"
                    >
                      <template v-if="item.label == '模板标题'">
                        <el-form-item :label="item.label" :prop="`keylist.${index}.value`">
                          <el-input
                            v-model="item.value"
                            placeholder="请输入模板标题"
                            maxlength="15"
                            show-word-limit
                            :ref="`keyinput${index}`"
                            @blur="blurHandle($event, index)"
                            @focus="focusHandle($event, index)"
                            @click.native="clickHandle($event, index)"
                            @input="inputHandle($event, index)"
                            class="wd-450"
                          />
                        </el-form-item>
                      </template>
                      <template v-if="item.label == '模板内容'">
                        <el-form-item :label="item.label">
                          <el-input
                            type="textarea"
                            :rows="6"
                            v-model="item.value"
                            placeholder="请输入模板内容"
                            :ref="`keyinput${index}`"
                            @blur="blurHandle($event, index)"
                            @focus="focusHandle($event, index)"
                            @click.native="clickHandle($event, index)"
                            @input="inputHandle($event, index)"
                            class="wd-450"
                          />
                          <p style="font-size:14px;line-height: 1.6;padding-top:10px;" class="keywords-tip wd-450">
                              <span style="font-weight: bold;">短信计费规则:</span><br>
                              <span style="font-size:13px;">
                            当前内容：{{item.enteredlength}}字符<br>
                              - 总字符数=当前内容字符数+字段内容和签名字符数<br>
                              - 总字符数≤70字符按1条计费<br>
                              - 总字符数＞70字符将自动拆分为67字符/条计费，拆分会产生额外费用</span>
                          </p>

                          <p style="font-size:14px;line-height: 1.6;" class="keywords-tip wd-450">
                              <span style="font-weight: bold;">审核必备要求：</span><br>
                            <span style="font-size:13px;">
                              请务必在模板中添加退订声明（如："拒收请回复R"），否则无法通过审核！</span>
                          </p>

                          <p style="font-size:14px;line-height: 1.6;" class="keywords-tip wd-450">
                              <span style="font-weight: bold;">字段内容说明：</span><br>
                              <span style="font-size:13px;">"字段内容"为您引用的业务字段变量信息（如：用户昵称）</span>
                          </p>
                        </el-form-item>
                      </template>
                    </div>
                  </div>
                </el-card>

                <el-card class="box-card box-fieldcard mg-l-10">
                  <span class="card-arrow"></span>
                  <div class="box-card-field">
                    <div class="box-field">
                      <p class="field-title">可选业务字段</p>
                      <div class="box-field-con">
                        <p
                          class="field-item"
                          v-for="item in businessfield"
                          :key="item.name"
                          @click="selectFieldHandle(item)"
                        >
                          {{ item.name }}
                        </p>
                      </div>
                    </div>
                    <!-- <div class="box-field" v-if="!hide_msgtpl_field">
                      <p class="field-title">可选基础字段</p>
                      <div class="box-field-con">
                        <p
                          class="field-item"
                          v-for="item in basefield"
                          :key="item.name"
                          @click="selectFieldHandle(item)"
                        >
                          {{ item.name }}
                        </p>
                      </div>
                    </div> -->
                    <div class="box-field">
                      <p class="field-title">添加页面</p>
                      <div class="box-field-con">
                        <p class="field-item" @click="addH5Handle">H5页面</p>
                        <p class="field-item" @click="addAppletHandle">微信小程序页面</p>
                      </div>
                    </div>
                  </div>
                </el-card>
              </div>
            </el-row>
            <el-row class="mg-b-20">
              <p>注：请在模板内容中配置退订提示（如拒收请回复R），以免短信模板审核失败</p>
              <el-form-item label="短信渠道账号选择" prop="smsAccountId" label-width="140px" style="display: flex;margin-top: 20px;">
                <el-select v-model="subform.smsAccountId" placeholder="请选择账号" style="width: 240px;" @change="changeSms">
                  <el-option-group
                    v-for="(item, index) in smsAccountIdOptions"
                    :key="index"
                    :label="`${item.smsTypeName} ${item.smsTypeDesc}`"
                  >
                  <el-option
                    v-for="i in item.accounts"
                    :key="i.accountId"
                    :label="`${i.account}(${i.supplier})`"
                    :value="i.accountId">
                  </el-option>
                  </el-option-group>
                </el-select>
              </el-form-item>
            </el-row>
          </el-form>
          <div class="dialog-footer_custom">
            <el-button @click="beforeClose">取消</el-button>
            <el-button type="primary" @click="confirmHandle">确 定</el-button>
          </div>
        </template>
      </el-dialog>
    </div>
    <div v-if="isShowAppletDialog">
      <el-dialog
        append-to-body
        title="添加微信小程序页面地址"
        :visible.sync="isShowAppletDialog"
        width="1200px"
        class="mp-tpl-dialog"
        :close-on-click-modal="false"
      >
        <template v-if="isShowAppletDialog">
          <el-form
            ref="appletform"
            :model="appletform"
            :rules="appletrules"
            label-width="150px"
            size="large"
          >
            <el-form-item label="选择打开的小程序" prop="wxMiniAppId">
              <el-select v-model="appletform.wxMiniAppId" placeholder="请选择" class="wd-300">
                <el-option
                  v-for="item in appletoptions"
                  :key="`${item.name} (${item.appId}) `"
                  :label="`${item.name} (${item.appId}) `"
                  :value="item.appId"
                >
                </el-option> </el-select
            ></el-form-item>
            <el-form-item label="消息跳转地址" prop="CmsType">
              <system
                ref="appleteditSys"
                :iscross="iscross"
                :sysRes="resList[0]"
                :isInline="false"
                :isEdit="false"
                :sysOption="[{ value: 2, text: '自定义地址输入（小程序）', show: true }]"
                :mallID="mallId"
                @typeHandle="typeAppletHandle"
                tip="请选择消息跳转地址"
              ></system>
            </el-form-item>
          </el-form>
          <span slot="footer" class="dialog-footer">
            <el-button @click="cancelAppletHandle">取消</el-button>
            <el-button type="primary" @click="confirmAppletHandle">确 定</el-button>
          </span>
        </template>
      </el-dialog>
    </div>
    <div v-if="isShowH5Dialog">
      <el-dialog
        append-to-body
        title="添加H5页面地址"
        :visible.sync="isShowH5Dialog"
        width="1200px"
        class="mp-tpl-dialog"
        :close-on-click-modal="false"
      >
        <template v-if="isShowH5Dialog">
          <el-form ref="h5form" :model="h5form" :rules="h5rules" label-width="150px" size="large">
            <el-form-item label="消息跳转地址" prop="CmsType">
              <system
                ref="editSys"
                :iscross="iscross"
                :sysRes="resList[0]"
                :isInline="false"
                :isEdit="false"
                :sysOption="[{ value: 2, text: '自定义地址输入（小程序）', show: true }]"
                :mallID="mallId"
                @typeHandle="typeH5Handle"
                tip="请选择消息跳转地址"
              ></system>
            </el-form-item>
          </el-form>
          <span slot="footer" class="dialog-footer">
            <el-button @click="cancelH5Handle">取消</el-button>
            <el-button type="primary" @click="confirmH5Handle">确 定</el-button>
          </span>
        </template>
      </el-dialog>
    </div>
  </div>
</template>
<script>
import { mapGetters } from "vuex";
import { inputTransText, labelTransKeyWords, getFieldsHandle } from "@/components/MpMsgShared/utils/message";
import System from "mp.sys";
import { getSysfunctionUrlByObj, GetShortUrl, getBizEventConfig, getSmsAccountList } from "../api/message";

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
  { value: 0, text: "不配置跳转地址", show: true },
  { value: 2, text: "自定义地址输入（小程序）", show: true },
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
    smsAccountType: {
      type: String | Number,
      default: 0
    }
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
        keylist: _.cloneDeep(originkeylist),
        smsAccountId: '',
        smsAccount: '',
        smsSendType: '',
      },
      subrules: {
        "keylist.0.value": [
          { required: true, trigger: "change", message: "请输入模板标题" },
          { max: 15, message: "模板标题不能超过15个字符", trigger: "blur" }
        ],
        smsAccountId: [
          { required: true, trigger: "change", message: "请选择账号" },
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
      smsAccountIdOptions: [],
      hide_msgtpl_field: false,
      submitLoading: false
    };
  },
  created() {},
  mounted() {
    if(this.$route.query.hide_msgtpl_field) {
      this.hide_msgtpl_field = true
    }
  },
  methods: {
    beforeClose() {
      this.isShowMsgEditTpl = false
      this.$emit('closeDialog')
    },
    changeSms(val) {
      this.smsAccountIdOptions.forEach(f => {
        const item = f.accounts.find(s => s.accountId === val)
        if(item) {
          this.subform.smsAccount = item.account
          this.subform.smsSendType = item.smsSendType
        }
      })
    },
    async getMmsAccounts() {
      const res = await getSmsAccountList({mallId: this.mallId, accountType: +this.smsAccountType})
      if(res.m === 1 && res.d?.length) {
        this.smsAccountIdOptions = res.d.filter(f => f.accounts?.length)
        const item = res.d.find(f => f.smsType === 1)
        if(item && item.accounts?.length && !this.subform.smsAccountId) {
          this.subform.smsAccountId = item.accounts[0].accountId
          this.subform.smsAccount = item.accounts[0].account
          this.subform.smsSendType = item.accounts[0].smsSendType
        }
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
      if(this.submitLoading) return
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
          this.submitLoading = true
          getSysfunctionUrlByObj(data).then(async res => {
            let { Url: OrignUrl, CmsType } = res.data || {};
            let shortdata = { MallId, OrignUrl, Type: 1 };
            let result = await GetShortUrl(shortdata);
            let { LiteAppUrl, SchemaUrl } = result.d || {};

            that.redirectUrl = LiteAppUrl;
            this.insertShortUrlHandle(LiteAppUrl);

            that.h5form.CmsType = "";
            that.isShowH5Dialog = false;
            this.submitLoading = false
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

      this.subform.keylist = keylist;
      this.$refs[`keyinput${keyindex}`][0].focus();
    },
    addAppletHandle() {
      this.isShowAppletDialog = true;
    },
    cancelAppletHandle() {
      this.isShowAppletDialog = false;
    },
    confirmAppletHandle() {
      if(this.submitLoading) return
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
          this.submitLoading = true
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
            this.submitLoading = false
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
    show(isEditTem, { dataitem, channelindex, templateConfigsindex, eventId, channelId } = {}) {
      this.getFields();
      this.dataitem = _.cloneDeep(dataitem);
      let originlist = _.cloneDeep(originkeylist);
      if (isEditTem) {
        this.channelindex = channelindex;
        this.templateConfigsindex = templateConfigsindex;
        this.initTpl([...originlist], dataitem);
        this.initEnteredLength();
        if(dataitem.smsAccountId) {
          this.subform.smsAccount = dataitem.smsAccount
          this.subform.smsAccountId = dataitem.smsAccountId
          this.subform.smsSendType = dataitem.smsSendType
        }
        
      } else {
        this.channelindex = "";
        this.templateConfigsindex = "";
        this.subform.keylist = [...originlist];
      }
      this.isShowMsgEditTpl = true;
      this.getBizEventConfig(eventId, channelId);
      this.getMmsAccounts()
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
    //初始化单个模板内容
    initTpl(originkeylist, dataitem) {
      let { title, dataMap } = dataitem,
        { fields, labelfields } = this,
        titlevalue = title ? labelTransKeyWords(title, labelfields) : "",
        dataMapvalue = dataMap ? labelTransKeyWords(dataMap, labelfields) : "";

      originkeylist.forEach((item, index) => {
        item.value = index ? dataMapvalue : titlevalue;
        item.labeltext = index ? dataMap : title;
        item.example = index
          ? this.inputTransText(dataMapvalue, fields)
          : this.inputTransText(titlevalue, fields);
      });
      this.subform.keylist = [...originkeylist];
      this.selectedkeylist = [...originkeylist];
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

      this.subform.keylist = keylist;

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
      let { keylist, smsAccountId, smsAccount, smsSendType } = this.subform;
      let { fields, channelindex, templateConfigsindex, dataitem } = this;
      let [a, b] = keylist;
      let title = a.labeltext,
        // showtitle = a.example,
        // showdataMap = b.example,
        dataMap = b.labeltext;
      let { redirectUrl, wxMiniAppId } = this.appletform;
      let result = {
        ...dataitem,
        title,
        dataMap,
        redirectUrl,
        wxMiniAppId,
        channelindex,
        templateConfigsindex,
        smsAccountId,
        smsAccount,
        smsSendType
      };

      this.$refs.form.validate((valid, error) => {
        if (!valid) {
          return false;
        }

        this.isShowMsgEditTpl = false;
        this.$emit("getInfo", result);
        this.subform = _.assign(this.subform, { keylist: originkeylist });
      });
    }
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
</style>
