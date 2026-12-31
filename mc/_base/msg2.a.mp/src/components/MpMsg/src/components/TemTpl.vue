<template>
  <div>
    <div v-if="isShowTemTpl">
      <el-dialog
        append-to-body
        class="mp-tpl-dialog"
        title="微信模板消息 模板选择与配置"
        :visible.sync="isShowTemTpl"
        width="1260px"
        top="50px"
        :before-close="beforeClose"
      >
        <el-row class="mg-b-10 dialog-search-area">
          <el-col :span="12">
            <el-row>
              <div class="mp-dialog-title">
                <h3 class="mp-left" style="line-height: 32px">微信模板库</h3>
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
              <el-link href="https://mp.weixin.qq.com" target="_blank">
                <el-button type="primary">去微信添加我的模板</el-button>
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
                v-model="templateName"
                @blur="getAllPrivateTemplate"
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
          <el-table-column prop="keyWords" label="关键词" width="600"></el-table-column>
          <el-table-column prop="primary_industry" label="一级项目"> </el-table-column>
          <el-table-column prop="deputy_industry" label="二级项目"> </el-table-column>
          <el-table-column prop="operation" label="操作" width="100" fixed="right">
            <template slot-scope="scope">
              <el-button
                type="text"
                size="small"
                @click="selectSubTplHandle(scope.row.template_id, scope.row.title)"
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
    <div v-if="isShowTemEditTpl">
      <el-dialog
        append-to-body
        title="微信模板消息 模板选择与配置"
        :visible.sync="isShowTemEditTpl"
        :before-close="reSelectHandle"
        width="1230px"
        top="50px"
        class="mp-tpl-dialog no_footer"
      >
        <template v-if="isShowTemEditTpl">
          <p slot="title" class="dialog-sub-title">
            <span
              v-if="!isEditTem"
              class="back-btn mg-r-20"
              @click="
                isShowTemTpl = true;
                isShowTemEditTpl = false;
              "
              ><i class="el-icon-arrow-left"></i>返回</span
            ><span class="el-dialog__title">微信模板消息 模板选择与配置</span>
          </p>
          <el-form ref="form" :model="subform" :rules="subrules" label-width="170px" size="large" class="inner_form">
            <el-row class="mg-b-40">
              <el-col :span="6">
                <div class="tem-detailinfo">
                  <p class="detailinfo-top">{{ tpltitle }}</p>
                  <div class="detailinfo-context">
                    <template v-for="(item, index) in subform.keylist">
                      <p
                        class="detailinfo-title"
                        v-if="index == 0"
                        :key="index"
                        :style="{ color: item.color }"
                      >
                        {{ item.example }}
                      </p>

                      <p
                        class="detailinfo-title"
                        v-else-if="index == subform.keylist.length - 1"
                        :key="index"
                        :style="{ color: item.color }"
                      >
                        {{ item.example }}
                      </p>
                      <p class="detailinfo-item" :key="index" v-else>
                        <span class="item-tit">{{ item.name }}</span
                        ><span style="font-family: sans-serif; padding: 0px 2px">:</span
                        ><span class="item-text" :style="{ color: item.color }">{{
                          item.example
                        }}</span>
                      </p>
                    </template>
                  </div>
                  <p class="detailinfo-bot">
                    <a class="view-detail"
                      ><span>查看详情</span><i class="el-icon-arrow-right"></i
                    ></a>
                  </p>
                </div>
              </el-col>
              <el-col :span="18">
                <div class="box-card-container">
                  <el-card class="box-card box-keycard mg-l-10">
                    <span class="card-arrow"></span>
                    <div slot="header" class="box-card-title">
                      <span class="card-left-title">模板内容配置</span>
                      <span class="datalist-bottip fr">每个内容长度不超过200个汉字</span>
                    </div>

                    <div class="drag-context">
                      <div
                        class="drag-item mg-b-10"
                        v-for="(item, index) in subform.keylist"
                        :key="index"
                      >
                        <el-form-item
                          :label="item.name"
                          :prop="`keylist.${index}.value`"
                          label-width="75px"
                        >
                          <el-input
                            v-model="item.value"
                            placeholder="请输入"
                            maxlength="200"
                            :ref="`keyinput${index}`"
                            @blur="blurHandle($event, index)"
                            @focus="focusHandle($event, index)"
                            @click.native="clickHandle($event, index)"
                            @input="inputHandle($event, index)"
                            class="wd-300"
                          />
                          <span class="box-field-op mg-l-15">
                            <el-color-picker
                              v-model="item.color"
                              size="mini"
                              @change="colorChangleHandle($event, index)"
                              @active-change="colorActiveHandle($event, index)"
                            ></el-color-picker>
                          </span>
                          <p class="keywords-tip wd-300">
                            {{ item.ruletext }}
                          </p>
                        </el-form-item>
                      </div>
                    </div>
                  </el-card>

                  <el-card class="box-card mg-l-10">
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
                    </div>
                  </el-card>
                </div>
              </el-col>
            </el-row>
            <el-form-item label="跳转环境" prop="navigateType">
              <el-select
                v-model="subform.navigateType"
                placeholder="请选择"
                class="wd-300"
                @change="typeChangeHandle"
              >
                <el-option
                  v-for="item in navigateoptions"
                  :key="item.value"
                  :label="item.label"
                  :value="item.value"
                >
                </el-option> </el-select
            ></el-form-item>
            <el-form-item label="微信小程序" prop="wxMiniAppId" v-if="subform.navigateType == 2">
              <el-select
                v-model="subform.wxMiniAppId"
                placeholder="请选择"
                class="wd-300"
                @change="appletChangeHandle()"
              >
                <el-option
                  v-for="(item, index) in appletoptions"
                  :key="index"
                  :label="`${item.name} (${item.appId}) `"
                  :value="item.appId"
                >
                </el-option> </el-select
            ></el-form-item>
            <el-form-item label="消息跳转地址" prop="CmsType">
              <system
                ref="editSys"
                :iscross="iscross"
                :isInline="false"
                :sysOption="sysOption"
                :isPianYi="true"
                :sysFuncId="funcId"
                :sysRes="resList[0]"
                :mallID="mallId"
                @typeHandle="typeHandle"
                tip="请选择消息跳转地址"
              ></system>
            </el-form-item>
          </el-form>
          <div class="dialog-footer_custom">
            <el-button @click="reSelectHandle" v-if="!isEditTem">重新选择</el-button>
            <el-button @click="isShowTemEditTpl = false" v-if="isEditTem">取消</el-button>
            <el-button type="primary" @click="confirmHandle">确 定</el-button>
          </div>
        </template>
      </el-dialog>
    </div>
  </div>
