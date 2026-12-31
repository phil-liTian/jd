<template>
  <div>
    <div v-if="isShowTemTpl">
      <!-- <el-dialog
        append-to-body
        title="企微群发消息 模板配置"
        :visible.sync="isShowTemTpl"
        :before-close="beforeClose"
        width="1340px"
        top="70px"
        class="mp-tpl-dialog"
      > -->
      <div style="margin-bottom: 20px;display: inline-flex">
        <el-card class="box-card left-keycard mg-l-10" style="height: 650px; overflow-y: auto;">
          <div class="" v-if="channelId == 9">群发消息到客户</div>
          <div class="" v-if="channelId == 10">群发消息到客户群</div>
          <div class="content-box-main">
            <div class="left">
              <img src="/@pic/sp_mall/7fe4d367-407a-489b-9808-33a4bae944fe.png" alt="" />
            </div>
            <div class="right">
              <div class="content-box-type1 content-box-type" style="">
                <div class="">
                  <div class="" v-html="form1.desc || '文字正文内容'"></div>
                </div>
              </div>
              <template v-for="(item, index) in appendixList">
                <div class="content-box-type2 content-box-type" v-if="item.msgtype == 'link'" style=""
                  :key="index + item.msgtype">
                  <div class="type2_left">
                    <div class="type2_title">
                      {{ item.link.title }}
                    </div>
                    <div class="type2_link">{{ item.link.url }}</div>
                  </div>
                  <div class="type2_right">
                    <PicCanvas :w="40" :h="40" v-if="!item.link.imgUrl" />
                    <img style="width: 40px; height: 40px" :src="item.link.imgUrl" alt="" v-else />
                  </div>
                </div>
                <div class="content-box-type3 content-box-type" v-if="item.msgtype == 'image'"
                  :key="index + item.msgtype">
                  <div>
                    <PicCanvas :w="120" :h="110" v-if="!item.image.imgUrl" />
                    <img style="width: 120px; height: 110px" :src="item.image.imgUrl" alt="" v-else />
                  </div>
                </div>
                <div class="content-box-type4 content-box-type" v-if="item.msgtype == 'miniprogram'"
                  :key="index + item.msgtype">
                  <div class="type4_title">{{ item.miniprogram.title }}</div>
                  <div class="type4_dec"></div>
                  <div>
                    <PicCanvas :w="100" :h="90" v-if="!item.miniprogram.imgUrl" />
                    <img style="width: 100px; height: 90px" :src="item.miniprogram.imgUrl" alt="" v-else />
                  </div>
                </div>
                <div class="content-box-type3 content-box-type" v-if="item.msgtype == 'video'"
                  :key="index + item.msgtype">
                  <div>
                    <PicCanvas :w="120" :h="110" v-if="!item.video.videoUrl" />
                    <video style="width: 120px; height: 110px" :src="item.video.videoUrl"></video>
                  </div>
                </div>
                <div class="content-box-type3 content-box-type" v-if="item.msgtype == 'file'"
                  :key="index + item.msgtype">
                  <div :title="item.file.attachName">
                    <img src="/@pic/sp_mall/7fe0c27b-e7f9-4b3a-9bfc-c90f916808e7.png" alt="" />
                    <div class="file_name">{{ item.file.attachName }}</div>
                  </div>
                </div>
              </template>
            </div>
          </div>
        </el-card>
        <el-card class="box-card box-keycard mg-l-10"
          style="min-width: 640px;width: 790px;height: 650px;overflow-y: scroll">
          <div class="form-content">
            <div class="f-t">模板内容配置</div>
          </div>
          <div class="form-content">
            <el-form :model="form1" ref="form1" :rules="rules" label-position="top" size="small">
              <el-form-item label="标题内容" prop="title">
                <el-input v-model="form1.title" placeholder="仅用于区分模板内容，不对外展示，不超过15个汉字" maxlength="15" ref="form1_title"
                  @click.native="clickHandle($event, 'title')" @input="inputHandle($event, 'title')"
                  @focus="focusHandle($event, 'title')"></el-input>
              </el-form-item>

              <el-form-item label="正文内容" prop="desc">
                <el-input type="textarea" v-model="form1.desc" placeholder="不超过2000个汉字录入" maxlength="2000" :rows="10"
                  ref="form1_desc" @click.native="clickHandle($event, 'desc')" @input="inputHandle($event, 'desc')"
                  @focus="focusHandle($event, 'desc')"></el-input>
              </el-form-item>
              <el-button @click="showAppendix" icon="el-icon-circle-plus-outline">添加附件</el-button>
              <div style="margin-top: 20px;">
                <el-table :data="appendixList">
                  <el-table-column type="index" label="附件序号" width="150"> </el-table-column>
                  <el-table-column label="附件类型" width="">
                    <template slot-scope="scope">
                      {{ typeObj[scope.row.msgtype] }}
                    </template>
                  </el-table-column>
                  <el-table-column prop="attachName" label="附件名称" width="">
                    <template slot-scope="scope">
                      {{ scope.row[scope.row.msgtype].attachName }}
                    </template>
                  </el-table-column>
                  <el-table-column prop="index" label="操作" width="150">
                    <template slot-scope="scope">
                      <el-button type="text" @click="editAppendix(scope.$index)">编辑</el-button>
                      <el-button type="text" @click="deleteAppendix(scope.$index)">移除</el-button>
                    </template>
                  </el-table-column>
                </el-table>
              </div>
            </el-form>
          </div>
        </el-card>
      </div>
      <!-- <span slot="footer" class="dialog-footer">
          <el-button @click="beforeClose">取消</el-button>
          <el-button type="primary" @click="confirmHandle" :loading="saveloading">确 定</el-button>
        </span>
      </el-dialog> -->
    </div>
    <Appendix :appendixObj="appendixObj" v-if="AppendixStatus" :isEdit="isEditAppendix" @getData="getAppendixData"
      @close="closeAppendix" />
    <div v-if="isShowCropper">
      <el-dialog append-to-body title="选择图片" :visible.sync="isShowCropper" width="1000px" top="100px"
        class="mp-tpl-dialog">
        <template v-if="isShowCropper">
          <div style="height: 650px">
            <VueCropper ref="vue_cropper" :img="cropper.img" :canScale="true" :autoCrop="true" :autoCropWidth="750"
              :autoCropHeight="cropper.autoCropHeight"></VueCropper>
          </div>
          <span slot="footer" class="dialog-footer">
            <el-button @click="isShowCropper = false">取消</el-button>
            <el-button type="primary" @click="confirmCropperHandle">确 定</el-button>
          </span>
        </template>
      </el-dialog>
    </div>
  </div>
