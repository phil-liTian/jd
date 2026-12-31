<template>
  <div>
    <div v-if="isShowTemTpl">
      <el-dialog
        append-to-body
        title="应用内消息 模板配置"
        :visible.sync="isShowTemTpl"
        :before-close="beforeClose"
        width="1340px"
        top="50px"
        class="mp-tpl-dialog no_footer"
      >
        <div style="margin-bottom: 20px;display: inline-flex" class="inner_form">
          <el-card class="box-card left-keycard mg-l-10" style="height: 450px">
            <div class="content-box" v-show="currentType === 1">
              <div class="s-list">
                <div class="select-box">
                  <div class="bot-content">
                    <div class="_span">{{form1._title || '标题内容'}}</div>
                    <PicCanvas :w="254" :h="170" v-if="!form1.src.length" />
                    <img :src="form1.src[0].src" width="254px" height="170px" v-else>
                    <div class="_p" v-show="form1.desc" v-html="form1._desc"></div>
                    <div class="_b">点击前往<i class="el-icon-arrow-right" style="color: #ccc;font-size: 16px"></i></div>
                  </div>
                </div>
              </div>
            </div>
            <div class="content-box" v-show="currentType === 2" style="line-height: 0">
              <div class="bot-content">
                <div class="_span">{{form2._title || '标题内容'}}</div>
                <div class="_p" v-show="form2.content" v-html="form2._content"></div>
                <div class="_b">点击前往<i class="el-icon-arrow-right" style="color: #ccc;font-size: 16px"></i></div>
              </div>
            </div>
            <div class="content-box" v-show="currentType === 3" style="line-height: 0">
              <div class="bot-content">
                <div class="_span">{{form3._title || '标题内容'}}</div>
                <PicCanvas :w="254" :h="170" v-if="!form3.src.length" />
                <img :src="form3.src[0].src" width="254px" v-else>
              </div>
            </div>
          </el-card>
          <el-card class="box-card box-keycard mg-l-10" style="min-width: 640px;width: 640px;height: 450px;overflow-y: scroll">
            <div class="form-content">
              <div class="f-t">模板内容配置</div>
              <el-form label-position="top" size="small">
                <el-form-item label="消息类型">
                  <el-radio-group v-model="currentType" @change="radioCHangeHandle">
                    <el-radio :label="Number(item)" v-for="(item) in Object.keys(type)" :key="item">{{ type[item] }}</el-radio>
                  </el-radio-group>
                </el-form-item>
              </el-form>
            </div>
            <div class="form-content" v-show="currentType === 1">
              <el-form :model="form1" ref="form1" :rules="rules" label-position="top" size="small">
                <el-form-item label="标题内容" prop="title">
                  <el-input v-model="form1.title" placeholder="不超过15个汉字" maxlength="15" ref="form1_title"
                    @click.native="clickHandle($event, 'title')"
                    @input="inputHandle($event, 'title')"
                    @focus="focusHandle($event, 'title')"
                  ></el-input>
                </el-form-item>
                <el-form-item label="封面图片" prop="src">
                  <mc-cropper 
                    @cropperRemove="cropperRemove" 
                    @cropperSubmit="cropperSubmit" 
                    index="form1" 
                    :list="form1.src"
                    :tip="`仅支持${ filetypes.join('/') }格式，图片不超过10mb，建议尺寸750*500px`" />
                </el-form-item>
                <el-form-item label="摘要" prop="desc">
                  <el-input type="textarea" v-model="form1.desc" placeholder="不超过60个汉字" maxlength="60" :rows="3" ref="form1_desc"
                    @click.native="clickHandle($event, 'desc')"
                    @input="inputHandle($event, 'desc')"
                    @focus="focusHandle($event, 'desc')"></el-input>
                </el-form-item>
                <el-form-item label="模板内容" prop="content">
                  <div style="width: 620px" class="live-snippet">
                    <ckeditor
                      :editor="editor"
                      v-model="form1.content"
                      :config="editorConfig"
                      @focus="focusHandle($event, 'content')"
                      @input="onEditorInput($event, 'content')"
                      @ready="onEditorReady"
                      ref="form1_content"
                    ></ckeditor>
                  </div>
                </el-form-item>
              </el-form>
            </div>
            <div class="form-content" v-show="currentType === 2">
              <el-form :model="form2" ref="form2" :rules="rules" label-position="top" size="small">
                <el-form-item label="模板标题" prop="title">
                  <el-input v-model="form2.title" placeholder="不超过15个汉字" maxlength="15" ref="form2_title"
                    @click.native="clickHandle($event, 'title')"
                    @input="inputHandle($event, 'title')"
                    @focus="focusHandle($event, 'title')"></el-input>
                </el-form-item>
                <el-form-item label="模板内容" prop="content">
                  <el-input type="textarea" v-model="form2.content" placeholder="不超过800个汉字" maxlength="800" :rows="4" ref="form2_content"
                    @click.native="clickHandle($event, 'content')"
                    @input="inputHandle($event, 'content')"
                    @focus="focusHandle($event, 'content')"></el-input>
                </el-form-item>
              </el-form>
            </div>
            <div class="form-content" v-show="currentType === 3">
              <el-form :model="form3" ref="form3" :rules="rules" label-position="top" size="small">
                <el-form-item label="模板标题" prop="title">
                  <el-input v-model="form3.title" placeholder="不超过15个汉字" maxlength="15" ref="form3_title"
                    @click.native="clickHandle($event, 'title')"
                    @input="inputHandle($event, 'title')"
                    @focus="focusHandle($event, 'title')"></el-input>
                </el-form-item>
                <el-form-item label="封面图片" prop="src">
                  <mc-cropper 
                    @cropperRemove="cropperRemove" 
                    @cropperSubmit="cropperSubmit" 
                    index="form3" 
                    :list="form3.src" 
                    :tip="`仅支持${ filetypes.join('/') }格式，图片不超过10mb，建议宽750px`" />
                </el-form-item>
              </el-form>
            </div>
          </el-card>
          <el-card class="box-card box-fieldcard mg-l-10" style="width: 320px;height: 450px;flex: none">
            <span class="card-arrow"></span>
            <div class="box-card-field" style="height: 450px;min-height: 450px;max-height: 450px;width: 100%">
              <div class="box-field">
                <p class="field-title">可选业务字段</p>
                <div class="box-field-con" style="max-height: 410px">
                  <p
                    class="field-item"
                    v-for="(item, index) in businessfield"
                    :key="index"
                    @click="selectFieldHandle(item)"
                  >
                    {{ item.name }}
                  </p>
                </div>
              </div>
              <div class="box-field">
                <p class="field-title">可选基础字段</p>
                <div class="box-field-con" style="max-height: 410px">
                  <p
                    class="field-item"
                    v-for="item in basefield"
                    :key="item.name"
                    @click="selectFieldHandle(item)"
                  >
                    {{ item.name }}
                  </p>
                </div>
              </div>
              <!-- <div class="box-field">
                <p class="field-title">添加页面</p>
                <div class="box-field-con">
                  <p class="field-item" @click="addH5Handle">H5页面</p>
                  <p class="field-item" @click="addAppletHandle">微信小程序页面</p>
                </div>
              </div> -->
            </div>
          </el-card>
        </div>
        <el-form :model="formOpenUrl" ref="formOpenUrl" size="small" label-width="170px">
          <el-form-item label="消息跳转地址" prop="link" :rules="{
            required: true, message: '请选择消息跳转地址', trigger: 'change'
          }">
            <system
              style="width: 100%"
              ref="formOpenUrlRef"
              :iscross="iscross"
              :isInline="false"
              :sysOption="sysOption"
              :isPianYi="true"
              :sysFuncId="formOpenUrl.funcId"
              :sysRes="formOpenUrl.resList[0]"
              :mallID="mallId"
              @typeHandle="typeHandle"
              v-if="formOpenUrl.resList && formOpenUrl.resList.length && formOpenUrl.show"
              tip="请选择消息跳转地址"
            ></system>
          </el-form-item>
        </el-form>
        <div class="dialog-footer_custom">
          <el-button @click="beforeClose">取消</el-button>
          <el-button type="primary" @click="confirmHandle" :loading="saveloading">确 定</el-button>
        </div>
      </el-dialog>
    </div>
    <div v-if="isShowAppletDialog">
      <el-dialog
        append-to-body
        title="添加微信小程序页面地址"
        :visible.sync="isShowAppletDialog"
        width="1200px"
        class="mp-tpl-dialog"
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
                :sysOption="sysOption"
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
                :sysOption="sysOption"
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
    <div v-if="isShowAppletDialog">
      <el-dialog
        append-to-body
        title="添加微信小程序页面地址"
        :visible.sync="isShowAppletDialog"
        width="1200px"
        class="mp-tpl-dialog"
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
                :sysOption="sysOption"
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
  </div>
