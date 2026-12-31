<template>
  <div>
    <div v-if="isShowTemTpl">
      <el-dialog
        append-to-body
        title="微信群发消息 模板配置"
        :visible.sync="isShowTemTpl"
        :before-close="beforeClose"
        width="1230px"
        top="50px"
        class="mp-tpl-dialog no_footer"
      >
        <div class="box-card-container inner_form">
          <el-card class="box-card left-keycard mg-l-10">
            <div class="switch-title">
              <el-popover
                placement="bottom-start"
                popper-class="reference_pop"
                width="80"
                v-model="popSelect"
                trigger="click">
                <div class="el-select-dropdown__wrap el-scrollbar__wrap">
                  <ul class="el-scrollbar__view el-select-dropdown__list">
                    <li class="el-select-dropdown__item" v-for="item in types" :key="item.value" @click="switchHandle(item.value)"><span>{{ item.label }}</span></li>
                  </ul>
                </div>
                <el-link class="no-selected" slot="reference" type="primary" :underline="false">{{ type[currentType] }}<i class="el-icon-sort el-icon--right"></i> </el-link>
              </el-popover>
            </div>
            <div class="content-box" v-show="currentType === 2" style="line-height: 0">
              <div class="bot-content" v-if="form1.title || form1.content">
                <div class="_span" v-show="form1.title">{{form1.title}}</div>
                <div class="_p" v-show="form1.content">{{form1.content}}</div>
              </div>
            </div>
            <div class="content-box" v-show="currentType === 3" style="line-height: 0">
              <PicCanvas :w="274" :h="183" v-if="!form2.src.length" />
              <img :src="form2.src[0].url" width="274px" v-else>
              <div class="bot-content" v-if="form2.title">
                <div class="_span">{{form2.title}}</div>
              </div>
            </div>
            <div class="content-box" v-show="currentType === 1">
              <div class="s-list">
                <div class="select-box" :class="{'active': form3.subs[0].active}" @click="activeHandle(0)">
                  <PicCanvas :w="274" :h="183" v-if="!form3.subs[0].src.length" />
                  <img :src="form3.subs[0].src[0].url" width="274px" height="183px" v-else>
                  <div class="top-txt" v-if="form3.subs[0].title && form3.subs.length > 1"><div class="_span">{{form3.subs[0].title}}</div></div>
                  <div class="bot-content" v-if="form3.subs[0].title && form3.subs.length === 1">
                    <div class="_span">{{form3.subs[0].title}}</div>
                    <div class="_p" v-show="form3.subs[0].desc">{{form3.subs[0].desc}}</div>
                  </div>
                </div>
                <div class="s-item" v-for="(item, index) in form3.subs" :key="index">
                  <template v-if="index > 0">
                    <div class="select-box" :class="{'active': item.active}" @click="activeHandle(index)">
                      <div class="s-box">
                        <div class="s-t">{{ item.title || '标题' }}</div>
                        <div class="s-p">
                          <PicCanvas :w="40" :h="40" v-if="!item.src.length" />
                          <img :src="item.src[0].url" width="42px" height="42px" v-else>
                        </div>
                      </div>
                      <i class="el-icon-delete del-icon" @click.stop="delHandle(index)"></i>
                    </div>
                  </template>
                </div>
              </div>
              <div class="add-btn">
                <el-button class="btn" type="primary" icon="el-icon-plus" @click="addForm3Item" :disabled="form3.subs.length >= 6">新建消息</el-button>
              </div>
            </div>
          </el-card>
          <el-card class="box-card box-keycard mg-l-10">
            <div class="form-content" v-show="currentType === 2">
              <el-form :model="form1" ref="form1" :rules="rules" label-position="top" size="small">
                <!-- <el-form-item label="模板标题" prop="title">
                  <el-input v-model="form1.title" placeholder="不超过150个汉字" maxlength="150"></el-input>
                </el-form-item> -->
                <el-form-item label="模板内容" prop="content">
                  <el-input type="textarea" v-model="form1.content" placeholder="不超过300个汉字" maxlength="300" :rows="4"></el-input>
                </el-form-item>
              </el-form>
            </div>
            <div class="form-content" v-show="currentType === 3">
              <el-form :model="form2" ref="form2" :rules="rules" label-position="top" size="small">
                <!-- <el-form-item label="模板标题" prop="title">
                  <el-input v-model="form2.title" placeholder="不超过150个汉字" maxlength="150"></el-input>
                </el-form-item> -->
                <el-form-item label="封面图片" prop="src">
                  <el-upload 
                    action="#" 
                    class="upload-demo"
                    :file-list="form2.src"
                    :limit="1"
                    :on-remove="
                      file => {
                        uploadRemoveHandle(file)
                      }
                    "
                    :on-change="
                      file => {
                        uploadChangeHandle(file)
                      }
                    "
                    :http-request="
                      res => {
                        uploadFileHandle(res)
                      }
                    "
                  >
                    <el-button size="small" type="primary" plain>上传文件</el-button>
                    <div slot="tip" class="keywords-tip wd-430">仅支持{{ filetypes.join('/') }}格式，图片不超过10mb</div>
                  </el-upload>
                </el-form-item>
              </el-form>
            </div>
            <div class="form-content" v-show="currentType === 1">
              <div class="f-t">模板内容配置</div>
              <el-form :model="form3" ref="form3" :rules="rules" label-position="top" size="small">
                <div v-for="(item, index) in form3.subs" :key="index">
                  <div v-show="item.active">
                    <el-form-item label="标题内容" :prop="'subs.'+index+'.title'" :rules="{
                      required: true, message: '请输入模板标题', trigger: 'blur'
                    }">
                      <el-input v-model="item.title" placeholder="不超过64个汉字" maxlength="64"></el-input>
                    </el-form-item>
                    <el-form-item label="正文内容" :prop="'subs.'+index+'.content'" :rules="{
                      required: true, message: '请输入正文内容', trigger: 'blur'
                    }">
                      <div style="width: 620px;max-width: 100%" class="live-snippet">
                        <ckeditor
                          :editor="editor"
                          v-model="form3.subs[index].content"
                          :config="editorConfig"
                          @ready="onEditorReady"
                          @blur="onEditorBlur($event, index)"
                        ></ckeditor>
                      </div>
                    </el-form-item>
                    <el-form-item label="摘要" :prop="'subs.'+index+'.desc'" v-if="index === 0" :rules="{
                      required: true, message: '请输入模板摘要', trigger: 'blur'
                    }">
                      <el-input type="textarea" v-model="item.desc" placeholder="不超过120个汉字" maxlength="120" :rows="3"></el-input>
                    </el-form-item>
                    <el-form-item label="封面图片" :prop="'subs.'+index+'.src'" :rules="[{required: true, message: '请选择封面图片', trigger: 'blur'}, {
                      validator: (rule, value, callback) => {
                        if(!value || !value.length) {
                          callback(new Error('请选择封面图片'))
                        } else if(!value[0] || !value[0].url) {
                          callback(new Error('请选择封面图片'))
                        }
                        callback()
                      }
                    }]">
                      <el-upload 
                        action="#" 
                        class="upload-demo"
                        :file-list="form3.subs[index].src"
                        :limit="1"
                        :on-remove="
                          file => {
                            uploadRemoveHandle(file, index)
                          }
                        "
                        :http-request="
                          res => {
                            uploadFileHandle(res, index)
                          }
                        "
                      >
                        <el-button size="small" type="primary" plain>上传文件</el-button>
                        <div slot="tip" class="keywords-tip wd-430" v-if="index === 0">仅支持{{ filetypes.join('/') }}格式，建议尺寸750*500px，图片大小不超过64kb</div>
                        <div slot="tip" class="keywords-tip wd-430" v-if="index !== 0">仅支持{{ filetypes.join('/') }}格式，建议尺寸500*500px，图片大小不超过64kb</div>
                      </el-upload>
                    </el-form-item>
                    <el-form-item label="阅读原文跳转" :prop="'subs.'+index+'.env'" :rules="{
                      required: true, message: '请选择阅读原文跳转', trigger: 'change'
                    }">
                      <el-select v-model="item.env" clearable style="width: 100%" @change="typeChangeHandle($event, index)">
                        <el-option v-for="i in envOptions"
                          :key="i.value"
                          :label="i.label"
                          :value="i.value">
                        </el-option>
                      </el-select>
                    </el-form-item>
                    <el-form-item label="选择微信小程序" :prop="'subs.'+index+'.miniapp'" v-if="item.env === 2" :rules="{
                      required: true, message: '请选择微信小程序', trigger: 'change'
                    }">
                      <el-select v-model="item.miniapp" clearable style="width: 100%">
                        <el-option
                          v-for="item in appletoptions"
                          :key="item.name"
                          :label="`${item.name} (${item.appId}) `"
                          :value="item.appId"
                        >
                        </el-option>
                      </el-select>
                    </el-form-item>
                    <el-form-item label="消息跳转地址" :prop="'subs.'+index+'.link'" class="inner-formitem" :rules="{
                      required: true, message: '请选择消息跳转地址', trigger: 'change'
                    }">
                      <system
                        style="width: 100%"
                        :ref="`editSys-${index}`"
                        :iscross="iscross"
                        :isInline="false"
                        :sysOption="sysOption"
                        :isPianYi="true"
                        :sysFuncId="item.funcId"
                        :sysRes="item.resList[0]"
                        :mallID="mallId"
                        @typeHandle="typeHandle"
                        v-if="item.resList && item.resList.length"
                        tip="请选择消息跳转地址"
                      ></system>
                    </el-form-item>
                  </div>
                </div>
              </el-form>
            </div>
          </el-card>
        </div>
        <div class="dialog-footer_custom">
          <el-button @click="beforeClose">取消</el-button>
          <el-button type="primary" @click="confirmHandle" :loading="saveloading">确 定</el-button>
        </div>
      </el-dialog>
    </div>
  </div>
