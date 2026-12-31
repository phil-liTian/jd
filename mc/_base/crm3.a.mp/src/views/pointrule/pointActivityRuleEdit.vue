<template>
  <div class="app-container">
    <div class="pg-box">
      <page-head :name="title" :link="-1" />
      <div class="pg-edit-box">
        <el-form
          ref="form"
          :model="form"
          :rules="rules"
          label-width="170px"
          :disabled="this.isDetail"
        >
          <div>
            <el-row class="mg-b-10">
              <el-col :span="24" class="secondlevel-title mg-b-20">
                <strong>规则基础信息</strong>
              </el-col>
            </el-row>
            <el-row v-if="haveData">
              <el-col :span="span">
                <el-form-item label="规则编号">
                  <span>{{ id }}</span>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row>
              <el-col :span="span">
                <el-form-item label="规则名称" prop="ruleName">
                  <el-input
                    v-model.trim="form.ruleName"
                    :maxlength="20"
                    show-word-limit
                    clearable
                    autocomplete="off"
                    placeholder="请输入规则名称"
                  />
                </el-form-item>
              </el-col>
            </el-row>
          </div>
          <div class="mg-b-10">
            <el-row class="mg-b-10">
              <el-col :span="24" class="secondlevel-title mg-b-20">
                <strong>条件设置</strong>
              </el-col>
            </el-row>
            <el-row>
              <el-col :span="span">
                <el-form-item label="活动时间" prop="activityTime">
                  <el-date-picker
                    v-model="form.activityTime"
                    type="datetimerange"
                    value-format="yyyy-MM-dd HH:mm:ss"
                    :default-time="['00:00:00', '23:59:59']"
                    placeholder="选择日期时间"
                    style="width: 100%"
                  />
                </el-form-item>
              </el-col>
            </el-row>
            <el-row>
              <el-col :span="span">
                <el-form-item label="参与时间" prop="joinTime">
                  <el-radio-group v-model="form.joinTime">
                    <el-radio :label="1">全部</el-radio>
                    <el-radio :label="3">每周</el-radio>
                    <el-radio :label="2">每月</el-radio>
                  </el-radio-group>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row v-if="form.joinTime === 3">
              <el-col :span="16">
                <el-form-item prop="joinTimeDetail3">
                  <el-checkbox-group v-model="form.joinTimeDetail3">
                    <el-checkbox v-for="item in weeks" :key="item.Id" :label="item.id">{{
                      item.title
                    }}</el-checkbox>
                  </el-checkbox-group>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row v-if="form.joinTime === 2">
              <el-col :span="16">
                <el-form-item prop="joinTimeDetail2">
                  <el-checkbox-group v-model="form.joinTimeDetail2">
                    <el-checkbox v-for="item in months" :key="item.Id" :label="item.id">{{
                      item.title
                    }}</el-checkbox>
                  </el-checkbox-group>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row>
              <el-col :span="span">
                <el-form-item label="本人生日">
                  <el-select
                    v-model="form.birthdayType"
                    clearable
                    value-key="bdt"
                    placeholder="请选择"
                  >
                    <el-option label="生日当天" :value="1" />
                    <el-option label="生日当周" :value="3" />
                    <el-option label="生日当月" :value="2" />
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row>
              <el-col :span="span">
                <el-form-item label="子女生日">
                  <el-select
                    v-model="form.filialBirthdayType"
                    clearable
                    value-key="fbdt"
                    placeholder="请选择"
                  >
                    <el-option label="生日当天" :value="1" />
                    <el-option label="生日当周" :value="3" />
                    <el-option label="生日当月" :value="2" />
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row>
              <el-col :span="16">
                <el-form-item label="适用等级" prop="checkedCardIds">
                  <el-checkbox v-model="checkedAllCardIds" @change="handleCheckAllCardIdsChange"
                    >全选</el-checkbox
                  >
                  <div style="margin: 15px 0" />
                  <el-checkbox-group
                    v-model="form.checkedCardIds"
                    @change="handleCheckedCardIdsChange"
                  >
                    <el-checkbox v-for="card in cardList" :key="card.Id" :label="card.id">{{
                      card.title
                    }}</el-checkbox>
                  </el-checkbox-group>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row>
              <el-col :span="16">
                <el-form-item label="支付方式" prop="checkedPayTypes">
                  <el-checkbox v-model="form.allPayType" @change="handleCheckAllPayTypeChange"
                    >全选</el-checkbox
                  >
                  <span style="margin-left: 10px; color: gray">
                    若消费数据中包含多种支付方式，则每种支付方式均需命中，否则整笔交易无法享受此规则的多倍奖励；如全选则不校验支付方式条件。
                  </span>
                  <div style="margin: 15px 0" />
                  <el-checkbox-group
                    v-model="form.checkedPayTypes"
                    @change="handleCheckedPayTypesChange"
                  >
                    <el-checkbox
                      v-for="payType in enums.payTypeEnumList"
                      :key="payType.value"
                      :label="payType.value"
                      >{{ payType.label }}</el-checkbox
                    >
                  </el-checkbox-group>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row>
              <el-col :span="12">
                <el-form-item label="其他条件限制">
                  <el-button @click="handleAddExternalSystem">添加</el-button>
                </el-form-item>
                <el-form-item>
                  <el-table :data="form.externalSystems">
                    <el-table-column label="类型" prop="externalSystemTypeDesc" />
                    <el-table-column label="符合的规则Id" prop="externalTagDesc" />
                    <el-table-column label="操作">
                      <template slot-scope="scope">
                        <el-button
                          size="mini"
                          type="text"
                          @click="handleExternalSystemEdit(scope.$index, scope.row)"
                          >编辑</el-button
                        >
                        <el-button
                          size="mini"
                          type="text"
                          @click="handleExternalSystemDelete(scope.$index, scope.row)"
                          >删除</el-button
                        >
                      </template>
                    </el-table-column>
                  </el-table>
                </el-form-item>
              </el-col>
            </el-row>
          </div>
          <div class="mg-b-10">
            <el-row class="mg-b-10">
              <el-col :span="24" class="secondlevel-title mg-b-20">
                <strong>倍率设置</strong>
                <el-tooltip class="item" effect="dark" placement="top-start">
                  <i class="el-icon-warning-outline" />
                  <div slot="content">
                    1.规则匹配顺序：优先级按“商户层”>“业态层”>“项目层”；<br />
                    2.倍率计算出现积分小数，继承对应消费积分规则中计算方式，命中多个活动积分规则时，每个规则单独取整。
                  </div>
                </el-tooltip>
                <span style="color: red; font-size: 14px">（至少填写一个倍率规则）</span>
              </el-col>
            </el-row>
            <el-row>
              <el-col :span="12">
                <el-form-item label="商户层">
                  <el-button @click="addShopHandle">添加</el-button>
                </el-form-item>
                <el-form-item>
                  <el-table :data="form.shops">
                    <el-table-column label="商户名称" prop="name" show-overflow-tooltip />
                    <el-table-column label="" prop="" width="80px">
                      <template slot-scope="scope">
                        <span>共{{ scope.row.name.split(",").length }}家</span>
                      </template>
                    </el-table-column>
                    <el-table-column label="倍率" prop="multiple" />
                    <el-table-column label="操作">
                      <template slot-scope="scope">
                        <el-button size="mini" type="text" @click="editShopHandle(scope.$index)">
                          编辑
                        </el-button>
                        <el-button
                          size="mini"
                          type="text"
                          @click="deleteShopHandle(scope.$index, scope.row)"
                        >
                          删除
                        </el-button>
                      </template>
                    </el-table-column>
                  </el-table>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row>
              <el-col :span="12">
                <el-form-item label="业态层">
                  <el-button @click="handleAddCategory">添加</el-button>
                </el-form-item>
                <el-form-item>
                  <el-table :data="form.categories">
                    <el-table-column label="业态名称" prop="name" />
                    <el-table-column label="倍率" prop="multiple" />
                    <el-table-column label="操作">
                      <template slot-scope="scope">
                        <el-button
                          size="mini"
                          type="text"
                          @click="handleCategoryEdit(scope.$index, scope.row)"
                          >编辑</el-button
                        >
                        <el-button
                          size="mini"
                          type="text"
                          @click="handleCategoryDelete(scope.$index, scope.row)"
                          >删除</el-button
                        >
                      </template>
                    </el-table-column>
                  </el-table>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row>
              <el-col :span="8">
                <el-form-item label="项目层" prop="mallMultiple">
                  <el-input-number
                    v-model="form.mallMultiple"
                    :max="10000"
                    :precision="1"
                    :controls="false"
                    autocomplete="off"
                    style="width: 100%"
                    placeholder="请输入项目倍率，不填表示没有项目倍率"
                  />
                </el-form-item>
              </el-col>
            </el-row>
          </div>
          <div>
            <el-row class="mg-b-10">
              <el-col :span="24" class="secondlevel-title mg-b-20">
                <strong>其他设置</strong>
              </el-col>
            </el-row>
            <el-row>
              <el-col :span="span">
                <el-form-item label="是否可叠加" prop="enjoyAlone">
                  <el-radio-group v-model="form.enjoyAlone">
                    <el-radio :label="true">是</el-radio>
                    <el-radio :label="false">否</el-radio>
                  </el-radio-group>
                </el-form-item>
              </el-col>
            </el-row>

            <el-row>
              <el-col :span="span">
                <el-form-item label="参与次数限制" prop="isLimiteNum">
                  <el-radio-group v-model="form.isLimiteNum">
                    <el-radio :label="false">不限次</el-radio>
                    <el-radio :label="true">限次</el-radio>
                  </el-radio-group>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row>
              <el-col v-if="form.isLimiteNum" :span="5">
                <el-form-item prop="limiteType" label=" ">
                  <el-select v-model="form.limiteType" value-key="lt" placeholder="请选择">
                    <el-option label="活动期间每人" :value="1" />
                    <el-option label="活动期间每人每天" :value="2" />
                    <el-option label="活动期间每人每周" :value="3" />
                    <el-option label="活动期间每人每月" :value="4" />
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col v-if="form.isLimiteNum" :span="5">
                <el-form-item label-width="100px" label="最多参与" prop="limiteNum">
                  <el-input
                    v-model.number="form.limiteNum"
                    maxlength="2"
                    autocomplete="off"
                    placeholder="请输入限制次数"
                  >
                    <template slot="append">次</template>
                  </el-input>
                </el-form-item>
              </el-col>
            </el-row>

            <el-row>
              <el-col :span="15">
                <el-form-item label="活动积分清零时间" prop="activityClearTimeType">
                  <el-radio-group v-model="form.activityClearTimeType">
                    <el-radio :label="1">无需单独清零</el-radio>
                    <el-radio :label="2">在固定时间点清零</el-radio>
                    <el-radio :label="3">消费后在一定时长内清零（多少天后）</el-radio>
                  </el-radio-group>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row v-if="form.activityClearTimeType === 2">
              <el-col :span="span">
                <el-form-item label=" " prop="activityClearTime">
                  <div style="overflow: hidden">
                    <div style="float: left; width: 70%">
                      <el-date-picker
                        v-model="form.activityClearTime"
                        type="date"
                        value-format="yyyy-MM-dd HH:mm:ss"
                        placeholder="选择日期"
                        style="width: 100%"
                      />
                    </div>
                    <div style="float: left; margin-left: 10px; color: red">00:00:00</div>
                  </div>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row v-if="form.activityClearTimeType === 3">
              <el-col :span="span">
                <el-form-item label=" " prop="clearDelayDays">
                  <div style="overflow: hidden">
                    <div style="float: left; width: 70%">
                      <el-input
                        v-model.number="form.clearDelayDays"
                        maxlength="5"
                        autocomplete="off"
                        placeholder="请输入天数"
                      />
                    </div>
                    <div style="float: left; margin-left: 10px; color: red">天后的 00:00:00</div>
                  </div>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row v-if="activityRulesVersion == 2">
              <el-col>
                <el-form-item label="每人额外赠送积分最大值" prop="additionalGiveBonusMax">
                  <el-input-number
                    v-model="form.additionalGiveBonusMax"
                    placeholder=""
                    :controls="false"
                    :min="0"
                    :max="9999999999"
                  />
                </el-form-item>
              </el-col>
            </el-row>
          </div>
          <el-row v-show="!isDetail">
            <el-col :span="24">
              <el-form-item v-if="checkPermission('BonusActivityRuleEdit')" class="mg-t-30">
                <el-button type="primary" size="medium" :disabled="disabled" @click="save"
                  >提交</el-button
                >
                <el-button size="medium" :disabled="disabled" @click="cancel">取消</el-button>
              </el-form-item>
            </el-col>
          </el-row>
        </el-form>
        <el-button v-show="isDetail" size="medium" @click="cancel">取消</el-button>
      </div>
    </div>
    <!-- 添加商户、业态对话框 -->
    <div>
      <el-dialog
        :title="getDialogTitle()"
        :visible.sync="dialogFormVisible"
        :before-close="dialogFormCancel"
      >
        <div>
          <el-form ref="dialogForm" :model="dialogForm" :rules="rules" label-width="120px">
            <el-row v-if="dialogType === 1 || dialogType === 2">
              <el-col :span="12">
                <el-form-item label="倍率：" prop="multiple">
                  <el-input-number
                    v-model.number="dialogForm.multiple"
                    :max="10000"
                    :precision="1"
                    :controls="false"
                    autocomplete="off"
                    placeholder="请输入倍率"
                    style="width: 100%"
                  />
                </el-form-item>
              </el-col>
            </el-row>
            <el-row v-if="dialogType === 3">
              <el-col :span="12">
                <el-form-item label="类型：" prop="externalSystemType">
                  <el-select v-model="externalSystemType" value-key="est" placeholder="请选择">
                    <el-option
                      v-for="item in enums.externalSystemTypes"
                      :key="item.value"
                      :label="item.label"
                      :value="item.value"
                    />
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row v-if="dialogType === 1">
              <el-col :span="12">
                <el-form-item label="商户：" prop="shops">
                  <el-select
                    v-model="dialogForm.shops"
                    value-key="ss"
                    multiple
                    placeholder="请选择"
                    style="width: 100%"
                  >
                    <el-option
                      v-for="item in unSelectedShops"
                      :key="item.id"
                      :label="`${item.name}（${item.categoryName}）`"
                      :value="item.id"
                    />
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row v-else-if="dialogType === 2">
              <el-col :span="12">
                <el-form-item label="业态：" prop="categories">
                  <el-select
                    v-model="dialogForm.categories"
                    multiple
                    value-key="cs"
                    placeholder="请选择"
                    style="width: 100%"
                  >
                    <el-option
                      v-for="item in unSelectedCategories"
                      :key="item.id"
                      :label="item.name"
                      :value="item.id"
                    />
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row v-else-if="dialogType === 3">
              <el-col :span="16">
                <el-form-item label="符合的规则Id:" prop="externalTag" :rules="rules.externalTag">
                  <el-select
                    v-model="externalTag"
                    value-key="et"
                    multiple
                    filterable
                    allow-create
                    default-first-option
                    placeholder="请输入规则Id"
                  />

                  <!-- <div class="gray-tip notice" style="color:red">请输入IMS规则引擎列表基于“CRM会员消费积分”事件创建的规则id</div> -->
                </el-form-item>
                <span
                  :style="{
                    color: 'red',
                    whiteSpace: 'nowrap',
                    display: 'inline-block',
                    marginLeft: '120px'
                  }"
                >
                  请输入MA规则引擎列表基于"CRM会员消费积分"事件创建的规则id
                </span>
              </el-col>
            </el-row>
          </el-form>
        </div>
        <div slot="footer" class="dialog-footer">
          <el-button @click="dialogFormCancel">取 消</el-button>
          <el-button type="primary" @click="dialogConfirm">提 交</el-button>
        </div>
      </el-dialog>

      <select-shop
        ref="selectShopCom"
        :alldata="alldata"
        :selectedids="selectedids"
        :activeids="activeids"
        :is-remove-selected="isRemoveSelected"
        :is-edit="isEdit"
        :is-show-multiple="true"
        :multiple="curmultiple"
        @select="selectShopHandle"
      />
    </div>
  </div>