</template>
<script>
import { mapGetters } from "vuex";
import PicCanvas from './pic-canvas'
import System from "mp.sys";
import { uploadImg, formatImgUrl } from "../utils/img";
import { getRes, updateRes } from "../api/system";
import mcCropper from './mcCropper.vue'
import { inputTransText, labelTransKeyWords, getFieldsHandle } from "@/components/MpMsgShared/utils/message";
import {
  getSysfunctionUrlByObj,
  GetShortUrl,
  getMiniAppList,
  getAllPrivateTemplate,
  getSinglePrivateTemplate,
  getBizEventConfig,
  mediaUploadForever,
  wxBatchTemplateUpload,
  mediaUploadTemp,
  imageTextUpload,
} from "../api/message";
import CKEditor from "@ckeditor/ckeditor5-vue2";
import ClassicEditor from "./InEditor/core/ckeditor";
import MyUploadAdapter from "./InEditor/core/uploadadapter";
const modelForm = {
  title: '',
  desc: '',
  src: [],
  env: '',
  miniapp: '',
  link: '',
  active: false,
  mediaId: '',
  funcId: '',
  resList: [{}],
}
const sysOption = [
  // { value: -1, text: "默认详情", show: false },
  { value: 0, text: "不配置跳转地址", show: true },
  { value: 1, text: "系统功能页面选择", show: true },
  { value: 2, text: "自定义地址输入（微信小程序其他页面）", show: true },
  { value: 3, text: "小程序跳转", show: false }
]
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
      default: "",
    }
  },
  components: {
    PicCanvas,
    System,
    ckeditor: CKEditor.component,
    mcCropper
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  data() {
    return {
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
        1: '图文消息', 2: '文字消息', 3: '图片消息',
      },
      currentType: 1,
      formOpenUrl: {
        link: '',
        funcId: '',
        resList: [{}],
        CmsType: '',
        show: false
      },
      form1: {
        title: '',
        desc: '',
        content: '',
        src: [],
        _title: '',
        _desc: '',
        _content: '',
        __title: '',
        __content: '',
        __desc: '',
      },
      form2: {
        title: '',
        content: '',
        _title: '',
        _content: '',
        __title: '',
        __content: '',
      },
      form3: {
        title: '',
        src: [] ,
        _title: '',
        __title: '',
      },
      rules: {
        title: [{required: true, trigger: "blur", message: "请输入模板标题"}],
        content: [{required: true, trigger: "blur", message: "请输入模板内容"}],
        desc: [{required: true, trigger: "blur", message: "请输入模板摘要"}],
        src: [
          {required: true, trigger: "change", message: "请选择封面图片"},
          {validator: (rule, value, callback) => {
            if(!value || !value.length) {
              callback(new Error('请选择封面图片'))
            } else if(!value[0] || !value[0].src) {
              callback(new Error('请选择封面图片'))
            }
            callback()
          }}
        ],
      },
      envOptions: [
        { label: "H5", value: 1 },
        { label: "微信小程序", value: 2 },
        { label: "第三方小程序", value: 3 }
      ],
      sysOption: [...sysOption],
      funcId: '',
      resList: [{}],
      sysDefaultTitle: '',
      hasDefault: false,
      redirectUrl: '',
      saveloading: false,
      channelindex: '',
      templateConfigsindex: '',
      filetypes: ['png', 'jpeg', 'jpg', 'gif'],
      //光标位置
      cursorindex: 1,
      cursorProp: 'title',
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
        img: '',
        autoCropHeight: 500,
        fixedBox: true,
        prop: 'form1',
        fileName: '',
      },
    };
  },
  mounted() {
    
  },
  methods: {
    onEditorReady(editor) {
      this.refEditor = editor;
      editor.plugins.get("FileRepository").createUploadAdapter = loader => {
        return new MyUploadAdapter(loader);
      };
    },
    radioCHangeHandle(val) {
      // console.log(val)
      this.cursorindex = val
      this.cursorProp = 'title'
      this.enteredlength = this[`form${val}`].title.length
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
      const str = this[`form${cursorindex}`][cursorProp]
      const newstr = str.slice(0, enteredlength) + `${shorturl}`
      this[`form${cursorindex}`][cursorProp] = newstr + str.slice(enteredlength)
      this.enteredlength = newstr.length
      this.$refs[`form${cursorindex}_${cursorProp}`].focus()
      this.transHandle(this[`form${cursorindex}`][cursorProp])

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
      if(isEdit) {
        this.initTransLabels()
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
      this.cursorProp = prop
      this.transHandle(this.refEditor.getData());
    },
    //关键字文本框聚焦事件
    focusHandle($event, prop) {
      this.cursorProp = prop
      if(prop === 'content') {
        return
      }
      this.$nextTick(() => {
        $event.target.selectionStart = this.enteredlength;
        $event.target.selectionEnd = this.enteredlength;
        $event.target.setSelectionRange(this.enteredlength, this.enteredlength)
      });
    },
    //关键字文本框输入事件
    inputHandle($event, prop) {
      this.cursorProp = prop
      this.enteredlength = $event.length

      this.transHandle(this[`form${this.cursorindex}`][this.cursorProp]);
    },
    //关键字文本框点击事件
    clickHandle($event, prop) {
      this.cursorProp = prop
      this.enteredlength = $event.target.selectionStart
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
      const { fields } = this
      const { __title, __desc, __content } = this[`form${this.currentType}`]
      if(__title) {
        let title = this.labelTransName(__title)
        let _title = this.inputTransText(title, fields)
        this[`form${this.currentType}`].title = title
        this[`form${this.currentType}`]._title = _title
      }
      if(__desc) {
        let desc = this.labelTransName(__desc)
        let _desc = this.inputTransText(desc, fields)
        this[`form${this.currentType}`].desc = desc
        this[`form${this.currentType}`]._desc = _desc
      }
      if(__content) {
        let content = this.labelTransName(__content)
        let _content = this.inputTransText(content, fields)
        this[`form${this.currentType}`].content = content
        this[`form${this.currentType}`]._content = _content
      }
    },
    //可选字段点击事件
    selectFieldHandle(item) {
      
      let { name, type } = item;
      let { cursorindex, cursorProp, enteredlength } = this;

      if (cursorProp === 'content' && cursorindex === 1) {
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

      const str = this[`form${cursorindex}`][cursorProp]
      const newstr = str.slice(0, enteredlength) + `{{${name}}}`
      this[`form${cursorindex}`][cursorProp] = newstr + str.slice(enteredlength)
      this.enteredlength = newstr.length
      this.$refs[`form${cursorindex}_${cursorProp}`].focus()
      this.transHandle(this[`form${cursorindex}`][cursorProp])

    },
    //文本框输入东西转换成左边显示的内容和提交给后台的内容，两个不一样
    transHandle(newvalue) {
      let { fields, cursorindex, cursorProp } = this;

      let newshowtext = this.inputTransText(newvalue, fields);
      let newlabeltext = this.inputTransLabel(newvalue);

      if((cursorProp === 'desc' && newshowtext && cursorindex ==1) || (cursorProp === 'content' && newshowtext && cursorindex ==2)) {
        let newString = newshowtext.replace(/\n/g, '_@').replace(/\r/g, '_#')
        newString = newString.replace(/_#_@/g, '<br/>') // IE7-8
        newString = newString.replace(/_@/g, '<br/>') // IE9、FF、chrome
        newString = newString.replace(/\s/g, '&nbsp;') // 空格处理
        newshowtext = newString
      }

      this[`form${cursorindex}`][`_${cursorProp}`] = newshowtext
      this[`form${cursorindex}`][`__${cursorProp}`] = newlabeltext

    },
    resetForms() {
      this.formOpenUrl = {
        link: '',
        funcId: '',
        resList: [{}],
        CmsType: '',
        show: false
      }
      this.form1 = {
        title: '',
        desc: '',
        content: '',
        src: [],
        _title: '',
        _desc: '',
        _content: '',
        __title: '',
        __content: '',
        __desc: '',
      }
      this.form2 = {
        title: '',
        content: '',
        _title: '',
        _content: '',
        __title: '',
        __content: '',
      },
      this.form3 = {
        title: '',
        src: [] ,
        _title: '',
        __title: '',
      }
    },
    async confirmHandle() {
      let that = this;
      this.$refs[`form${this.currentType}`].validate((valid, error) => {
        this.$refs.formOpenUrlRef.getRefForm().validate(async (svalid, error) => {
          if (!svalid || !valid) {
            return false;
          }
          let data = that.$refs.formOpenUrlRef.getData();
          data = { ...data, MallID: this.mallId };

          let {
            ResDesc: sysFuncTitle,
            CmsType,
            Miniprogram: { ExtraData: url }
          } = data;
          let updateList = [data];
          let res = await updateRes({ updateList });
          let [sysFuncId] = res.d || [];
          if (CmsType == -1) {
            sysFuncId = -1;
            sysFuncTitle = this.sysDefaultTitle;
          }
          const _form = this[`form${this.currentType}`]
          const dataitem = this.dataitem
          let result = {
            ...dataitem,
            coverImg: _form.src?_form.src[0].src:'',
            messageType: this.currentType,
            dataMap: _form.__content?_form.__content:'',
            redirectUrl: this.redirectUrl,
            summary: _form.__desc?_form.__desc:'',
            sysFuncId,
            sysFuncTitle,
            title: _form.__title?_form.__title:'',
            templateConfigsindex: this.templateConfigsindex,
            channelindex: this.channelindex
          };
          that.isShowTemTpl = false;
          that.$emit("getInfo", result);
          that.resetForms()
        });
      });
    },
    async show(isEditTem, { dataitem, channelindex, templateConfigsindex, eventId, channelId } = {}) {
      this.isEditTem = isEditTem
      this.dataitem = dataitem
      if (isEditTem) {
        this.channelindex = channelindex;
        this.templateConfigsindex = templateConfigsindex;
        this.currentType = dataitem.messageType
        this.cursorindex = this.currentType
        const { title, summary, coverImg, dataMap } = dataitem
        this[`form${this.currentType}`] = {
          title: '',
          desc: '',
          content: '',
          src: [{
            src: coverImg,//formatImgUrl(coverImg, 750, 500)
            _src: coverImg,
            name: coverImg.split('/')[4]
          }],
          _title: '',
          _desc: '',
          _content: '',
          __title: title,
          __content: dataMap,
          __desc: summary, 
        }
        let { sysFuncId, navigateType } = dataitem;
        this.getBizEventConfig(eventId, channelId, navigateType);
        if (sysFuncId == -1) {
          this.formOpenUrl.funcId = -1;
          this.subform.CmsType = -1;
        } else {
          this.formOpenUrl.funcId = "";

          let resIDList = [sysFuncId];
          getRes({ resIDList }).then(res => {
            const data = res?.d || [{}];
            let [CmsType = ""] = data;
            this.subform.CmsType = CmsType;
            this.formOpenUrl.resList = data;
          });
        }
      } else {
        this.channelindex = "";
        this.templateConfigsindex = "";
        // this.subform.sceneDesc = "";
        this.resList = [{}];
        Object.assign(this.$data, this.$options.data())
        this.getBizEventConfig(eventId, channelId)
      }
      this.getFields(isEditTem);
      this.isShowTemTpl = true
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
          this.formOpenUrl.show = true
        }
      });
    },
    beforeClose() {
      this.isShowTemTpl = false
      this.resetForms()
      this.$emit('closeDialog')
    },
    typeHandle(CmsType) {
      //
    },
    
    beforeUpload([res, index]) {
      const { type, size } = res.file
      let typeflag = this.filetypes.some(f => {
        return type.includes(f.toLowerCase())
      })
      let sizeflag = true
      if (!typeflag) {
        this.$message.error(`仅支持${this.filetypes.join('/')}格式!`);
        return false
      }
      if (index === 'form3') {
        sizeflag = size <= 10*1024*1024
      }else {
        sizeflag = true
      }
      if (!sizeflag) {
        this.$message.error(`超出图片大小限制!`);
        return false
      }
      return typeflag && sizeflag
    },
    async uploadFileHandle(val, index) {
      if(!this.beforeUpload(arguments)) {
        return
      }
      let file = val.file;
      this.cropper.img = URL.createObjectURL(new Blob([val.file]))
      this.cropper.prop = index
      this.cropper.fileName = file.name
      this.isShowCropper = true
    },
    uploadRemoveHandle(val, index) {
      this[index].src = []
    },
    cropperSubmit(res) {
      this[res.index].src = [res]
    },
    cropperRemove(index) {
      this[index].src = []
    },
    confirmCropperHandle() {
      this.$refs['vue_cropper'].getCropBlob(async data => {
        const val = new window.File([data], '1.png', {type: data.type})
        const res = await uploadImg({file: val})
        const { path, prev } = res
        this[this.cropper.prop].src = [{
          name: this.cropper.fileName,
          src: prev,
          _src: path
        }]
        this.isShowCropper = false
      })
    },
  },
};
</script>
<style scoped lang="scss">
.inner-formitem {
  ::v-deep .el-form-item__content {
    margin-left: 0!important;
  }
  ::v-deep .result-offset .el-thirditem {
    margin-left: 0!important;
  }
  ::v-deep .el-select {
    width: 100%!important;
  }
  ::v-deep .el-input {
    width: 100%!important;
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
      color: #409EFF;
      transition: all 0.15s;
    }
    &::after {
      content: '';
      display: block;
      line-height: 0;
      position: absolute;
      z-index: 1;
      width: 100%;
      height: 100%;
      background: rgba($color: #409EFF, $alpha: 0.2);
      border: 1px solid #409EFF;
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
.no-selected {
  user-select: none;
}
.mp-dialog-title {
  display: flex;
}
.tem-detailinfo {
  border: 1px solid #ddd;
  border-radius: 5px;
  .detailinfo-top {
    display: flex;
    align-items: center;
    font-size: 15px;
    color: #000;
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
    font-size: 15px;
    padding: 13px 0px;
    color: #000;
  }
  .detailinfo-bot {
    padding: 10px;
    border-top: 1px solid #ddd;
    .view-detail {
      display: flex;
      align-items: center;
      justify-content: space-between;
    }
  }
  .detailinfo-item {
    display: flex;
    font-size: 15px;
    line-height: 1.5;
    padding: 3px 0px;
    .item-tit {
      font-family: sans-serif;
      color: #7f7f7f;
      line-height: 1.5;
      height: 22px;
      &::after {
        display: inline-block;
        width: 100%;
        content: "";
        height: 0;
      }
    }
    .item-text {
      flex: 2;
      line-height: 1.5;
      color: #000;
      padding-left: 10px;
      text-overflow: -o-ellipsis-lastline;
      overflow: hidden;
      text-overflow: ellipsis;
      display: -webkit-box;
      -webkit-line-clamp: 2;
      line-clamp: 2;
      -webkit-box-orient: vertical;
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
  font-size: 15px;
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
.box-card-title {
  .card-left-title {
    font-size: 15px;
  }
  .datalist-bottip {
    color: #7f7f7f;
  }
}
.keywords-tip {
  color: #707979;
  line-height: normal;
}
.pg-pagination-box {
  text-align: right;
}
.drag-context {
  max-height: 360px;
  min-height: 360px;
  overflow-y: auto;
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
  width: 300px;
  height: 600px;
}
.f-t {
  font-size: 16px;
}
</style>