</template>
<script>
import { mapGetters } from "vuex";
import PicCanvas from './pic-canvas'
import System from "mp.sys";
import { uploadImg } from "../utils/img";
import { getRes, updateRes } from "../api/system";
import {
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
        2: '文字消息', 3: '图片消息', 1: '图文消息',
      },
      types: [
        { value: 2, label: '文字消息' },
        { value: 3, label: '图片消息' },
        { value: 1, label: '图文消息' },
      ],
      currentType: 2,
      form3: {
        title: '',
        content: '',
        desc: '',
        src: '',
        env: '',
        miniapp: '',
        link: '',
        active: false,
        subs: [
          { ...modelForm, active: true },
        ],
        lastActive: 0,
      },
      form1: {
        content: '',
        title: '',
      },
      form2: {
        src: [],
        title: '',
      },
      rules: {
        title: [{required: true, trigger: "blur", message: "请输入模板标题"}],
        content: [{required: true, trigger: "blur", message: "请输入模板内容"}],
        src: [
          {required: true, trigger: "change", message: "请选择封面图片"},
          {validator: (rule, value, callback) => {
            if(!value || !value.length) {
              callback(new Error('请选择封面图片'))
            } else if(!value[0] || !value[0].url) {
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
      filetypes: ['PNG', 'JPEG', 'JPG', 'GIF'],
      popSelect: false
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
    checkForm() {
      return new Promise((resolve, reject) => {
        if (this.currentType === 2) {
          this.$refs.form1.validate((val) => {
            if(val) {
              resolve(true)
            }else {
              resolve(false)
            }
          })
        }else if (this.currentType === 3) {
          this.$refs.form2.validate((val) => {
            if(val) {
              resolve(true)
            }else {
              resolve(false)
            }
          })
        } else if (this.currentType === 1) {
          this.$refs.form3.validate((val) => {
            if(val) {
              resolve(true)
            }else {
              resolve(false)
            }
          })
        }
      })
      
    },
    async confirmHandle() {
      const flag = await this.checkForm()
      if (!flag) {
        this.$message.error('请补全模板内容配置')
        return
      }
      this.saveloading = true
      const templateContent = {}
      let mediaId = null
      let title = ''
      let messageType = ''
      let mallId = this.mallID
      if (this.currentType === 2) { // 文本类型
        title = '文字消息'
        messageType = 2
        templateContent.text = this.form1.content
      }else if (this.currentType === 3) { // 图片类型
        title = '图片消息'
        messageType = 3
        // const res = await mediaUploadForever({
        //   mallId,
        //   fileUrl: this.form2.src[0].url
        // })
        // mediaId = res?.d?.mediaId || null
        templateContent.image = {
          imgName: this.form2.src[0].name,
          imgUrl: this.form2.src[0].url,
        }
      } else if (this.currentType === 1) { // 图文类型
        const articles = []
        const updateList = []
        this.form3.subs.forEach(async (f, i) => {
          let envData = this.$refs['editSys-'+i][0].getData()
          envData = { ...envData, MallID: this.mallId }
          updateList.push(envData)
          // console.log(envData)
          articles.push({
            appId: f.miniapp,
            title: f.title,
            contentSourceUrl: envData.Url,
            digest: f.desc,
            content: f.content,
            funcId: '',
            funcTitle: envData.RefName,
            imgName: f.src[0].name,
            imgUrl: f.src[0].url,
            navigateType: f.env,
            thumbMediaId: f.mediaId,
            title: f.title
          })
        })
        const res = await updateRes({ updateList, mallId: this.mallID })
        let sysFuncIds = res.d || []
        sysFuncIds.forEach((f, i) => {
          articles[i].funcId = f
        })
        // const _res = await imageTextUpload({articles, mallId})
        // mediaId = _res?.d?.mediaId
        messageType = 1
        templateContent.articles = articles
        title = this.form3.subs[0].title
      }
      const _data = {
        mallId,
        mediaId,
        templateContent,
        title,
        messageType,
        channelindex: this.channelindex,
        templateConfigsindex: this.templateConfigsindex,
      }
      this.saveloading = false
      // const res = await wxBatchTemplateUpload(_data)
      // const id = res?.d?.id
      let dataitem = this.dataitem || {}
      if (this.isEditTem && this.dataitem) {
        let { isDelete = '', createTime = '' } = dataitem
        dataitem = isDelete === 0 ? { ...dataitem, isDelete: "", createTime: "" } : dataitem
      }
      const result = {
        ...dataitem,
        // id,
        messageType,
        title,
        isModify: true,
        channelindex: this.channelindex,
        templateConfigsindex: this.templateConfigsindex,
        templateContent: templateContent,
      }
      console.log(result)
      this.isShowTemTpl = false;
      this.$emit("getInfo", result);
    },
    async show(isEditTem, { dataitem, channelindex, templateConfigsindex, eventId, channelId } = {}) {
      this.isEditTem = isEditTem
      // console.log(templateConfigsindex)
      this.dataitem = dataitem
      if (isEditTem) {
        this.channelindex = channelindex;
        this.templateConfigsindex = templateConfigsindex;
        this.currentType = dataitem.messageType
        if (this.currentType === 2) {
          this.form1.title = dataitem.title
          this.form1.content = dataitem.templateContent.text
        } else if (this.currentType === 3) {
          this.form2.title = dataitem.title
          this.form2.src = [{
            name: dataitem.templateContent.image.imgName,
            url: dataitem.templateContent.image.imgUrl,
          }]
        } else if (this.currentType === 1) {
          const _arr = dataitem.templateContent.articles
          let arr = []
          _arr.forEach((f, i) => {
            arr.push({
              title: f.title,
              desc: f.digest,
              content: f.content,
              src: [{
                name: f.imgName,
                url: f.imgUrl
              }],
              env: f.navigateType,
              miniapp: f.appId,
              link: '',
              active: i === 0,
              mediaId: f.thumbMediaId,
              funcId: f.funcId,
              resList: [{}],
            })
            this.getBizEventConfig(eventId, channelId, f.navigateType, i)
            if (f.funcId == -1) {
              f.link = -1;
            }
          })
          const resIDList = arr.map(m => m.funcId)
          const res = await getRes({resIDList, mallId: this.mallID})
          const data = res?.d || []
          data.forEach((f, i) => {
            arr[i].resList = [f]
          })
          this.form3.subs = arr
        }
      } else {
        Object.assign(this.$data, this.$options.data())
        this.getBizEventConfig(eventId, channelId)
      }
      this.isShowTemTpl = true
    },
    getBizEventConfig(eventId, channelId, navigateType, index) {
      let { isEditTem, mallId, mallID } = this;
      mallId = mallID ? mallID : mallId;
      getBizEventConfig({ eventId, channelId, mallId }).then(res => {
        let { m, d } = res;
        if (m == 1) {
          let { title = "", redirectUrl = "" } = d;
          let option = [...sysOption];

          this.sysDefaultTitle = title;
          this.hasDefault = title ? true : false;
          this.sysOption = title
            ? [{ value: -1, text: `默认(${title})`, show: true }, ...option]
            : [...option];

          if (!isEditTem) {
            this.redirectUrl = redirectUrl
            // this.funcId = -1;
            // this.form3.subs.forEach(f => {
            //   f.link = -1
            // })
          }

          if (!title) {
            this.form3.subs.forEach(f => {
              f.link = isEditTem ? "" : 0
            })
          }
          if (navigateType !== "" && navigateType != undefined) {
            this.$nextTick(() => {
              this.typeChangeHandle(navigateType, index);
            });
          }
        }
      });
    },
    typeChangeHandle(val, index) {
      
      
      let isThrid = val == 3;
      let { sysOption, isEditTem, hasDefault } = this;
      if(!isEditTem) {
        this.form3.subs[index].miniapp = "";
      }
      sysOption.forEach(item => {
        if (item.value == 3) {
          item.show = isThrid;
        }
        if (isThrid && item.value != 3) {
          item.show = false;
        } else if (!isThrid && item.value != 3) {
          item.show = true;
        }
      });
      if (isThrid) {
        this.$refs['editSys-' + index][0].manualHandle({
          CmsType: 3,
          Miniprogram: { AppID: "", Path: "", ExtraData: "" }
        });
      } else {
        this.form3.subs[index].link = hasDefault ? -1 : 0
        this.$refs['editSys-' + index][0].manualHandle({ CmsType: hasDefault ? -1 : 0 });
      }

      this.sysOption = [...sysOption];
    },
    beforeClose() {
      this.isShowTemTpl = false
      this.$emit('closeDialog')
    },
    switchHandle(val) {
      this.currentType = val
      this.popSelect = false
      // const c = this.currentType
      // this.currentType = c + 1 > 3 ? 1 : c + 1
      // this.currentType = c + 1 > 3 ? 2 : c + 1
    },
    activeHandle(index, isDel) {
      this.form3.subs.forEach(f => {
        f.active = false
      })
      this.form3.subs[index].active = true
    },
    addForm3Item() {
      if (this.form3.subs.length >= 6) return
      this.form3.subs.push({...modelForm})
    },
    delHandle(index) {
      this.form3.subs.splice(index, 1)
      this.activeHandle(0, true)
    },
    typeHandle(CmsType) {
      // console.log(CmsType)
      // this.subform.CmsType = CmsType
      // this.$refs.form.clearValidate("CmsType")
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
      if (index === undefined) {
        sizeflag = size <= 10*1024*1024
      }else {
        sizeflag = size <= 64*1024
      }
      if (!sizeflag) {
        this.$message.error(`超出图片大小限制!`);
        return false
      }
      return typeflag && sizeflag
    },
    async uploadFileHandle(val, index) {
      if(!this.beforeUpload(arguments)) {
        index === undefined ? (this.form2.src = []) : (this.form3.subs[index].src = [])
        return
      }
      let type = "";
      let file = val.file;
      let filesize = file.size;

      let filetype = file.type;
      if (filetype.includes("image")) {
        type = 3;
      } else if (filetype.includes("audio")) {
        type = 2;
      } else if (filetype.includes("video")) {
        type = 1;
      }
      const res = await uploadImg(val)
      const { path, prev } = res
      if (index === undefined) {
        this.form2.src = [{
          name: file.name,
          url: prev,
        }]
      }else {
        this.form3.subs[index].src = [{
          name: file.name,
          url: prev,
        }]
        // const res = await mediaUploadTemp({
        //   fileUrl: prev,
        //   mallId: this.mallID,
        //   type: 'thumb'
        // })
        // this.form3.subs[index].mediaId = res?.d?.mediaId
      }
    },
    uploadRemoveHandle(val, index) {
      if (index === undefined) {
        this.form2.src = []
      } else {
        this.form3.subs[index].src = []
        this.form3.subs[index].mediaId = ''
      }
    },
    uploadChangeHandle() {},
    onEditorBlur(val, index) {
      this.$refs.form3.validateField('subs.'+index+'.content')
    },
  }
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
    padding: 10px;
    ._span {
      line-height: 16px;
      word-break: break-all;
      overflow: hidden;
      text-overflow: ellipsis;
      display: -webkit-box;
      -webkit-line-clamp: 2;
      line-clamp: 2;
      -webkit-box-orient: vertical;
    }
    ._p {
      font-size: 12px;
      color: #999;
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
    &:hover, &.active {
      &::after {
        opacity: 1;
      }
      .del-icon {
        opacity: 1;
      }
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
  overflow-y: scroll;
}
</style>

<style lang="scss">
.reference_pop {
  padding: 0!important;
}
</style>
