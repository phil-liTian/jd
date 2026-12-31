<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>券码导出</h1>
      </div>
      <div class="mg-con-box">
        <el-form ref="form" :model="form" label-width="230px" size="large">
          <el-form-item label="券模板名称" prop="couponRuleDto.name">
            {{ form.couponRuleDto.name }}
          </el-form-item>
          <el-form-item label="券模板ID" prop="couponRuleDto.ruleNo">
            {{ form.couponRuleDto.ruleNo }}
          </el-form-item>
          <el-form-item label="当前可用库存" prop="couponRuleDto.storeOverCount">
            {{ form.couponRuleDto.storeOverCount }} 张
          </el-form-item>

          <div class="coupon-title">
            券码导出
            <span class="tab-tip">
              (用户可凭此券码在券包“添加券”中输入并添加后，此用户将获得该券。每个券码只可被一个用户添加，添加券后方可使用。)
            </span>
          </div>

          <el-form-item label="共生成券码" prop="codePutInInfoDto.storeCount">
            <span class="div-left-width">{{ form.codePutInInfoDto.storeCount }} 张</span>
            <span class="div-left-width mg-l-10">
              <el-button
                type="primary"
                size="small"
                :loading="loading"
                @click="changeStoreShow(1)"
                v-if="checkPermission('couponcode_export_setting')"
                >+增加</el-button
              >
              <el-button
                type="primary"
                size="small"
                :loading="loading"
                @click="exportPureCode(1)"
                v-if="checkPermission('couponcode_export_setting')"
                >↓导出券码</el-button
              >
              <el-button
                type="primary"
                size="small"
                :loading="loading"
                @click="exportScanCode(1)"
                v-if="checkPermission('couponcode_export_setting')"
                >↓导出可扫码券码</el-button
              >
            </span>

            <p class="tab-tip">此处生成券码即会占用该券模板的可用库存</p>
          </el-form-item>

          <el-form-item label="已添加至用户券包" prop="codePutInInfoDto.useCount">
            <span class="div-left-width">{{ getCodePutInUseStore() }} 张</span>
            <span class="div-left-width mg-l-10">
              <el-button type="primary" size="small" :loading="loading" @click="exportPureCode(2)"
                >↓导出券码</el-button
              >
            </span>

            <p class="tab-tip">用户已将券码添加至券包的数量</p>
          </el-form-item>

          <el-form-item label="未添加至用户券包" prop="codePutInInfoDto.remnantCount">
            <span class="div-left-width">{{ form.codePutInInfoDto.remnantCount }} 张</span>
            <span class="div-left-width mg-l-10">
              <el-button
                type="primary"
                size="small"
                :loading="loading"
                @click="changeStoreShow(2)"
                v-if="checkPermission('couponcode_export_setting')"
                >-减少</el-button
              >
              <el-button
                type="primary"
                size="small"
                :loading="loading"
                @click="exportPureCode(3)"
                v-if="checkPermission('couponcode_export_setting')"
                >↓导出券码</el-button
              >
              <el-button
                type="primary"
                size="small"
                :loading="loading"
                @click="exportScanCode(3)"
                v-if="checkPermission('couponcode_export_setting')"
                >↓导出可扫码券码</el-button
              >
            </span>

            <p class="tab-tip">
              导出券码：纯字母+数字券码，用户可在券包输入或扫此券码生成的二维码添加此券至券包
            </p>

            <p class="tab-tip">
              导出可扫码券码：导出内容为链接地址，可以此链接生成二维码，用户使用微信、支付宝等扫一扫功能，扫码后“确认添加”则直接添加至券包
            </p>
          </el-form-item>

          <el-form-item label="特别注意">
             <label slot="label" class="color-red">特别注意</label>
            <span class="tab-tip"
              >此券码不可直接核销使用，必须被某用户添加至券包，成功添加后即刻作废，确保添加券的用户对此券的唯一所有权，并且每张券都可追溯券的所属用户及完整的券生命周期信息</span
            >
          </el-form-item>

          <div class="coupon-title">
            领取码设置
            <span class="tab-tip"
              >用户可凭领取码在限定条件内，在券包“添加券”中获取一张该券。每个领取码非唯一领取资格。可将领取码以线下海报、线上图片、广告、直播答题答案形式等多媒介进行传播</span
            >
          </div>

          <el-table v-loading="loading" :data="table.pageData" ref="multipleTable" stripe>
            <el-table-column
              prop="remark"
              label="后台备注"
              width="280"
              show-overflow-tooltip
            ></el-table-column>
            <el-table-column
              prop="code"
              label="领取码"
              min-width="180"
              show-overflow-tooltip
            ></el-table-column>
            <el-table-column
              prop="storeCount"
              label="券投放上限"
              min-width="100"
              show-overflow-tooltip
            ></el-table-column>
            <el-table-column
              prop="userGetCount"
              label="每人领取上限(次)"
              min-width="130"
              show-overflow-tooltip
            ></el-table-column>
            <el-table-column prop="activeTimeDesc" label="有效期" width="310">
              <template slot-scope="scope">
                {{ formatValidateDesc(scope.row) }}
              </template>
            </el-table-column>
            <el-table-column prop="createTimeDesc" label="创建时间" width="260">
              <template slot-scope="scope">
                {{ formatCreateTimeDesc(scope.row) }}
              </template>
            </el-table-column>
            <el-table-column prop="operation" label="操作" fixed="right" width="100">
              <template slot-scope="scope">
                <el-button
                  type="text"
                  class="status-blue"
                  size="small"
                  :loading="loading"
                  @click="updateSettingGetCodeRuleDialog(scope.row)"
                  v-if="checkPermission('couponcode_export_setting')"
                  >编辑</el-button
                >
              </template>
            </el-table-column>
          </el-table>

          <p class="tab-tip mg-t-10 mg-b-10">一个券模板最多创建5个领取码</p>

          <p class="tab-tip mg-b-10">
            券包添加券地址为：{{ couponUrl }}{{ this.mallId }}/mycoupon/index?code=
          </p>

          <p class="tab-tip mg-b-10">
            可直接将上述地址生成二维码，用户使用微信等“扫一扫”即可打开券包的“添加券”页面，用户输入后可确认添加获得券；也可在“code=”后加上领取码，则用户扫码后打开的券添加弹窗中将直接带入领取码，点击领取即可
          </p>

          <el-button
            type="primary"
            size="small"
            :loading="loading"
            @click="addSettingGetCodeRuleDialog()"
            >+新增领取码</el-button
          >
        </el-form>
      </div>
    </div>

    <!--增加库存-->
    <el-dialog :title="getStoreKeyDesc() + '库存'" :visible.sync="dialogStoreVisible" width="600px">
      <el-form
        :model="cprData"
        label-width="100px"
        ref="cprData"
        :rules="cprRules"
        key="cprData"
        size="large"
      >
        <el-form-item label="库存" prop="changeStore">
          <el-input
            placeholder="请输入大于0的整数"
            v-model="cprData.changeStore"
            type="number"
            clearable
          >
          </el-input>
          <p class="tab-tip">请输入要{{ getStoreKeyDesc() }}的库存数量（大于0的整数）</p>
        </el-form-item>
      </el-form>
      <div slot="footer" class="dialog-footer">
        <el-button @click="dialogStoreVisible = false" :loading="this.loading">取 消</el-button>
        <el-button type="primary" @click="saveStoreData()" :loading="this.loading">确 定</el-button>
      </div>
    </el-dialog>

    <!--领取码新增/设置-->
    <el-dialog title="领取码设置" :visible.sync="dialogGetCodeSettingVisible" width="800px">
      <el-form
        :model="getCodeData"
        label-width="120px"
        ref="getCodeData"
        :rules="getCodeRules"
        key="getCodeData"
        size="large"
      >
        <el-form-item label="后台备注" prop="remark">
          <el-input
            placeholder="仅用作此处后台区分展示"
            maxlength="30"
            v-model="getCodeData.remark"
            clearable
          >
          </el-input>
        </el-form-item>
        <el-form-item label="领取码" prop="code">
          <el-input
            placeholder="用户凭此码在券包“添加券”中获得券，不超过8个字"
            v-model="getCodeData.code"
            maxlength="8"
            clearable
          >
          </el-input>
          <span class="tab-tip color-red" v-if="getCodeRuleRepeatData.showTip">
            {{ getCodeRuleRepeatData.tip }}
            <a
              class="color-blue"
              v-if="getCodeRuleRepeatData.showViewBtn"
              @click="viewGcrRepeat(getCodeRuleRepeatData.repeatRuleId)"
              >点击查看</a
            >
          </span>
        </el-form-item>
        <el-form-item label="券投放上限" prop="store">
          <el-col :span="15">
            <el-input placeholder="投放上限" v-model="getCodeData.store" type="number" clearable>
            </el-input>
          </el-col>
          <el-col :span="6" :offset="2">
            <span class="tab-tip">已领取 {{ getCodeData.useStore }} 张</span>
          </el-col>
        </el-form-item>
        <el-form-item label="每人领取上限" prop="userGetCount">
          <el-input
            placeholder="每个人最多能领取几张券"
            v-model="getCodeData.userGetCount"
            type="number"
            clearable
          >
          </el-input>
        </el-form-item>
        <el-form-item label="有效期" prop="validate">
          <el-date-picker
            style="width: 100%"
            v-model="getCodeData.validate"
            type="datetimerange"
            range-separator="至"
            start-placeholder="开始日期"
            end-placeholder="结束日期"
            value-format="yyyy-MM-dd HH:mm:ss"
          >
          </el-date-picker>
        </el-form-item>
      </el-form>
      <div slot="footer" class="dialog-footer">
        <el-button @click="dialogGetCodeSettingVisible = false">取 消</el-button>
        <el-button type="primary" @click="saveGetCodeRuleData()">确 定</el-button>
      </div>
    </el-dialog>

    <!--设置小程序跳转（注：小程序那边提供的组件是html的，无法接入vue，沟通后由自己写一个组件用）-->
    <el-dialog title="设置小程序跳转" :visible.sync="dialogLiteappVisible" width="600px">
      <p class="tab-tip mg-b-10">业务二维码扫码后打开的小程序</p>
      <el-form
        :model="liteappData"
        :rules="liteappRules"
        label-width="100px"
        ref="liteappData"
        key="liteappData"
        size="large"
      >
        <el-form-item label="业务" prop="selectBusiness">
          <el-select v-model="liteappData.selectBusiness" style="width: 80%" :disabled="true">
            <el-option
              :value="item.id"
              v-bind:key="item.id"
              :label="item.name"
              v-for="item in liteappData.businessList"
            ></el-option>
          </el-select>
        </el-form-item>
        <el-form-item label="打开环境" prop="selectedEnvironment">
          <el-select v-model="liteappData.selectedEnvironment" style="width: 80%">
            <el-option
              :value="item.id"
              v-bind:key="item.id"
              :label="item.name"
              v-for="item in liteappData.environmentList"
            ></el-option>
          </el-select>
        </el-form-item>
        <el-form-item label="小程序" prop="selectedMiniId">
          <el-select v-model="liteappData.selectedMiniId" style="width: 80%">
            <el-option
              :value="item.ID"
              v-bind:key="item.ID"
              :label="item.Name"
              v-for="item in liteappData.appList"
            ></el-option>
          </el-select>
        </el-form-item>
      </el-form>
      <p class="tab-tip mg-b-10">
        请谨慎操作，设计支付的业务需要先确认该小程序完成配置后再修改，避免业务停摆
      </p>
      <div slot="footer" class="dialog-footer">
        <el-button @click="dialogLiteappVisible = false" :loading="this.loading">取 消</el-button>
        <el-button type="primary" @click="saveBusinessMiniAppData()" :loading="this.loading"
          >确 定</el-button
        >
      </div>
    </el-dialog>
  </div>