</template>

<script>
import { mapGetters } from "vuex";
import { externalSystemTypeEnum, payTypeEnum } from "@/utils/enum/enums";
import { getMemberCardConfigs } from "@/api/member";
import SelectShop from "@/components/SelectShop";
import {
  getBonusActivityCategoriesShops,
  updateBonusActivityRule,
  getBonusActivityRule,
  getBonusRuleSetting
} from "@/api/pointrule";
export default {
  name: "PointActivityRuleEdit",
  components: {
    SelectShop
  },
  props: {},
  data() {
    // 参与次数限制的输入次数验证
    const checkLimiteNum = (rule, value, callback) => {
      if (!Number.isInteger(value) || value <= 0 || value > 99) {
        return callback(new Error("请输入 1 - 99 内的限制次数"));
      }
      callback();
    };

    // 在固定时间点清零日期的验证
    const checkActivityClearTime = (rule, value, callback) => {
      if (value == undefined || value == "" || value == null) {
        return callback(new Error("请输入固定时间"));
      }
      if (new Date(value) <= new Date(this.form.activityTime[1])) {
        return callback(new Error("固定清零时间点必须要大于活动结束时间"));
      }
      callback();
    };

    // 一定时长后清零的天数配置的验证
    const checkClearDelayDays = (rule, value, callback) => {
      if (
        value == undefined ||
        value == null ||
        value == "" ||
        !Number.isInteger(value) ||
        value <= 0 ||
        value > 10000
      ) {
        return callback(new Error("请输入 1 - 10000 之间的整数"));
      }
      callback();
    };

    // 商户/业态/项目 倍率格式校验
    const checkMultiple = (rule, value, callback) => {
      if (value !== "" && value !== null && value !== undefined) {
        if (value <= 0 || value > 10000) {
          return callback(new Error("请输入 0 - 10000 之间的数（不包含0）"));
        }
      }
      callback();
    };

    return {
      alldata: [],
      selectedids: [], // 已选择过的，不能再选择的商户
      activeids: [], // 需要高亮的商户
      selectedidarr: [], // 选择的所有数据
      isRemoveSelected: false,
      curmultiple: "", // 编辑的时候，当前的倍率
      isEdit: false, // 是添加商户还是编辑商户
      disabled: false,
      span: 10,
      ht: 1, // 1新增，2编辑，3查看
      haveData: false, // 页面是否有数据（编辑和查看时有，新增时没有）
      isDetail: false, // 是否查看明细进入（true：查看明细）
      title: "", // 页面标题
      enums: {
        externalSystemTypes: [],
        payTypeEnumList: []
      },
      dialogForm: {
        multiple: undefined,
        shops: [],
        categories: []
      },
      dialogFormVisible: false,
      dialogType: 1, // 1是商户，2是业态，3是其它条件限制
      editIndex: -1, // 用来区分商户、业态弹框是编辑还是新增状态。-1：新增，>=0：编辑。
      form: {
        ruleName: "",
        activityTime: "",
        activityClearTime: "",
        activityClearTimeType: 1,
        additionalGiveBonusMax: undefined,
        birthdayType: "",
        filialBirthdayType: "",
        clearDelayDays: "",
        mallMultiple: undefined,
        endTime: "",
        joinTime: "",
        joinTimeDetail: [],
        joinTimeDetail2: [], // 每月选中值集合
        joinTimeDetail3: [], // 每周选中值集合
        checkedCardIds: [],
        enjoyAlone: false,
        shops: [], // [{ids:[], name:'', multiple:0}]
        categories: [],
        externalSystems: [],
        isLimiteNum: false,
        limiteType: "",
        limiteNum: "",
        allPayType: true,
        checkedPayTypes: []
      },

      cardList: [],
      checkedAllCardIds: false,
      shops: [], // 全部商户列表
      unSelectedShops: [], // 未被选择的商户列表
      categories: [], // 全部业态列表
      unSelectedCategories: [], // 未被选择的业态列表
      externalSystemType: 2,
      externalTag: [],
      weeks: [
        { id: 1, title: "周一" },
        { id: 2, title: "周二" },
        { id: 3, title: "周三" },
        { id: 4, title: "周四" },
        { id: 5, title: "周五" },
        { id: 6, title: "周六" },
        { id: 7, title: "周日" }
      ],
      months: [],
      rules: {
        ruleName: [{ required: true, message: "请输入规则名称", trigger: "blur" }],
        activityTime: [{ required: true, message: "请选择活动时间", trigger: "blur" }],
        joinTime: [{ required: true, message: "请选择参与时间", trigger: "change" }],
        joinTimeDetail2: [{ required: true, message: "请选择参与时间", trigger: "blur" }],
        joinTimeDetail3: [{ required: true, message: "请选择参与时间", trigger: "blur" }],
        checkedCardIds: [{ required: true, message: "请选择适用等级", trigger: "blur" }],
        checkedPayTypes: [{ required: true, message: "请选择支付方式", trigger: "blur" }],
        enjoyAlone: [{ required: true, message: "请选择是否可叠加", trigger: "change" }],
        activityClearTime: [
          {
            required: true,
            message: "请选择活动积分清零时间",
            trigger: "change"
          },
          { validator: checkActivityClearTime }
        ],
        multiple: [
          { required: true, message: "请输入倍率", trigger: "blur" },
          { validator: checkMultiple, trigger: "blur" }
        ],
        mallMultiple: [{ validator: checkMultiple, trigger: "blur" }],
        shops: [{ required: true, message: "请选择商户", trigger: "change" }],
        categories: [{ required: true, message: "请选择业态", trigger: "change" }],
        clearDelayDays: [
          { required: true, message: "请输入天数", trigger: "change" },
          { validator: checkClearDelayDays }
        ],
        limiteType: [{ required: true, message: "请选择类型", trigger: "blur" }],
        limiteNum: [
          { required: true, message: "请输入限制次数", trigger: "blur" },
          { validator: checkLimiteNum, trigger: "blur" }
        ]
      },
      activityRulesVersion: ""
    };
  },
  computed: {
    ...mapGetters(["groupId", "projectId"])
  },
  created() {},
  async mounted() {
    this.buildEnum();
    this.months = this.buildMonths();

    this.ht = this.$route.query.ht;
    this.haveData = this.ht == 2 || this.ht == 3;
    this.isDetail = this.ht == 3;
    this.getTitle();

    this.getSettingAsync();
    if (this.haveData) {
      this.id = Number(this.$route.query.id);
      await this.getMemberCardConfigsAsync();
      await this.getBonusActivityCategoriesShopsAsync();
      this.initForm();
    } else {
      await this.getMemberCardConfigsAsync();
      await this.getBonusActivityCategoriesShopsAsync();
      //支付方式，默认全选
      this.handleCheckAllPayTypeChange(true);
    }
  },
  methods: {
    cancelHandle() {
      this.dialogFormVisible = false;
    },
    confirmHandle() {
      this.dialogFormVisible = false;
    },
    // 介绍商户组件选择的数据
    selectShopHandle(data) {
      const { selectedids, selectednames, multiple } = data;
      const { isEdit, editIndex } = this;
      if (isEdit) {
        this.selectedidarr[editIndex] = selectedids;
        const form = _.cloneDeep(this.form);
        form.shops[editIndex] = { ids: selectedids, multiple, name: selectednames.join() };
        this.form = form;
      } else {
        selectedids.length && this.selectedidarr.push(selectedids);
        selectedids.length &&
          this.form.shops.push({ ids: selectedids, multiple, name: selectednames.join() });
      }
    },
    buildEnum() {
      if (this.enums.externalSystemTypes.length == 0) {
        this.enums.externalSystemTypes = externalSystemTypeEnum.getList();
      }
      if (this.enums.payTypeEnumList.length == 0) {
        this.enums.payTypeEnumList = payTypeEnum.getList();
      }
    },
    cancel() {
      this.$router.back();
    },
    // 弹窗标题
    getDialogTitle() {
      if (this.dialogType == 3) {
        return "新增其它条件限制";
      }
      return "新增";
    },
    // 获取页面标题
    getTitle() {
      if (this.ht == 1) {
        this.title = "新增";
      } else if (this.ht == 2) {
        this.title = "修改";
      } else if (this.ht == 3) {
        this.title = "查看";
      }
    },
    buildMonths() {
      const months = [];
      for (let index = 1; index <= 31; index++) {
        months.push({ id: index, title: `${index}日` });
      }
      return months;
    },
    // 会员卡选择框【单选】事件
    handleCheckedCardIdsChange(value) {
      const checkedCount = value.length;
      if (checkedCount == this.cardList.length) {
        this.checkedAllCardIds = true;
      } else {
        this.checkedAllCardIds = false;
      }
    },
    // 会员卡选择框【全选】事件
    handleCheckAllCardIdsChange(checkedAll) {
      if (checkedAll) {
        this.form.checkedCardIds = this.cardList.map(item => {
          return item.id;
        });
      } else {
        this.form.checkedCardIds = [];
      }
    },
    // 支付方式选择框【单选】事件
    handleCheckedPayTypesChange(value) {
      const checkedCount = value.length;
      if (checkedCount == this.enums.payTypeEnumList.length) {
        this.form.allPayType = true;
      } else {
        this.form.allPayType = false;
      }
    },
    // 支付方式选择框【全选】事件
    handleCheckAllPayTypeChange(checkedAll) {
      if (checkedAll) {
        this.form.checkedPayTypes = this.enums.payTypeEnumList.map(item => {
          return item.value;
        });
      } else {
        this.form.checkedPayTypes = [];
      }
    },
    // 添加商户
    handleAddShop() {
      this.unSelectedShops = this.shops.filter(t => !t.selected);
      this.dialogFormVisible = true;
      this.dialogType = 1;
    },
    // 新添加商户
    addShopHandle() {
      const { selectedidarr } = this;
      const arr = _.flatten(selectedidarr);
      this.isEdit = false;
      this.isRemoveSelected = true; // 添加把已选中的商户剔除不显示
      this.selectedids = [...arr];
      this.activeids = [];
      this.$refs.selectShopCom.show(false);
    },
    // 新编辑商户
    editShopHandle(index) {
      const { selectedidarr } = this;
      const selectids = selectedidarr.filter((item, xindex) => xindex !== index);
      const arr = _.flatten(selectids);
      this.isEdit = true;
      this.editIndex = index;
      this.isRemoveSelected = true; // 添加把已选中的商户剔除不显示
      this.selectedids = [...arr];
      this.activeids = selectedidarr[index];
      this.curmultiple = this.form.shops[index].multiple;
      this.$refs.selectShopCom.show(true);
    },
    // 新删除商户
    deleteShopHandle(index) {
      const { selectedidarr } = this;
      selectedidarr.splice(index, 1);
      this.form.shops.splice(index, 1);
    },
    // 编辑商户
    handleShopEdit(index, value) {
      this.editIndex = index;

      this.dialogForm = {
        multiple: value.multiple,
        shops: value.ids
      };

      const tempShops = _.cloneDeep(this.shops);

      value.ids.forEach(id => {
        const _index = tempShops.findIndex(t => t.id === id);
        if (_index > -1) {
          tempShops[_index].selected = false;
        }
      });

      this.unSelectedShops = tempShops.filter(t => !t.selected);

      this.dialogFormVisible = true;
      this.dialogType = 1;
    },
    // 删除商户
    handleShopDelete(index, value) {
      value.ids.forEach(id => {
        const _index = this.shops.findIndex(t => t.id == id);
        if (_index > -1) {
          this.shops[_index].selected = false;
        }
      });

      this.form.shops.splice(index, 1);
    },
    // 添加业态
    handleAddCategory() {
      this.dialogForm = {
        multiple: undefined,
        categories: [],
        originCategories: []
      };
      this.unSelectedCategories = this.categories.filter(t => !t.selected);
      this.dialogFormVisible = true;
      this.dialogType = 2;
    },
    // 编辑业态
    handleCategoryEdit(index, value) {
      this.editIndex = index;

      this.dialogForm = {
        multiple: value.multiple,
        categories: value.ids,
        originCategories: value.ids
      };

      const tempCategories = _.cloneDeep(this.categories);

      value.ids.forEach(id => {
        const _index = tempCategories.findIndex(t => t.id === id);
        if (_index > -1) {
          tempCategories[_index].selected = false;
        }
      });

      this.unSelectedCategories = tempCategories.filter(t => !t.selected);

      this.dialogFormVisible = true;
      this.dialogType = 2;
    },
    // 删除业态
    handleCategoryDelete(index, value) {
      value.ids.forEach(id => {
        const _index = this.categories.findIndex(t => t.id == id);
        if (_index > -1) {
          this.categories[_index].selected = false;
        }
      });

      this.form.categories.splice(index, 1);
    },
    // 添加其它条件限制
    handleAddExternalSystem() {
      this.dialogFormVisible = true;
      this.dialogType = 3;
    },
    // 编辑其它条件限制
    handleExternalSystemEdit(index, value) {
      this.editIndex = index;

      this.externalSystemType = value.externalSystemType;
      this.externalTag = value.externalTag;

      this.dialogFormVisible = true;
      this.dialogType = 3;
    },
    // 删除其它条件限制
    handleExternalSystemDelete(index, value) {
      this.externalTag = [];
      this.form.externalSystems.splice(index, 1);
    },
    dialogFormCancel() {
      this.dialogFormVisible = false;
      this.dialogForm = {};
      this.$refs.dialogForm.resetFields();
    },
    dialogConfirm() {
      this.$refs.dialogForm.validate(valid => {
        if (valid) {
          if (this.dialogType === 1) {
            const names = this.dialogForm.shops.map(item => {
              return this.shops.find(t => t.id == item).name;
            });
            const ids = this.dialogForm.shops;

            if (this.editIndex > -1) {
              this.form.shops.splice(this.editIndex, 1, {
                ids: ids,
                name: names.join("，"),
                multiple: this.dialogForm.multiple
              });
            } else {
              this.form.shops.push({
                ids: ids,
                name: names.join("，"),
                multiple: this.dialogForm.multiple
              });
            }
            // 修改未被选择的商户数组，移除已经被选择的商户
            ids.forEach(id => {
              const index = this.shops.findIndex(t => t.id === id);
              if (index > -1) {
                this.shops[index].selected = true;
              }
            });
          } else if (this.dialogType === 2) {
            const names = this.dialogForm.categories.map(item => {
              return this.categories.find(t => t.id == item).name;
            });
            const ids = this.dialogForm.categories;

            if (this.editIndex > -1) {
              this.form.categories.splice(this.editIndex, 1, {
                ids: ids,
                name: names.join("，"),
                multiple: this.dialogForm.multiple
              });
            } else {
              this.form.categories.push({
                ids: ids,
                name: names.join("，"),
                multiple: this.dialogForm.multiple
              });
            }
            // 修改未被选择的业态数组，移除已经被选择的业态
            const originIds = this.dialogForm.originCategories;
            if (originIds) {
              var notSelectedIds = originIds.filter(item => ids.indexOf(item) == -1);
              notSelectedIds.forEach(id => {
                const _index = this.categories.findIndex(t => t.id == id);
                if (_index > -1) {
                  this.categories[_index].selected = false;
                }
              });
            }

            ids.forEach(id => {
              const index = this.categories.findIndex(t => t.id == id);
              if (index > -1) {
                this.categories[index].selected = true;
              }
            });
          } else if (this.dialogType === 3) {
            const externalSystem = this.getExternalSystem();

            if (externalSystem.externalSystemType != 2) {
              this.$message.error("请选择类型");
              return;
            }
            if (!externalSystem.externalTag || externalSystem.externalTag.length == 0) {
              this.$message.error("请至少增加一个规则Id");
              return;
            }

            if (this.editIndex > -1) {
              this.form.externalSystems.splice(this.editIndex, 1, externalSystem);
            } else {
              this.form.externalSystems = [externalSystem];
            }
          }

          this.$refs.dialogForm.resetFields();
          this.dialogFormVisible = false;
          this.editIndex = -1;
        }
      });
    },
    getExternalSystem() {
      const externalSystem = {
        externalSystemType: this.externalSystemType,
        externalSystemTypeDesc: externalSystemTypeEnum
          .getList()
          .find(t => t.value == this.externalSystemType)?.label,
        externalTag: this.externalTag,
        externalTagDesc: "符合id为" + this.externalTag.join("、") + "MA规则的用户及消费"
      };
      return externalSystem;
    },
    // 保存
    save() {
      this.$refs.form.validate(async valid => {
        if (valid) {
          if (
            this.form.categories.length == 0 &&
            this.form.shops.length == 0 &&
            this.form.mallMultiple <= 0
          ) {
            this.$message.error("请至少添加一个商户倍率规则或业态倍率规则或项目倍率规则");
            return;
          }
          const param = {
            groupId: this.groupId,
            projectId: this.projectId,
            id: this.id,
            ruleName: this.form.ruleName,
            startTime: this.form.activityTime[0],
            endTime: this.form.activityTime[1],
            joinTime: this.form.joinTime,
            joinTimeDetail: this.getJoinTimeDetail(),
            birthdayType: this.form.birthdayType,
            filialBirthdayType: this.form.filialBirthdayType,
            mccIdList: this.form.checkedCardIds,
            categories: this.form.categories?.map(item => {
              return { iDList: item.ids, multiple: item.multiple };
            }),
            shops: this.form.shops?.map(item => {
              return { iDList: item.ids, multiple: item.multiple };
            }),
            enjoyAlone: this.form.enjoyAlone,
            multiple: this.form.mallMultiple,
            activityClearTimeType: this.form.activityClearTimeType,
            additionalGiveBonusMax: this.form.additionalGiveBonusMax,
            activityClearTime: this.form.activityClearTime,
            clearDelayDays: this.form.clearDelayDays,
            externalSystems: this.form.externalSystems,
            isLimiteNum: this.form.isLimiteNum,
            limiteType: this.form.limiteType,
            limiteNum: this.form.limiteNum,
            allPayType: this.form.allPayType ? 1 : 0,
            payTypeList: this.form.checkedPayTypes
          };
          this.disabled = true;
          const res = await updateBonusActivityRule(param);
          if (res.bizCode === 1) {
            const that = this;
            this.$message.success({
              message: "保存成功",
              onClose: () => {
                that.$router.push({
                  name: "pointActivityRules",
                  query: {
                    groupId: this.groupId,
                    projectId: this.projectId
                  }
                });
              }
            });
          } else {
            this.disabled = false;
            this.$message.error(res.msg);
          }
        }
      });
    },
    // 参与时间处理
    handleJoinTimeDetail(joinTime, joinTimeDetail) {
      if (joinTime == 2) {
        this.form.joinTimeDetail2 = joinTimeDetail;
      } else if (joinTime == 3) {
        this.form.joinTimeDetail3 = joinTimeDetail;
      }
    },
    // 获取选择的参与时间
    getJoinTimeDetail() {
      if (this.form.joinTime == 1) {
        return [];
      } else if (this.form.joinTime == 2) {
        return this.form.joinTimeDetail2;
      } else if (this.form.joinTime == 3) {
        return this.form.joinTimeDetail3;
      }
      return [];
    },
    // 编辑时，初始化数据
    async initForm() {
      const res = await getBonusActivityRule({ id: this.id });
      if (res.bizCode === 1) {
        this.form.ruleName = res.data.ruleName;
        this.form.activityTime = [res.data.startTime, res.data.endTime];
        this.form.joinTime = res.data.joinTimeType;
        this.form.joinTimeDetail = res.data.joinTimeDetail;
        this.handleJoinTimeDetail(res.data.joinTimeType, res.data.joinTimeDetail);
        this.form.birthdayType = res.data.birthdayType;
        if (this.form.birthdayType == 0) {
          this.form.birthdayType = "";
        }
        this.form.filialBirthdayType = res.data.filialBirthdayType;
        if (this.form.filialBirthdayType == 0) {
          this.form.filialBirthdayType = "";
        }
        this.form.checkedCardIds = res.data.mccIdList;
        this.form.mallMultiple = res.data.multiple == null ? undefined : res.data.multiple;
        this.form.enjoyAlone = res.data.enjoyAlone;
        this.form.activityClearTimeType = res.data.activityClearTimeType;
        this.form.additionalGiveBonusMax =
          res.data.additionalGiveBonusMax > 0 ? res.data.additionalGiveBonusMax : undefined;
        this.form.activityClearTime = res.data.activityClearTime;
        this.form.clearDelayDays = res.data.clearDelayDays;
        this.form.isLimiteNum = res.data.isLimiteNum;
        if (res.data.limiteType != 0) {
          this.form.limiteType = res.data.limiteType;
        }
        if (res.data.limiteNum != 0) {
          this.form.limiteNum = res.data.limiteNum;
        }

        if (res.data.externalSystems && res.data.externalSystems.length > 0) {
          this.externalSystemType = res.data.externalSystems[0].externalSystemType;
          this.externalTag = res.data.externalSystems[0].externalTag;
          const externalSystem = this.getExternalSystem();
          this.form.externalSystems = [externalSystem];
        }
        this.form.allPayType = res.data.allPayType == 1 ? true : false;
        this.form.checkedPayTypes = res.data.payTypeList == null ? [] : res.data.payTypeList;

        // 组装商户数据
        const tempShops = res.data.shops;
        tempShops?.forEach(item => {
          const shop = { multiple: item.multiple };
          shop.name = item.iDList.map(id => {
            return this.shops.find(t => t.id === id)?.name;
          });
          shop.name = shop.name.join();
          shop.ids = item.iDList;

          this.form.shops.push(shop);
        });
        this.selectedidarr = this.form.shops.map(item => item.ids);

        // 组装业态数据
        const tempCategories = res.data.categories;
        tempCategories?.forEach(item => {
          const category = { multiple: item.multiple };
          category.name = item.iDList
            .map(id => {
              this.categories.forEach(item => {
                if (item.id == id) {
                  item.selected = true;
                }
              });

              return this.categories.find(t => t.id == id)?.name;
            })
            .join("，");
          category.ids = item.iDList;

          this.form.categories.push(category);
        });

        // 适用等级全选
        this.handleCheckedCardIdsChange(this.form.checkedCardIds);

        // 支付方式全选
        if (this.form.allPayType == false) {
          this.handleCheckedPayTypesChange(this.form.checkedPayTypes);
        } else {
          this.handleCheckAllPayTypeChange(true);
        }
      } else {
        this.$message.error(res.msg);
      }
    },
    // 查询会员卡等级列表
    async getMemberCardConfigsAsync() {
      const res = await getMemberCardConfigs({
        groupId: this.groupId,
        projectId: this.projectId
      });
      if (res.bizCode === 1) {
        this.cardList = res.data;
      } else {
        this.$message.error(res.msg);
      }
    },
    // 查询业态和商户列表
    async getBonusActivityCategoriesShopsAsync() {
      const res = await getBonusActivityCategoriesShops({
        groupId: this.groupId,
        projectId: this.projectId
      });
      if (res.bizCode === 1) {
        const _shops = [];
        this.alldata = res.data.shops;
        this.alldata.forEach(item => {
          item.name = item.category.name;
          item.id = item.category.id;
        });
        res.data.shops?.forEach(item => {
          item.shops.forEach(item2 => {
            _shops.push({
              id: item2.id,
              name: item2.name,
              categoryId: item.category.id,
              categoryName: item.category.name,
              selected: false
            });
          });
        });
        this.shops = _.cloneDeep(_shops);
        this.unSelectedShops = _.cloneDeep(_shops);
        this.categories = this.unSelectedCategories = res.data.categories;
      } else {
        this.$message.error(res.msg);
      }
    },
    // 获取全局配置
    async getSettingAsync() {
      const res = await getBonusRuleSetting({
        groupId: this.groupId,
        projectId: this.projectId
      });
      if (res.bizCode == 1) {
        if (res.data) {
          this.activityRulesVersion = res.data.activityRulesVersion;
        }
      } else {
        this.$message.error("全局配置加载失败");
      }
    }
  }
};
</script>

<style lang="scss" scoped>
.mytitle {
  width: 150px;
  display: block;
  text-align: right;
  float: left;
  padding-right: 12px;
  line-height: 32px;
  font-size: 14px;
  color: #606266;
}
.mytable {
  margin: 18px 0 18px 100px;
}
</style>
