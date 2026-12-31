<template>
  <div>
    <div v-if="isShowSubTpl">
      <el-dialog append-to-body title="微信订阅消息 模板选择与配置" :visible.sync="isShowSubTpl" width="1240px" top="50px"
        @close="closeSubtpl" class="mp-tpl-dialog" :modal-append-to-body="true">
        <el-row>
          <el-col :span="18">

            <div class="mp-dialog-item">
              <div class="grid-content bg-purple">我的服务类目：</div>
              <div class="">
                <div>
                  {{ categorylist }}
                </div>
                <p class="datalist-tittip">
                  可选择模板取决于我的服务类目，如要修改需登录微信后台变更
                </p>
              </div>
            </div>
          </el-col>
          <el-col :span="6">
            <div class="mp-right">
              <el-button type="primary" @click="changeServiceCateHandle">去微信更改服务类目</el-button>
            </div>
          </el-col>
        </el-row>
        <el-row class="mg-t-15 mg-b-10 pd-t-5 dialog-search-area">
          <!-- <el-col :span="24"><h3 class="mp-left">微信模板库</h3></el-col> -->
          <el-tabs @tab-click="tplTabHandle" v-model="tplTabActive" key="tplTab" class="tpl-tab">
            <el-tab-pane label="我的模板库" name="mytpl" key="mytpl">
              <p>
                选用“我的模板库”中的模板将不会占用50个模板上限，但模板关键字选用与关键字顺序不可调整
              </p>
              <div class="datalist-toptip mg-b-20">
                如您在微信小程序后台添加了模板,或下表未找到您曾经添加的模板请点击<el-button type="text" @click="refreshBtnHandle"
                  style="font-size:14px;">刷新</el-button>(每日刷新次数有限,请勿反复刷新)
              </div>
              <el-table :data="mydata.data" ref="multipleTable" stripe v-loading="mydata.loading" class="el-msg-table">
                <el-table-column prop="title" label="模板标题" width="250"></el-table-column>
                <el-table-column prop="keywords" label="已选用关键词" width="420"></el-table-column>
                <el-table-column prop="usedEvent" label="使用中事件" width="428"> </el-table-column>
                <el-table-column prop="subRes.totalAuthPeople" label="已订阅人数" width="100" align="center">
                </el-table-column>
                <el-table-column prop="subRes.totalAuthRecord" label="已订阅次数" width="100" align="center">
                </el-table-column>
                <el-table-column prop="operation" label="操作" width="100" fixed="right">
                  <template slot-scope="scope">
                    <el-button type="text" size="small" @click="selectSubTplHandle(scope.row, true)">选择</el-button>
                  </template>
                </el-table-column>
              </el-table>
              <div v-if="mydata.total" class="pg-pagination-box">
                <el-pagination class="el-msg-pagination" :current-page.sync="mydata.currentPage"
                  :page-size="mydata.pageSize" layout="total, prev, pager, next,jumper" :total="mydata.total"
                  @current-change="currentMyChangeHandle" />
              </div>
            </el-tab-pane>
            <el-tab-pane label="公共模板库" name="apptpl" key="apptpl">
              <p class="mg-b-20">所有业务事件合计还可添加{{ surplusMiniTempCount }}个模板</p>
              <div class="mg-t-10 mg-b-20" style="display:flex"><span class="category-title">按类目筛选:</span><el-tabs
                  v-model="activeId" @tab-click="temHandleClick" key="temTab" class="category-tab">
                  <el-tab-pane :label="item.secondName" :name="String(item.secondId)" v-for="item in categoryTabArr"
                    :key="item.secondName"></el-tab-pane> </el-tabs></div>

              <el-table :data="subdata.data" ref="multipleTable" stripe v-loading="subdata.loading"
                class="el-msg-table">
                <el-table-column prop="title" label="模板标题" width="250"></el-table-column>
                <el-table-column prop="keyWords" label="关键词"></el-table-column>
                <el-table-column prop="categoryName" label="服务类目" width="200"> </el-table-column>
                <el-table-column prop="operation" label="操作" width="100">
                  <template slot-scope="scope">
                    <el-button type="text" size="small" @click="selectSubTplHandle(scope.row, false)">选择</el-button>
                  </template>
                </el-table-column>
              </el-table>
              <div v-if="subdata.total" class="pg-pagination-box">
                <el-pagination class="el-msg-pagination" :current-page.sync="subdata.currentPage"
                  :page-size="subdata.pageSize" layout="total, prev, pager, next,jumper" :total="subdata.total"
                  @current-change="currentChangeHandle" />
              </div>
            </el-tab-pane>
          </el-tabs>
        </el-row>

        <span slot="footer" class="dialog-footer">
          <el-button @click="closeHandle">取 消</el-button>
          <el-button type="primary" @click="closeHandle">确 定</el-button>
        </span>
      </el-dialog>
    </div>
    <div v-if="isShowSubEditTpl">
      <el-dialog append-to-body title="微信订阅消息 模板选择与配置" :visible.sync="isShowSubEditTpl" width="1230px"
        class="mp-tpl-dialog no_footer" top="50px" :modal-append-to-body="true" :before-close="reSelectHandle">
        <template v-if="isShowSubEditTpl">
          <p slot="title" class="dialog-sub-title">
            <span v-if="!isEditSub" class="back-btn mg-r-20" @click="
              isShowSubTpl = true;
            isShowSubEditTpl = false;
            "><i class="el-icon-arrow-left"></i>返回</span><span class="el-dialog__title">微信订阅消息 模板选择与配置</span>
          </p>
          <div class="datalist-toptip mg-b-20">
            {{
              isMy
                ? "该模板从“我的模板库”中选用，无法调整关键字选用与顺序"
                : " 同一模板可以被选用多次，且可配置不同的关键词。提交后，关键词的内容和顺序将无法修改"
            }}
          </div>

          <el-form ref="form" :model="subform" :rules="subrules" label-width="120px" size="large" class="inner_form">
            <el-row class="mg-b-40">
              <el-col :span="6">
                <div class="sub-detailinfo">
                  <p class="detailinfo-top">
                    <span class="detailinfo-imgout">
                      <img class="detailinfo-img" :src="MallLogo" /></span><span class="detailinfo-name mg-l-20">{{
                      MallName }}</span>
                  </p>
                  <div class="detailinfo-context">
                    <p class="detailinfo-title">{{ tpltitle }}</p>
                    <template v-for="(item, index) in subform.keylist">
                      <p class="detailinfo-item" :key="index" v-if="item.checked">
                        <span class="item-tit"> {{ item.name }} </span><span class="item-text">{{ item.showtext
                          }}</span>
                      </p>
                    </template>
                  </div>
                  <p class="detailinfo-bot">
                    <a class="view-detail"><span>查看详情</span><i class="el-icon-arrow-right"></i></a>
                  </p>
                </div>
              </el-col>
              <el-col :span="18">
                <div class="box-card-container">
                  <el-card class="box-card box-keycard mg-l-10">
                    <span class="card-arrow"></span>
                    <div slot="header" class="box-card-title">
                      <span class="card-left-title">模板关键字选择</span>
                      <span class="datalist-bottip fr">已选择({{ selectedkeylist.length }}/{{ subform.keylist.length
                        }})</span>
                    </div>
                    <div class="drag-context">
                      <draggable handle=".handle" :list="subform.keylist" :disabled="isMy" @change="dragChangeHandle">
                        <div class="drag-item" v-for="(item, index) in subform.keylist" :key="`kid${item.kid}`">
                          <el-checkbox v-model="item.checked" @change="changeHandle($event, index)"
                            :disabled="item.checkboxdisabled"></el-checkbox>
                          <el-form-item :label="item.name" :prop="`keylist.${index}.value`" label-width="75px"
                            :rules="subrules[item.rule]" :class="rulearr.includes(item.rule) ? 'long-item' : ''">
                            <el-input v-model="item.value" placeholder="请输入" :disabled="item.inputdisabled"
                              :ref="`keyinput${index}`" @blur="blurHandle($event, index)"
                              @focus="focusHandle($event, index)" @click.native="clickHandle($event, index)"
                              @input="inputHandle($event, index)" :class="!isMy ? 'wd-300' : 'wd-330'" />
                            <span class="box-field-op mg-l-10 handle" v-show="!isMy">
                              <!-- <i class="el-icon-s-operation"></i> -->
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
                          <p class="field-item" v-for="item in businessfield" :key="item.name"
                            @click="selectFieldHandle(item)">
                            {{ item.name }}
                          </p>
                        </div>
                      </div>
                      <div class="box-field">
                        <p class="field-title">可选基础字段</p>
                        <div class="box-field-con">
                          <p class="field-item" v-for="item in basefield" :key="item.name"
                            @click="selectFieldHandle(item)">
                            {{ item.name }}
                          </p>
                        </div>
                      </div>
                    </div>
                  </el-card>
                </div>
              </el-col>
            </el-row>
            <el-form-item label="场景说明" prop="sceneDesc">
              <el-input v-model.trim="subform.sceneDesc" :disabled="isMy" placeholder="请输入场景说明" maxlength="15"
                show-word-limit class="wd-300" />
              <p class="scene-tip">说明订阅通知服务场景</p>
            </el-form-item>
            <el-form-item label="消息跳转地址" prop="CmsType">
              <system ref="editSys" :iscross="iscross" :sysOption="sysOption" :sysFuncId="funcId" :sysRes="resList[0]"
                :mallID="mallId" @typeHandle="typeHandle" tip="请选择消息跳转地址"></system>
            </el-form-item>
          </el-form>
          <div class="dialog-footer_custom">
            <el-button @click="reSelectHandle" v-if="!isEditSub">重新选择</el-button>
            <el-button @click="isShowSubEditTpl = false" v-if="isEditSub">取消</el-button>
            <el-button type="primary" @click="confirmHandle">确 定</el-button>
          </div>
        </template>
      </el-dialog>
    </div>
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
  getBizEventConfig,
  getMiniPriTemp,
  refreshPriTempList
} from "../api/message";

