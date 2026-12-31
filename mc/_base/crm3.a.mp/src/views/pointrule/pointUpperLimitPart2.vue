<template>
  <div>
    <div class="mg-b-10">
      <el-row class="rule">
        <el-col :span="24">
          <span>*规则：</span>
          <ul>
            <li>
              1、根据规则优先级按序计算，命中一条规则后不再继续计算。
            </li>
            <li>
              2、同级规则配置互斥，示例：业态层规则下规则A选择了零售业态，规则B即不支持继续选择零售业态。
            </li>
            <li>
              3、单一层级规则下所选范围，上限统计为独立计算，如某业态层规则选择了零售业态和美食业态某等级单日上限为10000元，该等级某会员在申请一笔美食业态下商户的500元消费积分，则计算该笔消费该会员是否达美食业态单日申请消费积分上限。
            </li>
          </ul>
          <div class="mg-t-20">
            <el-button v-if="checkPermission('BonusLimitEdit')" class="link_rule" type="primary"
              @click="addRule">新增</el-button>
            <el-button class="link_rule" @click="goLimitRule1">返回</el-button>
          </div>
        </el-col>
      </el-row>
    </div>
    <div class="content-box">
      <div class="content-box">
        <el-table :data="ruleList" style="width: 100%">
          <el-table-column prop="id" label="规则编号" width="120" />
          <el-table-column prop="ruleName" label="规则名称" />
          <el-table-column prop="ruleType" label="规则层级">
            <template slot-scope="scope">{{ levelLabel(scope.row) }} </template>
          </el-table-column>
          <el-table-column prop="createTime" label="创建时间" width="200" />
          <el-table-column label="最后修改" width="300">
            <template slot-scope="scope">
              {{ scope.row.updateTime + ' ' + scope.row.updater }}
            </template>
          </el-table-column>
          <el-table-column prop="bizStatus" label="状态" width="100">
            <template slot-scope="scope">
              <span :class="getStatusClass(scope.row.bizStatus)">
                {{ statusLabel(scope.row) }}
              </span>
            </template>
          </el-table-column>
          <el-table-column prop="address" label="操作" width="180">
            <template slot-scope="scope">
              <div v-if="checkPermission('BonusLimitEdit')">
                <el-button v-if="isDisableRule(scope.row)" type="text" size="small"
                  @click="editRule(scope.row)">编辑</el-button>
                <el-button v-if="isDisableRule(scope.row)" type="text" size="small"
                  @click="dialogHandleShow(3, scope.row)">禁用</el-button>
                <el-button v-else type="text" size="small" @click="dialogHandleShow(2, scope.row)">启用</el-button>
                <el-button type="text" size="small" @click="dialogHandleShow(1, scope.row)">删除</el-button>
                <el-button type="text" size="small" @click="editRule(scope.row, 'read')">查看</el-button>
              </div>
              <div v-if="!checkPermission('BonusLimitEdit') && checkPermission('BonusLimit')">
                <el-button type="text" size="small" @click="editRule(scope.row, 'read')">查看</el-button>
              </div>
            </template>
          </el-table-column>
        </el-table>
        <div v-if="totalCount" class="pg-pagination-box">
          <el-pagination :hide-on-single-page="false" layout="total, prev, pager, next" :current-page="pageIndex"
            :page-size="pageSize" :total="totalCount" @current-change="currentPageChange" />
        </div>
      </div>
    </div>
    <el-dialog title="消费积分上限规则编辑" class="addDialog" :show-close="true" :close-on-click-modal="false"
      :close-on-press-escape="false" :visible.sync="dialogVisible" :before-close="discardDialogClose" width="1300px">
      <el-form ref="form" :model="form" label-width="120px">
        <div class="tit">新增消费积分上限规则</div>
        <el-form-item label="规则层级" prop="ruleType" :rules="rules.ruleType">
          <el-select v-model="form.ruleType" clearable placeholder="请选择" :disabled="isAdd"
            @change="handleRuleLevelChange">
            <el-option v-for="item in enums.consumeBonusRuleList" :key="item.value" :value="item.value" :label="item.label">
              <span style="float: left;">{{ item.label }}</span>
              <template v-if="item.value === 1">
                <span style="float: right;color: #000;">（优先级：<em style="color: #aaa;font-style: normal;">低</em>）</span>
              </template>
              <template v-else-if="item.value === 2">
                <span style="float: right;color: #000;">（优先级：<em style="color: greenyellow;font-style: normal;">中</em>）</span>
              </template>
              <template v-else-if="item.value === 3">
                <span style="float: right;color: #000;">（优先级：<em style="color: red;font-style: normal;">高</em>）</span>
              </template>
            </el-option>
          </el-select>
        </el-form-item>
        <el-form-item label="规则名称" :rules="rules.ruleName" prop="ruleName">
          <el-input v-model.trim="form.ruleName" style="width:400px" maxlength="25" show-word-limit
            :disabled="disabled" />
        </el-form-item>
        <div class="tit">会员卡级及限制</div>
        <el-table :data="form.card" style="width: 100%" class="table">
          <el-table-column label="卡名称" width="130">
            <template v-slot="scope">{{ cardName(scope.row) }}</template>
          </el-table-column>
          <el-table-column label="个人每自然日">
            <template slot="header" slot-scope="scope">
              个人每自然日
              <span style="color: #000;">（优先级：<em style="color: red;font-style: normal;">高</em>）</span>
            </template>
            <template slot-scope="scope">
              <el-form-item :prop="'card[' + scope.$index + '].amountDayMax'" label=" " label-width="0"
                :rules="rules.validteType" class="td-item">
                <el-input v-model.number="scope.row.amountDayMax" style="width:90px" /> 元
              </el-form-item>
              <el-form-item :prop="'card[' + scope.$index + '].bonusDayMax'" label=" " label-width="0"
                :rules="rules.validteType" class="td-item">
                <el-input v-model.number="scope.row.bonusDayMax" style="width:90px" /> 积分
              </el-form-item>
              <el-form-item :prop="'card[' + scope.$index + '].frequencyDayMax'" label=" " label-width="0"
                :rules="rules.validteType" class="td-item">
                <el-input v-model.number="scope.row.frequencyDayMax" style="width:70px" /> 次
              </el-form-item>
            </template>
          </el-table-column>
          <el-table-column label="个人每自然月">
            <template slot="header" slot-scope="scope">
              个人每自然月              
              <span style="color: #000;">（优先级：<em style="color: greenyellow;font-style: normal;">中</em>）</span>
            </template>
            <template slot-scope="scope">
              <el-form-item :prop="'card[' + scope.$index + '].amountMonthMax'" label=" " label-width="0"
                :rules="rules.validteType" class="td-item">
                <el-input v-model.number="scope.row.amountMonthMax" style="width:90px" /> 元
              </el-form-item>
              <el-form-item :prop="'card[' + scope.$index + '].bonusMonthMax'" label=" " label-width="0"
                :rules="rules.validteType" class="td-item">
                <el-input v-model.number="scope.row.bonusMonthMax" style="width:90px" /> 积分
              </el-form-item>
              <el-form-item :prop="'card[' + scope.$index + '].frequencyMonthMax'" label=" " label-width="0"
                :rules="rules.validteType" class="td-item">
                <el-input v-model.number="scope.row.frequencyMonthMax" style="width:70px" /> 次
              </el-form-item>
            </template>
          </el-table-column>
          <el-table-column label="个人每自然年">
            <template slot="header" slot-scope="scope">
              个人每自然年
              <span style="color: #000;">（优先级：<em style="color: #aaa;font-style: normal;">低</em>）</span>
            </template>
            <template slot-scope="scope">
              <el-form-item :prop="'card[' + scope.$index + '].amountYearMax'" label=" " label-width="0"
                :rules="rules.validteType" class="td-item">
                <el-input v-model.number="scope.row.amountYearMax" style="width:90px" /> 元
              </el-form-item>
              <el-form-item :prop="'card[' + scope.$index + '].bonusYearMax'" label=" " label-width="0"
                :rules="rules.validteType" class="td-item">
                <el-input v-model.number="scope.row.bonusYearMax" style="width:90px" /> 积分
              </el-form-item>
              <el-form-item :prop="'card[' + scope.$index + '].frequencyYearMax'" label=" " label-width="0"
                :rules="rules.validteType" class="td-item">
                <el-input v-model.number="scope.row.frequencyYearMax" style="width:70px" /> 次
              </el-form-item>
            </template>
          </el-table-column>
        </el-table>
        <div v-if="showCategory" class="mg-t-30">
          <div class="tit">业态</div>
          <div>
            <el-button type="text" class="mg-b-10" :disabled="disabled" @click="selectCategoryBtnHandle">
              已选择{{ form.bizIds.length }}业态，点击可查看、修改
            </el-button>
          </div>
          <div>
            <el-row>
              <el-col :span="24">
                <el-table ref="categoryList" :data="categoryList" :height="tableHeight">
                  <el-table-column label="一级业态ID" prop="id" width="200" />
                  <el-table-column label="一级业态名称" prop="name" width="200" />
                  <el-table-column label="二级业态ID" prop="subCategoriesID" width="200">
                    <template slot-scope="scope">
                      {{ concatStr(scope.row.subCategories, 'id') }}
                    </template>
                  </el-table-column>
                  <el-table-column label="二级业态名称" prop="subCategories" :show-overflow-tooltip="true">
                    <template slot-scope="scope">
                      {{ concatStr(scope.row.subCategories, 'name') }}
                    </template>
                  </el-table-column>
                </el-table>
              </el-col>
            </el-row>
          </div>
        </div>
        <div v-if="showShop" class="mg-t-30">
          <div class="tit">商户</div>
          <div>
            <el-button type="text" class="mg-b-10" :disabled="disabled" @click="selectShopBtnHandle">
              已选择{{ form.bizIds.length }}商户，点击可查看、修改
            </el-button>
          </div>

          <el-row>
            <el-col :span="10">
              <el-table ref="shopList" :data="shopList" :height="tableHeight">
                <el-table-column label="商户ID" prop="id" width="100" />
                <el-table-column label="商户名" prop="name" />
              </el-table>
            </el-col>
          </el-row>
        </div>

        <el-form-item label="触发上限积分处理方式" label-width="170px" :rules="rules.bonusRiskSetting" prop="bonusRiskSetting"
          style="margin-top: 10px;">
          <el-radio-group v-model="form.bonusRiskSetting" @change="changeRuleType"
            :disabled="disabled || (riskSetting != null && riskSetting.projectAloneSetting == 0)">
            <el-radio :label="0">未配置（不单独处理）</el-radio>
            <el-radio :label="1">触发当笔积0分</el-radio>
            <el-radio :label="2">人工审核</el-radio>
          </el-radio-group>
        </el-form-item>

        <el-form-item label="消费积分超上限条件设置" label-width="170px" prop="consBonusLimitSetting">
          <el-checkbox v-model="form.consBonusLimitSetting" :true-label="1" :false-label="0"
            :disabled="disabled || (form.bonusRiskSetting === 0) || (riskSetting != null && riskSetting.projectAloneSetting == 0)" :label="1">
            以优先级最高的规则中积分额度上限进行剩余积分额度赋分</el-checkbox>
        </el-form-item>

      </el-form>
      <div v-if="!disabled" slot="footer" class="dialog-footer">
        <el-button @click="discardDialogClose">取 消</el-button>
        <el-button type="primary" :disabled="disabledSubmit" @click="discardDialogSubmit">确 定</el-button>
      </div>
    </el-dialog>
    <select-shop ref="selectShopCom" :alldata="alldata" :activeids="activeids" :is-remove-selected="false"
      :is-edit="false" @select="selectShopHandle" />
    <select-category ref="selectCategoryCom" :alldata="allCategoryData" :activeids="activeCategoryIds"
      :is-remove-selected="true" :is-edit="false" @select="selectCategoryHandle" />
    <!-- 操作规则弹窗 -->
    <div>
      <el-dialog title="操作规则" :visible.sync="dialogHandleVisible" width="30%">
        <el-row class="mg-b-20">
          <el-col :span="4">
            <div>规则ID：</div>
          </el-col>
          <el-col :span="8">
            <div>{{ dialogData.id }}</div>
          </el-col>
        </el-row>
        <el-row class="mg-b-20">
          <el-col :span="4">
            <div>规则名称：</div>
          </el-col>
          <el-col :span="8">
            <div>{{ dialogData.ruleName }}</div>
          </el-col>
        </el-row>
        <el-row>
          <el-col>
            <p v-if="dialogType == 1" class="color-red">
              积分上限规则删除后不可恢复，确认要删除吗？
            </p>
            <p v-if="dialogType == 2" class="color-red">确认要启用规则吗？</p>
            <p v-if="dialogType == 3" class="color-red">
              规则下线后可能导致积分上限无匹配的规则或匹配到其他规则。
            </p>
          </el-col>
        </el-row>
        <span slot="footer" class="dialog-footer">
          <el-button @click="dialogHandleVisible = false">取 消</el-button>
          <el-button type="primary" @click="handle()">确 定</el-button>
        </span>
      </el-dialog>
    </div>
  </div>
