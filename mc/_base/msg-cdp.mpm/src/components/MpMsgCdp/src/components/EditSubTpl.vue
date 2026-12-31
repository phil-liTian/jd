<template>
  <div>
    <el-dialog
      append-to-body
      title="微信订阅消息 模板选择与配置"
      :visible.sync="isShowSubTpl"
      width="80%"
      top="50px"
      :before-close="closeHandle"
      :close-on-click-modal="false"
    >
      <el-row>
        <el-col :span="18">
          <el-row>
            <el-col :span="2"><div class="grid-content bg-purple">我的服务类目：</div></el-col>
            <el-col :span="22"
              ><div>
                {{ categorylist }}
              </div>
              <p class="datalist-bottip">
                可选择模板取决于我的服务类目，如要修改需登录微信后台变更
              </p>
            </el-col>
          </el-row>
        </el-col>
        <el-col :span="6">
          <div class="mp-right">
            <el-button type="primary" @click="changeServiceCateHandle"
              >去微信更改服务类目</el-button
            >
          </div>
        </el-col>
      </el-row>
      <el-row class="mg-t-20 mg-b-10 dialog-search-area">
        <el-col :span="24"><h3 class="mp-left">微信模板库</h3></el-col>
        <!-- <el-col :span="12"
          ><p class="mp-right">
            <el-input
              placeholder="请输入模板名称搜索"
              suffix-icon="el-icon-search"
              v-model="subTplKeyWord"
              class="wd-250"
            >
            </el-input></p
        ></el-col> -->
      </el-row>
      <el-tabs v-model="activeId" @tab-click="temHandleClick">
        <el-tab-pane
          :label="item.secondName"
          :name="String(item.secondId)"
          v-for="item in categoryTabArr"
          :key="item.secondName"
        ></el-tab-pane>
      </el-tabs>
      <el-table
        :data="subdata.data"
        ref="multipleTable"
        stripe
        v-loading="subdata.loading"
        class="el-msg-table"
      >
        <el-table-column prop="title" label="模板标题"></el-table-column>
        <el-table-column prop="keyWords" label="关键词"></el-table-column>
        <el-table-column prop="categoryName" label="服务类目"> </el-table-column>
        <el-table-column prop="operation" label="操作" width="100">
          <template slot-scope="scope">
            <el-button
              type="text"
              size="small"
              @click="selectSubTplHandle(scope.row.tid, scope.row.title)"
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
        <el-button @click="closeHandle">取 消</el-button>
        <el-button type="primary" @click="closeHandle">确 定</el-button>
      </span>
    </el-dialog>
    <el-dialog
      append-to-body
      top="50px"
      title="微信订阅消息 模板选择与配置"
      :visible.sync="isShowSubEditTpl"
      width="1230px"
      class="mp-tpl-dialog no_footer"
      :before-close="closeEditHandle"
      :close-on-click-modal="false"
    >
      <template v-if="isShowSubEditTpl">
        <p slot="title" class="dialog-sub-title">
          <span
            v-if="!isEditSub"
            class="back-btn mg-r-20"
            @click="
              isShowSubTpl = true;
              isShowSubEditTpl = false;
            "
            ><i class="el-icon-arrow-left"></i>返回</span
          ><span class="el-dialog__title">微信订阅消息 模板选择与配置</span>
        </p>
        <div class="datalist-toptip mg-b-20">
          同一模板可以被选用多次，且可配置不同的关键词。提交后，关键词的内容和顺序将无法修改
        </div>
        <el-form ref="form" :model="subform" :rules="subrules" label-width="120px" size="large" class="inner_form">
          <el-row class="mg-b-40">
            <el-col :span="6">
              <div class="sub-detailinfo">
                <p class="detailinfo-top">
                  <span class="detailinfo-imgout">
                    <img class="detailinfo-img" :src="MallLogo" /></span
                  ><span class="detailinfo-name mg-l-20">{{ MallName }}</span>
                </p>
                <div class="detailinfo-context">
                  <p class="detailinfo-title">{{ tpltitle }}</p>
                  <template v-for="(item, index) in subform.keylist">
                    <p class="detailinfo-item" :key="index" v-if="item.checked">
                      <span class="item-tit"> {{ item.name }} </span
                      ><span class="item-text">{{ item.showtext }}</span>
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
                    <span class="card-left-title">模板关键字选择</span>
                    <span class="datalist-bottip fr"
                      >已选择({{ selectedkeylist.length }}/{{ subform.keylist.length }})</span
                    >
                  </div>
                  <div class="drag-context">
                    <draggable
                      handle=".handle"
                      :list="subform.keylist"
                      @change="dragChangeHandle"
                      :disabled="(isEdit && Boolean(iD)) || isEditMy"
                    >
                      <div class="drag-item" v-for="(item, index) in subform.keylist" :key="index">
                        <el-checkbox
                          v-model="item.checked"
                          @change="changeHandle"
                          :disabled="(isEdit && Boolean(iD)) || isEditMy"
                        ></el-checkbox>
                        <el-form-item
                          :label="item.name"
                          :prop="`keylist.${index}.value`"
                          label-width="75px"
                          :rules="subrules[item.rule]"
                          :class="rulearr.includes(item.rule) ? 'long-item' : ''"
                        >
                          <el-input
                            v-model="item.value"
                            placeholder="请输入"
                            :disabled="!item.checked"
                            :ref="`keyinput${index}`"
                            @blur="blurHandle($event, index)"
                            @focus="focusHandle($event, index)"
                            @click.native="clickHandle($event, index)"
                            @input="inputHandle($event, index)"
                            :class="!((isEdit && Boolean(iD)) || isEditMy) ? 'wd-300' : 'wd-320'"
                          />
                          <span
                            class="box-field-op mg-l-10 handle"
                            v-show="!((isEdit && Boolean(iD)) || isEditMy)"
                          >
                            <svg-icon icon-class="sort" />
                          </span>
                          <p class="keywords-tip wd-300">
                            {{ item.ruletext }}
                          </p>
                        </el-form-item>
                      </div>
                    </draggable>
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
                          :key="`${item.name}${item.label}`"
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
                          :key="`${item.name}${item.label}`"
                          @click="selectFieldHandle(item)"
                        >
                          {{ item.name }}
                        </p>
                      </div>
                    </div> -->
                  </div>
                </el-card>
              </div>
            </el-col>
          </el-row>
          <el-form-item label="场景说明" prop="sceneDesc">
            <el-input
              v-model="subform.sceneDesc"
              :disabled="(isEdit && Boolean(iD)) || isEditMy"
              placeholder="请输入场景说明"
              maxlength="15"
              show-word-limit
              class="wd-300"
            />
            <p>说明订阅通知服务场景</p>
          </el-form-item>
          <el-form-item label="消息跳转地址" prop="CmsType">
            <system
              ref="editSys"
              :iscross="iscross"
              :isInline="false"
              :sysOption="sysOption"
              :sysFuncId="funcId"
              :sysRes="resList[0]"
              :mallID="mallId"
              @typeHandle="typeHandle"
              tip="请选择消息跳转地址"
            ></system>
          </el-form-item>
        </el-form>
        <div class="dialog-footer_custom">
          <el-button @click="reSelectHandle" v-if="!isEditSub">重新选择</el-button>
          <el-button @click="closeEditHandle" v-if="isEditSub">取消</el-button>
          <el-button type="primary" @click="confirmHandle">确 定</el-button>
        </div>
      </template>
    </el-dialog>
  </div>
