<template>
  <div class="system-context">
    <el-form
      ref="sysform"
      label-width="130px"
      class="result-form"
      :hide-required-asterisk="true"
      :rules="rules"
      :model="result"
      :disabled="disabled"
    >
      <div v-if="isShowNav" class="el-item mg-b-10">
        <el-form-item prop="CmsType" class="s-item">
          <el-radio-group v-model="result.CmsType" @change="typeHandle">
            <!-- <el-radio :label="0">无</el-radio> -->
            <el-radio :label="1">通过业务页面选择器</el-radio>
            <el-radio :label="2">通过H5地址定位</el-radio>
            <!-- <el-radio :label="3">小程序跳转</el-radio> -->
          </el-radio-group>
        </el-form-item>
      </div>
      <div class="el-item mg-b-10" v-if="result.CmsType == 1">
        <el-form-item prop="OptionLevel1" class="s-item s-oneitem">
          <!-- 一级 -->
          <el-select
            ref="optionlevel1"
            v-model="result.OptionLevel1"
            filterable
            clearable
            placeholder="请选择"
            @change="optionLevel1Handle"
          >
            <el-option
              v-for="item in selectData"
              :key="item.MSysfunction"
              :label="item.Name"
              :value="item.MSysfunction"
            >
            </el-option>
          </el-select>
        </el-form-item>
        <el-form-item prop="OptionLevel2" class="mg-l-10 s-item s-oneitem" v-if="OptionType1 == 1">
          <!-- 二级 -->
          <el-select
            v-model="result.OptionLevel2"
            filterable
            clearable
            placeholder="请选择"
            @change="optionLevel2Handle"
          >
            <el-option
              v-for="item in secData[0].ChildrenList"
              :key="item.MSysfunction"
              :label="item.Name"
              :value="item.MSysfunction"
            >
            </el-option>
          </el-select>
        </el-form-item>
        <el-form-item prop="CategoryValue" class="mg-l-10 s-item s-oneitem" v-if="OptionType2 == 4">
          <!-- 分类 -->
          <el-select
            v-model="result.CategoryValue"
            filterable
            clearable
            placeholder="请选择"
            @change="optionCategoryHandle"
          >
            <el-option
              v-for="item in cateGoryData"
              :key="item.ID"
              :label="item.Name"
              :value="item.Level == 1 ? item.ID : `${item.ParentID}-${item.ID}`"
              :class="item.Level == 1 ? 'select-c-title' : 'select-c-context'"
            >
            </el-option>
          </el-select>
        </el-form-item>
        <el-form-item prop="RefName" class="mg-l-10 s-item s-oneitem" v-if="OptionType2 == 6">
          <!-- 详情 -->
          <el-input
            placeholder="请选择"
            suffix-icon="el-icon-arrow-down"
            v-model="result.RefName"
            @focus="optionDetailHandle"
            class="wd-200"
          >
          </el-input>
          <!-- <el-select v-model="result.RefID" placeholder="请选择" @focus="optionDetailHandle"
            ><el-option
              v-for="item in detailData"
              :key="item.ID"
              :label="item.Name"
              :value="item.ID"
            >
            </el-option>
          </el-select> -->
        </el-form-item>
      </div>
      <div class="el-item mg-b-10" v-if="result.CmsType == 2">
        <el-form-item prop="Url" class="s-item">
          <el-input
            clearable
            v-model="result.Url"
            placeholder="请输入自定义链接"
            @input="customUrlHandle"
          ></el-input>
        </el-form-item>
      </div>
      <div class="el-item mg-b-20" v-if="result.CmsType == 3">
        <el-form-item prop="Miniprogram.AppID" label="小程序appid：">
          <el-input
            clearable
            v-model="result.Miniprogram.AppID"
            placeholder="请输入小程序appid"
            @input="appidInputHandle"
          ></el-input>
        </el-form-item>
      </div>
      <div class="el-item mg-b-20" v-if="result.CmsType == 3">
        <el-form-item prop="Miniprogram.Path" label="小程序path：">
          <el-input
            clearable
            v-model="result.Miniprogram.Path"
            placeholder="请输入小程序path"
          ></el-input>
        </el-form-item>
      </div>
      <div class="el-item mg-b-20" v-if="result.CmsType == 3">
        <el-form-item prop="Miniprogram.ExtraData" label="小程序extraData：">
          <el-input
            clearable
            v-model="result.Miniprogram.ExtraData"
            placeholder="请输入小程序extraData"
          ></el-input>
        </el-form-item>
      </div>
    </el-form>
    <el-dialog
      :title="detailName"
      :visible.sync="isShowDetailDialog"
      class="sys-detail-dialog"
      width="1100px"
      append-to-body
    >
      <component
        :is="currentComponent"
        @selectDetailHandle="selectDetailHandle"
        :mallId="mallID"
        :detailType="detailType"
        :key="detailType"
      ></component>
      <div slot="footer" class="dialog-footer">
        <el-button size="medium" @click="isShowDetailDialog = false">关闭</el-button>
        <!-- <el-button type="primary" size="medium" @click="editUserHandle">确 定</el-button> -->
      </div>
    </el-dialog>
  </div>
