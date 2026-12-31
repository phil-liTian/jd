<template>
  <div class="app-container">
    <div class="pg-box">
      <page-head :name="$route.meta.title" :link="-1" />
      <div class="pg-edit-box">
        <el-form
          ref="form"
          :model="form"
          :rules="rules"
          label-width="170px"
          :disabled="this.isDetail"
        >
          <div>
            <el-row>
              <el-col :span="24" class="content-title">
                <span>{{ this.title }}消费积分规则</span>
              </el-col>
            </el-row>
            <el-row v-if="this.haveData">
              <el-col :span="8">
                <el-form-item label="规则编号">
                  <span>{{ this.$route.query.id }}</span>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row>
              <el-col :span="8">
                <el-form-item label="规则层级" prop="ruleLevel">
                  <el-select
                    v-model="form.ruleLevel"
                    clearable
                    placeholder="请选择"
                    :disabled="this.haveData"
                    @change="handleRuleLevelChange"
                  >
                    <el-option
                      v-for="item in enums.consumeBonusRuleList"
                      :key="item.value"
                      :label="item.label"
                      :value="item.value"
                    />
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row>
              <el-col :span="8">
                <el-form-item label="规则名称" prop="ruleName">
                  <el-input
                    v-model.trim="form.ruleName"
                    :maxlength="25"
                    show-word-limit
                    clearable
                    autocomplete="off"
                    placeholder="请输入规则名称"
                  />
                </el-form-item>
              </el-col>
            </el-row>
            <el-row>
              <el-col :span="8">
                <el-form-item label="生效时间" prop="effectiveTime">
                  <el-date-picker
                    v-model="form.effectiveTime"
                    type="datetime"
                    value-format="yyyy-MM-dd HH:mm:ss"
                    placeholder="选择日期时间"
                  />
                </el-form-item>
              </el-col>
            </el-row>
            <el-row>
              <el-col :span="12">
                <el-form-item label="换算规则" prop="isSimpleRuleMode">
                    <el-radio-group v-model="form.isSimpleRuleMode">
                      <el-radio :label="1">简易模式</el-radio>
                      <el-radio :label="0">高级模式</el-radio>
                      <el-radio :label="2">固定模式</el-radio>
                    </el-radio-group>
                  </el-form-item>
              </el-col>
            </el-row>
            <div v-if="form.isSimpleRuleMode === 1" class="simple-model">
              <el-row>
                <el-col :span="1">
                  <el-form-item label />
                </el-col>
                <el-col :span="6">
                  <el-form-item label="每消费" prop="simple.unit">
                    <el-input v-model.number="form.simple.unit" maxlength="9">
                      <template slot="append">元</template>
                    </el-input>
                  </el-form-item>
                </el-col>
                <el-col :span="6">
                  <el-form-item label="获得" prop="simple.bonus">
                    <el-input v-model.number="form.simple.bonus" maxlength="9">
                      <template slot="append">积分</template>
                    </el-input>
                  </el-form-item>
                </el-col>
              </el-row>
            </div>
            <div v-if="form.isSimpleRuleMode === 2" class="fixed-model">
              <el-row>
                <el-col :span="1">
                  <el-form-item label />
                </el-col>
                <el-col :span="8">
                  <el-form-item label="消费满" prop="simple.beginTotalAmount">
                    <el-input v-model.number="form.simple.beginTotalAmount" maxlength="9">
                      <template slot="append">元(含)</template>
                    </el-input>
                  </el-form-item>
                </el-col>
                <el-col :span="8">
                  <el-form-item label="获得" prop="simple.bonus">
                    <el-input v-model.number="form.simple.bonus" maxlength="9">
                      <template slot="append">积分</template>
                    </el-input>
                  </el-form-item>
                </el-col>
              </el-row>
            </div>
            <div v-show="form.isSimpleRuleMode === 0" class="advance-model">
              <el-row>
                <el-col :span="13">
                  <el-table :data="form.advanceList">
                    <el-table-column label="单笔消费金额(元)">
                      <template slot-scope="scope">
                        <span class="start-prefix">{{
                          scope.$index == form.advanceList.length - 1
                            ? "大于"
                            : scope.row.beginTotalAmount + " ~ "
                        }}</span>
                        <span
                          v-if="
                            scope.$index == form.advanceList.length - 1 &&
                            form.advanceList.length > 1
                          "
                          >{{ scope.row.beginTotalAmount }}</span
                        >
                        <el-input
                          v-else-if="
                            scope.$index == form.advanceList.length - 1 &&
                            form.advanceList.length == 1
                          "
                          v-model.number="scope.row.beginTotalAmount"
                          type="number"
                          class="start"
                          @input="handleAmountInput($event, scope.$index)"
                        />
                        <el-input
                          v-else
                          v-model.number="scope.row.endTotalAmount"
                          type="number"
                          class="start"
                          @input="handleAmountInput($event, scope.$index)"
                        />
                      </template>
                    </el-table-column>
                    <el-table-column label="每消费(元)">
                      <template slot-scope="scope">
                        <el-input v-model.number="scope.row.unit" maxlength="9" />
                      </template>
                    </el-table-column>
                    <el-table-column label="获得积分">
                      <template slot-scope="scope">
                        <el-input v-model.number="scope.row.bonus" maxlength="9" />
                      </template>
                    </el-table-column>
                    <el-table-column>
                      <template slot-scope="scope">
                        <el-button
                          v-if="
                            scope.$index == form.advanceList.length - 2 ||
                            form.advanceList.length == 1
                          "
                          type="text"
                          size="small"
                          plain
                          @click="handleAddAdvanceItem(scope.$index)"
                          >添加</el-button
                        >
                        <el-button
                          v-if="scope.$index != form.advanceList.length - 1"
                          type="text"
                          size="small"
                          plain
                          @click="handleDeleteAdvanceItem(scope.$index)"
                          >删除</el-button
                        >
                      </template>
                    </el-table-column>
                  </el-table>
                </el-col>
              </el-row>
            </div>
            <el-row>
              <el-col :span="8">
                <el-form-item label="计算方式" prop="computingMode">
                  <el-select v-model="form.computingMode" clearable placeholder="请选择">
                    <el-option
                      v-for="item in enums.bonusComputingModeList"
                      :key="item.value"
                      :label="item.label"
                      :value="item.value"
                    />
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
          </div>
          <div>
            <el-row>
              <el-col :span="24" class="content-title">
                <span>适用会员卡等级及倍率</span>
              </el-col>
            </el-row>
            <div>
              <el-row>
                <el-col :span="8">
                  <el-table
                    ref="cardList"
                    :data="form.cardList"
                    @selection-change="handleCardsSelectionChange"
                  >
                    <el-table-column type="selection" width="55" />
                    <el-table-column label="卡名称" prop="title" />
                    <el-table-column label="积分倍率">
                      <template slot-scope="scope">
                        <el-form-item
                          label-width="0px"
                          :prop="'cardList.' + scope.$index + '.multiple'"
                          :rules="rules.multiple"
                        >
                          <el-input-number
                            v-model="scope.row.multiple"
                            placeholder="大于0"
                            :controls="false"
                            :precision="1"
                          />
                        </el-form-item>
                      </template>
                    </el-table-column>
                  </el-table>
                </el-col>
              </el-row>
            </div>
          </div>
          <div v-show="showCategory">
            <el-row>
              <el-col :span="24" class="content-title">
                <span>业态</span>
              </el-col>
              <el-button type="text" class="mg-b-10" @click="selectCategoryBtnHandle">
                已选择{{ categoryNumber }}业态，点击可查看、修改
              </el-button>
            </el-row>
            <div>
              <el-row>
                <el-col :span="12">
                  <el-table ref="categoryList" :data="categoryList">
                    <el-table-column label="一级业态" prop="name" width="200" />
                    <el-table-column
                      label="二级业态"
                      prop="subCategories"
                      :show-overflow-tooltip="true"
                    >
                      <template slot-scope="scope">
                        <span v-if="scope.row.subCategories.length == 0"> 全部 </span>
                        <span v-for="(item, index) in scope.row.subCategories" v-else :key="index">
                          {{ item.name + "; " }}
                        </span>
                      </template>
                    </el-table-column>
                  </el-table>
                </el-col>
              </el-row>
            </div>
          </div>
          <div v-show="showShop">
            <el-row>
              <el-col :span="24" class="content-title">
                <span>商户</span>
              </el-col>
              <el-button type="text" class="mg-b-10" @click="selectShopBtnHandle">
                已选择{{ shopNumber }}商户，点击可查看、修改
              </el-button>
            </el-row>

            <el-row>
              <el-col :span="6">
                <el-table ref="shopList" :data="shopList" :height="shopTableHeight">
                  <el-table-column label="商户名" prop="name" />
                  <el-table-column label="业态" prop="categoryName" />
                </el-table>
              </el-col>
            </el-row>
          </div>
          <div v-show="!isDetail" class="bottom-btn">
            <el-row>
              <el-col :span="24">
                <el-form-item v-if="checkPermission('BonusRuleEdit')" class="mg-t-30">
                  <el-button
                    type="primary"
                    size="medium"
                    :disabled="disabled"
                    @click="save('form')"
                  >
                    提交
                  </el-button>
                  <el-button size="medium" :disabled="disabled" @click="cancel">取消</el-button>
                </el-form-item>
              </el-col>
            </el-row>
          </div>
        </el-form>
        <el-button v-show="isDetail" size="medium" class="mg-t-30" @click="cancel">取消</el-button>
      </div>
      <select-shop
        ref="selectShopCom"
        :alldata="alldata"
        :activeids="activeids"
        :is-remove-selected="false"
        :is-edit="isEdit"
        @select="selectShopHandle"
      />
      <select-category
        ref="selectCategoryCom"
        :alldata="allCategoryData"
        :activeids="activeCategoryIds"
        :is-remove-selected="true"
        :is-edit="isEdit"
        @select="selectCategoryHandle"
      />
    </div>
  </div>
