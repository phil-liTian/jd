<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <el-steps :active="stepActive" finish-status="success" simple style="margin-top: 20px">
        <el-step title="产品基础信息" icon="el-icon-edit"></el-step>
        <el-step title="产品售卖信息" icon="el-icon-edit"></el-step>
        <el-step title="完成" icon="el-icon-success"></el-step>
      </el-steps>
      <div class="mg-con-box">
        <el-form ref="formProduct" :model="formData" :rules="formRules" label-width="230px" size="large">
          <div class="mg-edit-box wd-1000" v-show="stepActive == 0">
            <el-form-item prop="prodName" label="产品名称">
              <el-input v-model="formData.prodName" class="wd-400" clearable maxlength="30"></el-input>
            </el-form-item>
            <el-form-item prop="prodCode" label="产品编号">
              <el-input v-model="formData.prodCode" class="wd-400" clearable maxlength="30"></el-input>
            </el-form-item>
            <el-form-item prop="prodLabel" label="产品类型">
              <el-select v-model="formData.prodLabel" class="wd-400" placeholder="请选择" @change="changeLable">
                <el-option :value="1" label="项目层产品"></el-option>
                <el-option :value="2" label="集团层产品"></el-option>
                <el-option :value="3" label="BI项目组产品"></el-option>
              </el-select>
            </el-form-item>
            <el-form-item prop="prodType" label="产品属性">
              <el-select v-model="formData.prodType" class="wd-400" clearable placeholder="请选择">
                <el-option :value="1" label="系统"></el-option>
                <el-option :value="2" label="应用"></el-option>
              </el-select>
            </el-form-item>
            <el-form-item prop="belongId" label="所属系统" v-show="formData.prodType == 2">
              <el-select v-model="formData.belongId" class="wd-400" clearable filterable>
                <el-option v-for="item in productSysList" :key="item.id" :value="item.id" value-key="id" :label="'[' + item.id + ']' + item.prodName"></el-option>
              </el-select>
            </el-form-item>
            <el-form-item prop="developerId" label="开发者">
              <el-select v-model="formData.developerId" class="wd-400" placeholder="请选择">
                <el-option :value="1" label="猫酷"></el-option>
                <el-option :value="2" label="第三方"></el-option>
              </el-select>
            </el-form-item>
            <el-form-item prop="backUrl" label="后台管理页URL">
              <el-input v-model="formData.backUrl" class="wd-400" clearable maxlength="100"></el-input>
              <el-popover placement="top-start" width="200" trigger="hover" content="url中涉及客户身份字段需用模板标识（如营销中心现有{mallid}）">
                <i slot="reference" class="el-icon-question mg-l-10"></i>
              </el-popover>
            </el-form-item>
            <el-form-item prop="relationIds" label="产品依赖关系">
              <el-select v-model="formData.relationIds" class="wd-400" clearable filterable multiple :multiple-limit="10">
                <el-option v-for="item in productBriList" :key="item.id" :value="item.id" value-key="id" :label="'[' + item.id + ']' + item.prodName"></el-option>
              </el-select>
            </el-form-item>
            <el-form-item prop="docUrl" label="产品使用说明文档URL">
              <el-input v-model="formData.docUrl" class="wd-400" clearable></el-input>
            </el-form-item>

            <el-form-item>
              <el-button type="primary" @click="setStep(1)">下一步</el-button>
            </el-form-item>
          </div>

          <div class="mg-edit-box wd-1000" v-show="stepActive == 1">
            <el-form-item label="显示图片" prop="photoUrl">
              <el-upload action="#" :show-file-list="false" class="avatar-uploader" :http-request="handleAvatarSuccess">
                <img v-if="formData.photoUrl" :src="formData.img" class="avatar" alt width="100%" />
                <img v-else src="@/assets/defaultprod.png" class="avatar" alt width="100%" />
                <div slot="tip" class="el-upload__tip">只能上传jpg/png文件，300x300</div>
              </el-upload>
              <span v-if="formData.photoUrl" @click="handleRemove">
                <i class="el-icon-delete"></i>
              </span>
            </el-form-item>
            <el-form-item label="定价模式" prop="pricingModel">
              <el-radio-group v-model="formData.pricingModel" :disabled="isQuantityPricing">
                <el-radio :label="1">时长定价</el-radio>
                <el-radio :label="2">用量定价</el-radio>
                <el-radio :label="3">人天定价</el-radio>
                <el-radio :label="4">按单定价</el-radio>
              </el-radio-group>
            </el-form-item>
            <el-form-item v-if="formData.pricingModel && formData.pricingModel != 2" class="price-mar">
              <el-col :span="4">
                <el-form-item prop="pricingModelType" v-if="formData.pricingModel == 1">
                  <el-select v-model="formData.pricingModelType" class="wd-100" size="small" clearable placeholder="请选择">
                    <el-option :value="1" label="每日"></el-option>
                    <el-option :value="2" label="每月"></el-option>
                    <el-option :value="3" label="每年"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="4">
                <el-form-item prop="pricingAmount">
                  <el-input class="wd-100" size="small" v-model="formData.pricingAmount" />
                </el-form-item>
              </el-col>
              <el-col :span="4">
                <span>元</span>
              </el-col>
            </el-form-item>
            <el-form-item prop="autoSplitPricing" label="是否纳入自动拆价" v-if="formData.pricingModel != 2">
              <el-select v-model="formData.autoSplitPricing" class="wd-400" clearable placeholder="请选择">
                <el-option :value="1" label="是"></el-option>
                <el-option :value="0" label="否"></el-option>
              </el-select>
            </el-form-item>
            <el-form-item prop="isProbation" label="是否支持试用">
              <el-select v-model="formData.isProbation" class="wd-400" clearable placeholder="请选择">
                <el-option :value="1" label="是"></el-option>
                <el-option :value="0" label="否"></el-option>
              </el-select>
            </el-form-item>
            <el-form-item prop="isDonate" label="是否支持赠送" v-if="formData.pricingModel == 2">
              <el-select v-model="formData.isDonate" class="wd-400" clearable placeholder="请选择">
                <el-option :value="1" label="是"></el-option>
                <el-option :value="0" label="否"></el-option>
              </el-select>
            </el-form-item>
            <el-form-item prop="prodWeight" label="产品抵扣权重" v-if="formData.pricingModel == 2">
              <el-input type="number" v-model="formData.prodWeight" class="wd-400" clearable min="0"></el-input>
            </el-form-item>
            <el-form-item label="产品抵扣系数来源" prop="prodDeductSource" v-if="formData.pricingModel == 2">
              <el-radio-group v-model="formData.prodDeductSource">
                <el-radio :label="1">业务自定义</el-radio>
                <el-radio :label="2">跟随销控配置</el-radio>
              </el-radio-group>
            </el-form-item>
            <el-form-item label="产品子项管理" prop="pmsProductItemDTOList" v-if="formData.pricingModel == 2">
              <el-button type="primary" plain @click="handleAddProduct">新增</el-button>
            </el-form-item>
            <template v-if="formData.pmsProductItemDTOList&&formData.pmsProductItemDTOList.length&&formData.pricingModel == 2">
              <el-form-item label="">
                <div class="table_lay">
                  <el-table :data="formData.pmsProductItemDTOList">
                    <el-table-column prop="id" width="120" label="产品子项ID" />
                    <el-table-column prop="prodItemName" width="250" label="产品子项名称" />
                    <el-table-column prop="invokeCharge" width="140" label="单次调用抵扣系数" />
                    <el-table-column label="编辑" width="120" fixed="right">
                      <template #default="scope">
                        <el-button type="text" size="small" @click="productEdit(scope.$index)">调整</el-button>
                        <el-button type="text" size="small" @click="getHistoryListData(scope.row.prodId, scope.row.id)" v-if="scope.row.prodId&&scope.row.id">调整记录</el-button>
                        <el-button type="text" size="small" @click="productDel(scope.$index)" v-if="scope.row.prodStatus===0||!scope.row.id">删除</el-button>
                      </template>
                    </el-table-column>
                  </el-table>
                </div>
              </el-form-item>
            </template>
            <el-form-item prop="probationDays" label="可试用时长" v-show="formData.isProbation == 1" v-if="formData.pricingModel != 2">
              <el-input type="number" v-model="formData.probationDays" class="wd-400" clearable min="0"></el-input>天
            </el-form-item>
            <el-form-item prop="customMade" label="是否支持填写定制备注" v-if="formData.pricingModel != 2">
              <el-switch v-model="formData.customMade" :active-value="1" :inactive-value="0">
              </el-switch>
            </el-form-item>
            <el-form-item prop="categoryId" label="产品分类">
              <el-select v-model="formData.categoryId" class="wd-400" clearable filterable>
                <el-option v-for="item in categoryList" :key="item.id" :value="item.id" value-key="id" :label="'[' + item.id + ']' + item.catName" :class="item.Level == 1 ? 'select-c-title' : 'select-c-context'"></el-option>
              </el-select>
            </el-form-item>
            <el-form-item prop="ranks" label="权重">
              <el-input type="number" v-model="formData.ranks" class="wd-400" min="0"></el-input>
            </el-form-item>
            <el-form-item prop="experienceType" label="体验方式">
              <el-select v-model="formData.experienceType" class="wd-400" clearable placeholder="请选择" @change="experienceTypeChange">
                <el-option :value="0" label="无"></el-option>
                <el-option :value="1" label="H5"></el-option>
                <el-option :value="2" label="小程序"></el-option>
              </el-select>
            </el-form-item>
            <el-form-item prop="appType" label="小程序类型" v-show="formData.experienceType == 2">
              <el-radio-group v-model="formData.appType">
                <el-radio :label="1" v-model="formData.appType">猫酷小程序</el-radio>
                <el-radio :label="2" v-model="formData.appType">第三方小程序</el-radio>
              </el-radio-group>
            </el-form-item>
            <el-form-item prop="appId" label="小程序原始账号ID" v-show="formData.experienceType == 2">
              <el-input v-model="formData.appId" class="wd-400" clearable></el-input>
            </el-form-item>
            <el-form-item prop="appUrl" v-show="formData.experienceType != 0">
              <span slot="label">{{ this.appUrlLabel }}</span>
              <el-input v-model="formData.appUrl" class="wd-400" clearable></el-input>
            </el-form-item>
            <el-form-item prop="summary" label="产品简介">
              <el-input type="textarea" v-model="formData.summary" class="wd-600"></el-input>
            </el-form-item>
            <el-form-item prop="description" label="产品使用说明">
              <div class="edit-zindexout">
                <Editor v-model="formData.description" class="ht-350 wd-800" refN1="c" />
              </div>
            </el-form-item>

            <el-form-item>
              <el-button type="primary" @click="setStep(0)">上一步</el-button>
              <el-button type="primary" @click="save()">保存</el-button>
            </el-form-item>
          </div>

          <div class="mg-edit-box" v-show="stepActive == 3" style="text-align: center">
            <Over text="已完成录入" />
            <div class="mg-t-30">
              <el-button v-if="formData.prodStatus == 0" type="primary" @click="enableProductConfirm()">启用产品</el-button>
              <el-button type="primary" @click="$router.go(-1)">返回</el-button>
            </div>
          </div>
        </el-form>
      </div>
    </div>
    <el-dialog title="调整记录" :visible="dialogHistoryVisible" width="60%" @close="dialogHistoryVisible = false">
      <el-table :data="historyTable.pageData">
        <el-table-column type="index" label="编号" width="120" />
        <el-table-column prop="createTime" label="调整时间" width="180" />
        <el-table-column prop="creater" label="操作人" width="220" />
        <el-table-column prop="invokeChargeBefore" label="修改前抵扣系数" width="150" />
        <el-table-column prop="invokeChargeAfter" label="修改后抵扣系数" width="150" />
        <el-table-column prop="prodItemNameBefore" label="修改前名称" width="150" />
        <el-table-column prop="prodItemNameAfter" label="修改后名称" width="150" />
      </el-table>
      <template #footer>
        <span class="dialog-footer">
          <el-button @click="dialogHistoryVisible = false">取消</el-button>
          <el-button type="primary" @click="dialogHistoryVisible = false">确定</el-button>
        </span>
      </template>
    </el-dialog>
    <el-dialog :visible="productDialogVisible" :title="!productFormData.isEdit ? '新增产品子项' : '编辑产品子项'" width="25%">
      <el-form ref="productRef" :model="productFormData" :rules="productFormRules">
        <el-form-item label="产品子项名称">
          <el-input v-model="productFormData.prodItemName" placeholder="填写名称" clearable maxlength="20" show-word-limit></el-input>
        </el-form-item>
        <el-form-item label="单次调用抵扣系数">
          <el-input-number v-model="productFormData.invokeCharge" placeholder="填写抵扣系数" :min="1" clearable :controls="false"></el-input-number>
        </el-form-item>
        <el-form-item label="" v-if="productFormData.isEdit">
          <el-text class="red-text">产品售卖信息点击保存后将正式生效</el-text>
        </el-form-item>
      </el-form>
      <template #footer>
        <span class="dialog-footer">
          <el-button @click="productDialogVisible = false">取消</el-button>
          <el-button type="primary" @click="saveProduct">保存</el-button>
        </span>
      </template>
    </el-dialog>
  </div>