</template>
<script>
import { mapGetters } from "vuex";
import { rulearr, ruledef, includes, subrules, getFieldsHandle } from "@/components/MpMsgShared/utils/message";
import { param2Obj } from "@/components/MpMsgShared/utils";
import draggable from "vuedraggable";
import System from "mp.sys";
import { getRes, updateRes } from "../api/system";
import {
  getCategorySet,
  getPubTemplateTitleList,
  getPubTemplateKeyWordsById,
  getBizEventConfig
} from "../api/message";

let originkeylist = [];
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
  components: { draggable, System },
  computed: {
    ...mapGetters(["mallId"])
  },
  data() {
    return {
      //系统默认跳转地址
      sysDefaultTitle: "",
      sysOption: [],
      subdata: {
        loading: false,
        data: [],
        currentPage: 1,
        pageIndex: 1,
        pageSize: 10,
        total: 0
      },
      activeId: "",
      categoryTabArr: [],
      //是否显示订阅消息模板选择
      isShowSubTpl: false,
      //是否是编辑'我的模板'中选择的模板
      isEditMy: false,
      //页面是否是编辑
      isEdit: false,
      isEditSub: false,
      //订阅消息模板选择与配置
      isShowSubEditTpl: false,
      //私有模板库id
      priTemplateId: "",
      //单个公共模板库tid;
      tid: "",
      //单个模板标题
      tpltitle: "",
      appId: "",
      subTplKeyWord: "", //搜索订阅信息模板
      subform: {
        keylist: [],
        //场景说明
        sceneDesc: "",
        //跳转地址
        CmsType: ""
      },
      selectedkeylist: [],
      rulearr,
      subrules,
      //光标位置
      cursorindex: 0,
      //哪个关键字
      keyindex: 0,
      businessfield: [],
      basefield: [],
      //获取服务类目从外面传来的小程序appId
      categorylist: "",
      ids: [],
      //可选字段对应显示的example文案
      fields: {},
      //可选字段对应显示的label内容
      labels: {},
      //label对应的字段名称:productName->商品名名称
      labelfields: {},
      resIDList: ["0"],
      //编辑的是哪条大的发送渠道（首发，并行，补偿）
      channelindex: "",
      //编辑模板的时候锁定是编辑哪条模板的索引
      templateConfigsindex: "",
      //为了初始化默认选项的值
      funcId: "",
      resList: [{}],
      MallLogo: "",
      MallName: "",
      dataitem: "",
      //编辑单个模板的id
      iD: ""
    };
  },
  mounted() {
    let { MallLogo, name } = param2Obj(location.href);
    this.MallLogo = MallLogo || process.env.VUE_APP_pic + "/sp_mall/62ncbf2e-07f8-4786-b09e-df0e3411031e.png";
    this.MallName = name;
  },
  methods: {
    beforeClose() {
      this.$emit('closeDialog')
    },
    closeHandle() {
      this.isShowSubTpl = false
      this.$emit('closeDialog')
    },
    closeEditHandle() {
      this.isShowSubEditTpl = false
      this.$emit('closeDialog')
    },
    temHandleClick() {
      this.subdata.currentPage = 1;
      this.getPubTemplateTitleList();
    },
    //获取服务类目
    getCategorySet() {
      let { mallId, mallID, appId } = this;
      mallId = mallID ? mallID : mallId;
      getCategorySet({
        mallId,
        appId
      }).then(res => {
        let { m, d } = res;
        if (m == 1) {
          let data = [...d];
          data.forEach(item => {
            item.show = item.firstName + " > " + item.secondName;
          });
          this.categorylist = data.reduce((total, item) => {
            return total ? total + "; " + item.show : item.show;
          }, "");
          this.categoryTabArr = [{ secondName: "全部模板", secondId: "0" }];
          data.forEach(item => {
            this.categoryTabArr.push({ secondId: item.secondId, secondName: item.secondName });
          });
          this.getPubTemplateTitleList();
        }
      });
    },
    //获取单个模板内容
    getPubTemplateKeyWordsById(dataitem) {
      let { tid, appId, isEditSub, mallId, mallID } = this;
      mallId = mallID ? mallID : mallId;
      if (!tid) {
        this.initTplNoTid(dataitem);
        return;
      }
      getPubTemplateKeyWordsById({ tid, appId, mallId }).then(res => {
        let { m, d } = res || { d: [] };

        if (m == 1) {
          let data = [...d];
          originkeylist = data;
          data.forEach((item, index) => {
            item.includes = includes[item.rule];
            item.ruletext = ruledef[`${item.rule}`];
            item.value = "";
          });

          if (isEditSub) {
            this.initTpl(data, dataitem);
          }
          this.subform.keylist = data;
        }
      });
    },
    dragChangeHandle(evt) {},
    initTplNoTid(dataitem) {
      let { fields } = this;
      let data = [];
      let { dataMap, keywords } = dataitem;
      dataMap = JSON.parse(dataMap);
      let words = keywords.split(",") || [];
      let keys = Object.keys(dataMap);
      keys.forEach((item, index) => {
        let arr = item.match(/([a-z_A-Z]+)(\d+)/);
        let name = words[index];
        let example = fields[name];
        let value = dataMap[item].value;
        let [, rule, kid] = arr;

        value = (value && this.labelTransName(value)) || "";
        let labeltext = (value && this.inputTransLabel(value)) || "";
        let showtext = (value && this.inputTransText(value)) || "";

        let o = { example, name, rule, kid, ruletext: ruledef[rule], value, labeltext, showtext };
        data.push(o);
      });
      data.forEach(item => {
        // item.value = "";
        // item.labeltext = "";
        // item.showtext = "";
        item.checkboxdisabled = true;
        if (keys.includes(String(`${item.rule}${item.kid}`))) {
          item.checked = true;
          item.inputdisabled = false;
        }
      });
      this.subform.keylist = [...data];
      this.selectedkeylist = data.filter(item => item.checked);
    },
    //初始化单个模板内容
    initTpl(data, dataitem) {
      let { dataMap } = dataitem;
      dataMap = JSON.parse(dataMap);
      let keys = Object.keys(dataMap);
      data.forEach((item, index) => {
        let { value = "" } = dataMap[`${item.rule}${item.kid}`] || { value: "" },
          newvalue = value && this.labelTransName(value);
        item.value = newvalue;
        item.labeltext = newvalue && this.inputTransLabel(newvalue);
        item.showtext = newvalue && this.inputTransText(newvalue);
        if (keys.includes(String(`${item.rule}${item.kid}`))) {
          item.checked = true;
          item.sort = dataMap[`${item.rule}${item.kid}`].sort;
        }
      });
      data.sort((a, b) => a.sort - b.sort);
      this.selectedkeylist = data.filter(item => item.checked);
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
    //获取订阅消息模板
    getPubTemplateTitleList() {
      let { mallId, mallID, appId, activeId: ids } = this;
      mallId = mallID ? mallID : mallId;
      let { pageIndex, pageSize } = this.subdata;
      let data = { mallId, appId, ids, pageIndex, pageSize };
      this.subdata.loading = true;
      getPubTemplateTitleList(data).then(res => {
        let { m, d } = res;
        let { list, totalCount } = d || { list: [], totalCount: 0 };
        if (m == 1) {
          this.subdata.data = list;
          this.subdata.total = totalCount;
        }
        this.subdata.loading = false;
      });
    },
    //微信订阅消息模板分页
    currentChangeHandle(currentPage) {
      this.subdata.currentPage = currentPage;
      this.subdata.pageIndex = currentPage;
      this.getPubTemplateTitleList();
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
    //每个字段对应的显示文案；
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
    fieldShowHandle() {
      let { eventargs, baseargs, keyindex } = this;
      let { eventarr: businessfield, baseargs: basefield } = getFieldsHandle(eventargs, baseargs);
      let { keylist } = this.subform;
      let rule = keylist[keyindex].rule;

      basefield = basefield.filter(item => item.ruleTypes.includes(rule));
      businessfield = businessfield.filter(item => item.ruleTypes.includes(rule));
      this.basefield = [...basefield];
      this.businessfield = [...businessfield];
    },
    show(
      isEditSub,
      { dataitem, channelindex, templateConfigsindex, appId, isEdit, eventId, channelId } = {}
    ) {
      this.isEditSub = isEditSub;
      this.appId = appId;
      this.isEdit = isEdit; //页面编辑模板
      this.dataitem = _.cloneDeep(dataitem);
      this.getFields();

      if (isEditSub) {
        let { pubTemplateId, priTemplateId, sceneDesc, sysFuncId, title, id, isMy } = dataitem;
        //如果操作编辑是添加的'我的模板',就当作是页面编辑的处理,不能修改关键字和顺序
        if (isMy) {
          this.isEditMy = isMy;
        }
        this.tid = pubTemplateId;
        this.priTemplateId = priTemplateId;
        this.subform.sceneDesc = sceneDesc;
        this.channelindex = channelindex;
        this.tpltitle = title;
        this.iD = id;
        this.templateConfigsindex = templateConfigsindex;

        this.getPubTemplateKeyWordsById(dataitem);

        if (sysFuncId == -1) {
          this.funcId = -1;
          this.isShowSubEditTpl = true;
        } else {
          this.funcId = "";
          let resIDList = [sysFuncId];
          getRes({ resIDList }).then(res => {
            this.resList = res?.d || [{}];
            this.isShowSubEditTpl = true;
          });
        }
      } else {
        this.channelindex = "";
        this.templateConfigsindex = "";
        this.subform.sceneDesc = "";
        this.resList = [{}];

        this.getCategorySet();
        this.isShowSubTpl = true;
      }

      this.subdata.data = [];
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
            this.subform.CmsType = -1;
            this.redirectUrl = redirectUrl;
            this.sysDefaultTitle = title;
            title = `默认(${title})`;
            this.sysOption = [{ value: -1, text: title, show: true }, ...sysOption];
          } else {
            this.subform.CmsType = 0;

            this.sysOption = [...sysOption];
          }
        }
      });
    },
    //选择微信订阅信息模板
    selectSubTplHandle(tid, tpltitle) {
      this.tid = tid;
      this.tpltitle = tpltitle;
      this.isShowSubTpl = false;
      this.getPubTemplateKeyWordsById();
      this.isShowSubEditTpl = true;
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
      //this.getFields();
      if (text) {
        return;
      }

      let newshowtext = this.inputTransText(value);
      let newlabeltext = this.inputTransLabel(value);

      keylist[keyindex].showtext = newshowtext;
      keylist[keyindex].labeltext = newlabeltext;
      this.subform.keylist = [...keylist];
    },
    //关键字文本框聚焦事件
    focusHandle($event, index) {
      this.keyindex = index;
      this.$nextTick(() => {
        $event.target.selectionStart = this.cursorindex;
        $event.target.selectionEnd = this.cursorindex;
      });
      this.fieldShowHandle();
    },
    //关键字文本框输入事件
    inputHandle($event) {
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
      let { value: newvalue = "", name, includes, rule } = item;
      let fields = this.businessfield.concat(this.basefield);
      let arr = newvalue.match(/{{[^}{]*}}/gi),
        inputarr = [];
      arr = arr ? arr : [];
      arr.forEach(item => {
        let name = item.match(/{{(.*)}}/)[1],
          field = fields.filter(item => item.name == name);
        inputarr.push(...field);
        // newvalue = newvalue.replace(new RegExp(item, "gi"), val);
      });
      let textarr = inputarr.filter(item => !item.ruleTypes?.includes(rule));
      textarr.forEach(item => {
        let keyword = `{{${item.name}}}`;
        newvalue = newvalue.replace(new RegExp(keyword, "gi"), "");
      });
      let text = textarr.reduce(
        (total, item) => (total.name ? total.name + "," + item.name : item.name),
        ""
      );
      text &&
        this.$message({
          message: `关键字'${name}'不可以填充${text}`,
          type: "warning",
          offset: 350,
          duration: 3000,
          onClose: () => {
            item.value = newvalue;
          }
        });
      return text;
    },
    //关键字文本选项转换成大括号name显示内容
    inputTransText(newvalue) {
      let { fields, labels } = this;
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
      let { name, desc, type, ruleTypes = [] } = item;

      let { keyindex, cursorindex } = this;

      let { keylist } = this.subform;

      let value = keylist[keyindex].value || "",
        keyname = keylist[keyindex].name,
        rule = keylist[keyindex].rule;

      if (!ruleTypes.includes(rule)) {
        this.$message({
          message: `关键字'${keyname}'不可以填充${name}`,
          type: "warning",
          offset: 350,
          duration: 2000
        });
        return;
      }

      let newvalue1 = value.substr(0, cursorindex) + `{{${name}}}`;
      let newvalue2 = value.substr(cursorindex);
      let newvalue = newvalue1 + newvalue2;

      this.transHandle(newvalue);

      keylist[keyindex].value = newvalue;
      this.cursorindex = newvalue1.length;

      this.subform.keylist = [...keylist];

      this.$refs[`keyinput${keyindex}`][0].focus();
    },
    //文本框输入东西转换成左边显示的内容和提交给后台的内容，两个不一样
    transHandle(newvalue) {
      let { keyindex } = this;
      let { keylist } = this.subform;

      let newshowtext = this.inputTransText(newvalue);
      let newlabeltext = this.inputTransLabel(newvalue);

      keylist[keyindex].showtext = newshowtext;
      keylist[keyindex].labeltext = newlabeltext;
    },
    //重新选择
    reSelectHandle() {
      this.isShowSubTpl = true;
      this.isShowSubEditTpl = false;
      this.selectedkeylist = [];
      this.subform = _.assign(this.subform, { keylist: originkeylist, sceneDesc: "" });
    },
    //确定按钮操作
    confirmHandle() {
      let that = this;
      let { keylist, sceneDesc } = this.subform,
        {
          // appId: wxMiniAppId,
          tpltitle: title,
          tid: pubTemplateId,
          priTemplateId,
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
      keylist = keylist.filter(item => item.checked);
      if (keylist.length < 2) {
        this.$message({
          message: `至少选择2个模板关键字`,
          type: "warning",
          offset: 350,
          duration: 3000
        });
        return;
      }
      keylist.forEach((item, index) => {
        dataMap[`${item.rule}${item.kid}`] = {
          value: item.labeltext || "",
          desc: item.name,
          sort: index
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
          let { ResDesc: sysFuncTitle, CmsType } = data;
          let updateList = [data];
          let res = await updateRes({ updateList });
          let [sysFuncId] = res.d || [];
          if (CmsType == -1) {
            sysFuncId = -1;
            sysFuncTitle = sysDefaultTitle;
          }
          let result = {
            ...dataitem,
            dataMap,
            sceneDesc,
            title,
            sysFuncId,
            sysFuncTitle,
            pubTemplateId,
            priTemplateId,
            keywords,
            channelindex,
            templateConfigsindex
          };
          that.isShowSubEditTpl = false;
          that.$emit("getInfo", result);
          that.subform = _.assign(that.subform, { keylist: [...originkeylist], sceneDesc: "" });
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
          window.open("https://mp.weixin.qq.com/");
        })
        .catch(() => {});
    }
  }
};
</script>
<style scoped lang="scss">
::v-deep .el-tabs__content {
  padding: 0px;
}
.sub-detailinfo {
  border: 1px solid #ddd;
  border-radius: 5px;
  .detailinfo-top {
    display: flex;
    align-items: center;
    padding: 15px 30px;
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
      font-size: 15px;
    }
  }
  .detailinfo-context {
    padding: 20px 15px;
  }
  .detailinfo-title {
    padding-bottom: 20px;
    font-size: 15px;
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
    padding: 3px 0px;
    .item-tit {
      color: #7f7f7f;
      padding-right: 40px;
      min-width: 130px;
    }
    .item-text {
      color: #000;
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
  .el-form-item__error {
    font-size: 14px;
    line-height: normal;
    background: #f6f8f9;
    margin-top: -16px;
    padding-top: 0px;
  }
  .long-item {
    .el-form-item__error {
      margin-top: -36px;
    }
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
