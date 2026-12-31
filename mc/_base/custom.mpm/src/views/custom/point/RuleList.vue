<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>

      <customTable ref="customTab" v-model="searchData" :ResetFun="resetFun" :SearchFun="getIntegralDeductionRuleList">
        <template #SearchContent>
          <el-form ref="form" label-width="170px" size="large">
            <el-row>
              <el-col :span="8">
                <el-form-item label="规则ID">
                  <el-input placeholder="规则ID" v-model="searchData.ruleID" clearable></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="规则名称">
                  <el-input placeholder="规则名称" v-model="searchData.activityName" clearable></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="规则状态">
                  <el-select v-model="searchData.status" clearable placeholder="规则状态" style="width: 100%">
                    <el-option v-for="item in statusTypes" :key="item.value" :label="item.label" :value="item.value">
                    </el-option>
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
          </el-form>
        </template>

        <template #ActionBtn>
          <el-button plain size="small" @click="gotoEdit()" type="primary">新增规则</el-button>
          <el-button plain size="small" @click="gotoConfig()" type="primary">全局配置</el-button>
        </template>

        <template #TableContent>
          <el-table-column prop="id" width="80" label="规则ID"></el-table-column>
          <el-table-column prop="activityName" label="规则名称"></el-table-column>
          <el-table-column prop="activityBegin" width="160" label="活动时间">
            <template slot-scope="{ row }">
              <span>{{ row.activityBegin }}<br />{{ row.activityEnd }}</span>
            </template>
          </el-table-column>
          <el-table-column prop="activityTotalAmount" width="170" label="活动金额/笔数">
            <template slot-scope="{ row }">
              <span>{{ row.activityTotalAmount == 0 ? "不限" : row.activityTotalAmount }}/{{ row.activitiesTotalNumber == 0
                ? "不限" : row.activitiesTotalNumber }}</span>
            </template>
          </el-table-column>
          <el-table-column prop="singeTotalAmountLimit" width="160" label="单日限额/笔数">
            <template slot-scope="{ row }">
              <span>{{ row.hasSingeTotalAmountLimit == false ? "不限" : row.singeTotalAmountLimit }}/{{
                row.hasSingeTotalNumberLimit == false ? "不限" : row.singeTotalNumberLimit }}</span>
            </template>
          </el-table-column>
          <el-table-column prop="maxAmount" width="160" label="今日剩余金额/笔数">
            <template slot-scope="{ row }">
              <span>{{ row.hasSingeTotalAmountLimit == false ? "不限" : row.singeTotalAmountLimit - row.singeTotalAmount
              }}/{{
  row.hasSingeTotalNumberLimit == false ? "不限" : row.singeTotalNumberLimit - row.singeTotalCount }}</span>
            </template>
          </el-table-column>
          <el-table-column prop="orderDeductionRatio" width="90" label="整单比率"></el-table-column>
          <el-table-column prop="status" width="90" label="状态">
            <template slot-scope="{ row }">
              <el-tag :type="orderStatusCssInit(row.status)">{{
                orderStatusStrInit(row.status)
              }}</el-tag>
            </template>
          </el-table-column>
          <el-table-column prop="createTime" width="150" label="创建时间/创建人">
            <template slot-scope="{ row }">
              <span>{{ row.createTime }}<br />{{ row.creator }}</span>
            </template>
          </el-table-column>
          <el-table-column prop="updateTime" width="150" label="修改时间/修改人">
            <template slot-scope="{ row }">
              <span>{{ row.updateTime }}<br />{{ row.updator }}</span>
            </template>
          </el-table-column>
          <el-table-column prop="operation" width="180" label="操作">
            <template slot-scope="{ row }">
              <el-button type="text" size="small" @click="gotoDetail(row.id)">查看 </el-button>
              <el-button v-if="row.status != 1" type="text" size="small" @click="changeStatus(row.id, 1)">启用
              </el-button>
              <el-button v-if="row.status != 1" type="text" size="small" @click="gotoEdit(row.id)">编辑 </el-button>
              <el-button v-if="row.status != 1" type="text" size="small" @click="changeStatus(row.id, -1)">删除
              </el-button>
              <el-button v-if="row.status == 1" type="text" size="small" @click="changeStatus(row.id, 0)">冻结
              </el-button>
              <el-button type="text" size="small" @click="gotoRecord(row.id)">抵扣明细列表
              </el-button>
            </template>
          </el-table-column>
        </template>
      </customTable>
    </div>
  </div>
</template>
  
  
<script>
import customTable from "@/components/customTableV2";

import { mapGetters } from "vuex";
import { GetIntegralDeductionRuleList, UpdateIntegralDeductionRuleStatus } from "@/api/point-api";

export default {
  components: {
    customTable
  },
  data() {
    return {
      statusTypes: [
        {
          value: 0,
          label: "冻结"
        },
        {
          value: 1,
          label: "正常"
        }
      ],
      searchData: {
        ruleID: null,
        activityName: null,
        status: null,

      }
    };
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  mounted() {

  },
  methods: {
    getIntegralDeductionRuleList: GetIntegralDeductionRuleList,
    resetFun() {
      this.searchData = {
        ruleID: null,
        activityName: null,
        status: null,
      };
    },
    orderStatusCssInit(status) {
      if (status == 1) return "success";
      else if (status == 0) return "danger";
      else return "info";
    },
    orderStatusStrInit(status) {
      if (status == 1) return "正常";
      else if (status == 0) return "冻结";
      else return "未知";
    },
    changeStatus(rid, status) {
      var self = this;
      var message = "";
      if (status == 1) message = "启用";
      else if (status == 0) message = "冻结";
      else message = "删除";

      self
        .$confirm("此操作将会" + message + "该积分抵现规则, 是否确认?", "提示", {
          confirmButtonText: "确定",
          cancelButtonText: "取消",
          type: "warning"
        })
        .then(() => {
          UpdateIntegralDeductionRuleStatus({ id: rid, status: status }).then(response => {
            if (response.m == 1) {
              if (response.d.bizCode == 1 && response.d.data) {
                var result = response.d.data;
                if (result.success) {
                  self.$message({
                    message: message + "成功",
                    type: "success",
                    onClose: () => {
                      this.$refs.customTab.getList();
                    }
                  });
                } else {

                  this.$confirm("" + result.message + "；卡等级：" + result.cardTitles + "；商户名称：" + result.shopNames + " 产生规则冲突", "提示", {
                    type: "warning"
                  })
                    .then(() => { })
                    .catch(() => { });
                }
              } else {
                self.$message.error(response.d.msg);
              }
            } else {
              self.$message.error(response.e);
            }
          });
        })
        .catch(() => { });

    },
    gotoEdit(id) {
      if (id) {
        this.$router.push(`ruleEdit?mallId=${this.mallId}&id=${id}`);
      } else {
        this.$router.push(`ruleEdit?mallId=${this.mallId}`);
      }
    },
    gotoDetail(id) {
      this.$router.push(`ruleDetail?mallId=${this.mallId}&id=${id}`);
    },
    gotoConfig(id) {
      this.$router.push(`globalConfig?mallId=${this.mallId}`);
    },
    gotoRecord(id) {
      if (id) {
        this.$router.push(`PointDeductionList?mallId=${this.mallId}&id=${id}`);
      }
    }

  }
};
</script>
<style lang="scss" scoped></style>