</template>
<script>
import { mapGetters } from "vuex";
import { getFieldsHandle, ruledef } from "@/components/MpMsgShared/utils/message";
import System from "mp.sys";
import { getRes, updateRes } from "../api/system";
import {
  getMiniAppList,
  getAllPrivateTemplate,
  getSinglePrivateTemplate,
  getBizEventConfig
} from "../api/message";

let originkeylist = [],
  defaultColor = "#000";
const sysOption = [
  // { value: -1, text: "默认详情", show: false },
  { value: 0, text: "不配置跳转地址", show: true },
  { value: 1, text: "系统功能页面选择", show: true },
  { value: 2, text: "自定义地址输入（微信小程序其他页面）", show: true },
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
    }
  },
  components: { System },
  computed: {
    ...mapGetters(["mallId"])
  },
  data() {
    return {
      subdata: {
        loading: false,
        data: [],
        currentPage: 1,
        pageIndex: 1,
        pageSize: 10,
        total: 0
      },
      //系统默认跳转地址
      sysDefaultTitle: "",
      sysOption: [],
      //是否有跳转系统默认选项
      hasDefault: false,
      //是否显示模板消息模板选择
      isShowTemTpl: false,
      isEditTem: false,
      //模板消息模板选择与配置
      isShowTemEditTpl: false,
      //单个模板tid;
      tid: "",
      //单个模板标题
      tpltitle: "",
      templateName: "", //搜索订阅信息模板
      subform: {
        keylist: [],
        //跳转地址
        CmsType: "",
        navigateType: "",
        wxMiniAppId: ""
      },
      //appletoptions: [],
      selectedkeylist: [],
      subrules: {
        navigateType: [{ required: true, trigger: "change", message: "请选择跳转环境" }],
        wxMiniAppId: [{ required: true, trigger: "change", message: "请选择微信小程序" }],
        CmsType: [{ required: true, trigger: "change", message: "请选择跳转地址" }]
      },
      navigateoptions: [
        { label: "H5", value: 1 },
        { label: "微信小程序", value: 2 },
        { label: "第三方小程序", value: 3 }
      ],
      //光标位置
      cursorindex: 0,
      //哪个关键字
      keyindex: 0,
      channelindex: "",
      templateConfigsindex: "",
      businessfield: [],
      basefield: [],
      fields: {},
      labelfields: {},
      //为了初始化默认选项的值
      funcId: "",
      resIDList: ["0"],
      resList: [{}],
      dataitem: ""
    };
  },
  mounted() {
    //this.getFields();
    //this.getMiniAppList();
  },
  methods: {
    beforeClose() {
      this.isShowTemTpl = false
      this.$emit('closeDialog')
    },
    typeChangeHandle(val) {
      this.subform.wxMiniAppId = "";
      let isThrid = val == 3;
      let { sysOption, isEditTem, hasDefault } = this;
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
        this.$refs.editSys.manualHandle({
          CmsType: 3,
          Miniprogram: { AppID: "", Path: "", ExtraData: "" }
        });
      } else {
        this.subform.CmsType = hasDefault ? -1 : 0;
        this.$refs.editSys.manualHandle({ CmsType: hasDefault ? -1 : 0 });
      }

      this.sysOption = [...sysOption];
    },
    //获取模板列表
    getAllPrivateTemplate() {
      let { mallId, mallID, templateName } = this;
      mallId = mallID ? mallID : mallId;
      let { pageIndex, pageSize } = this.subdata;
      let data = { mallId, templateName, pageIndex, pageSize };
      this.subdata.loading = true;
      getAllPrivateTemplate(data).then(res => {
        let { m, d } = res;
        let { list, totalCount } = d || { list: [] };
        if (m == 1) {
          this.subdata.data = list || [];
          this.subdata.total = totalCount || 0;
        }
        this.subdata.loading = false;
      });
    },
    //微信订阅消息模板分页
    currentChangeHandle(currentPage) {
      this.subdata.currentPage = currentPage;
      this.subdata.pageIndex = currentPage;
      this.getAllPrivateTemplate();
    },
    //获取单个模板内容
    getSinglePrivateTemplate(dataitem) {
      let { tid: templateId, mallId, mallID, isEditTem } = this;
      mallId = mallID ? mallID : mallId;
      getSinglePrivateTemplate({ templateId, mallId }).then(res => {
        let { m, d } = res;
        let { content = [] } = d;
        content = content ? content : [];
        originkeylist = [...content];
        if (m == 1) {
          content.forEach(item => {
            item.color = defaultColor;
            item.value = "";
            item.ruletext = ruledef[`${item.argType}`];
          });

          if (isEditTem) {
            this.initTpl(content, dataitem);
          }
          this.subform.keylist = content;
        }
      });
    },
    //初始化单个模板内容
    initTpl(data, dataitem) {
      let { dataMap, wxMiniAppId, navigateType, title } = dataitem;
      dataMap = JSON.parse(dataMap);
      let keys = Object.keys(dataMap);
      data.forEach(item => {
        let { value = "", color } = dataMap[item.kid] || { value: "", color: "" },
          newvalue = value && this.labelTransName(value);
        item.value = newvalue;
        item.color = color || defaultColor;
        item.labeltext = newvalue && this.inputTransLabel(newvalue);
        item.example = newvalue && this.inputTransText(newvalue);
      });
      this.tpltitle = title;
      this.subform.navigateType = navigateType;
      this.subform.wxMiniAppId = wxMiniAppId;
      this.selectedkeylist = [...data];
    },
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
    //获取微信小程序
    getMiniAppList() {
      let { mallId, mallID } = this;
      mallId = mallID ? mallID : mallId;
      let data = { mallId, publish: true };
      getMiniAppList(data).then(res => {
        let { m, d } = res;
        if (m == 1) {
          this.appletoptions = d;
        }
      });
    },
    searchHandle() {
      this.subdata.pageIndex = 1;
      this.subdata.currentPage = 1;
      this.getAllPrivateTemplate();
    },
    refreshHandle() {
      this.subdata.pageIndex = 1;
      this.subdata.currentPage = 1;
      this.templateName = "";
      this.getAllPrivateTemplate();
    },
    getRes() {
      let data = { resIDList: this.resIDList };
      getRes(data).then(res => {
        this.resList = res?.d || [{}];
      });
    },
    typeHandle(CmsType) {
      this.subform.CmsType = CmsType;
      this.$refs.form.clearValidate("CmsType");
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
      this.isEditTem = isEditTem;
      this.dataitem = _.cloneDeep(dataitem);
      this.getFields();
      if (isEditTem) {
        let { priTemplateId, wxMiniAppId, sysFuncId, navigateType } = dataitem;
        this.tid = priTemplateId;
        this.channelindex = channelindex;
        this.templateConfigsindex = templateConfigsindex;
        this.subform.wxMiniAppId = wxMiniAppId;
        this.isShowTemEditTpl = true;
        this.getSinglePrivateTemplate(dataitem);

        //传navigateType是因为当值为第三方小程序的话,需要初始化跳转系统隐藏的选项
        this.getBizEventConfig(eventId, channelId, navigateType);

        if (sysFuncId == -1) {
          this.funcId = -1;
          this.subform.CmsType = -1;
        } else {
          this.funcId = "";
          //this.subform.CmsType = "";

          let resIDList = [sysFuncId];
          getRes({ resIDList }).then(res => {
            const data = res?.d || [{}];
            let [CmsType = ""] = data;
            this.subform.CmsType = CmsType;
            this.resList = data;
          });
        }
      } else {
        this.channelindex = "";
        this.templateConfigsindex = "";
        this.subform.wxMiniAppId = "";
        this.subform.navigateType = "";
        this.funcId = "";
        this.subform.CmsType = "";
        this.resList = [{}];
        this.subdata.data = [];
        this.getAllPrivateTemplate();
        this.getBizEventConfig(eventId, channelId);
        this.isShowTemTpl = true;
      }
    },
    getBizEventConfig(eventId, channelId, navigateType) {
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
            this.funcId = -1;
            this.subform.CmsType = -1;
          }

          if (!title) {
            this.subform.CmsType = isEditTem ? "" : 0;
          }
          if (navigateType !== "" && navigateType != undefined) {
            this.$nextTick(() => {
              this.typeChangeHandle(navigateType);
            });
          }
        }
      });
    },
    colorChangleHandle(val, index) {},
    colorActiveHandle(val, index) {},
    appletChangeHandle() {},

    //选择微信订阅信息模板
    selectSubTplHandle(tid, tpltitle) {
      this.tid = tid;
      this.tpltitle = tpltitle;
      this.isShowTemTpl = false;
      //获取单个模板信息内容
      this.getSinglePrivateTemplate();
      this.isShowTemEditTpl = true;
    },
    //关键字复选框选择
    changeHandle() {
      let { keylist } = this.subform;
      let arr = keylist.filter(item => item.checked);
      this.selectedkeylist = [...arr];
    },
    //关键字文本框失焦事件
    blurHandle($event, index) {
      let { keylist } = this.subform;
      let { keyindex } = this;
      let value = keylist[keyindex].value || "";
      let text = this.inputHasText(keylist[keyindex]);
      if (text) {
        return;
      }
      let newshowtext = this.inputTransText(value);
      keylist[keyindex].example = newshowtext;
      this.subform.keylist = [...keylist];
    },
    //关键字文本框聚焦事件
    focusHandle($event, index) {
      this.keyindex = index;
      this.$nextTick(() => {
        $event.target.selectionStart = this.cursorindex;
        $event.target.selectionEnd = this.cursorindex;
      });
      this.fieldShowHandle()
    },
    fieldShowHandle() {
      let { eventargs, baseargs, keyindex } = this;
      let { eventarr: businessfield, baseargs: basefield } = getFieldsHandle(eventargs, baseargs);
      let { keylist } = this.subform;
      let ruleList = keylist[keyindex].ruleList;

      basefield = basefield.filter(item => this.hasSameRule(item.ruleTypes, ruleList));
      businessfield = businessfield.filter(item => this.hasSameRule(item.ruleTypes, ruleList));
      this.basefield = [...basefield];
      this.businessfield = [...businessfield];
    },
    hasSameRule(arr1, arr2) {
      if(!arr2 || !arr2.length) return true
      let flag = false
      arr1.forEach(f => {
        if(arr2.findIndex(_f => _f === f) > -1) {
          flag = true
        }
      })
      return flag
    },
    //关键字文本框输入事件
    inputHandle($event, index) {
      let newvalue = $event;
      this.cursorindex = newvalue.length;

      this.transHandle(newvalue);
    },
    //关键字文本框点击事件
    clickHandle($event) {
      this.cursorindex = $event.target.selectionStart;
    },
    //关键字文本选项判断是否能填充有些字段
    inputHasText(item) {
      let { value: newvalue = "", label, includes } = item;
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
    //关键字文本选项转换成显示内容
    inputTransText(newvalue) {
      let { fields } = this;
      let arr = newvalue.match(/{{[^}{]*}}/gi);
      arr = arr ? arr : [];
      arr.forEach(item => {
        let name = item.match(/{{(.*)}}/)[1],
          val = fields[name] || "";
        newvalue = newvalue.replace(new RegExp(item, "gi"), val);
      });
      return newvalue;
    },
    //关键字文本选项转换成大括号label显示内容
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

      let value = keylist[keyindex].value || "";
      let newvalue1 = value.substr(0, cursorindex) + `{{${name}}}`;
      let newvalue2 = value.substr(cursorindex);
      let newvalue = newvalue1 + newvalue2;

      keylist[keyindex].value = newvalue;
      this.cursorindex = newvalue1.length;

      this.transHandle(newvalue);

      this.subform.keylist = [...keylist];
      this.$refs[`keyinput${keyindex}`][0].focus();
    },
    //文本框输入东西转换成左边显示的内容和提交给后台的内容，两个不一样
    transHandle(newvalue) {
      let { keyindex } = this;
      let { keylist } = this.subform;

      let newshowtext = this.inputTransText(newvalue);
      let newlabeltext = this.inputTransLabel(newvalue);

      keylist[keyindex].example = newshowtext;
      keylist[keyindex].labeltext = newlabeltext;
    },
    //重新选择
    reSelectHandle() {
      this.isShowTemEditTpl = false;

      //不是编辑的时候，关闭重新选择列表，只有新增的时候，关闭弹框重新打开选择列表
      if (!this.isEditTem) {
        this.$nextTick(() => {
          this.isShowTemTpl = true;
          this.subform = _.assign(this.subform, { keylist: originkeylist, scenedes: "" });
        });
      }
    },
    //确定按钮操作
    confirmHandle() {
      let that = this;
      let { keylist, wxMiniAppId, navigateType } = this.subform,
        {
          tpltitle: title,
          tid: priTemplateId,
          channelindex,
          templateConfigsindex,
          dataitem,
          mallId,
          mallID,
          sysDefaultTitle
        } = this,
        keywords = "",
        dataMap = {};
      mallId = mallID ? mallID : mallId;
      keylist.forEach(item => {
        dataMap[item.kid] = {
          value: item.labeltext || "",
          color: item.color || "",
          desc: item.name
        };
      });
      dataMap = JSON.stringify(dataMap);
      keywords = keylist.reduce((total, item) => (total ? total + "," + item.name : item.name), "");

      this.$refs.form.validate((valid, error) => {
        this.$refs.editSys.getRefForm().validate(async (svalid, error) => {
          if (!svalid || !valid) {
            return false;
          }
          let data = that.$refs.editSys.getData();
          data = { ...data, MallID: mallId };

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
            sysFuncTitle = sysDefaultTitle;
          }
          let result = {
            ...dataitem,
            url,
            dataMap,
            wxMiniAppId,
            sysFuncId,
            sysFuncTitle,
            title,
            navigateType,
            priTemplateId,
            keywords,
            channelindex,
            templateConfigsindex
          };
          that.isShowTemEditTpl = false;
          that.$emit("getInfo", result);
          that.subform = _.assign(that.subform, { keylist: originkeylist, scenedes: "" });
        });
      });
    },
    //去微信更改服务类目
    changeServiceCateHandle() {
      this.$confirm(
        "替换现有服务类目，将导致已配置所属于该服务类目下的模板失效，请谨慎核对现有模板所属服务类目后再做修改",
        "温馨提示",
        {
          confirmButtonText: "确定",
          cancelButtonText: "取消",
          type: "warning"
        }
      )
        .then(() => {
          window.open("https://www.baidu.com");
        })
        .catch(() => {});
    }
  }
};
</script>
<style scoped lang="scss">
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
</style>
