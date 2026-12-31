<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-search-box">
          <el-form ref="form" label-width="170px" size="large">
            <el-row>
              <el-col :span="8">
                <el-form-item label="规则层次" prop="RuleLevel">
                  <el-select v-model="searchData.RuleLevel" placeholder="请选择" clearable>
                    <el-option label="商场层" :value="1"></el-option>
                    <el-option label="业态层" :value="2"></el-option>
                    <el-option label="商户层" :value="3"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="一级业态">
                  <el-select v-model="searchData.OneLevelCategory" placeholder="请选择" clearable>
                    <el-option
                      v-for="item in oneLevelCategory"
                      :key="item.Code"
                      :label="item.Name"
                      :value="item.Code"
                    >
                    </el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="二级业态">
                  <el-select
                    v-model="searchData.TwoLevelCategory"
                    placeholder="请选择"
                    clearable
                    @focus="getMallCategoryListV2()"
                  >
                    <el-option
                      v-for="item in twoLevelCategory"
                      :key="item.ID"
                      :label="item.Name"
                      :value="item.ID"
                    >
                    </el-option>
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row>
              <el-col :span="8">
                <el-form-item label="商家名称">
                  <el-select v-model="searchData.ShopId" placeholder="请选择" clearable>
                    <el-option
                      v-for="item in shops"
                      :key="item.id"
                      :label="item.name"
                      :value="item.id"
                    >
                    </el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="状态">
                  <el-select v-model="searchData.Status" placeholder="状态" clearable>
                    <el-option
                      v-for="item in statusEnum"
                      :key="item"
                      :label="statusEnum[item]"
                      :value="item"
                    >
                    </el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <!-- <el-col :span="8">
                <el-form-item label="规则名称">
                  <el-input v-model="searchData.RuleName" clearable></el-input>
                </el-form-item>
              </el-col> -->
            </el-row>
            <el-form-item>
              <el-button size="small" icon="el-icon-search" round @click="getList(1)"
                >查询</el-button
              >
            </el-form-item>
          </el-form>
        </div>
        <div class="mg-operation-box">
          <el-button size="small" type="primary" plain @click="addActivity()">新增规则</el-button>
        </div>
        <div class="mg-result-box">
          <el-table v-loading="table.listLoading" :data="tableData" ref="multipleTable" stripe>
            <el-table-column type="expand">
              <template slot-scope="props">
                <el-form label-position="left" inline class="demo-table-expand">
                  <el-form-item
                    label="业态："
                    v-if="props.row.RuleLevel == 1 || props.row.RuleLevel == 2"
                  >
                    <span v-if="props.row.RuleLevel == 1">全部业态</span>
                    <span v-if="props.row.RuleLevel == 2">
                      {{ props.row.CommercialTypesName }}
                    </span>
                  </el-form-item>
                  <el-form-item label="商户：">
                    <span v-if="props.row.RuleLevel == 1 || props.row.RuleLevel == 2"
                      >全部商户</span
                    >
                    <span v-if="props.row.RuleLevel == 3">
                      {{ props.row.ShopsName }}
                    </span>
                  </el-form-item>
                  <el-form-item label="绿心：">
                    <span>{{ props.row.Integral }}</span>
                  </el-form-item>
                </el-form>
              </template>
            </el-table-column>
            <el-table-column prop="RuleLevel" label="规则层次" width="100" align="center">
              <template slot-scope="{ row }">
                {{ RuleLevelEnum[row.RuleLevel] }}
              </template>
            </el-table-column>
            <el-table-column
              prop="ID"
              label="规则编号"
              width="100"
              align="center"
            ></el-table-column>
            <el-table-column prop="RuleName" label="规则名称" width="200"> </el-table-column>
            <el-table-column prop="EffectiveTime" label="生效时间" width="300">
              <template slot-scope="{ row }">
                {{ $moment(row.EffectiveTime).format("YYYY-MM-DD HH:mm:ss") }}
              </template>
            </el-table-column>
            <el-table-column prop="updateTime" label="修改人/修改时间" width="300">
              <template slot-scope="{ row }">
                {{
                  `${row.Updator || ""}/${$moment(row.UpdateTime).format("YYYY-MM-DD HH:mm:ss")}`
                }}
              </template>
            </el-table-column>
            <el-table-column label="状态">
              <template slot-scope="{ row }">
                {{ statusEnum[row.Status] }}
              </template>
            </el-table-column>
            <el-table-column prop="operation" width="220" label="操作">
              <template slot-scope="{ row }">
                <el-button type="text" size="small" @click="editActivity(row.ID)">编辑</el-button>
                <el-button
                  type="text"
                  size="small"
                  @click="offActivity(row.ID, row.RuleName)"
                  v-if="row.Status==1"
                  >禁用</el-button
                >
                 <el-button
                  type="text"
                  size="small"
                  @click="onlineActivity(row.ID, row.RuleName)"
                  v-if="row.Status==0"
                  >启用</el-button
                >
                   <el-button
                  type="text"
                  size="small"
                  @click="deleteActivity(row.ID, row.RuleName)"
                  >删除</el-button
                >
              </template>
            </el-table-column>
          </el-table>
        </div>
        <div class="mg-pagination-box">
          <pagination
            v-show="table.total > 0"
            :total="table.total"
            :page.sync="table.pageIndex"
            :limit.sync="table.pageSize"
            @pagination="paginationFunc"
          />
        </div>
      </div>
    </div>
  </div>
</template>

