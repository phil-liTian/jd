<template>
  <div class="app-container" v-loading="loading">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>
          {{ this.pageTitle }}
        </h1>
      </div>

      <div class="mg-con-box">
        <el-form ref="formData" :rules="rules" :model="formData" label-width="180px" v-if="!loading">
          <el-form-item label="储值卡名称：" prop="cardName" style="width: 700px">
            <el-input v-model="formData.cardName" placeholder="例如：800购1000元" type="text" maxlength="20" show-word-limit
              :disabled="true"></el-input>
          </el-form-item>

          <el-form-item label="储值卡面额：" prop="displayAmount" style="width: 700px">
            <el-input type="number" @input="limitInput($event, 'displayAmount')" v-model="formData.displayAmount"
              placeholder="请输入面值金额" :disabled="true"></el-input>
          </el-form-item>

          <el-form-item label="储值卡类型：" prop="cardType" style="width: 700px">
            <el-select v-model="formData.cardType" clearable placeholder="请选择储值卡类型" style="width: 100%" disabled>
              <el-option v-for="item in cardTypes" :key="item.value" :label="item.label" :value="item.value">
              </el-option>
            </el-select>
          </el-form-item>

          <el-form-item label="储值卡售价：" prop="salesAmount" style="width: 700px">
            <el-input type="number" @input="limitInput($event, 'salesAmount')" v-model="formData.salesAmount"
              placeholder="请输入售价金额" :disabled="true"></el-input>
          </el-form-item>

          <el-form-item label="市场价：" prop="marketPrice" style="width: 700px">
            <el-input type="number" @input="limitInput($event, 'marketPrice')" v-model="formData.marketPrice"
              placeholder="请输入市场价" :disabled="true"></el-input>
          </el-form-item>

          
          <el-form-item label="是否开启会员优惠价：" label-width="170px" prop="hasForVIP" class="wd-600">
            <el-switch v-model="formData.hasForVIP" disabled></el-switch>
            <span style="padding-left: 20px; color: gray;">开启后不同会员等级可享受专属优惠价</span>
          </el-form-item>

          <el-form-item label="会员优惠价：" label-width="170px"
            v-if="formData.hasForVIP && formData.cardLevelAmountList.length !== 0">
            <el-table :data="formData.cardLevelAmountList" border style="width: 342px;">
              <el-table-column prop="title" label="会员卡级" width="150px" show-overflow-tooltip>
                <template slot-scope="{ row }">
                  <span style="color:#F56C6C">* </span>
                  <span>{{ " " + row.title }}</span>
                </template>
              </el-table-column>
              <el-table-column prop="amount" label="专享优惠价" width="190px" show-overflow-tooltip>
                <template slot-scope="{ row }">
                  <el-input v-model="row.amount" style="width:120px"
                    type="Number" disabled></el-input>
                  <!-- <el-input v-else disabled style="width:70px" type="Number"></el-input> -->
                  <span>{{ " " + cardTypeUnit }}</span>
                </template>
              </el-table-column>
            </el-table>
          </el-form-item>



          <!-- v-if="formData.cardType == 1" -->
          <el-form-item label="适用商家：" label-width="170px">
            <el-link @click="selectShop.dialogVisible = true" type="primary">已选择{{
              selectShop.SelectShop.length
            }}家商户
            </el-link>
          </el-form-item>

          <el-form-item label="有效期" prop="useStartTime">
            <custom-date-time ref="custombeginEnd" v-model="formData" beginKey="useStartTime" endKey="useEndTime"
              cType="daterange" disabled></custom-date-time>
          </el-form-item>

          <el-form-item label="购买有效期" prop="startTime">
            <custom-date-time ref="custombeginEnd" v-model="formData" beginKey="startTime"
              endKey="endTime" disabled></custom-date-time>
          </el-form-item>

          <el-form-item label="总库存：" prop="storeCount" style="width: 700px">
            <el-input type="number" min="0" minlength="1" v-model="formData.storeCount" placeholder="请输入储值卡总库存"
              :disabled="true"></el-input>
          </el-form-item>

          <el-form-item label="已售数量：" prop="salesCount" style="width: 700px">
            <span>{{ formData.salesCount }}</span>
          </el-form-item>

          <el-form-item label="每人限购：" prop="limitCount" style="width: 700px">
            <el-input type="number" min="0" minlength="1" v-model="formData.limitCount" placeholder="请输入单用户最多可购买储值卡张数"
              :disabled="true"></el-input>
          </el-form-item>

          <el-form-item label="储值卡分类：" prop="cID" style="width: 700px">
            <el-select v-model="formData.cID" clearable placeholder="请选择储值卡分类" style="width: 100%" @change="changeConfig"
              :disabled="true">
              <el-option v-for="item in categoryList" :key="item.categoryID" :label="item.title" :value="item.categoryID">
              </el-option>
            </el-select>
          </el-form-item>

          <el-form-item label="权重：" prop="rank">
            <el-input-number v-model="formData.rank" :min="1" label="请输入权重" :disabled="true"></el-input-number>
          </el-form-item>

          <el-form-item label="卡样：" prop="cardImage">
            <custom-upload :height="420" :width="750" :check="false" :ShowSty="{
              width: 250,
              height: 120
            }" fKey="cardImage" v-model="formData"></custom-upload>
            <span class="el-upload__tip"
              style="color: #f56c6c; background-color: #fef0f0; padding: 10px; border-radius: 4px">建议上传尺寸为750*420PX的图片</span>
          </el-form-item>

          <el-form-item label="卡详情说明：" prop="cardDetail">
            <quill-editor id="ydg01" ref="text" maxlength="5000" :value="formData.cardDetail"
              v-model="formData.cardDetail" class="myQuillEditor wd-700" :disabled="true" />
          </el-form-item>

          <el-form-item style="margin-top: 20px">
            <el-button size="medium" class="wd-80" @click="$router.go(-1)">取消</el-button>
          </el-form-item>
        </el-form>


        <div class="mg-operation-box">
          <div class="mg-tit-bar-h3">
            <h3>操作记录</h3>
          </div>
        </div>
        <div class="mg-result-box">
          <div class="row">
            <div class="col-md-9">
              <div class="form-group" style="overflow-y:auto; overflow-x:auto; width:900px; max-height:500px;">
                <el-table :data="tableData" max-height="500px" border style="width: 100%">
                  <el-table-column type="expand">
                    <template slot-scope="{ row }">
                      <el-form label-position="left" class="demo-table-expand" style="width: 80%; padding-left: 20px;" label-width="160px">
                        <el-form-item v-for="item, index in  row.logModels" :key="index" :label="item.key">
                          <span style="color: rgb(205 163 163);">{{ row.version < 1 ? "创建为：  " : "修改为：  " }}</span>
                          <span v-if="item.type == 1">{{ item.value }}</span>
                          <span v-if="item.type == 4">{{ getCategoryValue(item.value) }}</span>
                          <el-button type="text" @click="showImage(item.value)" v-if="item.type == 2">[图片]</el-button>
                          <el-button type="text" @click="showDesc(item.value)" v-if="item.type == 3">[富文本]</el-button>
                        </el-form-item>
                      </el-form>
                    </template>
                  </el-table-column>
                  <el-table-column label="操作账号" prop="creatorId">
                  </el-table-column>
                  <el-table-column label="操作人" prop="creator">
                  </el-table-column>
                  <el-table-column label="操作时间" prop="createTime">
                  </el-table-column>
                </el-table>
              </div>
            </div>
          </div>
        </div>

      </div>
    </div>

    <select-shop @OK="SelectShopOk" v-model="selectShop"></select-shop>

    <el-dialog title="卡样" :visible.sync="dialogCardImageVisible">
      <el-image style="margin-bottom: 0px" width="375" height="210"
                                :src="formatImgUrl(dialogCardImageValue, 750, 420)"> </el-image>
    </el-dialog>

    <el-dialog title="卡详情说明" :visible.sync="dialogCardDetailVisible">
      <span style="padding: auto;margin: auto;" v-html="dialogCardDetailValue"></span>
    </el-dialog>



  </div>