</template>
<script>
const Miniprogram = { AppID: "", Path: "", ExtraData: "" };
const resResult = {
  ID: 0,
  CmsType: 1,
  Url: "",
  Miniprogram: { AppID: "", Path: "", ExtraData: "" },
  JsEvent: null,
  OptionType: "-1",
  OptionLevel1: "",
  OptionLevel2: "",
  CategoryID: "",
  SubCategoryID: "",
  RefID: "",
  RefName: "",
  CategoryValue: "",
  ResDesc: ""
};
import { getCategory, getSelect } from "./api";
import { sortCateGory, sortDraw } from "./utils";
import { validateUrl } from "./utils/validate";

import * as DetailComponent from "./detail";

export default {
  components: {
    ...DetailComponent
  },
  props: {
    // 是否显示选择类型导航
    isShowNav: {
      type: Boolean,
      default: true
    },
    mallID: {
      type: Number,
      default: 0
    },
    isEdit: {
      type: Boolean,
      default: false
    },
    disabled: {
      type: Boolean,
      default: false
    },
    showMiniOption: {
      type: Boolean,
      default: true
    },
    showNoOption: {
      type: Boolean,
      default: true
    },
    sysRes: {
      type: Object,
      default: () => {}
    },
    resID: {
      type: String,
      default: ""
    },
    //原来是数组，现在拆组件改成对象
    resList: {
      type: Object,
      default: () => {}
    },
    resIDList: {
      type: Array,
      default: () => ["25338"]
    },
    domain: { type: String, default: "" }
  },
  data() {
    return {
      selectData: [],
      secData: [],
      cateGoryData: [],
      detailName: "",
      detailType: "",
      isShowDetailDialog: false,
      detailData: [],
      currentComponent: "",
      OptionType1: "",
      OptionType2: "",
      drawList: [], //抽奖的二级菜单值,目前所有的抽奖二级菜单共用一个组件
      result: {
        ID: 0,
        CmsType: 1,
        Url: "",
        Miniprogram: { AppID: "", Path: "", ExtraData: "" },
        JsEvent: null,
        OptionType: "-1",
        OptionLevel1: "",
        OptionLevel2: "",
        CategoryID: "",
        SubCategoryID: "",
        RefID: "",
        RefName: "",
        CategoryValue: "",
        ResDesc: ""
      },
      rules: {
        CmsType: [
          {
            required: true,
            message: "请选择打开内容选项",
            trigger: "blur"
          }
        ],
        OptionLevel1: [
          {
            required: true,
            message: "请选择",
            trigger: "change"
          }
        ],
        OptionLevel2: [
          {
            required: true,
            message: "请选择",
            trigger: "change"
          }
        ],
        CategoryValue: [
          {
            required: true,
            message: "请选择",
            trigger: "change"
          }
        ],
        RefID: [
          {
            required: true,
            message: "请选择",
            trigger: "change"
          }
        ],
        RefName: [
          {
            required: true,
            message: "请选择",
            trigger: "change"
          }
        ],
        Url: [
          {
            validator: validateUrl,
            required: true,
            trigger: "blur"
          }
        ],
        "Miniprogram.AppID": [
          {
            required: true,
            message: "请输入小程序appid",
            trigger: "blur"
          }
        ]
      }
    };
  },
  created() {
    this.getSelectData();
  },
  watch: {
    sysRes(val) {
      if (!val || !Object.keys(val).length) {
        val = resResult;
      }
      if (val && !val.Miniprogram) {
        val.Miniprogram = Miniprogram;
      }

      this.result = { ...val };
      this.getSelectData();
    },
    isEdit(val) {
      if (!val) {
        this.result = resResult;
      }
    }
  },
  methods: {
    typeHandle() {
      //一级
      this.result.OptionLevel1 = "";
      this.OptionType1 = "";
      //this.result.JsEvent = arr[2] == "null" ? null : arr[2];
      this.result.OptionLevel1 = "";

      //（二级）
      this.result.OptionLevel2 = "";
      this.result.OptionLevel2 = "";
      this.OptionType2 = "";

      //分类
      this.result.CategoryValue = "";
      this.result.CategoryID = "";
      this.result.SubCategoryID = "";

      //详情
      this.result.RefID = "";
      this.result.RefName = "";

      this.result.Url = "";
      this.result.Miniprogram = { ...Miniprogram };
      this.$refs.sysform.clearValidate();
    },
    optionLevel1Handle(val) {
      let { selectData } = this;
      let option = selectData.filter(item => {
          return item.MSysfunction == val;
        }),
        optionitem = option[0],
        optiontype = optionitem?.OptionType,
        name = optionitem?.Name;

      this.OptionType1 = optiontype;

      if ([2, 3].includes(optiontype)) {
        this.result.OptionType = optiontype;
      }

      this.firstDesc = name;

      this.secData = selectData.filter(item => {
        return val == item.MSysfunction;
      });

      //二级
      this.result.OptionLevel2 = "";
      this.result.OptionLevel2 = "";
      this.OptionType2 = "";

      //分类
      this.result.CategoryValue = "";
      this.result.CategoryID = "";
      this.result.SubCategoryID = "";

      //详情
      this.result.RefID = "";
      this.result.RefName = "";
    },
    optionLevel2Handle(val) {
      const { secData, firstDesc } = this,
        data = secData[0].ChildrenList;
      //value:`${item.MSysfunction}-${item.OptionType}-${item.JsEvent}-${item.Name}`

      // let arr = val.split("-");
      // console.log(val, "level2");
      // this.result.OptionLevel2 = arr[0];
      // this.result.OptionType2 = arr[1];
      // this.result.JsEvent = arr[2] == "null" ? null : arr[2];

      // this.result.OptionLevel2 = val;

      const option = data.filter(item => {
          return item.MSysfunction == val;
        }),
        optionitem = option[0],
        optiontype = optionitem?.OptionType,
        name = optionitem?.Name;

      this.OptionType2 = optiontype;
      this.secDesc = name;
      this.result.JsEvent = optionitem?.JsEvent;

      if ([2, 3].includes(optiontype)) {
        this.result.ResDesc = firstDesc + ">" + name;
        this.result.OptionType = optiontype;
      }

      this.$refs.sysform.clearValidate();

      //清除下一个select值(分类)
      this.result.CategoryValue = "";
      this.result.CategoryID = "";
      this.result.SubCategoryID = "";

      //分类
      if (optiontype == 4) {
        this.loadCateGory(val);
      }
      //详情
      if (optiontype == 6) {
        let { drawList } = this;
        //清除下一个select值(详情)
        this.result.RefID = "";
        this.result.RefName = "";

        this.detailName = name;
        this.detailType = val;

        //抽奖的都公用一个组件
        if (drawList.includes(+val)) {
          this.currentComponent = "detaildraw";
        } else {
          this.currentComponent = `detail${val}`;
        }
      }
    },
    optionCategoryHandle(val) {
      let { cateGoryData, firstDesc, secDesc } = this;
      const option = cateGoryData.filter(item => {
          let value = val.includes("-") ? `${item.ParentID}-${item.ID}` : item.ID;
          return value == val;
        }),
        optionitem = option[0],
        level = optionitem?.Level,
        name = optionitem?.Name;

      //各个分类切换，需要清空，
      this.result.CategoryID = "";
      this.result.SubCategoryID = "";

      if (level == 1) {
        this.result.CategoryID = optionitem?.ID;
        this.result.OptionType = 4; //一级分类
      } else {
        this.result.CategoryID = optionitem?.ParentID;
        this.result.SubCategoryID = optionitem?.ID;
        this.result.OptionType = 5; //二级分类
      }
      this.result.ResDesc = `${firstDesc}>${secDesc}>${name}`;
    },
    optionDetailHandle() {
      this.isShowDetailDialog = true;
    },
    loadCateGory(mSysfunction, initValue) {
      let { mallID } = this;
      getCategory({ mallID, mSysfunction }).then(res => {
        let data = res?.d || [];
        let cateGoryData = sortCateGory(data);
        this.cateGoryData = cateGoryData;

        this.result.CategoryValue = initValue;
      });
    },
    getSelectData() {
      let { mallID: mallId } = this;
      getSelect({ mallId }).then(res => {
        let data = res?.d || [];
        this.selectData = data;
        this.drawList = sortDraw(data);
        this.initData();
      });
    },
    initData() {
      let { selectData, sysRes, drawList } = this;

      if (!sysRes) {
        return;
      }
      let { OptionLevel1 = "", OptionLevel2 = "", CategoryID = "", SubCategoryID = "" } = sysRes;

      if (OptionLevel1) {
        let data = selectData.filter(item => {
          return item.MSysfunction == OptionLevel1;
        });
        this.OptionType1 = data[0].OptionType;

        this.secData = data;
      }

      if (OptionLevel2) {
        let { secData } = this;
        let secdata = secData[0].ChildrenList,
          filterdata = secdata.filter(item => {
            return item.MSysfunction == OptionLevel2;
          }),
          optiontype = filterdata[0].OptionType;

        this.OptionType2 = optiontype;

        //分类
        if (optiontype == 4) {
          let initValue = SubCategoryID ? `${CategoryID}-${SubCategoryID}` : `${CategoryID}`;
          this.loadCateGory(OptionLevel2, initValue);
        }
        //详情
        if (optiontype == 6) {
          this.detailName = filterdata[0].Name;
          this.detailType = OptionLevel2;

          if (drawList.includes(+OptionLevel2)) {
            this.currentComponent = "detaildraw";
          } else {
            this.currentComponent = `detail${OptionLevel2}`;
          }
        }
      }

      this.result = { ...this.result, ...this.sysRes };
    },
    customUrlHandle() {
      this.result.ResDesc = this.result.Url;
      this.result.OptionType = 0;
    },
    appidInputHandle() {
      this.result.ResDesc = "小程序跳转";
    },
    selectDetailHandle(value, type) {
      let { firstDesc, secDesc } = this;
      let { ID, Name, ProductID, ProductName } = value;
      this.detailData = [value];

      switch (type) {
        case 184:
          this.result.RefID = ProductID;
          this.result.RefName = ProductName;
          this.result.ResDesc = `${firstDesc}>${secDesc}>${ProductName}`;

          break;
        default:
          this.result.RefID = ID;
          this.result.RefName = Name;
          this.result.ResDesc = `${firstDesc}>${secDesc}>${Name}`;
      }
      this.result.OptionType = 6;

      this.closeDialog();
    },
    closeDialog() {
      this.isShowDetailDialog = false;
    },
    getData() {
      return this.result;
    },
    getRefForm() {
      return this.$refs.sysform;
    }
  }
};
</script>
<style scoped lang="scss">
::v-deep.result-form {
  .s-item {
    .el-form-item__content {
      margin-left: 0px !important;
    }
  }
  .s-oneitem {
    display: inline-block;
  }
}
.select-c-title {
  font-weight: bold;
}
.select-c-context {
  padding-left: 28px;
}
</style>