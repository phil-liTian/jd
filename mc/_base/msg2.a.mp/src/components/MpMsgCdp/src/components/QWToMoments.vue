<template>
  <div>
    <div v-if="isShowTemTpl">
      <el-dialog
        append-to-body
        title="企微群发消息 模板配置"
        :visible.sync="isShowTemTpl"
        :before-close="beforeClose"
        width="1340px"
        top="50px"
        class="mp-tpl-dialog no_footer"
        :close-on-click-modal="false"
      >
        <div style="margin-bottom: 20px;display: inline-flex;" class="inner_form">
          <el-card class="box-card left-keycard mg-l-10" style="height: 650px; overflow-y: auto;">
            <div class="">群发消息到朋友圈</div>
            <div class="content-box-main">
              <div class="left">
                <img src="https://i1.mallcoo.cn/sp_mall/7fe4d367-407a-489b-9808-33a4bae944fe.png" />
              </div>
              <div class="right">
                <div class="content-box-type1 content-box-type" style="">
                  <div class="">
                    <div class="" v-html="form.desc || '文字正文内容'"></div>
                  </div>
                </div>
                <template>
                  <div
                    class="content-box-type2 content-box-type"
                    v-if="form.msgtype == 'link'"
                    style=""
                  >
                    <div class="type2_right">
                      <PicCanvas :w="40" :h="40" v-if="!form.linkSrc.length" />
                      <img
                        style="width: 40px; height: 40px"
                        :src="form.linkSrc[0].path"
                        alt=""
                        v-else
                      />
                    </div>
                    <div class="type2_left">
                      <div class="type2_title">
                        {{ form.linkDesc }}
                      </div>
                    </div>
                  </div>
                  <div class="content-box-type3 content-box-type" v-if="form.msgtype == 'image'">
                    <div v-for="item in form.src" :key="item.path">
                      <img style="width: 120px; height: 110px" :src="item.path" alt="" />
                    </div>
                    <PicCanvas v-if="!form.src.length" :w="120" :h="110" />
                  </div>
                  <div class="content-box-type3 content-box-type" v-if="form.msgtype == 'video'">
                    <div>
                      <PicCanvas :w="120" :h="110" v-if="!form.videoSrc.length" />
                      <video
                        style="width: 120px; height: 110px"
                        :src="form.videoSrc[0].fullPath"
                        v-else
                      />
                    </div>
                  </div>
                </template>
              </div>
            </div>
          </el-card>
          <el-card
            class="box-card box-keycard mg-l-10"
            style="min-width: 640px;width: 790px;height: 650px;overflow-y: scroll"
          >
            <div class="form-content">
              <div class="f-t">模板内容配置</div>
            </div>
            <div class="form-content">
              <el-form :model="form" ref="form1" :rules="rules" label-position="left" size="small">
                <el-form-item label="标题内容" prop="title">
                  <el-input
                    v-model="form.title"
                    placeholder="不超过64个汉字"
                    maxlength="64"
                    ref="form1_title"
                    @click.native="clickHandle($event, 'title')"
                    @input="inputHandle($event, 'title')"
                    @focus="focusHandle($event, 'title')"
                  ></el-input>
                </el-form-item>

                <el-form-item label="正文内容" prop="desc" v-if="form.msgtype == 'text'">
                  <el-input
                    type="textarea"
                    v-model="form.desc"
                    placeholder="不超过2000个汉字录入"
                    maxlength="2000"
                    :rows="10"
                    ref="form1_desc"
                    @click.native="clickHandle($event, 'desc')"
                    @input="inputHandle($event, 'desc')"
                    @focus="focusHandle($event, 'desc')"
                  ></el-input>
                </el-form-item>
                <el-form-item label="正文内容" v-if="form.msgtype != 'text'">
                  <el-input
                    type="textarea"
                    v-model="form.desc"
                    placeholder="不超过2000个汉字录入"
                    maxlength="2000"
                    :rows="10"
                    ref="form1_desc"
                    @click.native="clickHandle($event, 'desc')"
                    @input="inputHandle($event, 'desc')"
                    @focus="focusHandle($event, 'desc')"
                  ></el-input>
                </el-form-item>
                <el-form-item label="附件类型" prop="msgtype">
                  <el-radio-group v-model="form.msgtype" @input="changeMsgtype">
                    <el-radio :label="'text'">无</el-radio>
                    <el-radio :label="'image'">图片</el-radio>
                    <el-radio :label="'video'">视频</el-radio>
                    <el-radio :label="'link'">图文消息</el-radio>
                  </el-radio-group>
                </el-form-item>
                <template v-if="form.msgtype == 'image'">
                  <el-form-item label="图片" prop="src">
                    <el-upload
                      action="#"
                      class="upload-demo"
                      :file-list="form.src"
                      :limit="9"
                      :on-remove="
                        (file, fileList) => {
                          uploadRemoveHandle(file, 'src', fileList);
                        }
                      "
                      :http-request="
                        res => {
                          uploadFileHandle(res, 'src');
                        }
                      "
                    >
                      <el-button size="small" type="primary" plain>上传文件</el-button>
                      <div slot="tip" class="keywords-tip wd-430">
                        仅支持PNG\JPEG\JPG\GIF格式，，最多可上传9张图片图片大小不超过10mb，图片不超过1440*1080像素
                      </div>
                    </el-upload>
                  </el-form-item>
                </template>
                <template v-if="form.msgtype == 'video'">
                  <el-form-item label="视频内容" prop="videoSrc">
                    <el-upload
                      action="#"
                      class="upload-demo"
                      :file-list="form.videoSrc"
                      :limit="1"
                      :on-remove="
                        file => {
                          uploadRemoveHandle(file, 'videoSrc');
                        }
                      "
                      :http-request="
                        res => {
                          uploadTextFile(res, 'videoSrc');
                        }
                      "
                    >
                      <el-button size="small" type="primary" plain>上传文件</el-button>
                      <div slot="tip" class="keywords-tip wd-430">
                        仅支持MP4格式，视频大小不超过10mb，视频最长不超过30秒
                      </div>
                    </el-upload>
                  </el-form-item>
                </template>
                <template v-if="form.msgtype == 'link'">
                  <el-form-item label="图文链接" prop="linkUrl">
                    <el-input placeholder="以http或https开头" v-model="form.linkUrl"></el-input>
                  </el-form-item>
                  <el-form-item label="图文描述">
                    <el-input
                      maxlength="100"
                      placeholder="不多于100个汉字"
                      v-model="form.linkDesc"
                    ></el-input>
                  </el-form-item>
                  <el-form-item label="图文封面" prop="linkSrc">
                    <el-upload
                      action="#"
                      class="upload-demo"
                      :file-list="form.linkSrc"
                      :limit="1"
                      :on-remove="
                        file => {
                          uploadRemoveHandle(file, 'linkSrc');
                        }
                      "
                      :http-request="
                        res => {
                          uploadFileHandle(res, 'linkSrc');
                        }
                      "
                    >
                      <el-button size="small" type="primary" plain>上传文件</el-button>
                      <div slot="tip" class="keywords-tip wd-430">
                        仅支持PNG\JPEG\JPG\GIF格式，图片大小不超过2mb
                      </div>
                    </el-upload>
                  </el-form-item>
                </template>
                <el-form-item>
                  注意文字或附件至少需配置一项，否则将无法提交
                </el-form-item>
              </el-form>
            </div>
          </el-card>
        </div>
        <div class="dialog-footer_custom">
          <el-button @click="beforeClose">取消</el-button>
          <el-button type="primary" @click="confirmHandle" :loading="saveloading">确 定</el-button>
        </div>
      </el-dialog>
      <Appendix
        :appendixObj="appendixObj"
        v-if="AppendixStatus"
        :isEdit="isEditAppendix"
        @getData="getAppendixData"
        @close="closeAppendix"
      />
    </div>
    <div v-if="isShowCropper">
      <el-dialog
        append-to-body
        title="选择图片"
        :visible.sync="isShowCropper"
        width="1000px"
        top="100px"
        class="mp-tpl-dialog"
        :close-on-click-modal="false"
      >
        <template v-if="isShowCropper">
          <div style="height: 650px">
            <VueCropper
              ref="vue_cropper"
              :img="cropper.img"
              :canScale="true"
              :autoCrop="true"
              :autoCropWidth="750"
              :autoCropHeight="cropper.autoCropHeight"
            ></VueCropper>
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
import PicCanvas from "./pic-canvas";
import System from "mp.sys";
import { uploadImg, uploadFileQW } from "../utils/img";
import { getRes, updateRes } from "../api/system";
import { VueCropper } from "vue-cropper";
import { inputTransText, getFieldsHandle } from "@/components/MpMsgShared/utils/message";
import { getSysfunctionUrlByObj, GetShortUrl, getBizEventConfig } from "../api/message";
import CKEditor from "@ckeditor/ckeditor5-vue2";
import ClassicEditor from "./InEditor/core/ckeditor";
import MyUploadAdapter from "./InEditor/core/uploadadapter";
import Appendix from "./Appendix.vue";
const modelForm = {
  title: "",
  desc: "",
  src: [],
  env: "",
  miniapp: "",
  link: "",
  active: false,
  mediaId: "",
  funcId: "",
  resList: [{}]
};
const sysOption = [
  { value: 0, text: "不配置跳转地址", show: true },
  { value: 2, text: "自定义地址输入（小程序）", show: true },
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
    }
  },
  components: {
    PicCanvas,
    System,
    ckeditor: CKEditor.component,
    VueCropper,
    Appendix
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  data() {
    return {
      typeObj: {
        link: "图文消息",
        image: "图片",
        video: "视频",
        file: "文件",
        miniprogram: "小程序消息"
      },
      editor: ClassicEditor,
      refEditor: null,
      editorConfig: {
        htmlSupport: {
          allow: [
            {
              name: /.*/,
              attributes: true,
              classes: true,
              styles: true
            }
          ]
        },
        toolbar: {
          items: [
            "heading",
            "|",
            "bold",
            "italic",
            "underline",
            "strikethrough",

            "fontFamily",
            "fontsize",
            "fontColor",
            "fontBackgroundColor",
            "link",

            "|",
            //'indent',
            //'outdent',
            "bulletedList",
            "numberedList",
            "alignment",

            "uploadImage",
            "insertTable",

            "sourceEditing",
            "undo",
            "redo",

            "code",
            "subscript",
            "superscript",

            "specialCharacters"
            //"imageUpload",
            //'insertImage',
          ],
          removeItems: ["blockQuote", "mediaEmbed"]
        },
        link: {
          addTargetToExternalLinks: true
        },
        list: {
          properties: {
            styles: true,
            startIndex: true,
            reversed: true
          }
        },
        shouldNotGroupWhenFull: true,

        placeholder: "请输入模板内容",
        language: "zh-cn",
        fontSize: {
          options: ["9px", "10px", "11px", "12px", "13px", "14px", "15px"]
        },
        fontColor: {
          // Display 6 columns in the color grid.
          columns: 6,
          // And 12 document colors (2 rows of them).
          documentColors: 12
        }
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
      form: {
        title: "",
        desc: "",
        src: [], //图片地址
        linkUrl: "",
        videoSrc: [],
        linkSrc: [],
        linkDesc: "",
        msgtype: "text"
      },
      rules: {
        title: [{ required: true, trigger: "blur", message: "请输入模板标题" }],
        content: [{ required: true, trigger: "blur", message: "请输入模板内容" }],
        desc: [{ required: true, trigger: "blur", message: "请输入正文内容" }],
        linkUrl: [
          { required: true, trigger: "blur", message: "请输入图文链接" },
          {
            validator: (rule, value, callback) => {
              if (new RegExp(/[http\/*]/).test(value)) {
                callback();
              } else {
                callback(new Error("链接格式不正确！"));
              }
            }
          }
        ],
        linkDesc: [{ required: true, trigger: "blur", message: "请输入图文标题" }],
        videoSrc: [
          { required: true, trigger: "change", message: "请选择封面图片" },
          {
            validator: (rule, value, callback) => {
              if (!value || !value.length) {
                callback(new Error("请选择视频"));
              } else if (!value[0] || !value[0].fullPath) {
                callback(new Error("请选择视频"));
              }
              callback();
            }
          }
        ],
        src: [
          { required: true, trigger: "change", message: "请选择图片" },
          {
            validator: (rule, value, callback) => {
              if (!value || !value.length) {
                callback(new Error("请选择图片"));
              } else if (!value[0] || !value[0].path) {
                callback(new Error("请选择图片"));
              }
              callback();
            }
          }
        ],
        linkSrc: [
          { required: true, trigger: "change", message: "请选择封面图片" },
          {
            validator: (rule, value, callback) => {
              if (!value || !value.length) {
                callback(new Error("请选择图片"));
              } else if (!value[0] || !value[0].path) {
                callback(new Error("请选择图片"));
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
      filetypesimage: ["PNG", "JPEG", "JPG", "GIF"],
      filetypesvideo: ["MP4"],
      filetypeslink: ["PNG", "JPEG", "JPG", "GIF"],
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
  mounted() {},
  methods: {
    changeMsgtype() {
      this.$refs["form1"].clearValidate();
    },
    editAppendix(index) {
      this.appendixObj = this.appendixList[index];
      this.appendixIndex = index;
      this.isEditAppendix = true;
      this.showAppendix();
    },
    deleteAppendix(index) {
      this.appendixList.splice(index, 1);
    },
    getAppendixData(data) {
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
    closeAppendix() {
      this.AppendixStatus = false;
    },
    showAppendix() {
      this.AppendixStatus = true;
    },
    onEditorReady(editor) {
      this.refEditor = editor;
      editor.plugins.get("FileRepository").createUploadAdapter = loader => {
        return new MyUploadAdapter(loader);
      };
    },
    radioCHangeHandle(val) {
      // console.log(val)
      this.cursorindex = val;
      this.cursorProp = "title";
      this.enteredlength = this[`form${val}`].title.length;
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
      let { cursorindex, cursorProp, enteredlength } = this;
      const str = this[`form${cursorindex}`][cursorProp];
      const newstr = str.slice(0, enteredlength) + `${shorturl}`;
      this[`form${cursorindex}`][cursorProp] = newstr + str.slice(enteredlength);
      this.enteredlength = newstr.length;
      this.$refs[`form${cursorindex}_${cursorProp}`].focus();
      this.transHandle(this[`form${cursorindex}`][cursorProp]);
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
    getFields(isEdit) {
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
      if (isEdit) {
        this.initTransLabels();
      }
    },
    initEnteredLength() {
      let { keyindex } = this;
      let { keylist } = this.subform;
      keylist.forEach(item => {
        var val = item.value.replace(/{{[^}{]*}}/gi, "");
        item.enteredlength = val.length;
      });
    },
    onEditorInput($event, prop) {
      this.cursorProp = prop;
      this.transHandle(this.refEditor.getData());
    },
    //关键字文本框聚焦事件
    focusHandle($event, prop) {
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
    inputHandle($event, prop) {
      this.cursorProp = prop;
      this.enteredlength = $event.length;

      this.transHandle(this[`form${this.cursorindex}`][this.cursorProp]);
    },
    //关键字文本框点击事件
    clickHandle($event, prop) {
      this.cursorProp = prop;
      this.enteredlength = $event.target.selectionStart;
    },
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
    //{{ProductName}}->{{商品名称}}
    //业务字段label转换业务字段name
    labelTransName(value) {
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
    initTransLabels() {
      const { fields } = this;
      const { __title, __desc, __content } = this[`form${this.currentType}`];
      if (__title) {
        let title = this.labelTransName(__title);
        let _title = this.inputTransText(title, fields);
        this[`form${this.currentType}`].title = title;
        this[`form${this.currentType}`]._title = _title;
      }
      if (__desc) {
        let desc = this.labelTransName(__desc);
        let _desc = this.inputTransText(desc, fields);
        this[`form${this.currentType}`].desc = desc;
        this[`form${this.currentType}`]._desc = _desc;
      }
      if (__content) {
        let content = this.labelTransName(__content);
        let _content = this.inputTransText(content, fields);
        this[`form${this.currentType}`].content = content;
        this[`form${this.currentType}`]._content = _content;
      }
    },
    //可选字段点击事件
    selectFieldHandle(item) {
      let { name, type } = item;
      let { cursorindex, cursorProp, enteredlength } = this;

      if (cursorProp === "content" && cursorindex === 1) {
        const editor = this.refEditor;
        const viewFragment =
          type == 4096
            ? editor.data.htmlProcessor.toView(`<img src="{{${name}}}" />`)
            : editor.data.htmlProcessor.toView(`<span>{{${name}}}</span>`);
        const modelFragment = editor.data.toModel(viewFragment);
        editor.model.insertContent(modelFragment);
        this.transHandle(editor.getData());
        return;
      }

      const str = this[`form${cursorindex}`][cursorProp];
      const newstr = str.slice(0, enteredlength) + `{{${name}}}`;
      this[`form${cursorindex}`][cursorProp] = newstr + str.slice(enteredlength);
      this.enteredlength = newstr.length;
      this.$refs[`form${cursorindex}_${cursorProp}`].focus();
      this.transHandle(this[`form${cursorindex}`][cursorProp]);
    },
    //文本框输入东西转换成左边显示的内容和提交给后台的内容，两个不一样
    transHandle(newvalue) {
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
    resetForms() {},
    async confirmHandle() {
      if (this.imgLoading) {
        this.$message.error("图片正在上传中，请等待");
        return;
      }
      this.$refs[`form1`].validate((valid, error) => {
        if (!valid) {
          return;
        }
        this.saveFile();
      });
    },
    saveFile() {
      const dataitem = this.dataitem;
      const _form = this[`form`];
      // this.appendixList = [...this.handleData()];
      this.appendixList = this.handleData();
      let result = {
        ...dataitem,
        coverImg: "",
        note: this.form.desc,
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
    },
    handleData() {
      let data = {};
      let { form } = this;
      if (form.msgtype == "image") {
        let arr = [];
        arr = form.src.map((item, index) => {
          let dataObj = {
            msgtype: "image",
            image: {
              imgUrl: form.src[index]?.path,
              attachName: form.src[index]?.name
            }
          };
          return { ...dataObj };
        });
        return [...arr];
      } else if (form.msgtype == "link") {
        data = {
          msgtype: "link",
          link: {
            url: form.linkUrl,
            imgUrl: form.linkSrc[0]?.path,
            title: form.linkDesc,
            attachName: form.linkSrc[0]?.name
          }
        };
      } else if (form.msgtype == "video") {
        data = {
          msgtype: "video",
          video: {
            videoUrl: form.videoSrc[0]?.fullPath,
            attachName: form.videoSrc[0]?.name
          }
        };
      }
      return [{ ...data }];
    },
    handEditData(dataMap) {
      console.log(dataMap);
      if (dataMap.length == 0) return;
      let _form = dataMap[0];
      this.form.msgtype = _form.msgtype || "text";
      if (_form.msgtype == "image") {
        // this.form.src = [{ path: _form.image.imgUrl, name: _form.image.attachName }];
        this.form.src = dataMap.map(item => {
          let dataObj = {
            path: item.image.imgUrl,
            name: item.image.attachName
          };
          return dataObj;
        });
      } else if (_form.msgtype == "link") {
        this.form.linkUrl = _form.link.url;
        this.form.linkSrc = [{ path: _form.link.imgUrl, name: _form.link.attachName }];
        this.form.linkDesc = _form.link.title;
      } else if (this.form.msgtype == "video") {
        this.form.videoSrc = [
          {
            path: _form.video.videoUrl,
            fullPath: _form.video.videoUrl,
            name: _form.video.attachName
          }
        ];
      }
    },
    async show(
      isEditTem,
      { dataitem, channelindex, templateConfigsindex, eventId, channelId } = {}
    ) {
      this.isEditTem = isEditTem;
      this.dataitem = _.cloneDeep(dataitem);

      if (isEditTem) {
        this.channelindex = channelindex;
        this.templateConfigsindex = templateConfigsindex;
        const { title, dataMap } = dataitem;
        this.form.title = title;
        this.form.desc = dataitem.note;
        this.handEditData(JSON.parse(dataMap));
      } else {
        this.channelindex = "";
        this.templateConfigsindex = "";
        // this.subform.sceneDesc = "";
        this.resList = [{}];
        Object.assign(this.$data, this.$options.data());
        this.channelId = channelId;
        this.getBizEventConfig(eventId, channelId);
      }
      this.getFields(isEditTem);
      this.isShowTemTpl = true;
    },
    getBizEventConfig(eventId, channelId, navigateType, index) {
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
    beforeClose() {
      this.isShowTemTpl = false;
      this.resetForms();
      this.$emit('closeDialog')
    },
    typeHandle(CmsType) {
      //
    },
    getImageInfo(file) {
      return new Promise((resolve, reject) => {
        const reader = new FileReader()
        reader.readAsDataURL(file)
        reader.onloadend = (e) => {
          const imgBase64 = e.target.result
          const img = new Image()
          img.src = imgBase64
          img.onload = () => {
            resolve({ width: img.naturalWidth, height: img.naturalHeight })
          }
        }
      })
    },
    getAudioDuration(content) {
      return new Promise((resolve, reject) => {
        const url = URL.createObjectURL(content)
        const audioElement = new Audio(url)
        audioElement.addEventListener("loadedmetadata", function (_event) {
          resolve(parseInt(audioElement.duration))
        })
      })
    },
    beforeUpload([res, index]) {
      const { type, size } = res.file;
      let typeflag = this[`filetypes${this.form.msgtype}`].some(f => {
        return type.includes(f.toLowerCase());
      });
      let sizeflag = true;
      console.log(typeflag);
      if (!typeflag) {
        this.$message.error(`仅支持${this[`filetypes${this.form.msgtype}`].join("/")}格式!`);
        return false;
      }
      sizeflag = size <= 10 * 1024 * 1024;
      if (!sizeflag) {
        this.$message.error(`超出文件大小限制!`);
        return false;
      }
      return typeflag && sizeflag;
    },
    async uploadFileHandle(val, index) {
      if (!this.beforeUpload(arguments)) {
        if (index == "src") {
          this.form.src = this.form.src.filter(item => {
            return item.name != val.name;
          });
        } else {
          this.form[index] = [];
        }

        return;
      }
      if(index === 'src') {
        const { width, height } = await this.getImageInfo(val.file)
        if(width > 1440 || height > 1080) {
          this.$message.error(`图片不可超过1440*1080像素!`);
          this.form.src = this.form.src.filter(item => {
            return item.name != val.name;
          });
          return false;
        }
      }
      console.log(this.beforeUpload(arguments))
      let file = val.file;
      // this.cropper.img = URL.createObjectURL(new Blob([val.file]));
      // this.cropper.prop = index;
      // this.cropper.fileName = file.name;
      // this.isShowCropper = true;
      try {
        this.imgLoading = true;
        const res = await uploadImg({ file: file });
        this.imgLoading = false;
        const { path, prev } = res;
        if (index == "src") {
          this.form[index] = [
            ...this.form[index],
            {
              name: file.name,
              path: prev,
              prev: path
            }
          ];
        } else {
          this.form[index] = [
            {
              name: file.name,
              path: prev,
              prev: path
            }
          ];
        }
      } catch (error) {
        this.imgLoading = false;
      }
    },
    async uploadTextFile(val, index) {
      if (!this.beforeUpload(arguments)) {
        this.form[index] = [];
        return;
      }
      const duration = await this.getAudioDuration(val.file)
      if(duration > 30) {
        this.$message.error(`视频最长不可超过30秒!`);
        this.form[index] = [];
        return;
      }
      let file = val.file;
      const res = await uploadFileQW({ file });
      console.log(res);
      const { fullPath, prev, path } = res;
      this.form[index] = [{ name: file.name, src: prev, _src: path, fullPath }];
    },
    uploadRemoveHandle(val, index, fileList) {
      if (index == "src") {
        this.form.src = this.form.src.filter(item => {
          return item.name != val.name;
        });
      } else {
        this.form[index] = [];
      }
    },
    confirmCropperHandle() {
      this.$refs["vue_cropper"].getCropBlob(async data => {
        const val = new window.File([data], "1.png", { type: data.type });
        const res = await uploadImg({ file: val });
        const { path, prev } = res;
        if (this.cropper.prop == "src") {
          this.form[this.cropper.prop] = [
            ...this.form[this.cropper.prop],
            {
              name: this.cropper.fileName,
              path: prev,
              prev: path
            }
          ];
        } else {
          this.form[this.cropper.prop] = [
            {
              name: this.cropper.fileName,
              path: prev,
              prev: path
            }
          ];
        }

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
} /* 滚动条的滑轨背景颜色 */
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
        align-items: center;
        .type2_left {
          flex: 1;
          margin-left: 10px;
          font-weight: bold;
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
.video {
  border: 1px solid #ccc;
}
</style>