</template>

<script>
import imgup from "@/components/ImgUp";
import Editor from "@/components/Editor";
import Over from "@/components/Over";
import { formatImgUrl, uploadSuccess, parseFilePath } from "@/utils";
import { getCategoryList } from "@/api/prodcategory";
import {
  getProduct,
  getProductBriList,
  getProductSimList,
  addProduct,
  updateProduct,
  updateEnable,
  getProductItemLog
} from "@/api/product";
export default {
  components: { System, Editor, imgup, Over },
  data() {
    let checkForH5 = (rule, value, callback) => {
      if (!value && this.formData.experienceType != 0) {
        callback(new Error("请输入体验URL"));
      }
      callback();
    };
    let checkForApp = (rule, value, callback) => {
      if (!value && this.formData.experienceType == 2) {
        callback(new Error("请输入原账号ID"));
      }
      callback();
    };
    let checkForBelongId = (rule, value, callback) => {
      if (!value && this.formData.prodType == 2) {
        callback(new Error("请选择所属系统"));
      }
      callback();
    };
    let checkForProbationDays = (rule, value, callback) => {
      if (this.formData.isProbation == 1) {
        if (!value) {
          callback(new Error("请输入试用天数"));
        }
        if (value < 0) {
          callback(new Error("不能输入负数"));
        }
        const r = /^\+?[0-9][0-9]*$/;
        if (!r.test(value)) {
          return callback(new Error("请输入整数"));
        }
      }
      callback();
    };

    return {
      formData: {
        id: 0,
        img: "",
        photoUrl: "",
        appType: 1,
        ranks: 0,
        probationDays: 0,
        belongId: null,
        relationIds: [],
        pricingModel: "",
        pricingModelType: "",
        pricingAmount: "",
        autoSplitPricing: "",
        isDonate: "",
        isProbation: "",
        prodName: "",
        pmsProductItemDTOList: [],
        pmsProductItemDTOListDel: [], //删除的产品子项集合
        prodWeight: 0,
        prodDeductSource: ""
      },
      historyTable: {
        pageIndex: 1,
        pageSize: 10,
        total: 0,
        pageData: []
      },
      productFormData: {
        prodItemName: "",
        invokeCharge: "",
        isEdit: false,
        index: 0
      },
      productFormRules: {
        prodItemName: [{ required: true, message: "请输入产品子项名称", trigger: "blur" }],
        invokeCharge: [{ required: true, message: "请输入抵扣次数", trigger: "blur" }]
      },
      productDialogVisible: false,
      dialogHistoryVisible: false,
      formRules: {
        prodName: [
          { required: true, message: "请入输产品名称", trigger: "blur" },
          { max: 20, message: "产品名称不能超过20个字符", trigger: "blur" }
        ],
        prodCode: [{ required: true, message: "请输产品编号", trigger: "blur" }],
        prodType: [{ required: true, message: "请选择产品属性", trigger: "blur" }],
        belongId: [{ required: true, message: "", trigger: "blur", validator: checkForBelongId }],
        prodLabel: [{ required: true, message: "请选择产品标签", trigger: "blur" }],
        developerId: [{ required: true, message: "请选择开发者", trigger: "blur" }],
        backUrl: [
          {
            pattern:
              /^(https?:\/\/)([0-9a-z.]+)(:[0-9]+)?([/0-9a-z.]+)?(\?[0-9a-z&=]+)?(#[0-9-a-z]+)?/i,
            message: "请输入正确的URL"
          }
        ],
        docUrl: [
          {
            pattern:
              /^(https?:\/\/)([0-9a-z.]+)(:[0-9]+)?([/0-9a-z.]+)?(\?[0-9a-z&=]+)?(#[0-9-a-z]+)?/i,
            message: "请输入正确的URL"
          }
        ],
        isProbation: [{ required: true, message: "请选择是否支持试用", trigger: "blur" }],
        isDonate: [{ required: true, message: "请选择是否支持赠送", trigger: "blur" }],
        prodWeight: [{ required: true, message: "请输入产品抵扣权重", trigger: "blur" }],
        prodDeductSource: [{ required: true, message: "请选择产品抵扣系数来源", trigger: "blur" }],
        pmsProductItemDTOList: [{ required: true, message: "请添加产品子项", trigger: "blur" }],
        customMade: [{ required: true, trigger: "blur" }],
        probationDays: [{ message: "", trigger: "blur", validator: checkForProbationDays }],
        categoryId: [{ required: true, message: "请选择产品分类", trigger: "blur" }],
        ranks: [{ required: true, message: "请输入权重", trigger: "blur" }],
        experienceType: [{ required: true, message: "请选择体验方式", trigger: "blur" }],
        appId: [{ required: true, message: "", trigger: "blur", validator: checkForApp }],
        appUrl: [
          { required: true, message: "", trigger: "blur", validator: checkForH5 },
          {
            pattern:
              /^(https?:\/\/)([0-9a-z.]+)(:[0-9]+)?([/0-9a-z.]+)?(\?[0-9a-z&=]+)?(#[0-9-a-z]+)?/i,
            message: "请输入正确的URL"
          }
        ],
        summary: [
          { required: true, message: "产品简介", trigger: "blur" },
          { max: 50, message: "产品简介不能超过50个字符", trigger: "blur" }
        ],
        description: [
          { required: true, message: "请输入产品介绍说明", trigger: "blur" },
          { max: 2000, message: "产品介绍说明不能超过2000个字符", trigger: "blur" }
        ],
        autoSplitPricing: [{ required: true, message: "请选择是否纳入自动拆价", trigger: "blur" }],
        pricingModel: [{ required: true, message: "请选择定价模式", trigger: "blur" }],
        pricingModelType: [{ required: true, message: "请选择时长定价模式", trigger: "blur" }],
        pricingAmount: [{ required: true, message: "请输入定价金额", trigger: "blur" }]
      },
      categoryList: [],
      productBriList: [],
      productSysList: [],
      stepActive: 0,
      appUrlLabel: "小程序页面路径",
      appDisplay: 0,
      isQuantityPricing: false //编辑时,初始状态是否是用量定价
    };
  },
  created() {},
  mounted() {
    const { id } = this.$route.query;
    if (id > 0) {
      this.formData.id = id;
      this.getProduct();
    }
    this.getCategoryList();
    this.getProductList();
  },
  methods: {
    async getProduct() {
      let params = { id: this.formData.id };
      let res = await getProduct(params);
      this.formData = res.d.data || {};
      this.formData.pmsProductItemDTOListDel = [];
      this.formData.pmsProductItemDTOList = this.formData.pmsProductItemDTOList
        ? this.formData.pmsProductItemDTOList
        : [];
      if (res.d.data.categorySecondId) {
        this.formData.categoryId = res.d.data.categorySecondId;
      }
      this.formData.pricingModel = res.d.data.pricingModel == 0 ? "" : this.formData.pricingModel;
      this.formData.pricingModelType =
        res.d.data.pricingModelType == 0 ? "" : this.formData.pricingModelType;
      this.formData.pricingAmount =
        res.d.data.pricingAmount == 0 ? "" : this.formData.pricingAmount;
      this.isQuantityPricing = this.formData.pricingModel === 2;
      this.loadRelationIds();
      this.loadPhoto();
    },
    loadRelationIds() {
      let rids = this.formData.relationIds;
      if (rids) {
        let ridStrArr = rids.split(",");
        let ridArr = ridStrArr.map(function (x) {
          return parseInt(x);
        });

        this.formData.relationIds = ridArr;
      }
    },
    loadPhoto() {
      if (this.formData.photoUrl) {
        let file = parseFilePath(this.formData.photoUrl);
        this.formData.img = `${file.prev}`;
      }
    },
    async getCategoryList() {
      let res = await getCategoryList({});
      let list = res.d.data || { list: [] };
      list.forEach(item => {
        if (item.parentId == 0) {
          item.Level = 1;
        }
      });
      this.categoryList = this.sortCateGory(list);
    },
    sortCateGory(data = []) {
      const gorydata = [];
      data.forEach(item => {
        if (item.Level == 1) {
          gorydata.push(item);
          data.forEach(secitem => {
            if (item.id == secitem.parentId) {
              gorydata.push(secitem);
            }
          });
        }
      });
      return gorydata;
    },
    async getProductList() {
      let submitdata = {};
      let res = await getProductSimList(submitdata);
      this.productBriList = res.d.data || {};
      this.productSysList = this.productBriList.filter(obj => {
        return obj.prodType == 1;
      });
    },
    changeLable(e) {
      this.formData.belongId = null;
      this.productSysList = this.productBriList.filter(obj => {
        return obj.prodType == 1 && obj.prodLabel == e;
      });
    },
    handleAddProduct() {
      this.productFormData.isEdit = false;
      this.productFormData.index = 0;
      this.productFormData.prodItemName = "";
      this.productFormData.invokeCharge = "";
      this.productDialogVisible = true;
    },
    productDel(index) {
      if (this.formData.pmsProductItemDTOList[index].id) {
        this.formData.pmsProductItemDTOList[index].isDelete = 1;
        this.formData.pmsProductItemDTOList[index].approveEdit = true;
        this.formData.pmsProductItemDTOListDel.push(
          JSON.parse(JSON.stringify(this.formData.pmsProductItemDTOList[index]))
        );
      }
      this.formData.pmsProductItemDTOList.splice(index, 1);
    },
    productEdit(index) {
      this.productFormData.isEdit = true;
      this.productFormData.index = index;
      this.productFormData.prodItemName = this.formData.pmsProductItemDTOList[index].prodItemName;
      this.productFormData.invokeCharge = this.formData.pmsProductItemDTOList[index].invokeCharge;
      this.productDialogVisible = true;
    },
    saveProduct() {
      this.$refs.productRef.validate(async valid => {
        if (valid) {
          let data = {
            prodItemName: this.productFormData.prodItemName,
            invokeCharge: this.productFormData.invokeCharge
          };
          if (this.productFormData.isEdit) {
            this.formData.pmsProductItemDTOList[this.productFormData.index].prodItemName =
              this.productFormData.prodItemName;
            this.formData.pmsProductItemDTOList[this.productFormData.index].invokeCharge =
              this.productFormData.invokeCharge;
            this.formData.pmsProductItemDTOList[this.productFormData.index].approveEdit = true;
          } else {
            this.formData.pmsProductItemDTOList.push(data);
          }
          this.productDialogVisible = false;
        } else {
          this.$message.error("保存失败，请检查输入信息");
        }
      });
    },
    //获取产品子项调整记录
    async getHistoryListData(productId, productItemId) {
      let res = await getProductItemLog({
        productId,
        productItemId
      });
      if (res.m == 1 && res.d.bizCode == 1) {
        this.historyTable.pageData = res.d.data;
        this.dialogHistoryVisible = true;
      }
    },
    save() {
      if (this.formData.id > 0) {
        this.updateProduct();
      } else {
        this.addProduct();
      }
    },
    //新增产品
    addProduct() {
      this.$refs.formProduct.validate(async (valid, fields) => {
        if (valid) {
          let arr = this.formData.relationIds;
          this.formData.relationIds = arr != null && arr.length > 0 ? arr.join() : "";
          if (this.formData.prodType == 1) {
            //系统应用置所属系统为0
            this.formData.belongId = 0;
          }
          switch (this.formData.pricingModel) {
            case 2:
              this.formData.pricingModelType = 4;
              break;
            case 3:
              this.formData.pricingModelType = 5;
              break;
            case 4:
              this.formData.pricingModelType = 6;
              break;
          }
          if (this.formData.pricingModel != 2) {
            this.formData.isDonate = 0;
            this.formData.pmsProductItemDTOList = [];
            this.formData.prodWeight = 0;
          }

          let res = await addProduct(this.formData);
          if (res.m == 1 && res.d.bizCode == 1) {
            this.formData.id = res.d.data;
            this.setStep(3);
          }
          this.resultCallback(res);
        } else {
          console.log("error submit!", fields);
          this.$message.error("保存失败，请检查输入信息（包括上一步）");
        }
      });
    },
    //编辑产品
    updateProduct() {
      this.$refs.formProduct.validate(async valid => {
        if (valid) {
          var req = this.formData;
          if (req.pmsProductItemDTOListDel.length > 0) {
            req.pmsProductItemDTOList = req.pmsProductItemDTOList.concat(
              req.pmsProductItemDTOListDel
            );
          }
          let arr = req.relationIds;
          req.relationIds = arr != null && arr.length > 0 ? arr.join() : "";
          if (req.prodType == 1) {
            //系统应用置所属系统为0
            req.belongId = 0;
          }
          switch (req.pricingModel) {
            case 2:
              req.pricingModelType = 4;
              break;
            case 3:
              req.pricingModelType = 5;
              break;
            case 4:
              req.pricingModelType = 6;
              break;
          }
          if (req.pricingModel != 2) {
            req.isDonate = 0;
            req.pmsProductItemDTOList = [];
            req.prodWeight = 0;
            req.prodDeductSource = "";
          }
          let res = await updateProduct(req);
          if (res.m == 1 && res.d.bizCode == 1) {
            this.$router.push({
              name: "productList"
            });
          } else {
            this.resultCallback(res);
          }
        } else {
          this.$message.error("保存失败，请检查输入信息（包括上一步）");
        }
      });
    },
    enableProductConfirm() {
      this.$confirm("确认要启用该产品?", "提示", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning"
      }).then(() => {
        this.updateEnable();
      });
    },
    //启用
    async updateEnable() {
      let data = { ids: [this.formData.id], status: 1 };
      let res = await updateEnable(data);
      this.resultCallback(res, "产品启用成功");

      this.$router.push({
        name: "productList"
      });
    },
    resultCallback(res, info) {
      let { bizCode, msg } = res.d || {};
      if (bizCode == 1) {
        this.$message.success(info == null ? "保存成功" : info);
      } else {
        this.$message.error(msg);
      }
    },
    setStep(e) {
      this.stepActive = e;
    },
    async handleAvatarSuccess(obj) {
      try {
        let res = await uploadSuccess(obj, { width: 300, height: 300 });
        let prev = formatImgUrl(res.path, 200, 200);
        this.formData.img = `${prev}`;
        this.formData.photoUrl = `${res.path}`;
      } catch (err) {
        this.$message({ message: err, type: "warning" });
      }
      return false;
    },
    async handleRemove() {
      this.formData.img = "";
      this.formData.photoUrl = "";
      return false;
    },
    experienceTypeChange() {
      let type = this.formData.experienceType;
      this.appUrlLabel = "小程序页面路径";
      if (type == 0) {
      } else if (type == 1) {
        this.appUrlLabel = "体验页面URL";
      } else if (type == 2) {
      }
    }
  }
};
</script>
<style lang="scss" scoped>
.select-c-title {
  font-weight: bold;
}
.select-c-context {
  padding-left: 28px;
}
.success-over {
  font-size: 18px;
  text-align: center;
  color: #67c23a;
}
.price-mar {
  margin-top: -20px;
}
.red-text {
  font-size: 12px;
  color: #f56c6c;
}
</style>
