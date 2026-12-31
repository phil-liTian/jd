<template>
  <div class="system-context">
    <el-form
      ref="sysform"
      label-width="170px"
      size="large"
      class="result-form"
      :class="{
        'result-inlineform': isInline,
        'result-selectform': isSelect,
        'result-radioform': !isSelect,
        'result-offset': isSelect,
      }"
      :hide-required-asterisk="true"
      :rules="rules"
      :model="result"
    >
      <div class="el-item">
        <el-form-item prop="CmsType" class="s-item" v-if="isSelect">
          <el-select
            v-model="result.CmsType"
            @change="typeHandle"
            placeholder="请选择"
            class="wd-300"
          >
            <template v-for="item in sysOption">
              <el-option
                v-if="item.show"
                :key="item.value"
                :label="item.text"
                :value="item.value"
              >
              </el-option>
            </template>
          </el-select>
        </el-form-item>
        <el-form-item prop="CmsType" class="s-item" v-else>
          <el-radio-group v-model="result.CmsType" @change="typeHandle">
            <template v-for="item in sysOption">
              <el-radio
                :label="item.value"
                v-if="item.show"
                :key="item.value"
                >{{ item.text }}</el-radio
              >
            </template>
          </el-radio-group>
        </el-form-item>
      </div>
      <div class="el-item" v-if="result.CmsType == 1">
        <el-form-item prop="OptionLevel1" class="s-item s-oneitem mg-r-10">
          <!-- 一级 -->
          <el-select
            ref="optionlevel1"
            v-model="result.OptionLevel1"
            filterable
            clearable
            placeholder="请选择"
            class="wd-300"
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
        <el-form-item
          prop="OptionLevel2"
          class="mg-r-10 s-item s-oneitem"
          v-if="OptionType1 == 1"
        >
          <!-- 二级 -->
          <el-select
            v-model="result.OptionLevel2"
            filterable
            clearable
            placeholder="请选择"
            class="wd-300"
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
        <el-form-item
          prop="CategoryValue"
          class="mg-r-10 s-item s-oneitem"
          v-if="OptionType2 == 4"
        >
          <!-- 分类 -->
          <el-select
            v-model="result.CategoryValue"
            filterable
            clearable
            placeholder="请选择"
            class="wd-300"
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
        <el-form-item
          prop="RefName"
          class="mg-r-10 s-item s-oneitem"
          v-if="OptionType2 == 6"
        >
          <!-- 详情 -->
          <el-input
            placeholder="请选择"
            :suffix-icon="ArrowDown"
            v-model="result.RefName"
            @click="optionDetailHandle"
            class="wd-300"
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
      <div class="el-item el-selfitem" v-if="result.CmsType == 2">
        <el-form-item prop="Url" class="s-item">
          <el-input
            clearable
            v-model="result.Url"
            placeholder="请输入自定义链接"
            @input="customUrlHandle"
            class="wd-300"
          ></el-input>
        </el-form-item>
      </div>
      <div class="el-item el-thirditem" v-if="result.CmsType == 3">
        <el-form-item prop="Miniprogram.AppID" label="第三方小程序appid">
          <el-input
            clearable
            v-model="result.Miniprogram.AppID"
            placeholder="请输入第三方小程序appid"
            @input="appidInputHandle"
            class="wd-300"
          ></el-input>
        </el-form-item>
      </div>
      <div class="el-item el-thirditem" v-if="result.CmsType == 3">
        <el-form-item prop="Miniprogram.Path" label="第三方小程序页面路径">
          <el-input
            clearable
            class="wd-300"
            v-model="result.Miniprogram.Path"
            placeholder="请输入第三方小程序页面路径"
          ></el-input>
        </el-form-item>
      </div>
      <div class="el-item el-thirditem" v-if="result.CmsType == 3">
        <el-form-item prop="Miniprogram.ExtraData" label="备用页面地址">
          <el-input
            clearable
            class="wd-300"
            v-model="result.Miniprogram.ExtraData"
            placeholder="请输入备用页面地址"
          ></el-input>
        </el-form-item>
      </div>
    </el-form>
    <el-dialog
      :title="detailName"
      v-model="isShowDetailDialog"
      class="sys-detail-dialog"
      width="1100px"
      append-to-body
    >
      <component
        :is="currentComponent"
        @selectDetailHandle="selectDetailHandle"
        :iscross="iscross"
        :mallId="mallID"
        :detailType="detailType"
        :key="detailType"
      ></component>
      <template #footer>
        <div slot="footer" class="dialog-footer">
          <el-button size="medium" @click="isShowDetailDialog = false"
            >关闭</el-button
          >
          <!-- <el-button type="primary" size="medium" @click="editUserHandle">确 定</el-button> -->
        </div>
      </template>
    </el-dialog>
  </div>
