<template>
  <div>
    <div v-if="isShowMsgEditTpl">
      <el-dialog
        append-to-body
        title="彩信消息 模板配置"
        :visible.sync="isShowMsgEditTpl"
        width="1160px"
        top="50px"
        class="mp-tpl-dialog mp-msg-dialog"
        :before-close="beforeClose"
      >
        <template v-if="isShowMsgEditTpl">
          <p slot="title" class="dialog-sub-title">
            <span class="el-dialog__title">彩信消息 模板配置</span>
          </p>
          <el-row class="mg-b-10 dialog-search-area">
            <el-col :span="12">
              <el-row>
                <div class="mp-dialog-title">
                  <h3 class="mp-left" style="line-height: 32px;display: inline-block;">我的模板库</h3>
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
                <el-link target="_blank" @click="openMmsModel()">
                  <el-button type="primary">创建彩信模板</el-button>
                </el-link>
              </p></el-col
            >
          </el-row>
          <el-row class="mg-t-20 mg-b-10 dialog-search-area" align="middle">
            <el-col :span="14"><span class="mp-left">注意：彩信模板存在有效期（默认一个月），过期后彩信模板会自动失效，请注意及时更换。</span></el-col>
            <el-col :span="10"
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
            <el-table-column prop="id" label="彩信模板ID" width=""></el-table-column>
            <el-table-column prop="title" label="模板标题" width=""></el-table-column>
            <el-table-column prop="mmsTemplateNo" label="模板编号" width=""></el-table-column>
            <el-table-column prop="mmsTemplateStatus" label="模板状态" width="">
              <template slot-scope="scope">
                {{ mmsTemplateStatusOpt[scope.row.mmsTemplateStatus] }}
              </template>
            </el-table-column>
            <el-table-column prop="operation" label="操作" width="100">
              <template slot-scope="scope" v-if="!subdata.loading">
                <el-button type="text" size="small" @click="openMmsModel(scope.row)" v-if="scope.row.mmsTemplateStatus !== 1 && scope.row.mmsTemplateStatus !== 0">查看</el-button>
                <el-button type="text" size="small" @click="selectItemHandle(scope.row)" :disabled="scope.row.disabledChoose" v-if="scope.row.mmsTemplateStatus === 1 || scope.row.mmsTemplateStatus === 2">选择</el-button>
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
            <el-button @click="beforeClose">取消</el-button>
          </span>
        </template>
      </el-dialog>
    </div>
    <div v-if="isShowEamilTpl">
      <el-dialog
        append-to-body
        class="mp-tpl-dialog no_footer"
        title="彩信消息 模板配置"
        :visible.sync="isShowEamilTpl"
        :before-close="closeEmlTpl"
        width="1260px"
        top="50px"
      >
        <template v-if="isShowEamilTpl">
          <p slot="title" class="dialog-sub-title">
            <span class="el-dialog__title">彩信消息 模板配置</span>
          </p>
          <el-form
            ref="form"
            :model="subform"
            :rules="subrules"
            label-width="100px"
            size="large"
            class="mp-msg-form inner_form"
          >
            <el-row class="mg-b-40">
              <div class="box-card-container">
                <el-card class="box-card box-keycard">
                  <div slot="header" class="box-card-title">
                    <span>模板内容配置</span>
                  </div>
                  <div class="drag-container">
                    <div class="mms-drag-item mg-b-10">
                      <el-form-item
                        prop="title"
                        :rules="[
                          { required: true, trigger: 'change', message: '请输入模板标题' },
                          { max: 15, message: '模板标题不能超过15个字符', trigger: 'blur' }
                        ]"
                      >
                        <el-input
                          v-model="subform.title"
                          placeholder="请输入模板标题"
                          maxlength="15"
                          show-word-limit
                          class="wd-430"
                        />
                      </el-form-item>
                    </div>
                    <div class="mms-drag-item">
                      <el-form-item label="模板内容" style="margin-bottom: 0px"> </el-form-item>
                    </div>
                    <div class="mms-drag-item mg-b-10">
                      <div class="mms-total-container" ref="mmsContainer">
                        <div
                          class="mms-item-container"
                          v-for="(item, index) in subform.attachments"
                          :key="index"
                        >
                          <div class="mms-item-title">
                            <span class="mms-item-page">第{{ index + 1 }}页</span>
                            <i
                              class="el-icon-close"
                              @click="removeMmsHandle(index)"
                              v-show="subform.attachments.length > 1"
                            ></i>
                          </div>
                          <div class="mms-item-con" v-if="item.length">
                            <draggable v-model="subform.attachments[index]">
                              <div class="drag_content" v-for="(secitem, secindex) in subform.attachments[index]" :key="secindex">
                                <i class="el-icon-rank drag_i"></i>
                                <el-form-item
                                  v-if="secitem.type === 0"
                                  :key="secindex"
                                  :prop="`attachments.${index}.${secindex}.value`"
                                >
                                  <el-input
                                    type="textarea"
                                    :rows="5"
                                    v-model="secitem.value"
                                    placeholder="请输入模板内容"
                                    :ref="`keyinput${index}_${secindex}`"
                                    @focus="focusHandle($event, index, secindex)"
                                    @click.native="clickHandle($event, index, secindex)"
                                    @input="inputHandle($event, index, secindex)"
                                  />
                                </el-form-item>
                                <el-form-item
                                  v-else
                                  :key="secindex"
                                  :prop="`attachments.${index}.${secindex}.value`"
                                >
                                  <el-upload
                                    :key="`${index}_${secindex}_upload`"
                                    action="#"
                                    class="upload-demo"
                                    :file-list="secitem.filelist"
                                    :on-remove="
                                      file => {
                                        uploadRemoveHandle(file, index, secindex);
                                      }
                                    "
                                    :on-change="
                                      file => {
                                        uploadChangeHandle(file, index, secindex);
                                      }
                                    "
                                    :http-request="
                                      res => {
                                        uploadFileHandle(res, index, secindex);
                                      }
                                    "
                                  >
                                    <el-button size="small" type="primary">点击上传</el-button>
                                    <div slot="tip" class="keywords-tip wd-430">
                                      仅支持上传jpg/gif格式图片、mp3格式音频、mp4格式视频等
                                    </div>
                                  </el-upload>
                                </el-form-item>
                              </div>
                            </draggable>
                          </div>
                        </div>
                      </div>
                    </div>
                    <div style="display: flex; justify-content: space-between; padding: 0px 12px">
                      <el-link type="primary" @click="addMmsHandle">添加页码</el-link>
                      <span style="color: #707979" v-if="isEdit">模板文件可用空间1.8MB</span>
                      <span style="color: #707979" v-else>当前模板文件剩余剩余空间{{ totalsize }}</span>
                    </div>
                    <div style="padding: 0 12px;font-size: 12px;color: #999;">注：单条彩信可选业务字段及可选基础字段，合计不可超过5项，否则可能会导致发送失败</div>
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
                    <div class="box-field">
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
                    </div>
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
          </el-form>
          <div class="dialog-footer_custom">
            <el-button @click="closeEmlTpl">取消</el-button>
            <el-button type="primary" @click="confirmHandle" v-if="subform.mmsTemplateStatus === ''">确 定</el-button>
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
  </div>
