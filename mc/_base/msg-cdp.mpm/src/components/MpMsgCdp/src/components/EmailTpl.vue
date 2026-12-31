<template>
  <div>
    <div v-if="isShowEamilTpl">
      <el-dialog
        append-to-body
        class="mp-tpl-dialog"
        title="邮件模板消息 模板选择与配置"
        :visible.sync="isShowEamilTpl"
        width="1260px"
        top="50px"
        :before-close="beforeClose"
        :close-on-click-modal="false"
      >
        <el-row class="mg-b-10 dialog-search-area">
          <el-col :span="12">
            <el-row>
              <div class="mp-dialog-title">
                <h3 class="mp-left" style="line-height: 32px">我的模板库</h3>
                <el-button
                  type="primary"
                  plain
                  @click="refreshHandle"
                  icon="el-icon-refresh"
                  class="mg-l-20"
                  >刷新</el-button
                >
              </div>
            </el-row>
          </el-col>
          <el-col :span="12"
            ><p class="mp-right">
              <el-link :href="emailoptions.createtpllink" target="_blank">
                <el-button type="primary">自行创建邮件模板</el-button>
              </el-link>
            </p></el-col
          >
        </el-row>
        <el-row class="mg-t-20 mg-b-10 dialog-search-area">
          <!-- <el-col :span="12"><h3 class="mp-left"></h3></el-col> -->
          <el-col :span="24"
            ><p class="mp-right">
              <el-input
                placeholder="请输入模板名称搜索"
                suffix-icon="el-icon-search"
                v-model="templatetitle"
                @blur="searchHandle"
                @keyup.native.enter="searchHandle"
                class="wd-250"
              >
              </el-input></p
          ></el-col>
        </el-row>
        <el-table
          :data="subdata.data"
          ref="multipleTable"
          stripe
          v-loading="subdata.loading"
          class="el-msg-table"
        >
          <el-table-column prop="title" label="模板标题" width="250"></el-table-column>
          <el-table-column prop="note" label="备注说明" width=""></el-table-column>
          <el-table-column prop="operation" label="操作" width="100">
            <template slot-scope="scope">
              <el-button type="text" size="small" @click="selectEmailTplHandle(scope.row)"
                >选择</el-button
              >
            </template>
          </el-table-column>
        </el-table>
        <div v-if="subdata.total" class="pg-pagination-box">
          <el-pagination
            class="el-msg-pagination"
            :current-page.sync="subdata.currentPage"
            :page-size="subdata.pageSize"
            layout="total, prev, pager, next,jumper"
            :total="subdata.total"
            @current-change="currentChangeHandle"
          />
        </div>
        <span slot="footer" class="dialog-footer">
          <el-button @click="beforeClose">取 消</el-button>
          <el-button type="primary" @click="beforeClose">确 定</el-button>
        </span>
      </el-dialog>
    </div>
    <div v-if="isShowEditEmailTpl">
      <el-dialog
        append-to-body
        title="邮件营销 模板配置"
        :visible.sync="isShowEditEmailTpl"
        :before-close="cancelEditEmailTplHandle"
        width="1300px"
        top="50px"
        @close="closeEditEmailTplHandle"
        class="mp-tpl-dialog mp-msg-dialog no_footer"
        :close-on-click-modal="false"
      >
        <template v-if="isShowEditEmailTpl">
          <p slot="title" class="dialog-sub-title">
            <span class="el-dialog__title">邮件营销 模板配置</span>
          </p>
          <el-form
            ref="form"
            :model="subform"
            :rules="subrules"
            label-width="100px"
            size="large"
            class="mp-msg-form inner_form"
          >
            <el-row class="mg-b-30">
              <div class="box-card-container">
                <el-card class="box-card">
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
                            @focus="focusHandle($event, index)"
                            @click.native="clickHandle($event, index)"
                            @input="inputHandle($event, index)"
                            class="wd-450"
                          />
                        </el-form-item>
                      </template>
                      <template v-if="item.label == '模板内容'">
                        <el-form-item :label="item.label" :prop="`keylist.${index}.value`">
                          <div style="width: 810px" class="live-snippet">
                            <ckeditor
                              :editor="editor"
                              v-model="item.value"
                              :config="editorConfig"
                              @focus="focusHandle($event, index)"
                              @input="onEditorInput"
                              @ready="onEditorReady"
                            ></ckeditor>
                          </div>
                          <!-- <el-input
                            type="textarea"
                            :rows="6"
                            v-model="item.value"
                            placeholder="请输入模板内容"
                            :ref="`keyinput${index}`"
                            @focus="focusHandle($event, index)"
                            @click.native="clickHandle($event, index)"
                            @input="inputHandle($event, index)"
                            class="wd-450"
                          /> -->
                        </el-form-item>
                      </template>
                    </div>
                  </div>
                </el-card>

                <el-card class="box-card mg-l-10">
                  <span class="card-arrow"></span>
                  <div class="box-card-field box-emailcard-field">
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
                    <!-- <div class="box-field">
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
                  </div>
                </el-card>
              </div>
            </el-row>
            <el-form-item label="发件人选择" prop="mailMailboxId" class="send-mailbox-item">
              <el-select
                v-model="subform.mailMailboxId"
                placeholder="请选择发件人"
                class="wd-300"
                @change="mailBoxChangeHandle"
              >
                <el-option
                  v-for="item in SendOptions"
                  :label="item.sendMailbox"
                  :value="item.id"
                  :key="item.id"
                >
                </el-option>
              </el-select>
            </el-form-item>
          </el-form>
          <div class="dialog-footer_custom">
            <el-button @click="cancelEditEmailTplHandle" v-if="!isEditEmail">重新选择</el-button>
            <el-button @click="cancelEditEmailTplHandle" v-if="isEditEmail">取消</el-button>
            <el-button type="primary" @click="confirmHandle">确 定</el-button>
          </div>
        </template>
      </el-dialog>
    </div>
  </div>