</template>
<script>
import { mapGetters } from "vuex";
import PicCanvas from "@mcmidend/mp-msg/src/components/pic-canvas";
import { uploadImg } from "@mcmidend/mp-msg/src/utils/img";
import { VueCropper } from "vue-cropper";
import { inputTransText } from "@mcmidend/mp-msg/src/utils/message";
import { getSysfunctionUrlByObj, GetShortUrl, getBizEventConfig } from "@mcmidend/mp-msg/src/api/message";
import Appendix from "@mcmidend/mp-msg/src/components/Appendix.vue";
const sysOption = [
  // { value: -1, text: "默认详情", show: false },
  { value: 0, text: "不配置跳转地址", show: true },
  { value: 1, text: "系统功能页面选择", show: true },
  { value: 2, text: "自定义地址输入（微信小程序其他页面）", show: true },
  { value: 3, text: "小程序跳转", show: false }
];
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

const singleattachments = [
  {
    label: "模板内容",
    value: "",
    type: 0,
    filelist: []
  },
  {
    label: "模板内容",
    value: "",
    type: "",
    filelist: []
  }
];
const originattachments = [
  [
    {
      label: "模板内容",
      value: "",
      type: 0
    },
    {
      label: "模板内容",
      value: "",
      type: "",
      filelist: []
    }
  ]
];
export default {
  name: "qw",
  props: {
    mallID: {
      type: String | Number,
      default: ""
    }
  },
  components: {
    PicCanvas,
    VueCropper,
    Appendix
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  created () {
    window.addEventListener('message', (e) => {
      if (e?.data?.length) {
        const _data = JSON.parse(e.data)
        if (_data.msgType === 'showTpl') {
          const { isEdit, appId, eventId, channelId, surplusMiniTempCount } = _data.msgData
          this.show(isEdit, { appId, eventId, channelId, surplusMiniTempCount })
        }
        if (_data.msgType === 'confirm') {
          this.confirmHandle()
        }
        if (_data.msgType === 'close') {
          this.beforeClose()
        }
        if (_data.msgType === 'edit') {
          const { isEdit, dataitem, channelindex, eventId, channelId, templateConfigsindex } = _data.msgData
          this.show(isEdit, { dataitem, channelindex, eventId, channelId, templateConfigsindex })
        }
      }
    }, false)
  },
  data () {
    return {
      typeObj: {
        link: "图文消息",
        image: "图片",
        video: "视频",
        file: "文件",
        miniprogram: "小程序消息"
      },
      isShowTemTpl: false,
      isEditTem: false,
      dataitem: null,
      type: {
        1: "图文消息",
        2: "文字消息",
        3: "图片消息"
      },
      currentType: 1,
      formOpenUrl: {
        link: "",
        funcId: "",
        resList: [{}],
        CmsType: "",
        show: false
      },
      form1: {
        title: "",
        desc: "",
        content: "",
        src: [],
        _title: "",
        _desc: "",
        _content: "",
        __title: "",
        __content: "",
        __desc: ""
      },
      form2: {
        title: "",
        content: "",
        _title: "",
        _content: "",
        __title: "",
        __content: ""
      },
      form3: {
        title: "",
        src: [],
        _title: "",
        __title: ""
      },
      rules: {
        title: [{ required: true, trigger: "blur", message: "请输入模板标题" }],
        content: [{ required: true, trigger: "blur", message: "请输入模板内容" }],
        desc: [{ required: true, trigger: "blur", message: "请输入正文内容" }],
        src: [
          { required: true, trigger: "change", message: "请选择封面图片" },
          {
            validator: (rule, value, callback) => {
              if (!value || !value.length) {
                callback(new Error("请选择封面图片"));
              } else if (!value[0] || !value[0].src) {
                callback(new Error("请选择封面图片"));
              }
              callback();
            }
          }
        ]
      },
      envOptions: [
        { label: "H5", value: 1 },
        { label: "微信小程序", value: 2 },
        { label: "第三方小程序", value: 3 }
      ],
      sysOption: [...sysOption],
      funcId: "",
      resList: [{}],
      sysDefaultTitle: "",
      hasDefault: false,
      redirectUrl: "",
      saveloading: false,
      channelindex: "",
      templateConfigsindex: "",
      filetypes: ["PNG", "JPEG", "JPG", "GIF"],
      //光标位置
      cursorindex: 1,
      cursorProp: "title",
      enteredlength: 0,
      //哪个关键字
      keyindex: 0,
      secindex: 0,
      businessfield: [],
      basefield: [],
      isShowH5Dialog: false,
      isShowAppletDialog: false,
      fields: {},
      labels: {},
      labelfields: {},
      resIDList: ["0"],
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
        title: "",
        keylist: [...originkeylist],
        attachments: [...originattachments]
      },
      currentTmpSubform: {
        title: "",
        keylist: [...originkeylist],
        attachments: [...originattachments]
      },
      subrules: {
        "keylist.0.value": [
          { required: true, trigger: "change", message: "请输入模板标题" },
          { max: 15, message: "模板标题不能超过15个字符", trigger: "blur" }
        ]
      },
      isShowCropper: false,
      cropper: {
        img: "",
        autoCropHeight: 500,
        fixedBox: true,
        prop: "form1",
        fileName: ""
      },
      AppendixStatus: false,
      appendixList: [],
      isEditAppendix: false,
      appendixIndex: -1,
      appendixObj: {},
      channelId: ""
    };
  },
  mounted () { },
  methods: {
    editAppendix (index) {
      this.appendixObj = _.cloneDeep(this.appendixList[index]);
      this.appendixIndex = index;
      this.isEditAppendix = true;
      this.showAppendix();
    },
    deleteAppendix (index) {
      this.appendixList.splice(index, 1);
    },
    getAppendixData (data) {
      this.closeAppendix();
      if (this.isEditAppendix) {
        this.appendixList = this.appendixList.map((item, index) => {
          if (index == this.appendixIndex) {
            return data;
          } else {
            return item;
          }
        });
      } else {
        this.appendixList = [...this.appendixList, data];
      }
      this.isEditAppendix = false;
    },
    closeAppendix () {
      this.AppendixStatus = false;
      this.appendixObj = {};
    },
    showAppendix () {
      if (this.appendixList.length >= 9) {
        this.$message.error("最多支持9个附件！");
        return;
      }
      this.AppendixStatus = true;
    },
    radioCHangeHandle (val) {
      // console.log(val)
      this.cursorindex = val;
      this.cursorProp = "title";
      this.enteredlength = this[`form${val}`].title.length;
    },
    inputTransText,
    //添加H5
    addH5Handle () {
      this.isShowH5Dialog = true;
    },
    cancelH5Handle () {
      this.isShowH5Dialog = false;
      this.$nextTick(() => {
        this.isShowMsgEditTpl = true;
      });
    },
    confirmH5Handle () {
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
    insertShortUrlHandle (shorturl = "") {
      let { cursorindex, cursorProp, enteredlength } = this;
      const str = this[`form${cursorindex}`][cursorProp];
      const newstr = str.slice(0, enteredlength) + `${shorturl}`;
      this[`form${cursorindex}`][cursorProp] = newstr + str.slice(enteredlength);
      this.enteredlength = newstr.length;
      this.$refs[`form${cursorindex}_${cursorProp}`].focus();
      this.transHandle(this[`form${cursorindex}`][cursorProp]);
    },
    addAppletHandle () {
      this.isShowAppletDialog = true;
    },
    cancelAppletHandle () {
      this.isShowAppletDialog = false;
    },
    confirmAppletHandle () {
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
    typeAppletHandle (CmsType) {
      this.appletform.CmsType = CmsType;
      this.$refs.appletform.clearValidate("CmsType");
    },
    typeH5Handle (CmsType) {
      this.h5form.CmsType = CmsType;
      this.$refs.h5form.clearValidate("CmsType");
    },
    initEnteredLength () {
      let { keyindex } = this;
      let { keylist } = this.subform;
      keylist.forEach(item => {
        var val = item.value.replace(/{{[^}{]*}}/gi, "");
        item.enteredlength = val.length;
      });
    },
    onEditorInput ($event, prop) {
      this.cursorProp = prop;
      this.transHandle(this.refEditor.getData());
    },
    //关键字文本框聚焦事件
    focusHandle ($event, prop) {
      this.cursorProp = prop;
      if (prop === "content") {
        return;
      }
      this.$nextTick(() => {
        $event.target.selectionStart = this.enteredlength;
        $event.target.selectionEnd = this.enteredlength;
        $event.target.setSelectionRange(this.enteredlength, this.enteredlength);
      });
    },
    //关键字文本框输入事件
    inputHandle ($event, prop) {
      this.cursorProp = prop;
      this.enteredlength = $event.length;

      this.transHandle(this[`form${this.cursorindex}`][this.cursorProp]);
    },
    //关键字文本框点击事件
    clickHandle ($event, prop) {
      this.cursorProp = prop;
      this.enteredlength = $event.target.selectionStart;
    },
    //关键字文本选项转换成大括号label显示内容(业务字段转换成label,比如'{{商品名称}}->{{ProductName}}')
    inputTransLabel (newvalue) {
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
    //{{ProductName}}->{{商品名称}}
    //业务字段label转换业务字段name
    labelTransName (value) {
      let { labelfields } = this;
      let arr = value.match(/{{[^}{]*}}/gi);
      arr = arr ? arr : [];
      arr.forEach(item => {
        let label = item.match(/{{(.*)}}/)[1],
          name = labelfields[label] || "";
        value = value.replace(new RegExp(label, "gi"), name);
      });
      return value;
    },
    //文本框输入东西转换成左边显示的内容和提交给后台的内容，两个不一样
    transHandle (newvalue) {
      let { fields, cursorindex, cursorProp } = this;

      let newshowtext = this.inputTransText(newvalue, fields);
      let newlabeltext = this.inputTransLabel(newvalue);

      if (
        (cursorProp === "desc" && newshowtext && cursorindex == 1) ||
        (cursorProp === "content" && newshowtext && cursorindex == 2)
      ) {
        let newString = newshowtext.replace(/\n/g, "_@").replace(/\r/g, "_#");
        newString = newString.replace(/_#_@/g, "<br/>"); // IE7-8
        newString = newString.replace(/_@/g, "<br/>"); // IE9、FF、chrome
        newString = newString.replace(/\s/g, "&nbsp;"); // 空格处理
        newshowtext = newString;
      }

      this[`form${cursorindex}`][`_${cursorProp}`] = newshowtext;
      this[`form${cursorindex}`][`__${cursorProp}`] = newlabeltext;
    },
    resetForms () {
      this.formOpenUrl = {
        link: "",
        funcId: "",
        resList: [{}],
        CmsType: "",
        show: false
      };
      this.form1 = {
        title: "",
        desc: "",
        content: "",
        src: [],
        _title: "",
        _desc: "",
        _content: "",
        __title: "",
        __content: "",
        __desc: ""
      };
      (this.form2 = {
        title: "",
        content: "",
        _title: "",
        _content: "",
        __title: "",
        __content: ""
      }),
        (this.form3 = {
          title: "",
          src: [],
          _title: "",
          __title: ""
        });
    },
    async confirmHandle () {
      this.$refs[`form1`].validate((valid, error) => {
        if (!valid) return;
        const dataitem = this.dataitem;
        const _form = this[`form1`];
        let result = {
          ...dataitem,
          coverImg: "",
          note: this.form1.desc,
          messageType: this.currentType,
          dataMap: JSON.stringify(this.appendixList),
          redirectUrl: this.redirectUrl,
          summary: "",
          title: _form.title ? _form.title : "",
          templateConfigsindex: this.templateConfigsindex,
          channelindex: this.channelindex
        };
        this.isShowTemTpl = false;
        this.$emit("getInfo", result);
        this.resetForms();
        window.parent.postMessage(JSON.stringify({ msgType: 'confirm', msgData: result }), '*')
      });
    },
    async show (
      isEditTem,
      { dataitem, channelindex, templateConfigsindex, eventId, channelId } = {}
    ) {
      console.log({ dataitem, channelindex, templateConfigsindex, eventId, channelId });
      this.isEditTem = isEditTem;
      this.dataitem = _.cloneDeep(dataitem);

      if (isEditTem) {
        this.channelindex = channelindex;
        this.templateConfigsindex = templateConfigsindex;
        const { title, dataMap } = dataitem;
        this[`form1`] = {
          title: title,
          desc: dataitem.note,
          content: ""
        };
        this.appendixList = JSON.parse(dataMap);
      } else {
        this.channelindex = "";
        this.templateConfigsindex = "";
        // this.subform.sceneDesc = "";
        this.resList = [{}];
        Object.assign(this.$data, this.$options.data());
        this.channelId = channelId;
        this.getBizEventConfig(eventId, channelId);
      }
      this.isShowTemTpl = true;
    },
    getBizEventConfig (eventId, channelId, navigateType, index) {
      let { isEditTem, mallId, mallID } = this;
      mallId = mallID ? mallID : mallId;
      getBizEventConfig({ eventId, channelId, mallId }).then(res => {
        let { m, d } = res;
        if (m == 1) {
          let { title = "", redirectUrl = "" } = d;
          let option = _.cloneDeep(sysOption);

          this.sysDefaultTitle = title;
          this.hasDefault = title ? true : false;
          this.sysOption = title
            ? [{ value: -1, text: `默认(${title})`, show: true }, ...option]
            : [...option];

          if (!isEditTem) {
            this.redirectUrl = redirectUrl;
            //如果有默认选项就,把系统跳转功能初始化赋值默认选项
            this.formOpenUrl.funcId = -1;
            this.subform.CmsType = -1;
          }

          if (!title) {
            this.subform.CmsType = isEditTem ? "" : 0;
          }
          this.formOpenUrl.show = true;
        }
      });
    },
    beforeClose () {
      this.isShowTemTpl = false;
      this.resetForms();
    },
    typeHandle (CmsType) {
      //
    },

    beforeUpload ([res, index]) {
      const { type, size } = res.file;
      let typeflag = this.filetypes.some(f => {
        return type.includes(f.toLowerCase());
      });
      let sizeflag = true;
      if (!typeflag) {
        this.$message.error(`仅支持${this.filetypes.join("/")}格式!`);
        return false;
      }
      if (index === "form3") {
        sizeflag = size <= 10 * 1024 * 1024;
      } else {
        sizeflag = true;
      }
      if (!sizeflag) {
        this.$message.error(`超出图片大小限制!`);
        return false;
      }
      return typeflag && sizeflag;
    },
    async uploadFileHandle (val, index) {
      if (!this.beforeUpload(arguments)) {
        return;
      }
      let file = val.file;
      this.cropper.img = URL.createObjectURL(new Blob([val.file]));
      this.cropper.prop = index;
      this.cropper.fileName = file.name;
      this.isShowCropper = true;
    },
    uploadRemoveHandle (val, index) {
      this[index].src = [];
    },
    confirmCropperHandle () {
      this.$refs["vue_cropper"].getCropBlob(async data => {
        const val = new window.File([data], "1.png", { type: data.type });
        const res = await uploadImg({ file: val });
        const { path, prev } = res;
        this[this.cropper.prop].src = [
          {
            name: this.cropper.fileName,
            src: prev,
            _src: path
          }
        ];
        this.isShowCropper = false;
      });
    }
  }
};
</script>
<style scoped lang="scss">
.inner-formitem {
  ::v-deep .el-form-item__content {
    margin-left: 0 !important;
  }

  ::v-deep .result-offset .el-thirditem {
    margin-left: 0 !important;
  }

  ::v-deep .el-select {
    width: 100% !important;
  }

  ::v-deep .el-input {
    width: 100% !important;
  }

  ::v-deep .el-input__inner {
    height: 32px;
    line-height: 32px;
  }
}

.form-content {
  ::v-deep .el-form--label-top .el-form-item__label {
    padding: 0;
  }
}

.content-box {
  margin-top: 20px;

  .s-t {
    flex: 1;
    line-height: 1;
    word-break: break-all;
    overflow: hidden;
    text-overflow: ellipsis;
    display: -webkit-box;
    -webkit-line-clamp: 2;
    line-clamp: 2;
    -webkit-box-orient: vertical;
  }

  .bot-content {
    width: 100%;
    background: #ffffff;
    padding: 10px 10px 0 10px;

    ._span {
      line-height: 32px;
      word-break: break-all;
      overflow: hidden;
      text-overflow: ellipsis;
      display: -webkit-box;
      -webkit-line-clamp: 2;
      line-clamp: 2;
      -webkit-box-orient: vertical;
      font-size: 14px;
    }

    ._p {
      font-size: 14px;
      color: #999;
      word-break: break-all;
      margin-top: 10px;
      line-height: normal;
    }

    ._b {
      height: 32px;
      font-size: 14px;
      width: 100%;
      border-top: 1px solid #f4f4f4;
      display: flex;
      justify-content: space-between;
      align-items: center;
      margin-top: 10px;
    }
  }

  .select-box {
    position: relative;
    display: block;
    line-height: 0;
    cursor: pointer;

    .top-txt {
      width: 100%;
      padding: 10px;
      bottom: 0;
      background-color: rgba($color: #000, $alpha: 0.7);
      left: 0;
      position: absolute;
      z-index: 1;

      ._span {
        color: #fff;
        line-height: 16px;
        word-break: break-all;
        overflow: hidden;
        text-overflow: ellipsis;
        display: -webkit-box;
        -webkit-line-clamp: 2;
        line-clamp: 2;
        -webkit-box-orient: vertical;
      }
    }

    .del-icon {
      opacity: 0;
      position: absolute;
      z-index: 2;
      left: 50%;
      top: 50%;
      font-size: 18px;
      margin-left: -10px;
      margin-top: -10px;
      display: inline-block;
      width: 20px;
      height: 20px;
      color: #409eff;
      transition: all 0.15s;
    }

    &::after {
      content: "";
      display: block;
      line-height: 0;
      position: absolute;
      z-index: 1;
      width: 100%;
      height: 100%;
      background: rgba($color: #409eff, $alpha: 0.2);
      border: 1px solid #409eff;
      left: 0;
      top: 0;
      opacity: 0;
      transition: all 0.15s;
    }
  }

  .s-box {
    height: 60px;
    width: 100%;
    display: flex;
    justify-content: space-between;
    padding: 10px;
    align-items: center;
    background: #fff;
  }

  .add-btn {
    margin-top: 20px;

    .btn {
      width: 100%;
      height: 40px;
    }
  }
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
}

/* 滚动条的滑轨背景颜色 */
.left-keycard {
  width: 450px;
  height: 600px;

  .content-box-main {
    display: flex;
    margin-top: 15px;

    .left {
      flex: 0 0 50px;
    }

    .right {
      flex: 1;
      margin-left: 20px;
      line-height: 1;
      box-sizing: border-box;

      .content-box-type {
        margin-bottom: 15px;
        padding: 10px;
      }

      .content-box-type1 {
        border: 1px solid #ccc;
        background: #fff;
        min-height: 200px;
      }

      .content-box-type2 {
        display: flex;
        border: 1px solid #ccc;
        background: #fff;

        .type2_left {
          flex: 1;
        }

        .type2_right {
          width: 40px;
          flex: 0 0 40px;
        }
      }

      .content-box-type3 {
        padding: 0;
      }

      .content-box-type4 {
        border: 1px solid #ccc;
        background: #fff;

        .type4_title {
          font-weight: 600;
        }

        .type4_dec {
          margin: 10px 0;
        }
      }
    }
  }
}

.f-t {
  font-size: 16px;
}

.file_name {
  width: 350px;
  overflow: hidden;
  white-space: nowrap;
  text-overflow: ellipsis;
  -o-text-overflow: ellipsis;
}
</style>