</template>

<script>
import { mapGetters } from "vuex";
import { consumeBonusRuleEnum, bonusComputingModeEnum } from "@/utils/enum/enums";
import { getMemberCardConfigs } from "@/api/member";
import { request } from "@/utils/request";
import SelectShop from "@/components/SelectShop";
import SelectCategory from "@/components/SelectCategory";

export default {
  name: "PointUpperLimitPart2",
  components: {
    SelectShop,
    SelectCategory
  },
  props: {
    showCancel: {
      type: Boolean,
      default: true
    }
  },
  data() {
    const validateAmountDayMax = (rule, value, callback) => {
      if (!this.isNullOrEmpty(value)) {
        if (!Number.isInteger(value) || value <= 0) {
          return callback(new Error("请输入正整数"));
        }
      }
      callback();
    };
    return {
      disabledSubmit: false,
      disabled: false,
      // 操作弹窗
      dialogHandleVisible: false,
      dialogType: 1, // 1删除，2启用，3下线
      dialogData: {
        id: "",
        ruleName: ""
      },

      dialogVisible: false,
      enums: {
        consumeBonusRuleList: consumeBonusRuleEnum.getList(),
        bonusComputingModeList: bonusComputingModeEnum.getList()
      },
      cardLevelConfigList: [],
      form: {
        ruleName: "",
        bonusRiskSetting: 0,
        consBonusLimitSetting: 0,
        ruleType: null,
        card: [],
        bizIds: [], // 商户、业态ID
        id: null,
      },
      rules: {
        ruleName: [{ required: true, message: "请输入规则名称", trigger: "blur" }],
        bonusRiskSetting: [{ required: true, trigger: "blur" }],
        validteType: [{ validator: validateAmountDayMax, trigger: "blur" }],
        ruleType: [
          {
            required: true,
            message: "请选择规则层级",
            trigger: "change",
            type: "number"
          }
        ]
      },
      ruleList: [], // 规则列表
      isAdd: false, // 页面是否有数据（编辑和查看时有，新增时没有）
      // 商户
      shopList: [], // 商户列表
      alldata: [], // 弹窗商户组件数据
      activeids: [], // 需要高亮的商户
      showShop: false,
      tableHeight: null,
      // 业态
      showCategory: false,
      categoryList: [],
      allCategoryData: [], // 弹窗业态组件数据
      activeCategoryIds: [], // 需要高亮的业态
      riskSetting: {},//风控设置
      pageIndex: 1,
      pageSize: 20,
      totalCount: 0
    };
  },
  computed: {
    ...mapGetters(["groupId", "projectId"])
  },
  created() {
    this.getMemberCardConfigsAsync();
    this.getRuleList();
  },
  mounted() { },
  methods: {
    concatStr(arr, type) {
      const temp = arr.map(item => item[type]);
      return temp.join(" ; ");
    },
    isNullOrEmpty(value) {
      if (value !== "" && value !== null && value !== undefined) {
        return false;
      }
      return true;
    },
    goLimitRule1() {
      this.$emit("update:levelPointLimit", 1);
    },
    changeRuleType() {
      this.form.consBonusLimitSetting = 0;
    },
    // 新增
    addRule() {
      if (this.cardLevelConfigList.length) {
        this.disabled = false;
        this.showCategory = false;
        this.showShop = false;
        this.shopList = [];
        this.form.card = [];
        this.form.bizIds = [];
        this.form.ruleType = null;
        this.form.ruleName = "";
        this.form.bonusRiskSetting = 0;
        this.form.consBonusLimitSetting = 0;
        this.form.id = null;
        for (const item of this.cardLevelConfigList) {
          const oCard = {
            amountDayMax: "",
            amountMonthMax: "",
            amountYearMax: "",
            bonusDayMax: "",
            bonusMonthMax: "",
            bonusYearMax: "",
            frequencyDayMax: "",
            frequencyMonthMax: "",
            frequencyYearMax: "",
            memberCardConfigId: item["id"]
          };
          this.form.card.push(oCard);
        }
      }
      this.isAdd = false;
      this.dialogVisible = true;
      const that = this;
      this.$nextTick(function () {
        that.$refs["form"].clearValidate();
      });
      this.getRiskSetting();
    },
    discardDialogClose() {
      this.dialogVisible = false;
      const that = this;
      this.$nextTick(function () {
        that.$refs["form"].clearValidate();
      });
    },
    discardDialogSubmit() {
      // 业态
      if (this.form.ruleType === 2) {
        if (!this.form.bizIds || this.form.bizIds.length === 0) {
          this.$message.error("请选择业态");
          return false;
        }
      }
      if (this.form.ruleType === 3) {
        // 商户
        if (this.form.bizIds.length === 0) {
          this.$message.error("请选择商户");
          return false;
        }
      }
      // 规则填写
      const arr = [];
      for (const item of this.form.card) {
        for (const [key, value] of Object.entries(item)) {
          if (key !== "memberCardConfigId") {
            arr.push(value);
          }
        }
      }
      if (
        !arr.some(item2 => {
          return item2 > 0;
        })
      ) {
        this.$message.error("消费积分上限会员卡级限制规则最少填一个");
        return false;
      }

      this.$refs.form.validate(async valid => {
        if (valid) {
          this.disabledSubmit = true;
          const res = await request({
            url: "/consbonuslimitrule/save",
            data: {
              projectId: this.projectId,
              ruleDetail: this.form.card,
              ruleName: this.form.ruleName,
              bonusRiskSetting: this.form.bonusRiskSetting,
              consBonusLimitSetting: this.form.consBonusLimitSetting,
              ruleType: this.form.ruleType,
              bizIds: this.form.bizIds,
              id: this.form.id
            }
          });
          if (res.bizCode === 1) {
            this.$message.success("保存成功");
            this.getRuleList();
            this.dialogVisible = false;
          } else {
            this.$message.error(res.msg);
          }
          this.disabledSubmit = false;
        } else {
          console.log("error submit!!");
          return false;
        }
      });
    },
    // 切换规则层级
    handleRuleLevelChange(value) {
      if (value === 2) {
        this.showCategory = true;
        this.showShop = false;
        this.getBonusRuleCategoryListAsync({ id: 0 });
      } else if (value === 3) {
        this.showShop = true;
        this.showCategory = false;
        this.getBonusRuleShopListAsync(0);
      } else {
        this.showCategory = false;
        this.showShop = false;
      }
    },
    // 查询会员卡等级配置列表
    async getMemberCardConfigsAsync() {
      if (this.cardLevelConfigList.length === 0) {
        const res = await getMemberCardConfigs({
          groupId: this.groupId,
          projectId: this.projectId
        });
        if (res.bizCode === 1) {
          this.cardLevelConfigList = res.data;
        } else {
          this.$message.error("会员等级加载失败");
        }
      }
    },
    // 获取配置列表
    async getRuleList() {
      const res = await request({
        url: "/consbonuslimitrule/page",
        data: {
          pageIndex: this.pageIndex,
          pageSize: this.pageSize,
          projectId: this.projectId
        }
      });
      if (res.bizCode === 1) {
        this.ruleList = res.data.list;
        this.totalCount = res.data.totalCount;
      } else {
        this.$message.error(res.msg);
      }
    },
    // 查询商户列表
    async getRiskSetting() {
      const res = await request({
        url: "/consbonuslimitrule/getrisksetting",
        method: "get",
        params: {
          projectId: this.projectId
        }
      });

      if (res.bizCode === 1) {
        let data = res.data || {};
        this.riskSetting = data;
        if (this.riskSetting != null && this.riskSetting.projectAloneSetting == 0) {
          //this.form.bonusRiskSetting = this.riskSetting.bonusLimitSetting;
        }
      }
    },

    levelLabel(row) {
      return consumeBonusRuleEnum.getLabelByValue(row.ruleType);
    },
    statusLabel(row) {
      if (row.bizStatus === 1) {
        return "正常";
      }
      if (row.bizStatus === 2) {
        return "冻结";
      }
    },
    isDisableRule(row) {
      return row.bizStatus === 1;
    },
    // 弹出操作提示框
    dialogHandleShow(type, data) {
      this.dialogData = data;
      this.dialogType = type;
      this.dialogHandleVisible = true;
    },
    // 操作数据
    async handle() {
      // 删除
      if (this.dialogType === 1) {
        const res = await request({
          url: "/consbonuslimitrule/delete",
          data: { id: this.dialogData.id }
        });
        if (res.bizCode === 1) {
          this.$message.success("删除成功");
          this.getRuleList();
        } else {
          this.$message.error(res.msg);
        }
      } else if (this.dialogType === 2) {
        // 启用
        const res = await request({
          url: "/consbonuslimitrule/enable",
          data: { id: this.dialogData.id }
        });
        if (res.bizCode === 1) {
          this.$message.success("启用成功");
          this.getRuleList();
        } else {
          if (res.bizCode === 2) {
            this.$message.error(
              `该规则选择的${this.levelLabel({
                ruleType: this.dialogData.ruleType``
              }).replace("层", "")}被其他规则已选中`
            );
          } else {
            this.$message.error(res.msg);
          }
        }
      } else if (this.dialogType === 3) {
        // 禁用
        const res = await request({
          url: "/consbonuslimitrule/disable",
          data: { id: this.dialogData.id }
        });
        if (res.bizCode === 1) {
          this.$message.success("禁用成功");
          this.getRuleList();
        } else {
          this.$message.error(res.msg);
        }
      }
      this.dialogHandleVisible = false;
    },
    async editRule(row, readonly = "") {
      const res = await request({
        url: "/consbonuslimitrule/getconsbonuslimitrule",
        data: { id: row.id }
      });
      if (readonly === "read") {
        this.disabled = true;
      } else {
        this.disabled = false;
      }
      this.form.bizIds = [];
      this.form.ruleName = res.data.ruleName;
      this.form.bonusRiskSetting = res.data.bonusRiskSetting;
      this.form.consBonusLimitSetting = res.data.consBonusLimitSetting;
      const ruleType = res.data.ruleType;
      this.form.ruleType = ruleType;
      this.form.id = res.data.id;
      this.form.card = res.data.consBonusLimitDetailList;
      if (ruleType === 3) {
        this.form.bizIds = res.data.consBonusLimitRuleShopList.map(item => item.shopId);
      }
      if (ruleType === 2) {
        this.form.bizIds = res.data.consBonusLimitRuleCategoryList.map(item => item.code);
      }
      this.dialogVisible = true;
      this.isAdd = true;
      this.alldata = [];
      this.activeids = [];
      if (ruleType === 2) {
        this.showCategory = true;
        this.showShop = false;
        this.getBonusRuleCategoryListAsync(res.data);
      } else if (ruleType === 3) {
        this.showShop = true;
        this.showCategory = false;
        this.getBonusRuleShopListAsync(res.data.id);
      } else if (ruleType === 1) {
        this.showShop = false;
        this.showCategory = false;
      }
      this.getRiskSetting();
    },
    // 获取状态样式
    getStatusClass(bizStatus) {
      if (bizStatus === 1) {
        return "status-green";
      } else if (bizStatus === 2) {
        return "status-orange";
      } else {
        return "status-red";
      }
    },
    // 卡名称
    cardName(row) {
      const card = this.cardLevelConfigList.find(item => item.id === row.memberCardConfigId);
      return card?.title;
    },
    selectShopBtnHandle() {
      this.$refs.selectShopCom.show();
    },
    // 介绍商户组件选择的数据
    selectShopHandle(data) {
      const { selecteddata } = data;
      this.shopList = [...selecteddata];
      this.activeids = this.shopList.map(item => item.id);
      this.form.bizIds = this.activeids;

      // 数据过多，table下拉滚动显示
      if (this.form.bizIds.length > 10) {
        this.tableHeight = "500px";
      } else {
        this.tableHeight = (this.form.bizIds.length + 1) * 48;
      }
    },
    // 查询商户列表
    async getBonusRuleShopListAsync(id) {
      const res = await request({
        url: "/consbonuslimitrule/byshpnameorsearchnum",
        method: "get",
        params: {
          projectId: this.projectId,
          ruleId: id,
          shopNameOrSearchNum: ""
        }
      });

      if (res.bizCode === 1) {
        this.shopList = [];
        this.alldata = res.data || [];
        this.form.bizIds.forEach(item => {
          for (const item2 of res.data) {
            const shop = item2.shops.find(item3 => item3.id === item);
            if (shop) {
              this.shopList.push({
                id: item,
                name: shop.name
              });
              return;
            }
          }
        });
        this.activeids = this.shopList.map(item => item.id);

        // 数据过多，table下拉滚动显示
        if (this.form.bizIds.length > 10) {
          this.tableHeight = "500px";
        } else {
          this.tableHeight = (this.form.bizIds.length + 1) * 48;
        }
      } else {
        if (res.bizCode === 2) {
          this.$message.error("该规则选择的商户被其他规则已选中");
        } else {
          this.$message.error(res.msg);
        }
      }
    },
    // 查询业态列表
    async getBonusRuleCategoryListAsync(obj) {
      const res = await request({
        url: "/consbonuslimitrule/levellist",
        method: "get",
        params: {
          projectId: this.projectId,
          ruleId: obj.id,
          categoryName: ""
        }
      });
      if (res.bizCode === 1) {
        this.allCategoryData = res.data;
        this.activeCategoryIds = this.form.bizIds;
        this.categoryList = [];

        if (obj.id !== 0) {
          const parentArr = Array.from(
            new Set(obj.consBonusLimitRuleCategoryList.map(item => item.parentId))
          );
          const list = parentArr.map(item => {
            const tempSub = obj.consBonusLimitRuleCategoryList.filter(item1 => {
              return item1.parentId === item;
            });
            return {
              id: tempSub[0].parentId,
              name: tempSub[0].parentName,
              subCategories: tempSub.map(item2 => {
                return {
                  id: item2.code,
                  name: item2.name
                };
              })
            };
          });
          this.categoryList = list;
          // 数据过多，table下拉滚动显示
          if (parentArr.length > 10) {
            this.tableHeight = "500px";
          } else {
            this.tableHeight = (parentArr.length + 1) * 48;
          }
        }
      } else {
        if (res.bizCode === 2) {
          this.$message.error("该规则选择的业态被其他规则已选中");
        } else {
          this.$message.error(res.msg);
        }
      }
    },
    selectCategoryBtnHandle() {
      this.$refs.selectCategoryCom.show();
    },
    // 介绍业态组件选择的数据
    selectCategoryHandle(data) {
      const { selectedids, selecteddata } = data;

      this.categoryList = [...selecteddata];
      // 已激活业态id，兼容一级业态和二级业态
      this.activeCategoryIds = selectedids;
      const arr = [];
      this.categoryList.forEach(category => {
        category.subCategories.forEach(item => {
          arr.push(item.id);
        });
      });
      this.form.bizIds = arr;
      // 数据过多，table下拉滚动显示
      if (this.categoryList.length > 10) {
        this.tableHeight = "500px";
      } else {
        this.tableHeight = (this.categoryList.length + 1) * 48;
      }
    },
    // 切换分页
    currentPageChange(pageIndex) {
      this.pageIndex = pageIndex;
      this.getRuleList();
    }
  }
};
</script>

<style lang="scss" scoped>
.rule {
  color: red;
}

.rule ul>li {
  margin: 5px 0;
  font-size: 12px;
}

.bottom-button {
  margin-top: 20px;
}
</style>
<style scoped>
.table>>>.el-table__row {
  height: 68px;
}

/* .table >>> .el-form-item {
  margin-bottom: 0px;
} */
.table>>>.el-form-item {
  margin-top: 18px;
}

.addDialog .tit:first-of-type {
  margin-top: 0;
  padding-top: 0;
}

.addDialog .tit {
  margin: 30px 0 10px;
  /* padding: 10px 0; */
  /* border-bottom: 1px solid #ddd; */
  font-size: 16px;
  font-weight: 700;
}

.td-item {
  display: inline-block;
  margin: 5px 10px 15px 0 !important;
}

.color-red {
  color: red;
}
</style>
