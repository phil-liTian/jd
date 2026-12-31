<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-search-box">
        <el-steps :active="active" align-center>
          <el-step title="任务配置"></el-step>
          <el-step title="推广引导配置"></el-step>
        </el-steps>
        <br />
        <div v-if="this.active === 1">
          <el-form ref="form" :model="form" label-width="120px">
            <div class="portlet-title">基本信息管理</div>
            <el-divider></el-divider>
            <el-form-item label="任务编号：" label-width="170px">
            </el-form-item>
            <el-form-item label="任务名称：" label-width="170px" :rules="[{ required: true, message: '任务名称不能为空' }]"
              prop="taskNameType">
              <el-select v-model="form.taskNameType" clearable placeholder="任务名称" style="width:23%"
                @change="changeReward()">
                <el-option v-for="item in taskNameAll" :key="item.value" :label="item.label" :value="item.value">
                </el-option>
              </el-select>
            </el-form-item>
            <el-form-item label="奖励条件：" label-width="170px" v-if="form.taskNameType === 1"
              :rules="[{ required: true, message: '奖励条件不能为空' }]" prop="regCardOrBonusPointsConfig.rewardType">
              <el-checkbox-group v-model="form.regCardOrBonusPointsConfig.rewardType" :max="1">
                <el-checkbox :label="1">引导用户完成注册</el-checkbox>
                <el-checkbox :label="2">引导用户完成会员卡开通</el-checkbox>
              </el-checkbox-group>
            </el-form-item>
            <el-form-item label="奖励条件：" label-width="170px" v-if="form.taskNameType === 2"
              :rules="[{ required: true, message: '奖励条件不能为空' }]" prop="regCardOrBonusPointsConfig.rewardType">
              <el-checkbox-group v-model="form.regCardOrBonusPointsConfig.rewardType">
                <el-checkbox :label="3">完成消费积分上传</el-checkbox>
              </el-checkbox-group>
            </el-form-item>
            <el-form-item label="奖励条件：" label-width="170px" v-if="form.taskNameType === 3"
              :rules="[{ required: true, message: '奖励条件不能为空' }]" prop="onlineRetailersConfig.rewardType">
              <el-checkbox-group v-model="form.onlineRetailersConfig.rewardType">
                <el-checkbox :label="4">商品销售完成</el-checkbox>
              </el-checkbox-group>
            </el-form-item>

            <div v-if="this.form.taskNameType === 1 || this.form.taskNameType === 2">
              <el-form-item label="任务单价：" label-width="170px" :rules="[{ required: true, message: '任务单价不能为空' }]"
                prop="regCardOrBonusPointsConfig.taskPrice">
                <el-input id="taskPriceId" type="number" min="0" v-model="form.regCardOrBonusPointsConfig.taskPrice"
                  style="width:23%" @change="handleChangeId()" @keyup.native="UpNumberTaskPriceId"
                  @keydown.native="UpNumberTaskPriceId">
                </el-input>
                <span class="spanInput"> 金币/个</span>
              </el-form-item>
              <el-form-item label="任务额度：" label-width="170px" :rules="[{ required: true, message: '任务额度不能为空' }]"
                prop="regCardOrBonusPointsConfig.taskQuota">
                <el-input id="taskQuotaId" type="number" min="0" v-model="form.regCardOrBonusPointsConfig.taskQuota"
                  style="width:23%" @change="handleChangeIdTwo()" @keyup.native="UpNumberTaskQuotaId"
                  @keydown.native="UpNumberTaskQuotaId">
                </el-input>
                <span class="spanInput"> 个</span>
              </el-form-item>
              <el-form-item label="任务预算：" label-width="170px">
                <el-input v-model="form.regCardOrBonusPointsConfig.taskTotalPrice" style="width:23%"
                  disabled="disabled"></el-input>
                <span class="spanInput"> 金币</span>
              </el-form-item>
            </div>

            <div v-if="this.form.taskNameType === 3">
              <el-form-item label="奖励商品：" label-width="170px" prop="onlineRetailersConfig.onlineProductInfo.productId"
                :rules="[{ required: true, message: '商品信息不能为空' }]">
                <el-link @click="seleceProduct.dialogVisible = true" type="primary">已选择{{
                    seleceProduct.products.length
                }}样商品，点击修改
                </el-link>
              </el-form-item>
              <el-form-item label="商品信息：" label-width="170px" v-if="seleceProduct.products.length !== 0">
                <el-table :data="seleceProduct.products" border style="width: 100%">
                  <el-table-column prop="productCode" label="商品编号" width="100px" show-overflow-tooltip>
                  </el-table-column>
                  <el-table-column prop="productName" label="商品名称" width="100px" show-overflow-tooltip>
                  </el-table-column>
                  <el-table-column prop="shopName" label="商户名称" width="100px" show-overflow-tooltip></el-table-column>
                  <el-table-column prop="channelName" label="商品库" width="100px" show-overflow-tooltip></el-table-column>
                  <el-table-column prop="address" label="售价" width="150px" show-overflow-tooltip>
                    <span v-for="item in seleceProduct.products[0].productSkus" :key="item">
                      <span v-if="item.Price !== 0">{{ item.Price }}元</span>
                      <span v-if="item.Price !== 0 && item.Points !== 0">+</span>
                      <span v-if="item.Points !== 0">{{ item.Points }}积分</span>
                      <br>
                    </span>
                  </el-table-column>
                  <el-table-column prop="address" label="规格" width="100px" show-overflow-tooltip>
                    <span v-for="item in seleceProduct.products[0].productSkus" :key="item">
                      {{ item.PropertyValueNames }}<br>
                    </span>
                  </el-table-column>
                  <el-table-column prop="address" label="库存">
                    <span v-for="item in seleceProduct.products[0].productSkus" :key="item">
                      {{ item.StoreCount }}<br>
                    </span>
                  </el-table-column>
                  <el-table-column prop="statusName" label="状态"></el-table-column>
                </el-table>
              </el-form-item>
              <el-form-item label="奖励方式：" label-width="170px" :rules="[{ required: true, message: '奖励方式不能为空' }]"
                prop="onlineRetailersConfig.rewardWay">
                <el-checkbox-group v-model="form.onlineRetailersConfig.rewardWay" :max="1" @change="changeReway()">
                  <el-checkbox :label="1">销售分成</el-checkbox>
                  <el-checkbox :label="2">固定金额奖励</el-checkbox>
                </el-checkbox-group>
              </el-form-item>
              <div v-if="this.form.onlineRetailersConfig.rewardWay[0] === 1">
                <el-form-item label="分成比例：" label-width="170px" prop="onlineRetailersConfig.rewardDivide"
                  :rules="[{ required: true, message: '分成比例不能为空' }]">
                  <span class="spanInput">商品售价的 </span>
                  <el-input id="rewardDivideId" type="number" min="0" max="100"
                    v-model="form.onlineRetailersConfig.rewardDivide" style="width:16%" @change="handleChangeIdFour()">
                  </el-input>
                  <span class="spanInput"> %</span>
                </el-form-item>
                <el-form-item label="任务预算：" label-width="170px" prop="onlineRetailersConfig.taskTotalPriceType"
                  :rules="[{ required: true, message: '任务预算选择不能为空' }]">
                  <el-checkbox-group v-model="form.onlineRetailersConfig.taskTotalPriceType" :max="1"
                    @change="changeTotalPriceType()">
                    <el-checkbox :label="1">无预算上限</el-checkbox>
                    <el-checkbox :label="2">预算上限</el-checkbox>
                  </el-checkbox-group>
                </el-form-item>
                <el-form-item label-width="170px" prop="onlineRetailersConfig.taskTotalPrice"
                  :rules="[{ required: true, message: '任务预算不能为空' }]"
                  v-if="this.form.onlineRetailersConfig.taskTotalPriceType[0] === 2">
                  <el-input id="taskTotalPriceId" type="number" min="0"
                    v-model="form.onlineRetailersConfig.taskTotalPrice" style="width:23%" @change="handleChangeIdFive()"
                    @keyup.native="UpNumberTaskTotalPriceId" @keydown.native="UpNumberTaskTotalPriceId">
                  </el-input>
                  <span class="spanInput"> 金币</span>
                </el-form-item>
              </div>
              <div v-if="this.form.onlineRetailersConfig.rewardWay[0] === 2">
                <el-form-item label="任务单价：" label-width="170px" prop="onlineRetailersConfig.taskPrice"
                  :rules="[{ required: true, message: '任务单价不能为空' }]">
                  <el-input id="taskPriceTwoId" type="number" min="0" v-model="form.onlineRetailersConfig.taskPrice"
                    style="width:23%" @change="handleChangeTaskPriceTwoId()" @keyup.native="UpNumberTaskPriceTwoId"
                    @keydown.native="UpNumberTaskPriceTwoId">
                  </el-input>
                  <span class="spanInput"> 金币/个</span>
                </el-form-item>
                <el-form-item label="任务额度：" label-width="170px" prop="onlineRetailersConfig.taskQuota"
                  :rules="[{ required: true, message: '任务额度不能为空' }]">
                  <el-input id="taskQuotaTwoId" type="number" min="0" v-model="form.onlineRetailersConfig.taskQuota"
                    style="width:23%" @change="handleChangeTaskQuotaTwoId()" @keyup.native="UpNumberTaskQuotaTwoId"
                    @keydown.native="UpNumberTaskQuotaTwoId">
                  </el-input>
                  <span class="spanInput"> 个</span>
                </el-form-item>
                <el-form-item label="任务预算：" label-width="170px" :rules="[{ required: true, message: '任务预算不能为空' }]">
                  <el-input v-model="form.onlineRetailersConfig.taskTotalPrice" style="width:23%" disabled="disabled">
                  </el-input>
                  <span class="spanInput"> 金币</span>
                  <span class="spanInput"
                    v-if="this.form.onlineRetailersConfig.taskTotalPrice !== null && this.baseConfigForm.goldCoinsRatio !== null">
                    (预计{{
                        this.form.onlineRetailersConfig.taskTotalPrice / (this.baseConfigForm.goldCoinsRatio * 10000)
                    }}万元)
                  </span>
                </el-form-item>
              </div>
              <el-form-item label-width="170px" v-if="this.baseConfigForm.id === null">
                <span class="spanInput" style="color: #8c939d"> 注：销售分成需配置兑换比例，您尚未配置金币兑换比例
                  <span class="spanInput" style="color: #3a8ee6; text-decoration: underline"
                    @click="baseConfigDialogVisible = true">前往配置</span>
                </span>
              </el-form-item>
            </div>

            <br />
            <div class="portlet-title">任务时间和范围</div>
            <el-divider></el-divider>
            <el-form-item label="任务周期：" label-width="170px" :rules="[{ required: true, message: '任务周期不能为空' }]"
              prop="taskStartTime">
              <el-date-picker v-model="taskTime" type="daterange" range-separator="~" start-placeholder="开始日期"
                end-placeholder="结束日期" @change="taskTimeChange" :clearable="true" style="width: 40%"></el-date-picker>
            </el-form-item>
            <el-form-item label="任务审核时间：" label-width="170px" :rules="[{ required: true, message: '任务审核时间不能为空' }]"
              prop="examineMonthDay">
              <span class="spanInput">每月 </span>
              <el-input id="examineMonthDayId" type="number" min="0" max="31" v-model="form.examineMonthDay"
                style="width:20%" @change="handleChangeIdThree()" @keyup.native="UpNumber" @keydown.native="UpNumber">
              </el-input>
              <span class="spanInput"> 日</span>
            </el-form-item>
            <el-form-item label-width="170px">
              <span class="spanInput" style="color: #8c939d">
                注：设置完成后，将按设置时间当天0：00聚合任务进行审核。如设置31日，则上月31日0点0分至本月0点0分的任务将进入待审核列表</span>
            </el-form-item>
            <el-form-item label="参与商家：" label-width="170px">
              <el-link @click="seleceShop.dialogVisible = true" type="primary">已选择{{
                  seleceShop.SelectShop.length
              }}家商户，点击修改
              </el-link>
            </el-form-item>
            <div class="top20">
              <el-button @click="baskList()">返 回</el-button>
              <el-button @click="next()" type="primary">下一步</el-button>
            </div>
          </el-form>
        </div>
        <div v-if="this.active === 2">
          <el-form ref="saveForm" :model="saveForm" label-width="120px">
            <div class="portlet-title">推广引导</div>
            <el-divider></el-divider>
            <el-form-item label="推广话术设置：" label-width="170px" :rules="[{ required: true, message: '推广话术设置不能为空' }]"
              prop="spreadSpeech">
              <el-input type="textarea" rows="8" maxlength="300" v-model="saveForm.spreadSpeech" placeholder="300个汉字以内"
                style="width:65%"></el-input>
            </el-form-item>
            <el-form-item label="任务步骤说明：" label-width="170px" prop="taskStep"
              :rules="[{ required: true, message: '任务步骤说明不能为空' }]">
              <el-input type="textarea" rows="8" maxlength="700" v-model="saveForm.taskStep" placeholder="700个汉字以内"
                style="width:65%" @change="changeTaskStep()"></el-input>
            </el-form-item>
            <div class="portlet-title">分享设置</div>
            <el-divider></el-divider>
            <el-row>
              <el-col :span="11">
                <el-form-item label="推广海报底图：" label-width="170px" prop="posterUrl">
                  <custom-upload :height="1916" :width="750" :Iconfontsize="60" :ShowSty="{
                    width: 187.5,
                    height: 479
                  }" :accpectStr="'.PNG,.JPG,.JPEG'" fKey="ImgPath" v-model="addModel" @img-change="importImg">
                  </custom-upload>
                </el-form-item>
              </el-col>
              <el-col :span="13" v-if="this.addModel.ImgPath !== null">
                <el-form-item label="海报预览：" label-width="170px" prop="posterUrl">
                  <vue-canvas-poster :widthPixels="500" :painting="painting" @success="success" @fail="fail">
                  </vue-canvas-poster>
                  <el-image title="点击放大" style="width: 187.5px; height: 479px" :src="img" :preview-src-list="[img]">
                  </el-image>
                </el-form-item>
              </el-col>
            </el-row>
            <el-form-item label="" label-width="170px">
              <span class="spanInput">注：图片尺寸：750*1916；图片格式支持：PNG、JPG、JPEG；最大支持6M</span>
            </el-form-item>
            <el-divider></el-divider>
            <div class="top20">
              <el-button @click="active = 1">上一步</el-button>
              <el-button @click="saveConfig()" type="primary">提 交</el-button>
            </div>
          </el-form>
        </div>
      </div>
      <el-dialog title="基础配置" :visible.sync="baseConfigDialogVisible" width="40%" :before-close="handleCloseBaseConfig"
        center>
        <el-form ref="baseConfigForm" :model="baseConfigForm" label-width="200px">
          <el-form-item label="提现说明设置：" label-width="150px" prop="withdrawalDescription">
            <el-input type="textarea" rows="8" maxlength="300" v-model="baseConfigForm.withdrawalDescription"
              placeholder="300个汉字以内" style="width:80%"></el-input>
          </el-form-item>
          <el-form-item label="金币兑换比例：" label-width="150px" prop="goldCoinsRatio">
            <el-input id="goldCoinsRatioId" type="number" min="0" v-model="baseConfigForm.goldCoinsRatio"
              style="width:43%" @change="handleChangeGoldCoinsRatioId()" @keyup.native="UpGoldCoinsRatio"
              @keydown.native="UpGoldCoinsRatio"></el-input>
            <span class="spanInput"> 金币兑换1元</span>
          </el-form-item>
          <el-form-item label-width="150px">
            <span class="spanInput">注意：电商类型任务需配置兑换比例，否则会导致商户接收任务奖励失败</span>
          </el-form-item>
          <el-divider></el-divider>
          <el-form-item label-width="150px">
            <el-button type="primary" @click="saveBaseConfig()" round>提 交</el-button>
            <el-button @click="baseConfigDialogVisible = false" round>返 回</el-button>
          </el-form-item>
        </el-form>
      </el-dialog>
    </div>
    <select-shop @OK="SelectShopOk" v-model="seleceShop"></select-shop>
    <el-dialog title="" :visible.sync="seleceProduct.dialogVisible" width="80%" :before-close="handleCloseBaseConfig"
      center>
      <detail184 :mallId=this.mallId.toString() :detailType="184" @selectDetailHandle="selectDetailHandle"></detail184>
    </el-dialog>
  </div>