</template>
<script>
import { mapGetters } from "vuex";
import { inputTransText, labelTransKeyWords, getFieldsHandle } from "@/components/MpMsgShared/utils/message";
import System from "mp.sys";
import _ from "lodash";
import { uploadImg } from "../utils/img";
import { getFileSize } from "@/components/MpMsgShared/utils/index";
import {
  getSysfunctionUrlByObj,
  GetShortUrl,
  getBizEventConfig,
  createMmsTemplate,
  getMmsTemplates,
  getMmsTemplate
} from "../api/message";
import draggable from 'vuedraggable'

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
const sysOption = [
  { value: 0, text: "无", show: false },
  { value: 1, text: "系统功能页面选择", show: true },
  { value: 2, text: "自定义地址输入（仅限场内域名页面）", show: true },
  { value: 3, text: "小程序跳转", show: false }
];
const mmsTemplateStatusOpt = {
  '-3': '审核失败',
  '-2': '失效',
  '-1': '审核失败',
  '0': '审核中',
  '1': '审核中',
  '2': '审核通过'
}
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
  },
  components: { System, draggable },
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
        title: "",
        keylist: _.cloneDeep(originkeylist),
        attachments: _.cloneDeep(originattachments),
        mmsTemplateStatus: ''
      },
      currentTmpSubform: {
        title: "",
        keylist: _.cloneDeep(originkeylist),
        attachments: _.cloneDeep(originattachments),
        mmsTemplateStatus: ''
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
      templateConfigs: [],
      //哪个关键字
      keyindex: 0,
      secindex: 0,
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
      istitle: false,
      dataitem: "",
      totalsize: "1.8MB",
      isEdit: false,
      isShowEamilTpl: false,
      subdata: {
        loading: false,
        data: [],
        currentPage: 1,
        pageIndex: 1,
        pageSize: 10,
        total: 0
      },
      templatetitle: '',
      mmsTemplateStatusOpt,
      drags: [1,2,3,4]
    };
  },
  methods: {
    beforeClose() {
      this.isShowMsgEditTpl = false
      this.$emit('closeDialog')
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
      getMmsTemplates(data).then(res => {
        let { m, d } = res;
        let { list, totalCount } = d || { list: [] };
        list.forEach(f => {
          f.disabledChoose = f.mmsTemplateStatus === 1 || f.mmsTemplateStatus === 0 || this.templateConfigs.includes(f.mmsTemplateNo)
        })
        if (m == 1) {
          this.subdata.data = list || []
          this.subdata.total = totalCount || 0;
        }
        this.subdata.loading = false;
      });
    },
    closeEmlTpl() {
      this.isShowEamilTpl = false
      
      let attachments = _.cloneDeep(originattachments);
      this.subform.title = "";
      this.subform.mmsTemplateStatus = ''
      this.subform.attachments = [...attachments];
      this.currentTmpSubform.title = "";
      this.currentTmpSubform.attachments = [...attachments];
    },
    async openMmsModel(row) {
      this.isShowEamilTpl = true
      if(!row) {
        return
      }
      this.initTpl([], row)
    },
    selectItemHandle(row) {
      let { fields, channelindex, templateConfigsindex, dataitem } = this
      let { isDelete, createTime } = dataitem
      let { id, mmsTemplateNo, title, attachments, mmsTemplateStatus } = row
      dataitem =
        isDelete === 0
          ? { ...dataitem, isDelete: "", createTime: "", mmsTemplateStatus: "" }
          : dataitem;
      let result = {
        ...dataitem,
        mmsTemplateId: id,
        mmsTemplateNo,
        priTemplateId: mmsTemplateNo,
        mmsTemplateStatus,
        title,
        attachments,
        isModify: true,
        channelindex,
        templateConfigsindex
      };
      this.isShowMsgEditTpl = false;
      this.$emit("getInfo", result);
    },
    //确定按钮操作
    confirmHandle() {
      let { keylist, attachments, title } = this.subform;
      let flag = true
      attachments = attachments.map(item => {
        let arr = item.map(sitem => {
          let n = {};
          n.type = sitem.type;
          n.content = sitem.type === 0 ? sitem.labeltext || "" : sitem.value;
          return n;
        }).filter(f => {
          return f.type !== "" && f.content !== "";
        });
        if(!arr.length) flag = false
        return arr;
      });
      let { mallId, mallID } = this;
      mallId = mallID ? mallID : mallId;
      let { fields, channelindex, templateConfigsindex, dataitem } = this;
      let { redirectUrl, wxMiniAppId } = this.appletform;
      this.$refs.form.validate(async (valid, error) => {
        if (!valid) {
          return false;
        }
        if(!flag) {
          this.$message({
            message: "请输入模板内容或上传模板文件",
            type: "error",
          });
          return
        }
        // 检测是否有改动
        if (!this.checkSubformChange({title, attachments})) {
          this.isShowMsgEditTpl = false;
          return false;
        }
        let res = await createMmsTemplate({ title, attachments, mallId });
        if(res.m === 1) {
          this.closeEmlTpl()
          this.getList()
        }
      });
    },
    currentChangeHandle(currentPage) {
      this.subdata.currentPage = currentPage;
      this.subdata.pageIndex = currentPage;
      this.getList();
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
      let { cursorindex, keyindex, secindex } = this;

      let { attachments } = this.subform;

      let value = attachments[keyindex][secindex].value;

      let newvalue1 = value.substr(0, cursorindex) + shorturl;
      let newvalue2 = value.substr(cursorindex);
      let newvalue = newvalue1 + newvalue2;

      attachments[keyindex][secindex].value = newvalue;

      this.cursorindex = newvalue1.length;

      this.transHandle(newvalue);

      this.subform.attachments = [...attachments];
      this.$refs[`keyinput${keyindex}_${secindex}`][0].focus();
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
    show(
      isEditTem,
      { dataitem = {}, channelindex, templateConfigsindex, eventId, channelId, templateConfigs } = {}
    ) {
      this.getFields();
      this.dataitem = _.cloneDeep(dataitem);
      let originlist = _.cloneDeep(originkeylist);
      let attachments = _.cloneDeep(originattachments);
      this.templateConfigs = templateConfigs.map(m => m.mmsTemplateNo)
      if (isEditTem) {
        this.channelindex = channelindex;
        this.templateConfigsindex = templateConfigsindex;

        // this.initTpl([...originlist], dataitem);
        this.isEdit = true
        //this.initEnteredLength();
      } else {
        this.channelindex = "";
        this.templateConfigsindex = "";
        this.subform.title = "";
        this.subform.attachments = [...attachments];
        this.currentTmpSubform.title = "";
        this.currentTmpSubform.attachments = [...attachments];
        this.isEdit = false
      }
      this.refreshHandle()
      this.isShowMsgEditTpl = true;
      this.getBizEventConfig(eventId, channelId);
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
      let { title, attachments, mmsTemplateStatus } = dataitem,
        { fields, labelfields } = this;
      let origingattachments = _.cloneDeep(attachments);

      //添加缺少项，文本|视频、音频、图片
      origingattachments.forEach(item => {
        let textarr = item.filter(item => item.type === 0);
        let viarr = item.filter(item => [1, 2, 3].includes(item.type));
        if (!textarr.length) {
          item.unshift({ type: 0, content: "" });
        }
        if (!viarr.length) {
          item.push({ type: "", content: "", filelist: null });
        }
      });

      //接口content,type字段转换value，labeltext
      origingattachments = origingattachments.map(item => {
        let arr = item.map(o => {
          if (o.type === 0) {
            o.labeltext = o.content;
            o.value = labelTransKeyWords(o.content, labelfields);
          } else {
            o.value = o.content;
            o.filelist = o.content ? [{ name: o.content }] : [];
          }
          return o;
        });
        return arr;
      });

      // originkeylist.forEach((item, index) => {
      //   item.value = index ? dataMapvalue : titlevalue;
      //   item.labeltext = index ? dataMap : title;
      //   item.example = index
      //     ? this.inputTransText(dataMapvalue, fields)
      //     : this.inputTransText(titlevalue, fields);
      // });

      this.subform = { title, attachments: origingattachments, mmsTemplateStatus };
      this.currentTmpSubform = JSON.parse(JSON.stringify(this.subform));
      // this.selectedkeylist = [...originkeylist];
    },
    uploadRemoveHandle(file, index, secindex) {
      let { attachments } = this.subform;
      attachments[index][secindex]["type"] = "";
      this.subform.attachments = [...attachments];
    },
    uploadChangeHandle(file, index, secindex) {
      let { attachments } = this.subform;
    },
    //上传图片、视频，音频
    async uploadFileHandle(res, index, secindex) {
      let { attachments } = this.subform;

      let type = "";
      let file = res.file;
      let filesize = file.size;

      let filetype = file.type;
      if (filetype.includes("image")) {
        type = 3;
      } else if (filetype.includes("audio")) {
        type = 2;
      } else if (filetype.includes("video")) {
        type = 1;
      }

      attachments[index][secindex]["type"] = type;
      attachments[index][secindex]["size"] = filesize;

      let arr = attachments.reduce((init, item) => init.concat(item), []);
      let arrsize = arr.map(item => item.size || 0);
      let totalsize = arrsize.reduce((prev, curr) => prev + curr);
      let totallimit = 1.8 * 1024 * 1024;
      let resize = getFileSize(totallimit - totalsize);
      if (resize.includes("-")) {
        attachments[index][secindex]["filelist"] = [];
        this.$message({
          message: "剩余空间不足",
          type: "warning",
          offset: 350,
          duration: 2000
        });
        return;
      }
      this.totalsize = resize;
      let result = await uploadImg(res);
      let fileurl = result.prev || "";
      attachments[index][secindex]["filelist"] = [file];

      attachments[index][secindex]["value"] = fileurl;
      this.subform.attachments = [...attachments];
    },
    //删除页码
    removeMmsHandle(index) {
      let { attachments } = this.subform;
      let arr = _.cloneDeep(attachments);
      if (arr.length == 1) {
        return;
      }
      arr.splice(index, 1);
      this.subform.attachments = arr;
    },
    //添加页码
    addMmsHandle() {
      let { attachments } = this.subform;
      let arr = _.cloneDeep(singleattachments);

      attachments.push(arr);

      this.$nextTick(() => {
        let scrollHeight = this.$refs.mmsContainer.scrollHeight;
        this.$refs.mmsContainer.scrollTop = scrollHeight;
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
    },
    //关键字文本框聚焦事件
    focusHandle($event, index, secindex) {
      if (secindex === "istitle") {
        this.istitle = secindex;
        this.keyindex = index;
      } else {
        this.istitle = "";
        this.keyindex = index;
        this.secindex = secindex;
      }
      this.$nextTick(() => {
        $event.target.selectionStart = this.cursorindex;
        $event.target.selectionEnd = this.cursorindex;
      });
    },
    //关键字文本框输入事件
    inputHandle($event, index, secindex) {
      let { keyindex } = this;
      let { keylist } = this.subform;
      this.cursorindex = $event.length;

      if (secindex === "istitle") {
        this.istitle = secindex;
      } else {
        this.istitle = "";
        this.secindex = secindex;
      }

      this.transHandle($event);

      // if (index == 1) {
      //   let val = $event.replace(/{{[^}{]*}}/gi, "");
      //   keylist[keyindex].enteredlength = val.length;
      // }
    },
    //关键字文本框点击事件
    clickHandle($event, index, secindex) {
      this.cursorindex = $event.target.selectionStart;
      if (secindex === "istitle") {
        this.istitle = secindex;
      } else {
        this.istitle = "";
        this.secindex = secindex;
      }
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

      let { keyindex, secindex, cursorindex, istitle } = this;

      let { keylist, attachments, title } = this.subform;

      let value =
        istitle === "istitle" ? keylist[keyindex].value : attachments[keyindex][secindex].value;

      let newvalue1 = value.substr(0, cursorindex) + `{{${name}}}`;
      let newvalue2 = value.substr(cursorindex);
      let newvalue = newvalue1 + newvalue2;

      istitle === "istitle"
        ? (keylist[keyindex].value = newvalue)
        : (attachments[keyindex][secindex].value = newvalue);

      this.cursorindex = newvalue1.length;

      this.transHandle(newvalue);

      this.subform.attachments = [...attachments];
      istitle === "istitle"
        ? this.$refs[`keyinput${keyindex}`][0].focus()
        : this.$refs[`keyinput${keyindex}_${secindex}`][0].focus();
    },
    //文本框输入东西转换成左边显示的内容和提交给后台的内容，两个不一样
    transHandle(newvalue) {
      let { keyindex, secindex, istitle, fields } = this;
      let { keylist, attachments } = this.subform;

      let newshowtext = this.inputTransText(newvalue, fields);
      let newlabeltext = this.inputTransLabel(newvalue);

      if (istitle === "istitle") {
        keylist[keyindex].example = newshowtext;
        keylist[keyindex].labeltext = newlabeltext;
      } else {
        attachments[keyindex][secindex].example = newshowtext;
        attachments[keyindex][secindex].labeltext = newlabeltext;
      }
      this.subform.attachments = [...attachments];
    },
    checkSubformChange(subform) {
      let flag = false
      if (subform.title !== this.currentTmpSubform.title) {
        flag = true
        return flag
      }
      if (subform.attachments.length !== this.currentTmpSubform.attachments.length) {
        flag = true
        return flag
      }
      subform.attachments.forEach((f, i) => {
        f.forEach((_f, _i) => {
          if(_f.type !== this.currentTmpSubform.attachments[i][_i].type) {
            flag = true
          }
          if(_f.content !== this.currentTmpSubform.attachments[i][_i].content) {
            flag = true
          }
        })
      })
      return flag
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
.wd-430 {
  width: 430px;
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
.mms-drag-item {
  padding: 0px 10px;
}
.mms-total-container {
  max-height: 265px;
  min-height: 265px;
  overflow-y: auto;
  padding-right: 5px;
}
.mms-item-container {
  border: 1px solid #dcdfe6;
  background: #fff;
  margin-bottom: 10px;
  border-radius: 4px;
}
.mms-item-title {
  display: flex;
  justify-content: space-between;
  align-items: center;
  padding: 0px 5px;
  background: #f6f8f9;
  .mms-item-page {
    color: #606266;
    font-size: 13px;
  }

  i {
    cursor: pointer;
  }
}
.mms-item-con {
  padding: 5px;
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
.mms-total-container::-webkit-scrollbar-thumb,
.box-field-con::-webkit-scrollbar-thumb {
  background: #e8e9ea; //滚动条颜色
  border-radius: 4px;
}
.mms-total-container::-webkit-scrollbar-track,
.mms-total-container::-webkit-scrollbar-track-piece,
.drag-context::-webkit-scrollbar-track,
.drag-context::-webkit-scrollbar-track-piece,
.box-field-con::-webkit-scrollbar-track,
.box-field-con::-webkit-scrollbar-track-piece {
  background-color: #f6f8f9;
} /* 滚动条的滑轨背景颜色 */
.drag_content {
  position: relative;
  padding-right: 20px;
  .drag_i {
    position: absolute;
    z-index: 1;
    top: 50%;
    right: 0;
    font-size: 20px;
    transform: translate(0, -50%);
    color: #ccc;
    cursor: move;
  }
}
</style>