</template>

<script>
import { mapGetters } from "vuex";
import { consumeBonusRuleEnum, bonusComputingModeEnum } from "@/utils/enum/enums";
import {
  getBonusRuleCardList,
  getBonusRuleCategoryList,
  getBonusRuleShopList,
  createOrUpdateBonusRule,
  getBonusConsumeRule
} from "@/api/pointrule";
import { getProjectFormat } from "@/api/projectbase";
import SelectShop from "@/components/SelectShop";
import SelectCategory from "@/components/SelectCategory";
export default {
  name: "ConsumePointRuleAddUpdate",
  components: {
    SelectShop,
    SelectCategory
  },
  props: {},
  data() {
    // 简易模式换算规则（每消费金额验证）
    const checkSimpleUnit = (rule, value, callback) => {
      if (!Number.isInteger(value) || value <= 0 || value > 999999999) {
        return callback(new Error("请输入 1 - 999999999 内的整数"));
      }
      callback();
    };
    // 简易模式换算规则（获得积分验证）
    const checkSimpleBonus = (rule, value, callback) => {
      if (!Number.isInteger(value) || value <= 0 || value > 999999999) {
        return callback(new Error("请输入 1 - 999999999 内的整数"));
      }
      callback();
    };
    // 会员卡积分倍率验证
    const checkMultiple = (rule, value, callback) => {
      if (value !== "" && value !== null && value !== undefined) {
        if (value < 0) {
          return callback(new Error("大于0"));
        }
      }
      callback();
    };

    return {
      alldata: [],
      activeids: [], // 需要高亮的商户
      selectedidarr: [], // 选择的所有数据
      isEdit: false, // 是添加商户还是编辑商户
      shopNumber: 0,
      allCategoryData: [],
      activeCategoryIds: [], // 需要高亮的业态
      selectedCategoryIdArr: [], // 选择的所有数据
      isEditCategory: false, // 是添加业态还是编辑业态
      categoryNumber: 0,
      disabled: false,
      ht: 1, // 1新增，2编辑，3查看
      haveData: false, // 页面是否有数据（编辑和查看时有，新增时没有）
      isDetail: false, // 是否查看明细进入（true：查看明细）
      title: "", // 页面标题
      showCategory: false,
      showShop: false,
      shopTableHeight: null,
      enums: {
        consumeBonusRuleList: consumeBonusRuleEnum.getList(),
        bonusComputingModeList: bonusComputingModeEnum.getList()
      },
      form: {
        isSimpleRuleMode: 1, // 换算规则 0：高级模式 | 1：简易模式 | 2：固定模式
        ruleName: "",
        effectiveTime: "",
        computingMode: "",
        ruleItems: [{ unit: "", bonus: "" }],
        // 换算规则高级模式初始值
        advanceList: [
          {
            beginTotalAmount: 0,
            endTotalAmount: "",
            unit: "",
            bonus: ""
          },
          {
            beginTotalAmount: "",
            endTotalAmount: 99999999,
            unit: "",
            bonus: ""
          }
        ],
        shops: [],
        // 换算规则简易模式初始值
        simple: {
          beginTotalAmount: 0,
          endTotalAmount: 99999999,
          unit: "",
          bonus: ""
        },
        ruleLevel: null,
        cardList: [],
        cardBonusRules: [] // 存入所有列表，用于表单检验
      },
      selectedCardList: [],
      selectedCardIds: [],
      categoryList: [],
      shopList: [],
      rules: {
        ruleLevel: [
          {
            required: true,
            message: "请选择规则层级",
            trigger: "change",
            type: "number"
          }
        ],
        ruleName: [{ required: true, message: "请输入规则名称", trigger: "blur" }],
        isSimpleRuleMode: [{ required: true, message: "请选择换算规则", trigger: "blur" }],
        effectiveTime: [{ required: true, message: "请选择生效时间", trigger: "change" }],
        computingMode: [{ required: true, message: "请选择计算方式", trigger: "change" }],
        "simple.unit": [
          { required: true, message: "请输入符合格式的金额", trigger: "blur" },
          { validator: checkSimpleUnit, trigger: "blur" }
        ],
        "simple.bonus": [
          { required: true, message: "请输入符合格式的积分", trigger: "blur" },
          { validator: checkSimpleBonus, trigger: "blur" }
        ],
        "simple.beginTotalAmount": [
          { required: true, message: "请输入符合格式的金额", trigger: "blur" },
          { validator: checkSimpleUnit, trigger: "blur" }
        ],
        multiple: [{ validator: checkMultiple, trigger: "blur" }],
        "cardList.multiple": [{ validator: checkMultiple, trigger: "blur" }]
      }
    };
  },
  computed: {
    ...mapGetters(["groupId", "projectId"])
  },
  created() {},
  mounted() {
    this.ht = this.$route.query.ht;
    this.form.id = this.$route.query.id;
    this.haveData = this.ht == 2 || this.ht == 3;
    this.isDetail = this.ht == 3;
    this.getTitle();

    if (this.haveData) {
      this.getBonusConsumeRuleAsync();
    }
  },
  methods: {
    selectShopBtnHandle() {
      const { selectedCardList } = this;
      if (!selectedCardList.length) {
        this.$message.error("请选择会员卡");
        return;
      }
      this.$refs.selectShopCom.show();
    },
    // 介绍商户组件选择的数据
    selectShopHandle(data) {
      const { selecteddata } = data;
      this.shopList = [...selecteddata];
      this.activeids = this.shopList.map(item => item.id);
      this.form.shopIds = this.activeids;
      this.shopNumber = this.shopList.length;
    },
    // 介绍业态组件选择的数据
    selectCategoryHandle(data) {
      const { selectedids, selecteddata } = data;

      this.categoryList = [...selecteddata];
      // 已激活业态id，兼容一级业态和二级业态
      // this.activeCategoryIds = this.categoryList
      //   .reduce((result, item) => {
      //     return result.concat(item.subCategories);
      //   }, [])
      //   .map(item => item.id);
      this.activeCategoryIds = selectedids;

      const activeCategories = []; // 表单提交时需要的参数
      this.categoryList.forEach(category => {
        const categoryData = this.allCategoryData.find(t => t.id === category.id);
        if (category.subCategories.length === 0) {
          activeCategories.push({ categoryId: categoryData.id });
        } else {
          const tempCategory = { id: category.id, name: category.name, subCategories: [] };
          const tempActiveCategory = { categoryId: categoryData.id, subCategoryId: [] };

          category.subCategories.forEach(subCategory => {
            const temp = categoryData.subCategories.find(t => t.id === subCategory.id);
            tempCategory.subCategories.push(temp);
            tempActiveCategory.subCategoryId.push(subCategory.id);
          });

          activeCategories.push(tempActiveCategory);
        }
      });

      this.form.categoryDoubles = activeCategories;
      this.categoryNumber = this.activeCategoryIds.length;
    },
    selectCategoryBtnHandle() {
      const { selectedCardList } = this;
      if (!selectedCardList.length) {
        this.$message.error("请选择会员卡");
        return;
      }

      this.$refs.selectCategoryCom.show();
    },
    cancel() {
      this.$router.back();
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
    // 换算规则高级模式 - 添加
    handleAddAdvanceItem(index) {
      // 如果数组只有一条，则没有以下限制
      if (this.form.advanceList.length == 1) {
        this.form.advanceList.splice(0, 0, {
          beginTotalAmount: 0,
          endTotalAmount: "",
          unit: "",
          bonus: ""
        });
      } else {
        if (
          _.isNil(this.form.advanceList[index].endTotalAmount) ||
          this.form.advanceList[index].endTotalAmount == ""
        ) {
          this.$message.error("请填写当前行的单笔消费金额");
          return;
        }
        if (
          this.form.advanceList[index].endTotalAmount <
          this.form.advanceList[index].beginTotalAmount
        ) {
          this.$message.error("单笔消费金额需要大于上一行，且小于下一行");
          return;
        }

        this.form.advanceList.splice(index + 1, 0, {
          beginTotalAmount: this.form.advanceList[index].endTotalAmount,
          endTotalAmount: "",
          unit: "",
          bonus: ""
        });
      }
      this.form.advanceList[this.form.advanceList.length - 1].beginTotalAmount = "";
    },
    // 换算规则高级模式 - 删除
    handleDeleteAdvanceItem(index) {
      this.form.advanceList.splice(index, 1);

      const length = this.form.advanceList.length;
      if (length >= 2) {
        this.form.advanceList[length - 1].beginTotalAmount =
          this.form.advanceList[length - 2].endTotalAmount;
      } else {
        this.form.advanceList[length - 1].beginTotalAmount = 0;
      }
    },
    handleAmountInput(e, index) {
      if (this.form.advanceList.length <= 1) {
        return;
      }
      this.form.advanceList[index + 1].beginTotalAmount = Number(e);
    },
    // 切换规则层级
    handleRuleLevelChange(value) {
      if (value == 2) {
        this.showCategory = true;
        this.showShop = false;
      } else if (value == 3) {
        this.showShop = true;
        this.showCategory = false;
      } else {
        this.showCategory = false;
        this.showShop = false;
      }

      this.getBonusRuleCardListAsync(value);
    },
    // 选中会员卡事件
    handleCardsSelectionChange(value) {
      this.selectedCardList = value;
      this.selectedCardIds = value.map(item => {
        return item.cardId;
      });

      const selCardIds = value.map(item => {
        return item.cardId;
      });

      if (this.form.ruleLevel == 2) {
        this.getBonusRuleCategoryListAsync(selCardIds);
      } else if (this.form.ruleLevel == 3) {
        this.getBonusRuleShopListAsync(selCardIds);
      }

      this.form.cardBonusRules = value;
    },
    // 选中业态事件
    handleCategoriesSelectionChange(value) {
      this.form.categoryIds = value.map(item => {
        return item.id;
      });
    },
    // 选中商户事件
    handleShopsSelectionChange(value) {
      this.form.shopIds = value.map(item => {
        return item.id;
      });
    },
    // 保存
    save(formName) {
      this.$refs[formName].validate(async valid => {
        if (valid) {
          await this.createOrUpdateBonusRuleAsync();
        }
      });
    },
    // 查询会员卡配置列表
    async getBonusRuleCardListAsync(ruleLevel) {
      const param = {
        id: Number(this.$route.query.id),
        groupId: this.groupId,
        projectId: this.projectId,
        ruleLevel: ruleLevel
      };
      const res = await getBonusRuleCardList(param);
      if (res.bizCode === 1) {
        if (res.data == null || res.data.length == 0) {
          this.$message.error("暂无可配置的会员卡");
        }

        this.form.cardList = res.data.map(item => {
          return {
            cardId: item.cardId,
            title: item.title,
            multiple: undefined
          };
        });

        this.toggleCardSelection();
      } else {
        this.$message.error(res.msg);
      }
    },
    // 编辑或查看时默认选中会员卡
    toggleCardSelection() {
      if (this.haveData) {
        const selectedCardList = [];
        for (let j = 0; j < this.form.cardBonusRules.length; j++) {
          for (let i = 0; i < this.form.cardList.length; i++) {
            if (this.form.cardBonusRules[j].cardId == this.form.cardList[i].cardId) {
              selectedCardList.push(i);
              this.form.cardList[i].multiple = this.form.cardBonusRules[j].multiple;
              break;
            }
          }
        }

        this.$nextTick(() => {
          for (let index = 0; index < selectedCardList.length; index++) {
            this.$refs.cardList.toggleRowSelection(
              this.form.cardList[selectedCardList[index]],
              true
            );
          }
        });
      }
    },
    // 查询业态列表
    async getBonusRuleCategoryListAsync(selCardIds) {
      const param = {
        id: Number(this.$route.query.id),
        groupId: this.groupId,
        projectId: this.projectId,
        selCardIds: selCardIds
      };
      const res = await getBonusRuleCategoryList(param);
      if (res.bizCode === 1) {
        this.allCategoryData = res.data;

        // 重选卡级后，清理已选的业态
        this.categoryList = [];
        this.categoryNumber = 0;

        this.toggleCategorySelection();
      } else {
        this.$message.error(res.msg);
      }
    },
    // 编辑或查看时默认选中业态
    toggleCategorySelection() {
      // if (this.haveData && this.showCategory) {
      if (this.showCategory) {
        this.categoryList = [];
        this.form.categories = this.form.categories || [];
        const activeCategories = []; // 表单提交时需要的参数

        // 修改选中的会员卡级后，需要清理form.categories中的数据，防止出现不符合条件的业态
        for (var i = this.form.categories.length - 1; i >= 0; i--) {
          var top = this.form.categories[i];
          var topTemp = this.allCategoryData.find(t => t.id === top.id);
          if (topTemp == null || (top.allChildren && !topTemp.allChildren)) {
            this.form.categories.splice(i, 1);
          } else {
            for (var j = top.subCategories.length - 1; j >= 0; j--) {
              var sub = top.subCategories[j];
              var subTemp = topTemp.subCategories.find(t => t.id === sub.id);
              if (subTemp == null) {
                top.subCategories.remove(j, 1);
              }
            }
          }
        }
        // console.log(this.form.categories);
        this.form.categories.forEach(category => {
          const categoryData = this.allCategoryData.find(t => t.id === category.id);
          if (category.subCategories.length === 0) {
            const tempCategoryData = _.cloneDeep(categoryData);
            tempCategoryData.subCategories = [];
            this.categoryList.push(tempCategoryData);
            activeCategories.push({ categoryId: tempCategoryData.id });
          } else {
            const tempCategory = { id: category.id, name: category.name, subCategories: [] };
            const tempActiveCategory = { categoryId: categoryData.id, subCategoryId: [] };

            category.subCategories.forEach(subCategory => {
              const temp = categoryData.subCategories.find(t => t.id === subCategory.id);
              tempCategory.subCategories.push(temp);
              tempActiveCategory.subCategoryId.push(subCategory.id);
            });

            this.categoryList.push(tempCategory);
            activeCategories.push(tempActiveCategory);
          }
        });
        // console.log("activeCategories");
        // console.log(activeCategories);

        const selectedCategories = this.form.categories
          .reduce((result, item) => {
            return result.concat(item.subCategories);
          }, [])
          .filter(t => t.id);
        // 选中一级业态
        this.form.categories.forEach(item => {
          if (!item.subCategories || item.subCategories.length == 0) {
            selectedCategories.push(item);
          }
        });

        this.categoryNumber = selectedCategories.length || 0;

        this.activeCategoryIds = selectedCategories.map(item => {
          return item.id;
        });

        this.form.categoryDoubles = activeCategories;

        // 代码执行和组件渲染顺序问题，需要加  this.$nextTick
        this.$nextTick(() => {
          for (let index = 0; index < selectedCategories.length; index++) {
            this.$refs.categoryList.toggleRowSelection(
              this.categoryList[selectedCategories[index]],
              true
            );
          }
        });
      }
    },
    // 查询商户列表
    async getBonusRuleShopListAsync(selCardIds) {
      const param = {
        id: Number(this.$route.query.id),
        groupId: this.groupId,
        projectId: this.projectId,
        selCardIds: selCardIds
      };
      const res = await getBonusRuleShopList(param);
      if (res.bizCode === 1) {
        this.shopList = [];
        this.alldata = res.data || [];
        res.data?.map(item => {
          item.shops.map(item2 => {
            this.shopList.push({
              id: item2.id,
              name: item2.name,
              categoryName: item.categoryName
            });
          });
        });

        // 商户数据过多，table下拉滚动显示
        if (this.shopList.length > 10) {
          this.shopTableHeight = "500px";
        } else {
          this.shopTableHeight = null;
        }

        this.toggleShopSelection();
      } else {
        this.$message.error(res.msg);
      }
    },
    // 编辑或查看时默认选中商户
    toggleShopSelection() {
      if (this.showShop) {
        const selectedShop = [];
        for (let i = 0; i < this.form.shops.length; i++) {
          for (let j = 0; j < this.shopList.length; j++) {
            if (this.form.shops[i].id == this.shopList[j].id) {
              selectedShop.push(this.shopList[j]);
              break;
            }
          }
        }

        this.shopNumber = selectedShop.length || 0;
        this.shopList = [...selectedShop];
        this.activeids = selectedShop.map(item => {
          return item.id;
        });
        this.form.shopIds = this.activeids;

        // 代码执行和组件渲染顺序问题，需要加  this.$nextTick
        // this.$nextTick(() => {
        //   for (let index = 0; index < selectedIds.length; index++) {
        //     this.$refs.shopList.toggleRowSelection(this.shopList[selectedIds[index]], true);
        //   }
        // });
      }
    },
    // 调用新增或更新消费积分规则接口
    async createOrUpdateBonusRuleAsync() {
      const checkResult = this.checkSubmit();
      if (!checkResult) {
        return;
      }

      this.disabled = true;

      const param = {
        id: Number(this.$route.query.id),
        groupId: this.groupId,
        projectId: this.projectId,
        ...this.form,
        cardBonusRules: this.selectedCardList
      };
      const res = await createOrUpdateBonusRule(param);
      if (res.bizCode === 1) {
        const that = this;
        this.$message.success({
          message: "保存成功",
          onClose: () => {
            that.$router.push({
              name: "consumePointRules",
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
    },
    getFormRuleItems() {
      if (this.form.isSimpleRuleMode === 1 || this.form.isSimpleRuleMode === 2) {
        this.form.ruleItems = [this.form.simple];
        // 固定模式下，unit字段设为0
        if (this.form.isSimpleRuleMode === 2) {
          this.form.ruleItems[0].unit = 0;
        }
      } else {
        this.form.ruleItems = this.form.advanceList;
      }
    },
    // 提交前校验
    checkSubmit() {
      this.getFormRuleItems();

      if (!this.form.ruleItems || this.form.ruleItems.length == 0) {
        this.$message.error("请填写换算规则");
        return false;
      }
      for (let i = 0; i < this.form.ruleItems.length; i++) {
        var item = this.form.ruleItems[i];
        // 固定模式不需要验证 unit 字段，但需要设置为 0
        if (this.form.isSimpleRuleMode !== 2) {
          if (
            item.unit <= 0 ||
            item.unit > 999999999 ||
            item.bonus <= 0 ||
            item.bonus > 999999999 ||
            !Number.isInteger(item.unit) ||
            !Number.isInteger(item.bonus)
          ) {
            this.$message.error("请正确配置换算规则（1-999999999之间的整数）");
            return false;
          }
        }
        // 简易模式
        if (this.form.isSimpleRuleMode === 1) {
          item.beginTotalAmount = 0;
          item.endTotalAmount = 99999999;
        } else if (this.form.isSimpleRuleMode === 2) {
          // 固定模式
          if (
            item.beginTotalAmount < 0 ||
            item.beginTotalAmount > 999999999 ||
            !Number.isInteger(item.beginTotalAmount) ||
            item.bonus <= 0 ||
            item.bonus > 999999999 ||
            !Number.isInteger(item.bonus)
          ) {
            this.$message.error("请正确配置换算规则（1-999999999之间的整数）");
            return false;
          }
        } else {
          // 高级模式
          if (
            item.beginTotalAmount < 0 ||
            item.beginTotalAmount > 999999999 ||
            !Number.isInteger(item.beginTotalAmount) ||
            item.endTotalAmount <= 0 ||
            item.endTotalAmount > 999999999 ||
            !Number.isInteger(item.endTotalAmount)
          ) {
            this.$message.error("请正确配置换算规则（1-999999999之间的整数）");
            return false;
          }
          // 高级模式下，只有一条规则时，开始金额要大于0，多条时，开始金额等于0
          if (this.form.ruleItems.length == 1) {
            if (item.beginTotalAmount <= 0) {
              this.$message.error("请正确配置换算规则（1-999999999之间的整数）");
              return false;
            }
          }

          // 单笔消费金额要大于上一行，小于下一行
          if (i > 0) {
            var lastItem = this.form.advanceList[i - 1];
            if (item.endTotalAmount <= lastItem.endTotalAmount) {
              this.$message.error("单笔消费金额要大于上一行，小于下一行");
              return false;
            }
          }
        }
      }

      if (!this.selectedCardList || this.selectedCardList.length == 0) {
        this.$message.error("请选择会员卡");
        return false;
      }

      for (let i = 0; i < this.selectedCardList.length; i++) {
        var item = this.selectedCardList[i];
        if (!item.multiple || item.multiple < 0 || item.multiple > 1000) {
          this.$message.error(item.title + "对应的积分倍率必须在0-1000之间");
          return false;
        }
      }

      // 业态
      if (this.form.ruleLevel == 2) {
        if (!this.form.categoryDoubles || this.form.categoryDoubles.length == 0) {
          this.$message.error("请选择业态");
          return false;
        }
      }
      // 商户
      else if (this.form.ruleLevel == 3) {
        if (!this.form.shopIds || this.form.shopIds.length == 0) {
          this.$message.error("请选择商户");
          return false;
        }
      }

      return true;
    },
    // 编辑时查询详情
    async getBonusConsumeRuleAsync() {
      if (this.$route.query.id > 0) {
        const res = await getBonusConsumeRule({ id: this.$route.query.id });
        if (res.bizCode === 1) {
          this.form.ruleName = res.data.ruleName;
          this.form.ruleLevel = res.data.ruleLevel;
          this.form.effectiveTime = res.data.effectiveTime;
          this.form.isSimpleRuleMode = res.data.isSimpleRuleMode;
          this.form.computingMode = res.data.computingMode;
          this.form.cardBonusRules = res.data.cardBonusRules;
          this.form.categories = res.data.categories;
          this.form.shops = res.data.shops || [];
          if (this.form.isSimpleRuleMode === 1 || this.form.isSimpleRuleMode === 2) {
            this.form.simple = res.data.ruleItems[0];
          } else {
            this.form.advanceList = res.data.ruleItems;
          }

          this.form.desc = res.data.desc;

          this.handleRuleLevelChange(this.form.ruleLevel);

          const selectedCardIds = this.form.cardBonusRules?.map(item => {
            return item.cardId;
          });

          await this.getBonusRuleCategoryListAsync(selectedCardIds);
        } else {
          this.$message.error(res.msg);
        }
      }
    }
  }
};
</script>

<style lang="scss" scoped>
.normal-bg {
  padding: 10px;
  margin: 10px;
  background-color: #fff;
}
.content-title {
  margin: 20px 0;
  padding: 10px 0;
  border-bottom: 1px solid #ddd;
  font-size: 16px;
  font-weight: bold;
}
.simple-model span {
  margin: 0 10px;
}
.simple-model .simple-model-span-first {
  margin: 0 10px 0 0;
}
.fixed-model span {
  margin: 0 10px;
}
.fixed-model .fixed-model-span-first {
  margin: 0 10px 0 0;
}
.advance-model {
  margin-bottom: 20px;
}
.advance-model .start-prefix {
  margin-right: 2px;
}
.advance-model .start {
  width: calc(100% - 50px);
}
.advance-model .el-table {
  left: 100px;
}
.bottom-btn {
  margin-top: 20px;
}
::v-deep.el-input-number .el-input__inner {
  text-align: left;
}
</style>