</template>

<script>
import customUpload from "@/components/customUploadV2";
import selectShop from "@/components/selectShop";
import detail184 from "@/components/System/detail184.vue";
import { VueCanvasPoster } from 'vue-canvas-poster';
import { formatImgUrlV2 } from "@/utils";
import {
  saveTaskConfig,
  qryTaskConfigDetail,
  updateTaskConfig,
  qryBaseConfig,
  updateBaseConfig
} from "@/api/shjl-api";
import { mapGetters } from "vuex";
import moment from "moment";

export default {
  components: {
    customUpload,
    selectShop,
    VueCanvasPoster,
    detail184
  },
  data() {
    return {
      baseConfigDialogVisible: false,
      seleceShop: {
        dialogVisible: false,
        SelectShop: []
      },
      seleceProduct: {
        dialogVisible: false,
        products: []
      },
      defaultProduct: {
        channelName: "",
        productCode: "",
        productId: null,
        productName: "",
        shopId: null,
        shopName: "",
        statusName: "",
        productSkus: []
      },
      active: 1,
      addModel: {
        limit: false,
        Name: null,
        Logo: null,
        Begin: null,
        End: null,
        ImgPath: null,
        Content: null
      },
      form: {
        updateType: null,
        id: null,
        taskNameType: null,
        regCardOrBonusPointsConfig: {
          rewardType: [],
          taskPrice: null,
          taskQuota: null,
          taskTotalPrice: null,
          taskName: ""
        },
        onlineRetailersConfig: {
          rewardType: [],
          onlineProductInfo: {
            channelName: "",
            productCode: "",
            productId: null,
            productName: "",
            shopId: null,
            shopName: "",
            statusName: "",
            productSkus: []
          },
          rewardWay: [],
          rewardDivide: null,
          taskPrice: null,
          taskQuota: null,
          taskTotalPriceType: [],
          taskTotalPrice: null,
          taskName: ""
        },
        taskStartTime: null,
        taskEndTime: null,
        examineMonthDay: null,
        storeIds: [],
        spreadSpeech: "",
        taskStep: "",
        posterUrl: ""
      },
      saveForm: {
        updateType: null,
        id: null,
        taskNameType: null,
        regCardOrBonusPointsConfig: {
          rewardType: [],
          taskPrice: null,
          taskQuota: null,
          taskTotalPrice: null,
          taskName: ""
        },
        onlineRetailersConfig: {
          rewardType: [],
          onlineProductInfo: {
            channelName: "",
            productCode: "",
            productId: null,
            productName: "",
            shopId: null,
            shopName: "",
            statusName: "",
            productSkus: []
          },
          rewardWay: [],
          rewardDivide: null,
          taskPrice: null,
          taskQuota: null,
          taskTotalPriceType: [],
          taskTotalPrice: null,
          taskName: ""
        },
        taskStartTime: null,
        taskEndTime: null,
        examineMonthDay: null,
        storeIds: [],
        spreadSpeech: "",
        taskStep: "",
        posterUrl: ""
      },
      qryForm: {
        id: null
      },
      baseConfigForm: {
        id: null,
        withdrawalDescription: "",
        goldCoinsRatio: null
      },
      taskTime: [],
      taskNameAll: [
        {
          value: 1,
          label: '注册开卡',
        },
        /*{
          value: 2,
          label: '消费积分',
        },*/
        {
          value: 3,
          label: '电商',
        }
      ],
      goodAll: [],
      painting: {
        width: '1875px',
        height: '4790px',
        background: '',
        views: [{//海报title 0
          type: 'text',
          text: '',
          css: {//0
            top: '190px',
            left: '550px',
            width: '1360px',
            maxLines: 10,
            fontSize: '130px',
            fontWeight: 'bold'
          },
        }, {//时间 1
          type: 'text',
          text: '',
          css: {
            top: '430px',
            left: '330px',
            width: '1360px',
            maxLines: 10,
            fontSize: '100px',
          },
        },
        {//二维码背景图 2
          type: 'image',
          url: require('./img.png'),
          css: {
            top: '1950px',
            left: '106px',
            borderRadius: '40px',
            width: '1680px',
            height: '1050px',
          },
        },
        {//二维码 3
          type: 'qrcode',
          content: '',
          css: {
            bottom: '2050px',
            left: '570px',
            color: '#000',
            background: '#fff',
            width: '730px',
            height: '730px',
            borderWidth: '10px',
            borderColor: '#fff'
          },
        },
        {// 4
          type: 'text',
          text: '扫描二维码，立领奖励~',
          css: {
            top: '2790px',
            left: '400px',
            width: '1360px',
            maxLines: 10,
            fontSize: '100px',
          },
        }, {//任务步骤背景图 5
          type: 'image',
          url: require('./img.png'),
          css: {
            top: '3150px',
            left: '530px',
            borderRadius: '40px',
            width: '800px',
            height: '160px',
          },
        }, {//6
          type: 'text',
          text: '任务步骤',
          css: {
            top: '3150px',
            left: '680px',
            width: '660px',
            maxLines: 10,
            fontSize: '120px',
            fontWeight: 'bold'
          },
        }, {//具体步骤背景图 7
          type: 'image',
          url: require('./img.png'),
          css: {
            top: '3480px',
            left: '106px',
            borderRadius: '40px',
            width: '1680px',
            height: '1100px',
          },
        },
        {//8
          type: 'text',
          text: '',
          css: {
            top: '3500px',
            left: '150px',
            width: '1550px',
            maxLines: 9,
            lineHeight: '115px',
            fontSize: '100px'
          },
        }]
      },
      img: ''
    }
  },
  methods: {
    UpNumber(e) {
      this.examineMonthDay = e.target.value.replace(/[^\d]/g, '')
    },
    UpGoldCoinsRatio(e) {
      this.baseConfigForm.goldCoinsRatio = e.target.value.replace(/[^\d]/g, '')
    },
    UpNumberTaskPriceId(e) {
      this.form.regCardOrBonusPointsConfig.taskPrice = e.target.value.replace(/[^\d]/g, '')
    },
    UpNumberTaskQuotaId(e) {
      this.form.regCardOrBonusPointsConfig.taskQuota = e.target.value.replace(/[^\d]/g, '')
    },
    UpNumberTaskTotalPriceId(e) {
      this.form.onlineRetailersConfig.taskTotalPrice = e.target.value.replace(/[^\d]/g, '')
    },
    UpNumberTaskPriceTwoId(e) {
      this.form.onlineRetailersConfig.taskPrice = e.target.value.replace(/[^\d]/g, '')
    },
    UpNumberTaskQuotaTwoId(e) {
      this.form.onlineRetailersConfig.taskQuota = e.target.value.replace(/[^\d]/g, '')
    },
    importImg() {
      this.painting.background = formatImgUrlV2(this.addModel.ImgPath)
    },
    success(src) {
      this.img = src
    },
    fail(err) {
      console.log('fail', err)
    },
    handleCloseBaseConfig(done) {
      this.$confirm('确认关闭？')
        .then(_ => {
          done();
          this.baseConfigForm.goldCoinsRatio = null;
          this.baseConfigForm.withdrawalDescription = "";
        }).catch(_ => {
        });
    },
    handleChangeGoldCoinsRatioId() {
      let elementById = document.getElementById("goldCoinsRatioId");
      if (elementById.value < 0) {
        this.form.goldCoinsRatio = 0;
      }
    },
    saveBaseConfig() {
      this.$refs.baseConfigForm.validate(valid => {
        if (valid) {
          updateBaseConfig(this.baseConfigForm).then(res => {
            if (res.m === 1) {
              if (res.d.bizCode === 1) {
                this.$message.success("提交成功");
                this.baseConfigDialogVisible = false;
                this.baseConfigForm.id = 0;
              } else {
                this.$message.error(res.d.msg);
              }
            } else {
              this.$message.error(res.m);
            }
          });
        } else {
          return false;
        }
      });
    },
    SelectShopOk() {
      if (this.seleceShop.SelectShop.length === 0) {
        this.$message.warning("未选择商户");
      }
      this.form.storeIds = [];
      this.seleceShop.SelectShop.forEach(x => {
        this.form.storeIds.push(x.id);
      });
    },
    selectDetailHandle(e) {
      if (e.ProductID === null) {
        this.$message.error("请选择商品信息");
        return;
      }
      debugger;
      this.seleceProduct.products = [];
      this.form.onlineRetailersConfig.onlineProductInfo = this.defaultProduct;
      this.form.onlineRetailersConfig.onlineProductInfo.channelName = e.ChannelName;
      this.form.onlineRetailersConfig.onlineProductInfo.productCode = e.ProductCode;
      this.form.onlineRetailersConfig.onlineProductInfo.productId = e.ProductID;
      this.form.onlineRetailersConfig.onlineProductInfo.productName = e.ProductName;
      this.form.onlineRetailersConfig.onlineProductInfo.shopId = e.ShopID;
      this.form.onlineRetailersConfig.onlineProductInfo.shopName = e.ShopName;
      this.form.onlineRetailersConfig.onlineProductInfo.statusName = e.StatusName;
      this.form.onlineRetailersConfig.onlineProductInfo.productSkus = e.productSkus;
      this.seleceProduct.products.push(this.form.onlineRetailersConfig.onlineProductInfo);
      this.seleceProduct.dialogVisible = false;
    },
    saveConfig() {
      this.saveForm.posterUrl = this.addModel.ImgPath;
      this.$refs["saveForm"].validate(valid => {
        if (valid) {
          if (this.saveForm.id === null) {
            saveTaskConfig(this.saveForm).then(res => {
              if (res.m === 1) {
                if (res.d.bizCode === 1) {
                  this.$message.success("提交成功");
                  this.baskList();
                } else {
                  this.$message.error(res.d.msg);
                }
              } else {
                this.$message.error(res.m);
              }
            });
          } else {
            this.saveForm.updateType = 3;
            updateTaskConfig(this.saveForm).then(res => {
              if (res.m === 1) {
                if (res.d.bizCode === 1) {
                  this.$message.success("提交成功");
                  this.baskList();
                } else {
                  this.$message.error(res.d.msg);
                }
              } else {
                this.$message.error(res.m);
              }
            });
          }
        } else {
          return false;
        }
      });
    },
    changeReward() {
      if (this.form.taskNameType === 1 || this.form.taskNameType === 2) {
        this.form.regCardOrBonusPointsConfig.rewardType = []
        this.form.regCardOrBonusPointsConfig.taskPrice = null
        this.form.regCardOrBonusPointsConfig.taskQuota = null
        this.form.regCardOrBonusPointsConfig.taskTotalPrice = null
        this.form.regCardOrBonusPointsConfig.taskName = ""
      } else if (this.form.taskNameType === 3) {
        this.form.onlineRetailersConfig.rewardType = []
        this.form.onlineRetailersConfig.rewardGoods = null
        this.form.onlineRetailersConfig.rewardWay = []
        this.form.onlineRetailersConfig.rewardDivide = null
        this.form.onlineRetailersConfig.taskPrice = null
        this.form.onlineRetailersConfig.taskQuota = null
        this.form.onlineRetailersConfig.taskTotalPriceType = []
        this.form.onlineRetailersConfig.taskTotalPrice = null
        this.form.onlineRetailersConfig.taskName = ""
      }
      if (this.form.taskNameType === 1) {
        this.painting.views[0].text = '注册开卡有礼';
        this.painting.views[0].css.left = '550px';
      }
      if (this.form.taskNameType === 2) {
        this.painting.views[0].text = '消费积分有礼';
        this.painting.views[0].css.left = '550px';
      }
      if (this.form.taskNameType === 3) {
        this.painting.views[0].text = '电 商 有 礼';
        this.painting.views[0].css.left = '650px';
      }
    },
    changeTaskStep() {
      this.painting.views[8].text = this.form.taskStep
    },
    taskTimeChange(e) {
      if (e == null) {
        this.form.taskStartTime = null
        this.form.taskEndTime = null
      }
      if (e != null) {
        this.form.taskStartTime = this.$moment(new Date(e[0])).format('YYYY-MM-DD') + ' 00:00:00'
        this.form.taskEndTime = this.$moment(new Date(e[1])).format('YYYY-MM-DD') + ' 23:59:59'
        let taskStartTime2 = this.$moment(new Date(e[0])).format('YYYY-MM-DD')
        let taskEndTime2 = this.$moment(new Date(e[1])).format('YYYY-MM-DD')
        this.painting.views[1].text = taskStartTime2 + " 至 " + taskEndTime2
      }
      console.log(this.form.taskStartTime)
    },
    handleChangeId() {
      let elementById = document.getElementById("taskPriceId");
      if (elementById.value < 0) {
        this.form.regCardOrBonusPointsConfig.taskPrice = 0;
      }
      this.form.regCardOrBonusPointsConfig.taskTotalPrice = this.form.regCardOrBonusPointsConfig.taskPrice * this.form.regCardOrBonusPointsConfig.taskQuota;
    },
    handleChangeTaskPriceTwoId() {
      let elementById = document.getElementById("taskPriceTwoId");
      if (elementById.value < 0) {
        this.form.onlineRetailersConfig.taskPrice = 0;
      }
      this.form.onlineRetailersConfig.taskTotalPrice = this.form.onlineRetailersConfig.taskPrice * this.form.onlineRetailersConfig.taskQuota;
    },
    handleChangeIdTwo() {
      let elementById = document.getElementById("taskQuotaId");
      if (elementById.value < 0) {
        this.form.regCardOrBonusPointsConfig.taskQuota = 0;
      }
      this.form.regCardOrBonusPointsConfig.taskTotalPrice = this.form.regCardOrBonusPointsConfig.taskPrice * this.form.regCardOrBonusPointsConfig.taskQuota;
    },
    handleChangeTaskQuotaTwoId() {
      let elementById = document.getElementById("taskQuotaTwoId");
      if (elementById.value < 0) {
        this.form.onlineRetailersConfig.taskQuota = 0;
      }
      this.form.onlineRetailersConfig.taskTotalPrice = this.form.onlineRetailersConfig.taskPrice * this.form.onlineRetailersConfig.taskQuota;
    },
    handleChangeIdThree() {
      let elementById = document.getElementById("examineMonthDayId");
      if (elementById.value < 0) {
        this.form.examineMonthDay = 0;
      }
      if (elementById.value > 31) {
        this.form.examineMonthDay = 31;
      }
    },
    handleChangeIdFour() {
      let elementById = document.getElementById("rewardDivideId");
      if (elementById.value < 0) {
        this.form.onlineRetailersConfig.rewardDivide = 0;
      }
      if (elementById.value > 100) {
        this.form.onlineRetailersConfig.rewardDivide = 100;
      }
    },
    handleChangeIdFive() {
      let elementById = document.getElementById("taskTotalPriceId");
      if (elementById.value < 0) {
        this.form.onlineRetailersConfig.taskTotalPrice = 0;
      }
    },
    baskList() {
      this.$router.push(`taskConfigList?mallID=${this.mallId}`);
    },
    next() {
      this.$refs["form"].validate(valid => {
        if (valid) {
          this.saveForm = this.form
          this.active = 2;
        } else {
          return false;
        }
      });
    },
    createSelectShopId(shopIds) {
      let temp = [];
      for (let x of shopIds) {
        temp.push({ ID: x });
      }
      return temp;
    },
    qryDetail() {
      qryTaskConfigDetail(this.qryForm).then(res => {
        if (res.m === 1) {
          if (res.d.bizCode === 1) {
            this.form = res.d.data
            this.form.taskStartTime = res.d.data.taskStartTimeStr
            this.form.taskEndTime = res.d.data.taskEndTimeStr
            this.taskTime.push(res.d.data.taskStartTimeStr)
            this.taskTime.push(res.d.data.taskEndTimeStr)
            this.form.storeIds = res.d.data.storeIds
            if (res.d.data.posterUrl !== null) {
              this.addModel.ImgPath = res.d.data.posterUrl;
              this.painting.background = formatImgUrlV2(this.addModel.ImgPath)
            }
            if (this.form.taskNameType === 1) {
              this.painting.views[0].text = '注册开卡有礼';
              this.painting.views[0].css.left = '550px';
            }
            if (this.form.taskNameType === 2) {
              this.painting.views[0].text = '消费积分有礼';
              this.painting.views[0].css.left = '550px';
            }
            if (this.form.taskNameType === 3) {
              this.painting.views[0].text = '电 商 有 礼';
              this.painting.views[0].css.left = '650px';
            }
            this.painting.views[1].text = this.dateFormat(res.d.data.taskStartTime) + " 至 " + this.dateFormat(res.d.data.taskEndTime)
            if (res.d.data.onlineRetailersConfig === null) {
              this.form.onlineRetailersConfig = this.saveForm.onlineRetailersConfig
            }
            if (res.d.data.regCardOrBonusPointsConfig === null) {
              this.form.regCardOrBonusPointsConfig = this.saveForm.regCardOrBonusPointsConfig
            }
            this.painting.views[2].text = this.form.spreadSpeech
            this.painting.views[8].text = this.form.taskStep
            this.seleceShop = {
              dialogVisible: false,
              SelectShop: this.createSelectShopId(this.form.storeIds)
            };
            if (res.d.data.onlineRetailersConfig !== null) {
              this.seleceProduct.products.push(this.form.onlineRetailersConfig.onlineProductInfo);
            }
          } else {
            this.$message.error(res.d.msg);
            this.baskList()
          }
        } else {
          this.$message.error(res.e);
          this.baskList()
        }
      })
    },
    dateFormat(e) {
      if (e !== null) {
        return moment(e).format('YYYY-MM-DD')
      } else {
        return null
      }
    },
    qryBaseConfigDetail() {
      qryBaseConfig({ MallID: this.mallId }).then(res => {
        if (res.m === 1) {
          if (res.d.bizCode === 1) {
            this.baseConfigForm = res.d.data
          } else {
            this.$message.error(res.d.msg);
          }
        } else {
          this.$message.error(res.e);
        }
      })
    },
    changeReway() {
      this.form.onlineRetailersConfig.rewardDivide = null
      this.form.onlineRetailersConfig.taskTotalPriceType = []
      this.form.onlineRetailersConfig.taskPrice = null
      this.form.onlineRetailersConfig.taskQuota = null
      this.form.onlineRetailersConfig.taskTotalPrice = null
    },
    changeTotalPriceType() {
      this.form.onlineRetailersConfig.taskTotalPrice = null
    }
  },
  mounted() {
    this.seleceShop = {
      dialogVisible: false,
      SelectShop: []
    };
    if (this.$route.query.id) {
      this.qryForm.id = Number(this.$route.query.id)
      this.saveForm.id = Number(this.$route.query.id)
      this.qryDetail();
    }
    this.qryBaseConfigDetail()
  },
  created() {
  },
  computed: {
    ...mapGetters(["mallId"])
  },
};
</script>
<style scoped>
.mg-search-box {
  margin-left: 60px;
  width: 67%;
}

.top20 {
  margin-top: 20px;
  margin-left: 170px;
  margin-bottom: 20px;
}

.spanInput {
  font-size: 12.5px;
  color: #606266;
}

.portlet-title {
  /*margin-bottom: 10px;*/
  padding: 0 20px;
  /*background: #eee;*/
  color: #666;
  font-size: 20px;
  /*line-height: 40px;*/
}
</style>