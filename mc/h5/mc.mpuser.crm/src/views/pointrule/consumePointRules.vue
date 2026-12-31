<template>
  <div class="app-container">
    <div class="pg-box">
      <div class="pg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="pg-con-box">
        <div class="pg-search-box">
          <el-form
            ref="form"
            class="search-form"
            size="large"
            :model="form"
            :rules="rules"
            label-width="170px"
          >
            <el-row>
              <el-col :span="8">
                <el-form-item label="规则名称" prop="ruleName">
                  <el-input
                    v-model="form.ruleName"
                    :maxlength="25"
                    clearable
                    autocomplete="off"
                    placeholder="请输入规则名称"
                  />
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="规则编号" prop="id">
                  <el-input
                    v-model.number="form.id"
                    maxlength="15"
                    clearable
                    autocomplete="off"
                    placeholder="请输入规则编号"
                  />
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="适用等级" prop="cardConfigId">
                  <el-select
                    v-model="form.cardConfigId"
                    clearable
                    placeholder="请选择"
                    style="width: 100%"
                  >
                    <el-option
                      v-for="item in cardLevelConfigList"
                      :key="item.id"
                      :label="item.title"
                      :value="item.id"
                    />
                  </el-select>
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
                    style="width: 100%"
                  >
                    <el-option
                      v-for="item in enums.ruleLevelList"
                      :key="item.value"
                      :label="item.label"
                      :value="item.value"
                    />
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="父业态" prop="categoryId">
                  <el-select
                    v-model="form.categoryId"
                    clearable
                    placeholder="请选择"
                    style="width: 100%"
                    @change="handleCategoryChange"
                  >
                    <el-option
                      v-for="item in categoryList"
                      :key="item.id"
                      :label="item.name"
                      :value="item.id"
                    />
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="子业态" prop="subCategoryId">
                  <el-select
                    v-model="form.subCategoryId"
                    clearable
                    placeholder="请选择"
                    style="width: 100%"
                  >
                    <el-option
                      v-for="item in subCategoryList"
                      :key="item.id"
                      :label="item.name"
                      :value="item.id"
                    />
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row>
              <el-col :span="8">
                <el-form-item label="商户" prop="shopId">
                  <el-select
                    v-model="form.shopIds"
                    multiple
                    clearable
                    filterable
                    placeholder="请选择"
                    style="width: 100%"
                  >
                    <el-option
                      v-for="item in shopList"
                      :key="item.id"
                      :label="item.name"
                      :value="item.id"
                    />
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="状态" prop="bizStatus">
                  <el-select
                    v-model="form.bizStatus"
                    clearable
                    placeholder="请选择"
                    style="width: 100%"
                  >
                    <el-option
                      v-for="item in bizStatusList"
                      :key="item.value"
                      :label="item.label"
                      :value="item.value"
                    />
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row>
              <el-col :lg="24">
                <el-form-item v-if="checkPermission('BonusRuleList')">
                  <el-button size="small" icon="el-icon-search" round @click="search('form')"
                    >搜索</el-button
                  >
                </el-form-item>
              </el-col>
            </el-row>
          </el-form>
        </div>
        <div class="pg-operation-box">
          <el-button v-if="checkPermission('BonusRuleEdit')" type="primary" plain @click="handleAdd"
            >新增</el-button
          >
        </div>
        <div class="pg-result-box hasloading">
          <LoadingArea v-show="loading" />
          <transition name="fade">
            <el-table v-if="list.length" :data="list">
              <el-table-column type="expand">
                <template slot-scope="props">
                  <el-form label-position="left" inline class="my-table-expand" label-width="100px">
                    <el-form-item v-if="props.row.ruleLevel != 3" label="业态：">
                      <span>{{ props.row.categoriesCN }}</span>
                    </el-form-item>
                    <el-form-item label="商户：">
                      <span>{{ props.row.shopsCN }}</span>
                    </el-form-item>
                    <el-form-item label="适用等级：">
                      <span>{{ props.row.cardBonusRulesCN }}</span>
                    </el-form-item>
                    <el-form-item label="换算规则：">
                      <span
                        v-for="(item, index) in props.row.ruleItemsCNList"
                        :key="index"
                        class="rule-item"
                        >{{ item }}</span
                      >
                    </el-form-item>
                  </el-form>
                </template>
              </el-table-column>
              <el-table-column label="规则编号" prop="id" />
              <el-table-column label="规则名称" prop="ruleName" />
              <el-table-column label="规则层级" prop="ruleLevelCN" />
              <el-table-column label="生效时间" prop="effectiveTime" />
              <el-table-column label="最后修改" prop="updateDesc" min-width="160" />
              <el-table-column label="状态">
                <template slot-scope="scope">
                  <span :class="getStatusClass(scope.row.bizStatus)">
                    {{ scope.row.statusCN }}
                  </span>
                </template>
              </el-table-column>
              <el-table-column label="操作">
                <template slot-scope="scope">
                  <el-button
                    v-if="
                      checkPermission('BonusRuleEdit') &&
                      (scope.row.bizStatus == 1 || scope.row.bizStatus == 2)
                    "
                    size="mini"
                    type="text"
                    @click="handleEdit(scope.row.id)"
                    >编辑</el-button
                  >
                  <el-button
                    v-if="checkPermission('BonusRuleEdit') && scope.row.bizStatus == 1"
                    size="mini"
                    type="text"
                    @click="dialogHandleShow(3, scope.row)"
                    >下线</el-button
                  >
                  <el-button
                    v-if="checkPermission('BonusRuleEdit') && scope.row.bizStatus == 2"
                    size="mini"
                    type="text"
                    @click="dialogHandleShow(2, scope.row)"
                    >启用</el-button
                  >
                  <el-button
                    v-if="
                      checkPermission('BonusRuleEdit') &&
                      (scope.row.bizStatus == 1 || scope.row.bizStatus == 2)
                    "
                    size="mini"
                    type="text"
                    @click="dialogHandleShow(1, scope.row)"
                    >删除</el-button
                  >
                  <el-button
                    v-if="checkPermission('BonusRuleList')"
                    size="mini"
                    type="text"
                    @click="handleView(scope.row.id)"
                    >查看</el-button
                  >
                </template>
              </el-table-column>
            </el-table>
          </transition>
          <EmptyArea v-show="!loading && !list.length" />
        </div>
        <div v-if="totalCount" class="pg-pagination-box">
          <el-pagination
            :hide-on-single-page="false"
            layout="total, prev, pager, next"
            :current-page="pageIndex"
            :page-size="pageSize"
            :total="totalCount"
            @current-change="currentPageChange"
          />
        </div>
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
                  消费积分规则删除后不可恢复，规则删除后可能导致消费无匹配的规则或匹配到其他规则。确认要删除吗？
                </p>
                <p v-if="dialogType == 2" class="color-red">确认要启用规则吗？</p>
                <p v-if="dialogType == 3" class="color-red">
                  规则下线后可能导致消费无匹配的规则或匹配到其他规则。
                </p>
              </el-col>
            </el-row>

            <span slot="footer" class="dialog-footer">
              <el-button :disabled="disabled" @click="dialogHandleVisible = false">取 消</el-button>
              <el-button type="primary" :disabled="disabled" @click="handle()">确 定</el-button>
            </span>
          </el-dialog>
        </div>
      </div>
    </div>
  </div>