let originkeylist = [];
const sysOption = [
  // { value: -1, text: "默认详情", show: false },
  { value: 0, text: "不配置跳转地址", show: true },
  { value: 1, text: "系统功能页面选择", show: true },
  { value: 2, text: "自定义地址输入（小程序）", show: true },
  { value: 3, text: "小程序跳转", show: false }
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
  data () {
    return {
      tplTabActive: "mytpl",
      surplusMiniTempCount: "",
      //系统默认跳转地址
      sysDefaultTitle: "",
      sysOption: [
        // { value: -1, text: "默认详情", show: false },
        { value: 0, text: "不配置跳转地址", show: true },
        { value: 1, text: "系统功能页面选择", show: true },
        { value: 2, text: "自定义地址输入（小程序）", show: true },
        { value: 3, text: "小程序跳转", show: false }
      ],
      isMy: false,
      mydata: {
        loading: false,
        data: [],
        currentPage: 1,
        pageIndex: 1,
        pageSize: 10,
        total: 0
      },
      subdata: {
        loading: false,
        data: [],
        currentPage: 1,
        pageIndex: 1,
        pageSize: 10,
        total: 0
      },
      activeId: "666",
      categoryTabArr: [],
      //是否显示订阅消息模板选择
      isShowSubTpl: false,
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
      hasDefault: false,
      //编辑单个模板的id
      iD: ""
    };
  },
  mounted () {
    let { MallLogo, name } = param2Obj(location.href);
    this.MallLogo = MallLogo || "/@pic/sp_mall/62ncbf2e-07f8-4786-b09e-df0e3411031e.png";
    this.MallName = name;
    //this.getBizEventConfig();
  },
  methods: {
    //私有模板刷新清除缓存
    refreshBtnHandle () {
      let { appId, mallId, mallID } = this;
      mallId = mallID ? mallID : mallId;
      refreshPriTempList({ appId, mallId }).then(res => {
        let { m } = res;
        if ((m = 1)) {
          this.getMiniPriTemp();
        }
      });
    },
    tplTabHandle () {
      this.activeId = "0";
      this.getPubTemplateTitleList();
    },
    temHandleClick () {
      this.subdata.currentPage = 1;
      this.getPubTemplateTitleList();
    },
    //获取服务类目
    getCategorySet () {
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
            this.categoryTabArr.push({ secondId: item.secondId, secondName: item.show });
          });
          this.getPubTemplateTitleList();
        }
      });
    },
    //获取单个模板内容
    getPubTemplateKeyWordsById (dataitem, isMy) {
      let { tid, appId, mallId, mallID } = this;
      mallId = mallID ? mallID : mallId;
      //如果是我的模板,初始化选中的关键字,
      if (isMy) {
        this.initTpl(dataitem);
        return;
      }
      getPubTemplateKeyWordsById({ tid, appId, mallId }).then(res => {
        let { m, d = [] } = res || { d: [] };
        if (m == 1) {
          let data = [...d];
          originkeylist = data;
          data.forEach((item, index) => {
            item.includes = includes[item.rule];
            item.ruletext = ruledef[`${item.rule}`];
            item.inputdisabled = true;
            item.checkboxdisabled = false;
            item.value = "";
          });

          this.subform.keylist = data;
        }
      });
    },
    dragChangeHandle (evt) { },
    //初始化'我的模板'单个模板内容
    initTpl (dataitem) {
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
        let [, rule, kid] = arr;
        let o = { example, name, rule, kid, ruletext: ruledef[rule] };
        data.push(o);
      });
      data.forEach(item => {
        item.value = "";
        item.labeltext = "";
        item.showtext = "";
        item.checkboxdisabled = true;
        if (keys.includes(String(`${item.rule}${item.kid}`))) {
          item.checked = true;
          item.inputdisabled = false;
        }
      });
      this.subform.keylist = [...data];
      this.selectedkeylist = data.filter(item => item.checked);
    },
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
    //获取我的模板
    getMiniPriTemp () {
      let { appId, mallId, mallID } = this;
      let { pageIndex, pageSize } = this.mydata;
      mallId = mallID ? mallID : mallId;
      let data = { appId, pageIndex, pageSize, mallId };
      this.mydata.loading = true;
      getMiniPriTemp(data).then(res => {
        let { m, d } = res;
        let { list, totalCount } = d || { list: [], totalCount: 0 };
        if (m == 1) {
          this.mydata.data = list;
          this.mydata.total = totalCount;
        }
        this.mydata.loading = false;
      });
    },
    //我的模板分页
    currentMyChangeHandle (currentPage) {
      this.mydata.currentPage = currentPage;
      this.mydata.pageIndex = currentPage;
      this.getMiniPriTemp();
    },
    //获取订阅消息模板
    getPubTemplateTitleList () {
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
    currentChangeHandle (currentPage) {
      this.subdata.currentPage = currentPage;
      this.subdata.pageIndex = currentPage;
      this.getPubTemplateTitleList();
    },
    getRes () {
      let data = { resIDList: this.resIDList };
      getRes(data).then(res => {
        this.resList = res?.d || [{}];
      });
    },
    typeHandle (CmsType) {
      this.subform.CmsType = CmsType;
      this.$refs.form.clearValidate("CmsType");
    },
    //每个字段对应的显示文案；
    getFields () {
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
    fieldShowHandle () {
      let { eventargs, baseargs, keyindex } = this;
      let { eventarr: businessfield, baseargs: basefield } = getFieldsHandle(eventargs, baseargs);
      let { keylist } = this.subform;
      let rule = keylist[keyindex].rule;

      basefield = basefield.filter(item => item.ruleTypes.includes(rule));
      businessfield = businessfield.filter(item => item.ruleTypes.includes(rule));
      this.basefield = [...basefield];
      this.businessfield = [...businessfield];
    },
    show (
      isEditSub,
      {
        dataitem,
        channelindex,
        templateConfigsindex,
        appId,
        isEdit,
        eventId,
        channelId,
        surplusMiniTempCount
      } = {}
    ) {
      this.isEditSub = isEditSub;
      this.appId = appId;
      this.surplusMiniTempCount = surplusMiniTempCount;
      this.isEdit = isEdit; //页面编辑模板
      this.dataitem = _.cloneDeep(dataitem);
      this.getFields();

      if (isEditSub) {
        let { pubTemplateId, sceneDesc, sysFuncId, title, id } = dataitem;
        this.tid = pubTemplateId;
        this.subform.sceneDesc = sceneDesc;
        this.channelindex = channelindex;
        this.tpltitle = title;
        this.iD = id;
        this.templateConfigsindex = templateConfigsindex;

        this.getPubTemplateKeyWordsById(dataitem);

        let resIDList = [sysFuncId];
        getRes({ resIDList }).then(res => {
          this.resList = res?.d || [{}];
          this.isShowSubEditTpl = true;
        });
      } else {
        this.channelindex = "";
        this.templateConfigsindex = "";
        this.funcId = "";
        this.subform.sceneDesc = "";
        this.resList = [{}];

        this.getCategorySet();
        this.getMiniPriTemp();
        this.isShowSubTpl = true;
      }

      this.subdata.data = [];
      this.getBizEventConfig(eventId, channelId);
    },
    getBizEventConfig (eventId, channelId) {
      let { mallId, mallID } = this;
      mallId = mallID ? mallID : mallId;
      getBizEventConfig({ eventId, channelId, mallId }).then(res => {
        let { m, d } = res;
        if (m == 1) {
          let { title = "", redirectUrl = "" } = d;
          if (title) {
            this.hasDefault = true;
            this.subform.CmsType = -1;
            this.redirectUrl = redirectUrl;
            this.sysDefaultTitle = title;
            title = `默认(${title})`;
            this.sysOption = [{ value: -1, text: title, show: true }, ...sysOption];
          } else {
            this.hasDefault = false;
            this.subform.CmsType = 0;

            this.sysOption = [...sysOption];
          }
        }
      });
    },
    //选择微信订阅信息模板isMy,我的模板是true,公共模板是false
    selectSubTplHandle (dataitem, isMy) {
      let { tid, title: tpltitle, sceneDesc, priTemplateId } = dataitem;
      let { hasDefault } = this;
      let CmsType = hasDefault ? -1 : 0;
      let sdesc = isMy ? " " : "";

      this.tid = tid;
      this.priTemplateId = priTemplateId;
      this.tpltitle = tpltitle;
      this.subform.CmsType = CmsType;

      this.subform.sceneDesc = sceneDesc || sdesc;

      this.isMy = isMy;

      this.isShowSubTpl = false;
      this.getPubTemplateKeyWordsById(dataitem, isMy);
      this.isShowSubEditTpl = true;

      this.$nextTick(() => {
        this.$refs.editSys.manualHandle({
          CmsType
        });
      });
    },
    //关键字复选框选择
    changeHandle ($event, keyindex) {
      let { keylist } = this.subform;

      keylist.forEach((item, index) => {
        if (index == keyindex) {
          item.inputdisabled = !$event;
        }
      });
      let arr = keylist.filter(item => item.checked);
      if (arr.length == 5) {
        keylist.forEach((item, index) => {
          if (!item.checked) {
            item.checkboxdisabled = true;
          }
        });
      } else {
        keylist.forEach((item, index) => {
          if (item.checkboxdisabled) {
            item.checkboxdisabled = false;
          }
        });
      }

      this.selectedkeylist = [...arr];
    },
    //关键字文本框失焦事件
    blurHandle ($event, index) {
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
    focusHandle ($event, index) {
      this.keyindex = index;
      this.$nextTick(() => {
        $event.target.selectionStart = this.cursorindex;
        $event.target.selectionEnd = this.cursorindex;
      });
      this.fieldShowHandle();
    },
    //关键字文本框输入事件
    inputHandle ($event) {
      let newvalue = $event;
      this.cursorindex = newvalue.length;

      this.transHandle(newvalue);
    },
    //关键字文本框点击事件
    clickHandle ($event) {
      this.cursorindex = $event.target.selectionStart;
    },
    //关键字文本选项判断是否能填充有些字段
    inputHasText (item) {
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
      let textarr = inputarr.filter(item => {
        return !item.ruleTypes?.includes(rule);
      });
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
    inputTransText (newvalue) {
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
    //可选字段点击事件
    selectFieldHandle (item) {
      let { name, desc, type, ruleTypes = [] } = item;

      let { keyindex, cursorindex } = this;

      let { keylist } = this.subform;

      let value = keylist[keyindex].value || "",
        keyname = keylist[keyindex].name,
        rule = keylist[keyindex].rule;
      if (!ruleTypes.includes(rule)) {
        this.$message({
          message: `关键字 '${keyname}' 不可以填充字段 '${name}'`,
          offset: 350,
          type: "warning",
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
    transHandle (newvalue) {
      let { keyindex } = this;
      let { keylist } = this.subform;

      let newshowtext = this.inputTransText(newvalue) || "";
      let newlabeltext = this.inputTransLabel(newvalue) || "";

      keylist[keyindex].showtext = newshowtext;
      keylist[keyindex].labeltext = newlabeltext;
    },
    //重新选择
    reSelectHandle () {
      this.isShowSubEditTpl = false;
      this.$nextTick(() => {
        this.isShowSubTpl = true;
        this.selectedkeylist = [];
        this.subform = _.assign(this.subform, { keylist: originkeylist, sceneDesc: "" });
      });
    },
    closeSubtpl () {
      this.tplTabActive = 'mytpl'
      this.$emit('closeDialog')
    },
    closeHandle () {
      this.isShowSubTpl = false
      this.$emit('closeDialog')
    },
    //确定按钮操作
    confirmHandle () {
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
          isMy,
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
            isMy,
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
    changeServiceCateHandle () {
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
        .catch(() => { });
    }
  }
};
</script>
<style scoped lang="scss">
.mp-dialog-item {
  display: flex;
}

::v-deep .el-tabs__content {
  padding: 0px;
}

::v-deep .category-tab {
  .el-tabs__header {
    margin: 0px;
  }

  .el-tabs__active-bar {
    display: none;
  }

  .el-tabs__item {
    height: 30px;
    line-height: 30px;

    &.is-active {
      color: #fff;
      background-color: #409eff;
      border-radius: 10px;
    }

    &:nth-child(2) {
      padding-left: 20px !important;
    }

    &:last-child {
      padding-right: 20px !important;
    }
  }

  .el-tabs__nav-wrap {
    padding: 0px;

    &:after {
      display: none;
    }
  }
}

.dialog-search-area {
  border-top: 1px solid #ddd;
}

::v-deep .tpl-tab {
  .el-tabs__item {
    font-size: 15px;
  }

  .el-tabs__nav-wrap {
    padding: 0px;

    &:after {
      display: none;
    }
  }
}

#tab-mytpl,
#tab-apptpl {
  font-size: 15px;
}

.category-title {
  width: 100px;
  height: 30px;
  line-height: 30px;
  color: #000;
}

.pg-pagination-box {
  text-align: right;
}

.sub-detailinfo {
  border: 1px solid #ddd;
  border-radius: 5px;

  .detailinfo-top {
    display: flex;
    align-items: center;
    padding: 15px 30px;
    border-bottom: 1px solid #ddd;

    .detailinfo-imgout {
      width: 40px;
    }

    .detailinfo-img {
      width: 40px;
      height: 40px;
      border-radius: 50%;
    }

    .detailinfo-name {
      font-size: 15px;
      color: #000;
    }
  }

  .detailinfo-context {
    padding: 20px 15px;
  }

  .detailinfo-title {
    font-size: 15px;
    padding-bottom: 20px;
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

.datalist-tittip {
  color: #979797;
}

.scene-tip {
  color: #7f7f7f;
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
}

/* 滚动条的滑轨背景颜色 */
</style>