</template>
<script>
import QuillEditor from "@/components/QuillEditor";
import customUpload from "@/components/customUpload";
import customDateTime from "@/components/customDateTimeV2";
import selectShop from "@/components/selectShop";

import { formatImgUrl } from "@/utils";
import { mapGetters } from "vuex";
import {
  GetStoredCardConfigByMallID,
  GetStoredCardDetail,
  GetStoredCardLog
} from "@/api/jinguanghua-api";

export default {
  components: {
    customUpload,
    QuillEditor,
    selectShop,
    customDateTime
  },
  data() {
    const validatorNumber = (rule, value, callback) => {
      // 包含小数的数字
      let reg = /^[+-]?(0|([1-9]\d*))(\.\d+)?$/g;

      if (value === "") {
        callback(new Error());
      } else if (!reg.test(value)) {
        callback(new Error());
      } else {
        callback();
      }
    };
    return {
      dialogCardImageVisible:false,
      dialogCardImageValue:"",
      dialogCardDetailVisible:false,
      dialogCardDetailValue:"",
      tableData: [],
      cardTypeDes: "储值卡售价",
      cardTypeUnit: "元",
      pageTitle: "",
      categoryList: [],
      selectShop: {
        dialogVisible: false,
        SelectShop: []
      },
      cardTypes: [
        {
          value: 0,
          label: "现金支付"
        },
        {
          value: 1,
          label: "积分支付"
        }
      ],
      formData: {
        id: 0,
        cardActivityNo: "",
        cardName: "",
        displayAmount: null,
        salesAmount: null,
        marketPrice: null,
        useStartTime: null,
        useEndTime: null,
        startTime: null,
        endTime: null,
        storeCount: null,
        salesCount: null,
        limitCount: null,
        cardType: "",
        shopInfoList: [],
        cID: "",
        cTitle: "",
        cardImage: "",
        cardDetail: "",
        rank: 1,
        hasForVIP: false,
        cardLevelAmountList: [],
      },
      loading: true,
      logList: [],
      rules: {
        cardName: [{ required: true, message: "请输入卡标题", trigger: "blur" }],
        displayAmount: [
          {
            required: true,
            validator: validatorNumber,
            message: "请输入储值卡面额",
            trigger: "blur"
          }
        ],
        salesAmount: [
          {
            required: true,
            validator: validatorNumber,
            message: "请输入储值卡售价",
            trigger: "blur"
          }
        ],
        marketPrice: [
          { required: true, validator: validatorNumber, message: "请输入市场价", trigger: "blur" }
        ],
        storeCount: [{ required: true, message: "请输入总库存", trigger: "blur" }],
        limitCount: [{ required: true, message: "请输入限购属性", trigger: "blur" }],
        cID: [{ required: true, message: "请选择分类", trigger: "blur" }],
        cardImage: [{ required: true, message: "请上传卡样图片", trigger: "blur" }],
        cardDetail: [{ required: true, message: "请输入详情", trigger: "blur" }],
        useStartTime: [{ required: true, message: "请选择使用开始时间", trigger: "blur" }],
        useEndTime: [{ required: true, message: "请选择使用截止时间", trigger: "blur" }],
        startTime: [{ required: true, message: "请选择购买开始时间", trigger: "blur" }],
        endTime: [{ required: true, message: "请选择购买截止时间", trigger: "blur" }]
      }
    };
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  mounted() {
    this.selectShop = {
      dialogVisible: false,
      SelectShop: []
    };
    this.formData.id = this.$route.query.id || "0";
    this.pageTitle = this.formData.id > 0 ? "储值卡编辑" : "储值卡新增";
    document.title = this.pageTitle;
    this.getStoredCardConfigByMallID();
    this.getStoredCardDetail();
    this.getStoredCardLog();
  },
  methods: {
    /**
     * @param {string} value - 输入的值
     * @param {string} name - 匹配的对象属性
     */
    limitInput(value, name) {
      this.formData[name] =
        ("" + value) // 第一步：转成字符串
          .replace(/[^\d^\.]+/g, "") // 第二步：把不是数字，不是小数点的过滤掉
          .replace(/^0+(\d)/, "$1") // 第三步：第一位0开头，0后面为数字，则过滤掉，取后面的数字
          .replace(/^\./, "0.") // 第四步：如果输入的第一位为小数点，则替换成 0. 实现自动补全
          .match(/^\d*(\.?\d{0,2})/g)[0] || ""; // 第五步：最终匹配得到结果 以数字开头，只有一个小数点，而且小数点后面只能有0到2位小数

      if (this.formData[name].length >= 10) {
        this.formData[name] = this.formData[name].slice(0, 9);
      }
    },
    getCategoryValue(key){
      var value = "";
      this.categoryList.forEach(element => {
        if (element.categoryID == key) {
          value = element.title;
        }
      });
      return value;
    },
    changeConfig(e) {
      this.categoryList.forEach(element => {
        if (element.categoryID == e) {
          this.formData.cID = element.categoryID;
          this.formData.cTitle = element.title;
        }
      });
    },
    changeCardType(e) {
      if (e == 1) {
        this.cardTypeDes = "储值卡售价(积分)";
        this.cardTypeUnit = "积分";
      } else {
        this.cardTypeDes = "储值卡售价(元)";
        this.cardTypeUnit = "元";
      }
    },
    formatImgUrl(path, width, height) {
      return formatImgUrl(path, width, height);
    },
    getStoredCardConfigByMallID() {
      GetStoredCardConfigByMallID({}).then(res => {
        if (res.m == 1) {
          if (res.d.bizCode == 1) {
            this.categoryList = res.d.data.categoryList != null ? res.d.data.categoryList : [];
          }
        }
      });
    },
    getStoredCardDetail() {
      var self = this;
      // if (self.formData.id <= 0) {
      //   self.loading = false;
      //   return;
      // }
      GetStoredCardDetail({ Id: self.formData.id, MallID: this.mallId }).then(response => {
        self.loading = false;
        if (response.m == 1 && response.d.bizCode == 1 && response.d.data != null) {
          self.formData = response.d.data;
          if (self.formData.cardType == 1) {
            self.cardTypeDes = "储值卡售价(积分)";
            self.cardTypeUnit = "积分";
          } else {
            self.cardTypeDes = "储值卡售价(元)";
            self.cardTypeUnit = "元";
          }
          if (self.formData.shopInfoList != null) {
            self.selectShop = {
              dialogVisible: false,
              SelectShop: self.createSelectShopId(self.formData.shopInfoList)
            };
          }
        }
      });
    },
    getStoredCardLog() {
      var self = this;
      if (self.formData.id <= 0) {
        self.loading = false;
        return;
      }
      GetStoredCardLog({ id: self.formData.id }).then(response => {
        self.loading = false;
        if (response.m == 1 && response.d.bizCode == 1 && response.d.data != null) {
          self.tableData = response.d.data;
        }
      });
    },
    createSelectShopId(shopInfoList) {
      let temp = [];
      for (let x of shopInfoList) {
        temp.push({ ID: x.id });
      }
      return temp;
    },
    SelectShopOk() {

    },
        //操作记录，显示图片
    showImage(value) {
        this.dialogCardImageVisible = true;
        this.dialogCardImageValue = value;
    },
    //操作记录，显示描述，购买须知
    showDesc(value) {
      this.dialogCardDetailVisible = true;
      this.dialogCardDetailValue = value;
    },

    submitForm() {
      this.$refs.formData.validate(valid => {
        if (valid) {
          this.formData.mallID = this.mallId;

        } else {
          return false;
        }
      });
    }
  }
};
</script>

<style>
  .demo-table-expand {
    font-size: 0;
  }
  .demo-table-expand label {
    /* width: 90px; */
    color: #99a9bf;
  }
  .demo-table-expand .el-form-item {
    margin-right: 0;
    margin-bottom: 0;
    width: 100%;
  }
</style>