</template>
<script>
import { mapGetters } from "vuex";
import { inputTransText, labelTransKeyWords, getFieldsHandle } from "@/components/MpMsgShared/utils/message";
import { getPublicTemplateList, getPublicTemplate, getMailboxListByMallId } from "../api/tpl";

import CKEditor from "@ckeditor/ckeditor5-vue2";
import ClassicEditor from "./InEditor/core/ckeditor";
import MyUploadAdapter from "./InEditor/core/uploadadapter";

import { imageStyle1, imageStyle2 } from "./InEditor/core/encoreImageCss";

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

export default {
  props: {
    emailoptions: {
      type: Object,
      default: () => ({})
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
  components: { System, ckeditor: CKEditor.component },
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
      SendOptions: [],
      subdata: {
        loading: false,
        data: [],
        currentPage: 1,
        pageIndex: 1,
        pageSize: 10,
        total: 0
      },
      isShowEamilTpl: false,
      isEditEmail: false,
      isEmail: false,
      //单个模板tid;
      tid: "",
      note: "",
      //单个模板标题
      tpltitle: "",
      templatetitle: "", //搜索订阅信息模板
      isShowEditEmailTpl: false,
      subform: {
        mailMailboxId: "",
        sendMailbox: "",
        keylist: _.cloneDeep(originkeylist)
      },
      subrules: {
        "keylist.0.value": [
          { required: true, trigger: "change", message: "请输入模板标题" },
          { max: 15, message: "模板标题不能超过15个字符", trigger: "blur" }
        ],
        "keylist.1.value": [{ required: true, trigger: "blur", message: "请输入模板内容" }],
        mailMailboxId: [{ required: true, trigger: "change", message: "请选择发件人" }]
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
      fields: {},
      labels: {},
      redirectUrl: "",
      labelfields: {},
      resIDList: ["0"],
      resList: [],
      dataitem: ""
    };
  },
  created() {},
  mounted() {},
  methods: {
    beforeClose() {
      this.isShowEamilTpl = false
      this.$emit('closeDialog')
    },
    onEditorFocus() {},
    onEditorInput() {
      this.keyindex = 1;
      this.transHandle(this.refEditor.getData());
    },
    onEditorReady(editor) {
      // editor.ui
      //   .getEditableElement()
      //   .parentElement.insertBefore(editor.ui.view.toolbar.element, editor.ui.getEditableElement());
      this.refEditor = editor;
      editor.plugins.get("FileRepository").createUploadAdapter = loader => {
        return new MyUploadAdapter(loader);
      };
    },
    searchHandle() {
      this.subdata.pageIndex = 1;
      this.subdata.currentPage = 1;
      this.getList();
    },
    refreshHandle() {
      this.subdata.pageIndex = 1;
      this.subdata.currentPage = 1;
      this.templatetitle = "";
      this.getList();
    },
    //获取模板列表
    getList() {
      let { templatetitle: title, mallId, mallID } = this;
      let { pageIndex, pageSize } = this.subdata;
      mallId = mallID ? mallID : mallId;
      let data = { title, pageIndex, pageSize, mallId };
      this.subdata.loading = true;
      getPublicTemplateList(data).then(res => {
        let { m, d } = res;
        let { list, totalCount } = d || { list: [] };
        if (m == 1) {
          this.subdata.data = list || [];
          this.subdata.total = totalCount || 0;
        }
        this.subdata.loading = false;
      });
    },
    currentChangeHandle(currentPage) {
      this.subdata.currentPage = currentPage;
      this.subdata.pageIndex = currentPage;
      this.getList();
    },
    //选择模板
    selectEmailTplHandle(row) {
      let { id, note } = row;
      this.isShowEamilTpl = false;
      this.note = note;
      //获取单个模板信息内容
      this.getTemplate({ id });
      this.getMailboxList();
      this.isShowEditEmailTpl = true;
    },
    getTemplate({ id }) {
      let { mallId, mallID, note } = this;
      mallId = mallID ? mallID : mallId;
      getPublicTemplate({ id, mallId }).then(res => {
        let { m, d } = res;
        if (m == 1) {
          let { title, content } = d;
          this.subform.keylist[0].value = title;
          this.subform.keylist[1].value = content;
          let originlist = _.cloneDeep(originkeylist);
          this.initTpl([...originlist], { title, dataMap: content, note });
        }
      });
    },
    //关闭编辑邮件模板之后的回调
    closeEditEmailTplHandle() {
      let originlist = _.cloneDeep(originkeylist);
      this.subform.keylist = [...originlist];
      this.note = "";
    },
    //取消编辑邮件模板
    cancelEditEmailTplHandle() {
      this.isShowEditEmailTpl = false;
      //不是编辑的时候，关闭重新选择列表，只有新增的时候，关闭弹框重新打开选择列表
      if (!this.isEditEmail) {
        this.$nextTick(() => {
          this.isShowEamilTpl = true;
          this.closeEditEmailTplHandle();
        });
      }else {
        this.$emit('closeDialog')
      }
    },
    //获取发件人
    async getMailboxList() {
      let { mallId, mallID } = this;
      mallId = mallID ? mallID : mallId;
      let res = await getMailboxListByMallId({ mallId });
      if (res.m == 1) {
        this.SendOptions = res.d || [];
      }
    },
    //选择发件人
    mailBoxChangeHandle(val) {
      let options = this.SendOptions;
      let o = options.find(item => item.id == val);
      this.subform.sendMailbox = o.sendMailbox;
    },
    inputTransText,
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
      this.isEditEmail = isEditTem;
      //isEditTem true编辑false添加
      if (isEditTem) {
        this.isShowEditEmailTpl = true;
        this.channelindex = channelindex;
        this.templateConfigsindex = templateConfigsindex;
        this.getMailboxList();
        this.initTpl([...originlist], dataitem);
      } else {
        this.channelindex = "";
        this.templateConfigsindex = "";
        this.subform = { keylist: [...originlist], mailMailboxId: "", sendMailbox: "" };
        this.isShowEamilTpl = true;
        this.refreshHandle();
      }
    },
    //初始化单个模板内容
    initTpl(originkeylist, dataitem) {
      let { title, dataMap, mailMailboxId = "", sendMailbox = "", note = "" } = dataitem,
        { fields, labelfields } = this,
        titlevalue = title ? labelTransKeyWords(title, labelfields) : "";
      if(dataMap.split('<!-- insertcode -->').length > 1) {
        dataMap = dataMap.split('<!-- insertcode -->')[2]
      }
      let  dataMapvalue = dataMap ? labelTransKeyWords(dataMap, labelfields) : "";

      originkeylist.forEach((item, index) => {
        item.value = index ? dataMapvalue : titlevalue;
        item.labeltext = index ? dataMap : title;
        item.example = index
          ? this.inputTransText(dataMapvalue, fields)
          : this.inputTransText(titlevalue, fields);
      });
      this.note = note;
      this.subform = { keylist: [...originkeylist], mailMailboxId, sendMailbox };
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
    //关键字文本框聚焦事件
    focusHandle($event, index) {
      this.keyindex = index;

      if ($event.name == "focus") {
        this.isEmail = true;
        return;
      } else {
        this.isEmail = false;
      }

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
      let { name, type, desc } = item;

      //如果是邮件模板内容
      if (this.isEmail) {
        const editor = this.refEditor;
        const viewFragment =
          type == 4096
            ? editor.data.htmlProcessor.toView(`<img src="{{${name}}}" />`)
            : editor.data.htmlProcessor.toView(`<span>{{${name}}}</span>`);
        const modelFragment = editor.data.toModel(viewFragment);
        editor.model.insertContent(modelFragment);
        this.transHandle(editor.getData());
        return;
      } else {
        this.keyindex = 0;
      }

      let { keyindex, cursorindex } = this;

      let { keylist } = this.subform;

      let value = keylist[keyindex].value;

      let newvalue1 = value.substr(0, cursorindex) + `{{${name}}}`;
      let newvalue2 = value.substr(cursorindex);
      let newvalue = newvalue1 + newvalue2;

      keylist[keyindex].value = newvalue;

      this.cursorindex = newvalue1.length;

      this.transHandle(newvalue);

      this.subform.keylist = [...keylist];
      // this.subform = { keylist };注释不然点击字段填充title会把发件人重置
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
      this.refEditor.plugins.get("SourceEditing").isSourceEditingMode = false;

      this.$refs.form.validate((valid, error) => {
        if (!valid) {
          return false;
        }

        let { keylist, mailMailboxId, sendMailbox } = this.subform;
        let { fields, channelindex, templateConfigsindex, dataitem, note } = this;
        let [a, b] = keylist;
        let title = a.labeltext,
          // showtitle = a.example,
          // showdataMap = b.example,
          dataMap = imageStyle1 + b.labeltext + imageStyle2;
        let result = {
          ...dataitem,
          title,
          note,
          dataMap,
          mailMailboxId,
          sendMailbox,
          channelindex,
          templateConfigsindex
        };

        this.isShowEditEmailTpl = false;
        this.$emit("getInfo", result);
        this.subform = _.assign(this.subform, { keylist: originkeylist });
      });
    }
  }
};
</script>
<style scoped lang="scss">
::v-deep .live-snippet {
  .ck-source-editing-area {
    max-height: 300px;
    height: 300px;
    textarea {
      width: 100%;
      overflow: auto;
    }
  }
}
// ::v-deep .ck.ck-editor__editable_inline {
//   border: 1px solid var(--ck-color-base-border);
//   border-top: 1px solid transparent;
// }
::v-deep .ck-content {
  // padding: calc(2 * var(--ck-spacing-large));
  // background: var(--ck-color-base-foreground);
  // border: 1px solid var(--ck-color-base-border);
  // border-top: 1px solid transparent;
  max-height: 300px;
  min-height: 300px;
  overflow-y: auto;
  //box-shadow: var(--ck-inner-shadow), 0 0;
}
.mp-dialog-title {
  display: flex;
}
.pg-pagination-box {
  text-align: right;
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
}
::v-deep .mp-msg-form {
  .el-form-item__label {
    float: none;
  }
  .el-form-item__content {
    margin-left: 0px !important;
  }
  .send-mailbox-item {
    .el-form-item__label {
      float: left;
    }
    .el-form-item__content {
      margin-left: 100px !important;
    }
  }

  .box-card-container {
    .box-emailcard-field {
      max-height: 550px;
      min-height: 550px;
      .box-field {
        .box-field-con {
          max-height: 515px;
        }
      }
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