</template>

<script>
import {
  getRulePutInfo,
  addCodePutInInfo,
  updateCodePutInStore,
  addGetCodeGetInfo,
  updateGetCodeGetInfo,
  getGetCodeGetById,
  exportCode
} from "@/api/couponcodeexport";
import {
  //小程序环境配置
  getBusinessMiniAppData,
  getLiteAppMalls,
  saveBusinessMiniAppData
} from "@/api/liteapp";
import { formatTime, liteappBusinessType, liteappEnvironmentType } from "@/utils/common";
import { mapGetters } from "vuex";
import config from "@/utils/config";
export default {
  data() {
    //券码导出 库存文本框校验
    var checkCodePutInStore = (rule, value, callback) => {
      if (!value) {
        return callback(Error("请输入要变更的库存数量"));
      }

      var numRe = new RegExp(/^[0-9]*$/);
      if (!numRe.test(value)) {
        return callback(Error("请输入整数值"));
      }

      if (value < 0) {
        return callback(new Error("要变更的库存必须要大于0"));
      }

      if (value > 100000) {
        return callback(new Error("要变更的库存不能大于100000"));
      }

      //减少库存
      if (this.dialogStoreType == 2) {
        if (!this.haveCodePutIn()) {
          return callback(new Error("您还未配置过库存，无法减少"));
        }
        if (value > this.form.codePutInInfoDto.remnantCount) {
          return callback(
            new Error("要减少的库存不能大于" + this.form.codePutInInfoDto.remnantCount)
          );
        }
      } else {
        //增加库存
        if (value > this.form.couponRuleDto.storeOverCount) {
          return callback(
            new Error("要变更的库存不能大于" + this.form.couponRuleDto.storeOverCount)
          );
        }
      }

      return callback();
    };
    //领取码 库存文本框校验
    var checkGetCodeStore = (rule, value, callback) => {
      if (!value) {
        return callback(Error("请输入券投放上限"));
      }

      var numRe = new RegExp(/^[0-9]*$/);
      if (!numRe.test(value)) {
        return callback(Error("请输入整数值"));
      }

      if (value < 0) {
        return callback(new Error("券投放上限必须要大于0"));
      }
      //变更的库存（大于0表示是增加，小于0表示是减少）
      var changeCount = value - this.getCodeData.store;

      //编辑
      if (this.dialogGetCodeSettingType == 2) {
        if (value < this.getCodeData.useStore) {
          return callback(new Error("投放上限不可小于已领取数量"));
        }

        if (changeCount > this.form.couponRuleDto.storeOverCount) {
          return callback(new Error("券投放上限不能大于" + this.form.couponRuleDto.storeOverCount));
        }
      }
      //新增
      else {
        if (value > this.form.couponRuleDto.storeOverCount) {
          return callback(new Error("券投放上限不能大于" + this.form.couponRuleDto.storeOverCount));
        }
      }

      return callback();
    };
    return {
      couponUrl: config.couponUrl,
      form: {
        couponRuleDto: {
          ruleId: 0,
          ruleNo: null,
          name: null,
          storeCount: 0,
          storeOverCount: 0
        },
        codePutInInfoDto: {
          id: 0,
          mallId: 0,
          ruleId: 0,
          picmId: 0,
          storeCount: 0,
          remnantCount: 0
        }
      },
      table: {
        pageData: []
      },
      loading: false,
      //券码导出设置主键ID
      cprId: 0,
      cprData: {
        changeStore: 0
      },
      //领取码重复
      getCodeRuleRepeatData: {
        repeatRuleNo: "",
        tip: "",
        showTip: false,
        showViewBtn: false
      },
      //券码导出 变更库存弹窗
      dialogStoreVisible: false,
      //券码导出 库存弹窗类别（1：增加库存，2：减少库存）
      dialogStoreType: 1,
      //领取码 设置弹窗
      dialogGetCodeSettingVisible: false,
      //领取码 设置弹窗类别（1：新增，2：编辑）
      dialogGetCodeSettingType: 1,
      //设置小程序跳转 设置弹窗
      dialogLiteappVisible: false,
      //设置小程序数据
      liteappData: {
        selectedEnvironment: 1,
        selectedMiniId: null,
        selectBusiness: 2,
        environmentList: [],
        businessList: [],
        appList: []
      },
      getCodeData: {
        id: 0,
        mallId: 0,
        ruleId: 0,
        ruleNo: null,
        store: 0,
        remnant: 0,
        useStore: 0,
        code: null,
        userGetCount: 0,
        validate: [],
        activeTime: null,
        expireTime: null,
        remark: null
      },
      cprRules: {
        changeStore: [
          { required: true, message: "请输入要变更的库存数量", trigger: "blur" },
          { validator: checkCodePutInStore, trigger: "blur" }
        ]
      },
      getCodeRules: {
        remark: [{ required: true, message: "请输入后台备注", trigger: "blur" }],
        code: [{ required: true, message: "请输入领取码", trigger: "blur" }],
        store: [
          { required: true, message: "请输入券投放上限", trigger: "blur" },
          { validator: checkGetCodeStore, trigger: "blur" }
        ],
        userGetCount: [{ required: true, message: "请输入每人领取上限", trigger: "blur" }],
        validate: [{ required: true, message: "请设置有效期", trigger: "blur" }]
      },
      liteappRules: {
        selectBusiness: [{ required: true, message: "请选择业务", trigger: "blur" }],
        selectedEnvironment: [{ required: true, message: "请选择打开环境", trigger: "blur" }],
        selectedMiniId: [{ required: true, message: "请选择小程序", trigger: "blur" }]
      }
    };
  },
  created() {
    this.getInfo();
  },
  mounted() {
    this.liteappData.businessList = liteappBusinessType;
    this.liteappData.environmentList = liteappEnvironmentType;
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  methods: {
    formatTime(time) {
      return formatTime(time, "yyyy-MM-dd HH:mm:ss");
    },
    getInfo() {
      let data = {
        mallId: this.mallId,
        ruleNo: this.$route.query.ruleNo,
        platformType: this.$route.query.platformType
      };
      this.loading = true;
      getRulePutInfo(data).then(res => {
        this.loading = false;
        if (res.m == 1 && res.d.bizCode == 1 && !!res.d.data) {
          if (res.d.data.couponRuleDto != null) {
            this.form.couponRuleDto = res.d.data.couponRuleDto;
          }
          if (res.d.data.codePutInInfoDto != null) {
            this.form.codePutInInfoDto = res.d.data.codePutInInfoDto;
          }
          this.table.pageData = res.d.data.codeRuleDtos;
        } else {
          this.$message({
            message: "获取数据失败，请刷新页面后重试",
            type: "error",
            duration: 5000
          });
        }
      });
    },
    //领取码列表-有效期描述
    formatValidateDesc(data) {
      return data.activeTime + " ~ " + data.expireTime;
    },
    //领取码列表-创建时间描述
    formatCreateTimeDesc(data) {
      var desc = data.createTime;
      if (data.creator) {
        desc = desc + " " + data.creator;
      }
      return desc;
    },
    //新增领取码弹窗
    addSettingGetCodeRuleDialog() {
      if (this.getCodeData.id > 0) {
        this.getCodeData.id = 0;
        this.getCodeData.ruleId = 0;
        this.getCodeData.ruleNo = null;
        this.getCodeData.store = 0;
        this.getCodeData.remnant = 0;
        this.getCodeData.useStore = 0;
        this.getCodeData.code = null;
        this.getCodeData.userGetCount = 0;
        this.getCodeData.validate = [];
        this.getCodeData.activeTime = null;
        this.getCodeData.expireTime = null;
        this.getCodeData.remark = null;
      }

      this.settingGetCodeRuleShow(1);
    },
    //修改领取码弹窗
    updateSettingGetCodeRuleDialog(data) {
      this.getCodeData.id = data.id;
      this.getCodeData.store = data.storeCount;
      this.getCodeData.remnant = data.remnantCount;
      this.getCodeData.useStore = data.storeCount - data.remnantCount;
      this.getCodeData.code = data.code;
      this.getCodeData.userGetCount = data.userGetCount;
      this.getCodeData.validate = [
        this.formatTime(data.activeTime),
        this.formatTime(data.expireTime)
      ];
      this.getCodeData.activeTime = data.activeTime;
      this.getCodeData.expireTime = data.expireTime;
      this.getCodeData.remark = data.remark;

      this.settingGetCodeRuleShow(2);
    },
    //显示领取码设置弹窗
    settingGetCodeRuleShow(type) {
      this.dialogGetCodeSettingVisible = true;
      this.dialogGetCodeSettingType = type;
    },
    //保存领取码设置信息
    saveGetCodeRuleData() {
      this.$refs.getCodeData.validate(valid => {
        if (!valid) {
          return false;
        }

        this.getCodeData.mallId = this.mallId;
        this.getCodeData.activeTime = this.getCodeData.validate[0];
        this.getCodeData.expireTime = this.getCodeData.validate[1];

        if (this.dialogGetCodeSettingType == 1) {
          this.addSettingGetCodeRule();
        } else {
          this.updateSettingGetCodeRule();
        }
      });
    },
    //新增领取码规则
    addSettingGetCodeRule() {
      this.getCodeData.ruleId = this.form.couponRuleDto.ruleId;
      this.getCodeData.ruleNo = this.form.couponRuleDto.ruleNo;
      this.loading = true;
      addGetCodeGetInfo(this.getCodeData).then(res => {
        this.loading = false;
        if (res.m == 1 && res.d.bizCode == 1) {
          this.dialogGetCodeSettingVisible = false;
          this.$message({ message: "保存成功", type: "success", duration: 3000 });

          this.getInfo();
        } else {
          this.getCodeRuleRepeat(res.d.data);
          this.$message.error(`保存失败：${res.d.msg}`);
        }
      });
    },
    //修改指定领取码规则
    updateSettingGetCodeRule() {
      this.loading = true;

      updateGetCodeGetInfo(this.getCodeData).then(res => {
        this.loading = false;
        if (res.m == 1 && res.d.bizCode == 1) {
          this.dialogGetCodeSettingVisible = false;
          this.$message({ message: "保存成功", type: "success", duration: 3000 });

          this.getInfo();
        } else {
          this.getCodeRuleRepeat(res.d.data);
          this.$message.error(`保存失败：${res.d.msg}`);
        }
      });
    },
    //领取码-查看重复
    viewGcrRepeat() {
      var url =
        "./codeexport?mallID=" +
        this.mallId +
        "&ruleNo=" +
        this.getCodeRuleRepeatData.repeatRuleNo +
        "&platformType=" +
        this.$route.query.platformType;
      const newUrl = this.$router.resolve({ path: url });
      window.open(newUrl.href, "_blank");
    },
    //领取码-重复结果处理
    getCodeRuleRepeat(repeatData) {
      this.getCodeRuleRepeatData.repeatRuleNo = "";
      this.getCodeRuleRepeatData.tip = "";
      this.getCodeRuleRepeatData.showTip = false;
      this.getCodeRuleRepeatData.showViewBtn = false;

      if (!repeatData) {
        return;
      }

      this.getCodeRuleRepeatData.repeatRuleNo = repeatData.ruleNo;
      this.getCodeRuleRepeatData.tip = this.getCodeRuleRepeatTit(repeatData);
      this.getCodeRuleRepeatData.showTip = true;

      this.getCodeRuleRepeatData.showViewBtn = !this.getCodeRuleRepeatSameRule(repeatData);
    },
    getCodeRuleRepeatTit(repeatData) {
      if (this.getCodeRuleRepeatSameRule(repeatData)) {
        return "当前配置的领取码已被“" + repeatData.remark + "”占用";
      }

      return "当前配置的领取码已被“" + repeatData.ruleName + "”-“" + repeatData.remark + "”占用";
    },
    //领取码重复对应券模板是否跟当前券模板是同一个
    getCodeRuleRepeatSameRule(repeatData) {
      return repeatData.ruleNo == this.form.couponRuleDto.ruleNo;
    },

    //获取券码导出 已添加至用户券包的数量
    getCodePutInUseStore() {
      if (this.form.codePutInInfoDto == null) {
        return 0;
      }

      return this.form.codePutInInfoDto.storeCount - this.form.codePutInInfoDto.remnantCount;
    },
    //增加/减少 库存 关键字描述
    getStoreKeyDesc() {
      return this.dialogStoreType == 1 ? "增加" : "减少";
    },
    //增加/减少 库存 显示操作框
    changeStoreShow(type) {
      this.dialogStoreVisible = true;
      this.dialogStoreType = type;
    },
    //增加/减少库存 保存数据
    saveStoreData() {
      this.$refs.cprData.validate(valid => {
        if (!valid) {
          return false;
        }

        if (this.dialogStoreType == 1) {
          this.saveAddStore();
        } else {
          this.saveMinusStore();
        }
      });
    },
    //增加库存 保存数据
    saveAddStore() {
      this.loading = true;
      if (this.haveCodePutIn()) {
        //有就修改库存
        this.updateCodePutInStore(Math.abs(this.cprData.changeStore));
      } else {
        //没有就新增
        this.addCodePutIn();
      }
    },
    //减少库存 保存数据
    saveMinusStore() {
      if (this.form.codePutInInfoDto.remnantCount <= 0) {
        this.$message.error("保存失败：可用库存不足");
      }

      this.loading = true;
      //修改库存
      this.updateCodePutInStore(-Math.abs(this.cprData.changeStore));
    },
    //新增券码导出配置
    addCodePutIn() {
      var addData = {
        mallId: this.mallId,
        ruleId: this.form.couponRuleDto.ruleId,
        ruleNo: this.form.couponRuleDto.ruleNo,
        addCount: this.cprData.changeStore
      };
      this.loading = true;
      addCodePutInInfo(addData).then(res => {
        this.loading = false;
        if (res.m == 1 && res.d.bizCode == 1) {
          this.dialogStoreVisible = false;
          this.$message({ message: "保存成功", type: "success", duration: 3000 });

          this.getInfo();
        } else {
          this.$message.error(`保存失败：${res.d.msg}`);
        }
      });
    },
    //变更券码导出配置的库存
    updateCodePutInStore(changeStore) {
      var updateDate = {
        id: this.form.codePutInInfoDto.id,
        mallId: this.mallId,
        changeCount: changeStore
      };
      updateCodePutInStore(updateDate).then(res => {
        this.loading = false;
        if (res.m == 1 && res.d.bizCode == 1) {
          this.dialogStoreVisible = false;
          this.$message({ message: "保存成功", type: "success", duration: 3000 });

          this.getInfo();
        } else {
          this.$message.error(`保存失败：${res.d.msg}`);
        }
      });
    },
    //是否配置过券码导出
    haveCodePutIn() {
      if (this.form.codePutInInfoDto.id > 0) {
        return true;
      }
      return false;
    },
    //导出纯券码
    exportPureCode(exportDataType) {
      this.exportCode(exportDataType, 1);
    },
    //导出可扫码券码
    exportScanCode(exportDataType) {
      this.exportCode(exportDataType, 2);
    },
    //导出券码
    exportCode(exportDataType, exportType) {
      if (!this.haveCodePutIn()) {
        this.$message.error(`您还未配置过库存，无法导出`);
        return;
      }
      var data = {
        id: this.form.codePutInInfoDto.id,
        mallId: this.mallId,
        exportDataType: exportDataType,
        exportType: exportType
      };

      exportCode(data).then(res => {
        this.loading = false;
        if (res.m == 1 && res.d.bizCode == 1) {
          this.$confirm("请等待一段时间后去下载页面下载", "提醒", {
            confirmButtonText: "去下载",
            cancelButtonText: "取消",
            type: "success"
          })
            .then(() => {
              window.open(
                config.couponMp +
                  "Export/List?mallID=" +
                  this.mallId +
                  "&__its=1&groupID=1"
              );
            })
            .catch(() => {});
        } else {
          this.$message.error(`导出失败：${res.d.msg}`);
        }
      });
    },

    //小程序-弹窗（此处接完但是废弃了，因为产品要改到猫酷券模板列表页面去处理，好坑）
    liteappSettingShow() {
      this.getBusinessMiniAppData();
    },
    //小程序-获取业务选择设置信息
    getBusinessMiniAppData() {
      var data = {
        MallId: this.mallId,
        CommonCodeBussiness: this.liteappData.selectBusiness,
        NeedPublished: true
      };
      this.loading = true;
      getBusinessMiniAppData(data).then(res => {
        if (res.m == 1) {
          this.liteappData.selectedEnvironment = res.d.SelectedEnvironment;
          this.liteappData.selectedMiniId = res.d.SelectedMiniId;

          //获取项目下所有小程序
          this.getLiteAppMalls();
        } else {
          this.$message.error(`获取小程序环境配置失败：${res.e}`);
        }
      });
    },
    //小程序-获取项目下所有小程序
    getLiteAppMalls() {
      getLiteAppMalls(this.mallId).then(res => {
        this.loading = false;
        if (res.m == 1) {
          this.dialogLiteappVisible = true;

          this.liteappData.appList = res.d;
        } else {
          this.$message.error(`获取小程序列表失败：${res.e}`);
        }
      });
    },
    //小程序-保存设置信息
    saveBusinessMiniAppData() {
      this.$refs.liteappData.validate(valid => {
        if (!valid) {
          return false;
        }

        var data = {
          MallId: this.mallId,
          CommonCodeBussiness: this.liteappData.selectBusiness,
          UseEnvironmentType: this.liteappData.selectedEnvironment,
          MiniId: this.liteappData.selectedMiniId
        };
        this.loading = true;
        saveBusinessMiniAppData(data).then(res => {
          this.loading = false;
          if (res.m == 1) {
            this.dialogLiteappVisible = false;
            this.$message({ message: "保存成功", type: "success", duration: 3000 });
          } else {
            this.$message.error(`保存小程序环境配置失败：${res.e}`);
          }
        });
      });
    }
  }
};
</script>

<style lang="scss">
.coupon-title {
  padding: 20px;
  font-size: 16px;
  color: #303133;
  line-height: 18px;
  .tab-tip {
    font-size: 13px;
  }
}
.tab-tip {
  font-size: 13px;
  line-height: normal;
  color: #909294;
}
.div-left-width {
  min-width: 100px;
}
.color-red {
  color: red;
}
.color-blue {
  color: #409eff;
}
</style>