<script>
import Pagination from "@/components/Pagination";
import customDateTime from "@/components/customDateTimeV2";
import {
  getGreenIntegralRuleList,
  updateDonationProject,
  getMallCategoryList,
  updateGreenIntegralRuleStatus
} from "@/api/xtd-api";
import { getMallCategoryListV2 } from "@/api/common";
import { GetShops } from "@/api/shjl-api";
import { mapGetters } from "vuex";
export default {
  components: { Pagination, customDateTime },
  data() {
    return {
      searchData: {
        pageIndex: 1,
        pageSize: 10,
        RuleLevel: "",
        RuleName: "",
        timeStart: "",
        timeEnd: "",
        name: "",
        Status: "",
        OneLevelCategory: "",
        TwoLevelCategory: ""
      },
      table: {
        pageIndex: 1,
        pageSize: 10,
        total: 0,
        listLoading: true
      },
      tableData: [],
      statusEnum: {
        1: "启用",
        0: "禁用"
      },
      RuleLevelEnum: {
        1: "商场层",
        2: "业态层",
        3: "商户层"
      },
      oneLevelCategory: [],
      twoLevelCategory: [],
      shops: []
    };
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  mounted() {
    this.getList();
    this.getMallCategoryList();
    GetShops({}).then(res => {
      this.shops = res.data.data;
    });
  },
  methods: {
    editActivity(id) {
      this.$router.push(`integralRuleEdit?mallid=${this.mallId}&id=${id}`);
    },
    addActivity() {
      this.$router.push(`integralRuleEdit?mallid=${this.mallId}`);
    },
    offActivity(id, name) {
      this.$confirm(`将对【${name}】执行禁用操作, 是否确认?`, "禁用", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning"
      })
        .then(() => {
          updateGreenIntegralRuleStatus({ id: id, status: 0 }).then(response => {
            if (response.m == 1) {
              if (response.d.bizCode == 1) {
                this.$message.success("禁用成功!");
                this.getList(1);
              } else {
                this.$message.error(response.d.msg);
              }
            } else {
              this.$message.error(response.e || "网络异常，请稍后重试！");
            }
          });
        })
        .catch(() => {});
    },
    onlineActivity(id, name) {
      this.$confirm(`将对【${name}】执行启用操作, 是否确认?`, "启用", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning"
      })
        .then(() => {
          updateGreenIntegralRuleStatus({ id: id, status: 1 }).then(response => {
            if (response.m == 1) {
              if (response.d.bizCode == 1) {
                this.$message.success("启用成功!");
                this.getList(1);
              } else {
                this.$message.error(response.d.msg);
              }
            } else {
              this.$message.error(response.e || "网络异常，请稍后重试！");
            }
          });
        })
        .catch(() => {});
    },
    deleteActivity(id, name) {
       this.$confirm(`将对【${name}】执行删除操作, 是否确认?`, "删除", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning"
      })
        .then(() => {
          debugger
          updateGreenIntegralRuleStatus({ id: id, status: -1 }).then(response => {
            if (response.m == 1) {
              if (response.d.bizCode == 1) {
                this.$message.success("启用成功!");
                this.getList(1);
              } else {
                this.$message.error(response.d.msg);
              }
            } else {
              this.$message.error(response.e || "网络异常，请稍后重试！");
            }
          });
        })
        .catch(() => {});
    },
    getList(c) {
      if (c) {
        this.searchData.pageIndex = 1;
        this.searchData.pageSize = 10;
      }

      getGreenIntegralRuleList(this.searchData).then(response => {
        if (response.m == 1 && response.d) {
          if (response.d.bizCode == 1) {
            this.tableData = response.d.data.data;
            this.table.total = response.d.data.totalCount;
            if (c) {
              this.table.pageIndex = 1;
              this.table.pageSize = 10;
            }
          } else {
            this.$message.error(response.d.msg || "网络异常，请稍后重试");
          }
        } else {
          this.$message.error(response.e || "网络异常，请稍后重试");
        }
        this.table.listLoading = false;
      });
    },
    paginationFunc(e) {
      this.table.pageIndex = e.page;
      this.table.pageSize = e.limit;
      this.table.listLoading = true;
      this.searchData.pageIndex = this.table.pageIndex;
      this.searchData.pageSize = this.table.pageSize;
      this.getList();
    },
    getMallCategoryList() {
      getMallCategoryList({ MallID: this.mallId })
        .then(response => {
          if (response.m == 1) {
            if (response.d.bizCode == 1 && response.d.data) {
              this.oneLevelCategory = response.d.data || [];
            } else {
              // this.$message.error(response.d.msg);
            }
          } else {
            // this.$message.error(response.e);
          }
        })
        .catch(() => {});
    },
    getMallCategoryListV2() {
      getMallCategoryListV2({ Level: 2, ParentID: this.searchData.OneLevelCategory }).then(res => {
        this.twoLevelCategory = res.d.data || [];
      });
    }
  }
};
</script>
<style scoped>
.top20 {
  margin-top: 20px;
}
.max {
  width: 100%;
}
.tiaozhengtip {
  margin-top: 10px;
  margin-left: 10px;
}
.upload-demo {
  display: inline-block;
  margin-left: 10px;
}
.demo-table-expand {
  font-size: 0;
}
.demo-table-expand /deep/ .el-form-item__label {
  width: 70px;
}
.demo-table-expand .el-form-item {
  margin-right: 0;
  margin-bottom: 0;
  width: 100%;
}
</style>