</template>
<script>
import { ArrowDown } from '@element-plus/icons-vue'

const Miniprogram = { AppID: "", Path: "", ExtraData: "" };
const resResult = {
  ID: 0,
  CmsType: 1,
  Url: "",
  Miniprogram: { AppID: "", Path: "", ExtraData: "" },
  JsEvent: null,
  OptionType: "",
  OptionLevel1: "",
  OptionLevel2: "",
  CategoryID: "",
  SubCategoryID: "",
  RefID: "",
  RefName: "",
  CategoryValue: "",
  ResDesc: "",
};
import { getCategory, getSelect } from "./api";
import { sortCateGory, sortDraw } from "./utils";
import { validateUrl } from "./utils/validate";

import * as DetailComponent from "./detail";

import "./styles/sys.scss";

export default {
  components: {
    ...DetailComponent,
  },
  props: {
    iscross: {
      type: Boolean,
      default: false,
    },
    //是下拉框
    isSelect: {
      type: Boolean,
      default: true,
    },
    isPianYi: {
      type: Boolean,
      default: false,
    },
    isInline: {
      type: Boolean,
      default: false,
    },
    mallID: {
      type: [Number, String],
      default: 0,
    },
    sysOption: {
      type: Array,
      default: () => [
        { value: 0, text: "无", show: true },
        { value: 1, text: "系统功能", show: true },
        { value: 2, text: "自定义链接", show: true },
        { value: 3, text: "小程序跳转", show: true },
      ],
    },
    isEdit: {
      type: Boolean,
      default: false,
    },
    sysRes: {
      type: Object,
      default: () => {},
    },
    sysFuncId: {
      type: [Number, String],
      default: "",
    },
    tip: {
      type: String,
      default: "请选择打开内容选项",
    },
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
      gamesList: [], //互动游戏
      result: {
        ID: 0,
        CmsType: "",
        Url: "",
        Miniprogram: { AppID: "", Path: "", ExtraData: "" },
        JsEvent: null,
        OptionType: "",
        OptionLevel1: "",
        OptionLevel2: "",
        CategoryID: "",
        SubCategoryID: "",
        RefID: "",
        RefName: "",
        CategoryValue: "",
        ResDesc: "",
      },
      rules: {
        CmsType: [
          {
            required: true,
            message: this.tip,
            trigger: "blur",
          },
        ],
        OptionLevel1: [
          {
            required: true,
            message: "请选择",
            trigger: "change",
          },
        ],
        OptionLevel2: [
          {
            required: true,
            message: "请选择",
            trigger: "change",
          },
        ],
        CategoryValue: [
          {
            required: true,
            message: "请选择",
            trigger: "change",
          },
        ],
        RefID: [
          {
            required: true,
            message: "请选择",
            trigger: "change",
          },
        ],
        RefName: [
          {
            required: true,
            message: "请选择",
            trigger: "change",
          },
        ],
        Url: [
          {
            validator: validateUrl,
            required: true,
            trigger: "blur",
          },
        ],
        "Miniprogram.AppID": [
          {
            required: true,
            message: "请输入第三方小程序appid",
            trigger: "blur",
          },
        ],
        "Miniprogram.Path": [
          {
            required: true,
            message: "请输入第三方小程序页面路径",
            trigger: "blur",
          },
        ],
      },
    };
  },
  created() {
    this.getSelectData();
  },
  mounted() {},
  watch: {
    sysRes(val) {
      if (!val || !Object.keys(val).length) {
        val = resResult;
      }

      if (val && !val.Miniprogram) {
        val.Miniprogram = Miniprogram;
      }

      this.result = val.CategoryValue
        ? { ...val }
        : { ...val, CategoryValue: "" };
      this.getSelectData();
    },
    isEdit(val) {
      if (!val) {
        this.result = resResult;
      }
    },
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
      this.$emit("typeHandle", this.result.CmsType);
    },
    optionLevel1Handle(val) {
      let { selectData } = this;
      let option = selectData.filter((item) => {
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

      this.secData = selectData.filter((item) => {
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

      const option = data.filter((item) => {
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
        let { drawList, gamesList } = this;
        //清除下一个select值(详情)
        this.result.RefID = "";
        this.result.RefName = "";

        this.detailName = name;
        this.detailType = val;

        //抽奖的都公用一个组件
        if (drawList.includes(+val)) {
          this.currentComponent = "detaildraw";
        } else if (gamesList.includes(+val)) {
          this.currentComponent = "detailgames";
        } else {
          this.currentComponent = `detail${val}`;
        }
      }
      //点击二级回调
      this.$emit('getResDesc', firstDesc + ">" + name)
    },
    optionCategoryHandle(val) {
      let { cateGoryData, firstDesc, secDesc } = this;
      const option = cateGoryData.filter((item) => {
          let value = val.includes("-")
            ? `${item.ParentID}-${item.ID}`
            : item.ID;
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
        this.result.CategoryValue = optionitem?.ID;
        this.result.OptionType = 4; //一级分类
      } else {
        this.result.CategoryID = optionitem?.ParentID;
        this.result.CategoryValue = optionitem?.ParentID;
        this.result.SubCategoryID = optionitem?.ID;
        this.result.OptionType = 5; //二级分类
      }
      this.result.ResDesc = `${firstDesc}>${secDesc}>${name}`;
    },
    optionDetailHandle() {
      this.isShowDetailDialog = true;
    },
    loadCateGory(mSysfunction, initValue) {
      let { mallID, iscross } = this;
      this.result.CategoryValue = initValue;
      getCategory({ mallID, mSysfunction, iscross }).then((res) => {
        let data = res?.d || [];
        let cateGoryData = sortCateGory(data);
        this.cateGoryData = cateGoryData;
        //初始化optiontype=4得ResDesc值
        initValue && this.optionCategoryHandle(initValue);
        //this.result.CategoryValue = initValue;
      });
    },
    getSelectData() {
      let { mallID: mallId, iscross } = this;
      getSelect({ mallId, iscross }).then((res) => {
        let data = res?.d || [];
        this.selectData = data;
        this.drawList = sortDraw(data);
        this.gamesList = this.getGamesSysfunc(data);
        this.initData();
      });
    },
    getGamesSysfunc(data) {
      const item = data.find(f => f.MSysfunction === 260);
      if (!item?.ChildrenList?.length) return [];
      return item.ChildrenList.map(m => m.MSysfunction);
    },
    initResDesc() {},
    initData() {
      let { selectData, sysRes, drawList, sysFuncId, gamesList } = this;

      if (sysFuncId == -1) {
        this.result = { ...this.result, CmsType: -1 };
        return;
      }

      if (!sysRes) {
        return;
      }
      let {
        OptionLevel1 = "",
        OptionLevel2 = "",
        CategoryID = "",
        SubCategoryID = "",
        OptionLevel1Name,
        OptionLevel2Name,
        OptionTypeName,
        RefName,
        CmsType,
        Url,
      } = sysRes;

      if (OptionLevel1) {
        let data = selectData.filter((item) => {
          return item.MSysfunction == OptionLevel1;
        });
        this.OptionType1 = data[0]?.OptionType;
        this.firstDesc = OptionLevel1Name;
        this.secData = data;
      }

      if (OptionLevel2) {
        let { secData } = this;
        let secdata = secData[0].ChildrenList,
          filterdata = secdata.filter((item) => {
            return item.MSysfunction == OptionLevel2;
          }),
          optiontype = filterdata[0].OptionType;

        this.OptionType2 = optiontype;
        this.secDesc = OptionLevel2Name;

        if ([2, 3].includes(optiontype)) {
          this.result.ResDesc = OptionLevel1Name + ">" + OptionLevel2Name;
        }

        if (CmsType == 2) {
          this.result.ResDesc = '自定义地址';
        }

        if (CmsType == 3) {
          this.result.ResDesc = "小程序跳转";
        }

        //分类
        if (optiontype == 4) {
          let initValue = SubCategoryID
            ? `${CategoryID}-${SubCategoryID}`
            : `${CategoryID}`;
          this.result.ResDesc = `${OptionLevel1Name}>${OptionLevel2Name}>${OptionTypeName}`;
          this.loadCateGory(OptionLevel2, initValue);
        }
        //详情
        if (optiontype == 6) {
          this.detailName = filterdata[0].Name;
          this.detailType = OptionLevel2;
          this.result.ResDesc = `${OptionLevel1Name}>${OptionLevel2Name}>${RefName}`;
          if (drawList.includes(+OptionLevel2)) {
            this.currentComponent = "detaildraw";
          } else if (gamesList.includes(+OptionLevel2)) {
            this.currentComponent = "detailgames";
          } else {
            this.currentComponent = `detail${OptionLevel2}`;
          }
        }
      }

      this.result = { ...this.result, ...this.sysRes };
    },
    customUrlHandle() {
      this.result.ResDesc = '自定义地址';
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
        case 231:
          this.result.RefID = value.id;
          this.result.RefName = value.name;
          this.result.ResDesc = `${firstDesc}>${secDesc}>${value.name}`;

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
    manualHandle(res) {
      let { result } = this;
      let data = { ...result, ...res };
      this.result = _.cloneDeep(data);
      this.$refs.sysform.clearValidate();
    },
    getData() {
      return this.result;
    },
    getRefForm() {
      return this.$refs.sysform;
    },
  },
};
</script>
<style scoped lang="scss">
:deep(.result-form) {
  .s-item {
    .el-form-item__content {
      margin-left: 0px !important;
    }
  }
  .s-oneitem {
    display: inline-block;
  }
}

:deep(.result-form) {
  .el-thirditem {
    &:nth-child(2) {
      //padding-top: 10px;
    }
  }
}
:deep(.result-radioform) {
  .s-oneitem {
    margin-top: 5px;
  }
  .el-selfitem {
    margin-top: 5px;
  }
  .el-thirditem {
    margin-bottom: 20px;
    &:nth-child(2) {
      margin-top: 5px;
    }
    &:last-child {
      margin-bottom: 0px;
    }
  }
}
:deep(.result-selectform) {
  .s-oneitem {
    margin-top: 22px;
  }
  .el-selfitem {
    margin-top: 22px;
  }
  .el-thirditem {
    margin-bottom: 22px;
    &:nth-child(2) {
      margin-top: 22px;
    }
    &:last-child {
      margin-bottom: 0px;
    }
  }
}
:deep(.result-offset) {
  .el-thirditem {
    margin-left: -170px;
  }
}

:deep(.result-inlineform) {
  display: flex;
  .el-item {
    margin-right: 10px;
  }
  .el-select {
    width: 300px;
  }
  .el-thirditem {
    margin-right: 0px;
    &:nth-child(2) {
      padding-top: 0px;
    }
  }
}
.select-c-title {
  font-weight: bold;
}
.select-c-context {
  padding-left: 28px;
}
</style>