<template>
    <div class="app-container">
      <div class="mg-box">
        <div class="mg-tit-bar">
          <h1>{{ this.$route.meta.title }}</h1>
        </div>
  
        <customTable ref="customTab" v-model="searchData" :SearchFun="getPointRuleList">
          <template #SearchContent>
            <el-form ref="form" label-width="170px" size="large">
              <el-row>
                <el-col :span="8">
                  <el-form-item label="规则编号">
                    <el-input placeholder="规则编号" v-model="searchData.ruleNo" clearable></el-input>
                  </el-form-item>
                </el-col>
              </el-row>
            </el-form>
          </template>
  
          <template #ActionBtn>
            <el-button plain size="small" @click="gotoEdit()" type="primary">新增规则</el-button>
          </template>
  
          <template #TableContent>
            <el-table-column prop="ruleNo" width="120" label="规则编号"></el-table-column>
            <el-table-column prop="cardName" label="会员等级"></el-table-column>
            <el-table-column prop="effectiveStartTime" width="150" label="生效时间">
              <template slot-scope="{ row }">
                <span>{{ row.effectiveStartTime }}<br />{{ row.effectiveEndTime }}</span>
              </template>
            </el-table-column>
            <el-table-column prop="weekdayIntegral" width="180" label="积分使用规则(平日)">
              <template slot-scope="{ row }">
                <span>{{ row.weekdayIntegral }}积分={{ row.weekdayAmount }}元</span>
              </template>
            </el-table-column>
            <el-table-column prop="nonWeekdayIntegral" width="200" label="积分使用规则(非平日)">
              <template slot-scope="{ row }">
                <span>{{ row.nonWeekdayIntegral }}积分={{ row.nonWeekdayAmount }}元</span>
              </template>
            </el-table-column>
            <el-table-column prop="maxAmount" label="单日最大限额">
                <template slot-scope="{ row }">
                    <span>{{ row.maxAmount }}元</span>
                </template>
            </el-table-column>
            <el-table-column prop="maxTimesPerDay" label="单车每天积分消耗次数"></el-table-column>
            <el-table-column prop="ruleStatus" label="状态">
            <template slot-scope="{ row }">
              <el-tag :type="orderStatusCssInit(row.ruleStatus)">{{
                orderStatusStrInit(row.ruleStatus)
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
            <el-table-column prop="operation" width="200" label="操作">
              <template slot-scope="{ row }">
                <el-button v-if="row.ruleStatus==2" type="text" size="small" @click="changeStatus(row.id, 1)">上架 </el-button>
                <el-button v-if="row.ruleStatus==2" type="text" size="small" @click="gotoEdit(row.id)">编辑 </el-button>
                <el-button v-if="row.ruleStatus==2" type="text" size="small" @click="changeStatus(row.id, 3)">删除 </el-button>
                <el-button v-if="row.ruleStatus==1" type="text" size="small" @click="changeStatus(row.id, 2)">下架 </el-button>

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
  import { GetPointRuleList, ChangePointRuleStatus } from "@/api/shangjia-api";
  
  export default {
    components: {
      customTable
    },
    data() {
      return {
        searchData: {
            ruleNo:""
        }
      };
    },
    computed: {
      ...mapGetters(["mallId"])
    },
    mounted() {

    },
    methods: {
        getPointRuleList: GetPointRuleList,
        orderStatusCssInit(status) {
      if (status == 1) return "success";
      else if (status == 2) return "danger";
      else return "info";
    },
    orderStatusStrInit(status) {
      if (status == 1) return "正常";
      else if (status == 2) return "下架";
      else return "未知";
    },
    changeStatus(rid, status){
        var self = this;
        var message = "";
        if (status == 1) message = "上架";
         else if (status == 2) message = "下架";
            else message = "删除";

            self
          .$confirm("此操作将会" + message + "该积分规则, 是否确认?", "提示", {
            confirmButtonText: "确定",
            cancelButtonText: "取消",
            type: "warning"
          })
          .then(() => {
            ChangePointRuleStatus({ id: rid, ruleStatus: status }).then(response => {
              if (response.m == 1) {
                if (response.d.bizCode == 1 && response.d.data) {
                  self.$message({
                    message: message + "成功",
                    type: "success",
                    onClose: () => {
                      this.$refs.customTab.getList();
                    }
                  });
                } else {
                  self.$message.error(response.d.msg);
                }
              } else {
                self.$message.error(response.e);
              }
            });
          })
          .catch(() => {});

    },
  
      gotoEdit(id) {
        if (id) {
          this.$router.push(`ruleEdit?mallid=${this.mallId}&id=${id}`);
        } else {
          this.$router.push(`ruleEdit?mallid=${this.mallId}`);
        }
      }
    }
  };
  </script>
  <style lang="scss" scoped>
  </style>