</template>

<script>
import { mapGetters } from "vuex";
import { bizStatusEnum, consumeBonusRuleEnum } from "@/utils/enum/enums";
import { getMemberCardConfigs } from "@/api/member";
import { getProjectFormat } from "@/api/projectbase/index";
import { getShopList, getCategoryList } from "@/api/member";
import {
  getBonusConsumeRulePage,
  enableBonusConsumeRule,
  disableBonusConsumeRule,
  deleteBonusConsumeRule
} from "@/api/pointrule";
import EmptyArea from "@/components/user/empty";
export default {
  name: "ConsumePointRules",
  components: {
    EmptyArea
  },
  props: {},
  data() {
    // 规则编号校验
    const checkNumber = (rule, value, callback) => {
      if (value !== "" && value !== null && value !== undefined) {
        if (!Number.isInteger(value) || Number(value) <= 0) {
          return callback(new Error("请输入正整数"));
        }
      }
      callback();
    };

    return {
      // 操作弹窗
      dialogHandleVisible: false,
      dialogType: 1, // 1删除，2启用，3禁用
      dialogData: {
        id: "",
        ruleName: ""
      },

      disabled: false, // 按钮可用状态

      pageIndex: 1,
      pageSize: 20,
      totalCount: 0,
      enums: {
        statusList: [],
        ruleLevelList: []
      },
      cardLevelConfigList: [],
      categoryList: [],
      subCategoryList: [],
      shopList: [],
      form: {},
      loading: true,
      list: [],
      // 状态及对应描述
      bizStatusList: [
        { value: 1, label: "启用" },
        { value: 2, label: "未启用" },
        { value: 3, label: "已删除" }
      ],
      rules: {
        id: [{ validator: checkNumber, trigger: "blur" }]
      }
    };
  },
  beforeRouteLeave(to, from, next) {
    if (to.name == "consumePointRuleEdit") {
      this.$store.dispatch("app/cacheComponent", [from.name]);
    } else {
      this.$store.dispatch("app/cacheComponent", []);
    }

    next();
  },
  activated() {
    this.buildStatusEnum();
    this.getMemberCardConfigsAsync();
    this.getCategoryListAsync();
    this.getShopListAsync();
    this.getBonusConsumeRulePageAsync();
  },
  computed: {
    ...mapGetters(["groupId", "projectId"])
  },
  created() {
    this.buildStatusEnum();
    this.getMemberCardConfigsAsync();
    this.getCategoryListAsync();
    this.getShopListAsync();
    this.getBonusConsumeRulePageAsync();
  },
  mounted() {},
  methods: {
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
    buildStatusEnum() {
      if (this.enums.statusList.length == 0) {
        this.enums.statusList = this.bizStatusList;
      }

      if (this.enums.ruleLevelList.length == 0) {
        this.enums.ruleLevelList = consumeBonusRuleEnum.getList();
      }
    },
    // 搜索
    search(formName) {
      this.$refs[formName].validate(valid => {
        if (valid) {
          this.loading = true;
          this.pageIndex = 1;
          this.list = [];
          this.getBonusConsumeRulePageAsync();
        }
      });
    },
    // 切换分页
    currentPageChange(pageIndex) {
      this.pageIndex = pageIndex;
      this.getBonusConsumeRulePageAsync();
    },
    // 弹出操作提示框
    dialogHandleShow(type, data) {
      this.dialogData = data;
      this.dialogType = type;
      this.dialogHandleVisible = true;
    },
    // 操作数据
    async handle() {
      this.disabled = true;
      // 删除
      if (this.dialogType == 1) {
        await this.handleDelete(this.dialogData.id);
      }
      // 启用
      else if (this.dialogType == 2) {
        await this.handleEnable(this.dialogData.id);
      }
      // 禁用
      else if (this.dialogType == 3) {
        await this.handleDisable(this.dialogData.id);
      }
      this.dialogHandleVisible = false;
      this.disabled = false;
    },
    async handleDelete(id) {
      const res = await deleteBonusConsumeRule({ id });
      if (res.bizCode === 1) {
        this.$message.success("删除成功");
        await this.getBonusConsumeRulePageAsync();
      } else {
        this.$message.error(res.msg);
      }
    },
    async handleDisable(id) {
      const res = await disableBonusConsumeRule({ id });
      if (res.bizCode === 1) {
        this.$message.success("下线成功");
        await this.getBonusConsumeRulePageAsync();
      } else {
        this.$message.error(res.msg);
      }
    },
    async handleEnable(id) {
      const res = await enableBonusConsumeRule({ id });
      if (res.bizCode === 1) {
        this.$message.success("启用成功");
        await this.getBonusConsumeRulePageAsync();
      } else {
        this.$message.error(res.msg);
      }
    },
    // 新增
    handleAdd() {
      this.$router.push({
        name: "consumePointRuleEdit",
        query: {
          ht: 1, // 新增
          groupId: this.groupId,
          projectId: this.projectId
        }
      });
    },
    // 编辑
    handleEdit(id) {
      this.$router.push({
        name: "consumePointRuleEdit",
        query: {
          id: id,
          ht: 2, // 编辑
          groupId: this.groupId,
          projectId: this.projectId
        }
      });
    },
    // 查看
    handleView(id) {
      this.$router.push({
        name: "consumePointRuleEdit",
        query: {
          id: id,
          ht: 3, // 查看
          groupId: this.groupId,
          projectId: this.projectId
        }
      });
    },
    // 查询会员卡等级配置列表
    async getMemberCardConfigsAsync() {
      if (this.cardLevelConfigList.length == 0) {
        const res = await getMemberCardConfigs({
          groupId: this.groupId,
          projectId: this.projectId
        });
        if (res.bizCode == 1) {
          this.cardLevelConfigList = res.data;
        } else {
          this.$message.error("会员等级加载失败");
        }
      }
    },
    // 查询业态配置列表
    async getCategoryListAsync() {
      const res = await getProjectFormat({
        groupId: this.groupId,
        projectId: this.projectId
      });
      if (res.bizCode == 1) {
        this.categoryList = res.data;
        this.subCategoryList = this.categoryList.reduce((result, item) => {
          return result.concat(item.children);
        }, []);
      } else {
        this.$message.error("业态加载失败");
      }
    },
    // 一级业态下拉选择内容变化时，修改二级业态下拉列表内容
    handleCategoryChange(categoryId) {
      if (categoryId) {
        this.subCategoryList = this.categoryList
          .filter(item => item.id === categoryId)
          .reduce((result, item) => {
            return result.concat(item.children);
          }, []);
      } else {
        this.subCategoryList = this.categoryList.reduce((result, item) => {
          return result.concat(item.children);
        }, []);
      }
    },
    // 查询商户配置列表
    async getShopListAsync() {
      const res = await getShopList({
        groupId: this.groupId,
        projectId: this.projectId
      });
      if (res.bizCode == 1) {
        this.shopList = res.data;
      } else {
        this.$message.error("业态加载失败");
      }
    },
    // 查询消费积分规则列表
    async getBonusConsumeRulePageAsync() {
      const param = {
        groupId: this.groupId,
        projectId: this.projectId,
        pageIndex: this.pageIndex,
        pageSize: this.pageSize,
        ...this.form
      };
      const res = await getBonusConsumeRulePage(param);
      this.loading = false;
      if (res.bizCode === 1) {
        this.list = res.data.list?.map(item => {
          return {
            ruleLevelCN: consumeBonusRuleEnum.getList().find(t => t.value == item.ruleLevel)?.label,
            statusCN: this.bizStatusList.find(t => t.value == item.bizStatus)?.label,
            categoriesCN: this.convertCategoryString(item.categories),
            shopsCN: _.isNil(item.shops)
              ? "全部商户"
              : item.shops?.map(item2 => item2.name).join("，"),
            cardBonusRulesCN: item.cardBonusRules
              ?.map(item2 => {
                return item2.title + "(" + item2.multiple + "倍)";
              })
              .join("，"),
            ruleItemsCNList:
              item.isSimpleRuleMode === 0
                ? item.ruleItems?.map((item2, index2) => {
                    if (index2 == item.ruleItems.length - 1) {
                      return (
                        "单笔" +
                        item2.beginTotalAmount +
                        "元以上，每" +
                        item2.unit +
                        "元 → " +
                        item2.bonus +
                        "积分"
                      );
                    } else {
                      return (
                        "单笔" +
                        item2.beginTotalAmount +
                        " ~ " +
                        item2.endTotalAmount +
                        "元，每" +
                        item2.unit +
                        "元 → " +
                        item2.bonus +
                        "积分"
                      );
                    }
                  })
                : item.isSimpleRuleMode === 1
                ? ["每" + item.ruleItems[0].unit + "元 → " + item.ruleItems[0].bonus + "积分"]
                : item.isSimpleRuleMode === 2
                ? [
                    item.ruleItems[0].beginTotalAmount +
                      "元(含)以上 → " +
                      item.ruleItems[0].bonus +
                      "积分"
                  ]
                : [],
            updateDesc: item.updateTime + "," + item.updater,
            ...item
          };
        });
        this.totalCount = res.data.totalCount;
      } else {
        this.$message.error(res.msg);
      }
    },
    // 转换列表业态显示字符串
    convertCategoryString(categories) {
      if (_.isNil(categories)) {
        return "全部业态";
      }

      const categoryArray = [];
      categories.forEach(top => {
        if (_.isNil(top.subCategories) || top.subCategories.length == 0) {
          categoryArray.push(top.name + " - 全部" + top.name);
        } else {
          const tempArray = top.subCategories?.reduce((result, item) => {
            return result.concat(top.name + " - " + item.name);
          }, []);
          categoryArray.push(tempArray);
        }
      });

      return categoryArray.join("，");
    }
  }
};
</script>

<style lang="scss" scoped>
.my-table-expand {
  font-size: 0;
}
.my-table-expand label {
  width: 90px;
  color: #99a9bf;
}
.my-table-expand .el-form-item {
  margin-right: 0;
  margin-bottom: 0;
  width: 100%;
}
.my-table-expand .rule-item {
  display: block;
}
.color-red {
  color: red;
}
</style>
