<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-search-box">
          <el-form ref="form" label-width="100px" size="large">
            <el-row>
              <el-col :span="8">
                <el-form-item label="创建日期">
                  <custom-date-time ref="custombeginEnd" v-model="searchData" beginKey="TimeStart"
                    endKey="TimeEnd"></custom-date-time>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="状态">
                  <el-select v-model="searchData.Status" clearable placeholder="状态" class="wd-400">
                    <el-option :value="1" :label="'已上架'"></el-option>
                    <el-option :value="0" :label="'已下架'"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="关键字">
                  <el-input placeholder="关键字" v-model="searchData.KeyWord" clearable> </el-input>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row>
              <el-col :span="8">
                <el-form-item label="会员卡等级">
                  <el-select v-model="searchData.CardTypeId" clearable placeholder="请输入会员卡等级" class="wd-400">
                    <el-option :value="memberData.ID" :label="memberData.Title"
                      v-for="memberData in memberCardConfigData" :key="memberData.ID"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="支付方式">
                  <el-select v-model="searchData.PaymentMethod" clearable placeholder="支付方式" class="wd-400">
                    <el-option :value="1" :label="'纯积分'"></el-option>
                    <el-option :value="3" :label="'免费'"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
            <el-form-item>
              <el-button size="small" icon="el-icon-search" round @click="getList(1)">查询</el-button>
            </el-form-item>
          </el-form>
        </div>

        <div class="mg-operation-box">
          <el-button plain size="small" @click="add()" type="primary">新增</el-button>
          <el-button plain size="small" @click="batchUpdateStatus(0)" type="primary">批量下架</el-button>
          <el-button plain size="small" @click="batchUpdateStatus(1)" type="primary">批量上架</el-button>
          <el-button plain size="small" @click="goCategory()" type="primary">活动分类管理</el-button>
        </div>

        <div class="mg-result-box">
          <el-table v-loading="table.listLoading" :data="tableData" ref="multipleTable" stripe @sort-change="tabSort"
            @selection-change="handleSelectionChange">
            <el-table-column type="selection" width="50"> </el-table-column>
            <el-table-column prop="Id" label="编号" width="50"></el-table-column>
            <el-table-column prop="Name" label="券名称"></el-table-column>
            <el-table-column prop="CardTypeNames" label="适用卡等级"></el-table-column>
            <el-table-column prop="PaymentMethodName" label="支付方式" width="140"></el-table-column>
            <el-table-column prop="Bonus" label="所需积分" width="140">
              <template v-slot="scope">
                <el-link type="primary" @click="changeBonus(scope.row)">
                  <i class="el-icon-edit">{{ scope.row.Bonus }}</i></el-link>
              </template>
            </el-table-column>
            <el-table-column prop="StockCount" label="总库存" width="140"></el-table-column>
            <el-table-column prop="UsableCount" label="可用库存" width="140">
              <template v-slot="scope">
                <el-link type="primary" @click="changeStock(scope.row)">
                  <i class="el-icon-edit">{{ scope.row.UsableCount }}</i></el-link>
              </template>
            </el-table-column>
            <el-table-column prop="Rank" label="排序权重" width="100">
              <template v-slot="scope">
                <el-link type="primary" @click="changeRank(scope.row)">
                  <i class="el-icon-edit">{{ scope.row.Rank }}</i></el-link>
              </template>
            </el-table-column>
            <el-table-column prop="StatusName" label="状态" width="100"></el-table-column>
            <el-table-column label="操作" width="240" align="center">
              <template slot-scope="{ row }">
                <el-button type="text" size="small" @click="edit(row.Id)">编辑</el-button>
                <el-button type="text" size="small" @click="copy(row.Id)">复制</el-button>
                <el-button type="text" size="small" @click="updateStatus(row.Id, 1)"
                  v-if="row.Status == 0">上架</el-button>
                <el-button type="text" size="small" @click="updateStatus(row.Id, 0)"
                  v-if="row.Status == 1">下架</el-button>
                <el-button type="text" size="small" @click="goRecord(row.Id)">购买记录</el-button>
                <el-button type="text" size="small" @click="clipboard(row, $event)">复制链接</el-button>
              </template>
            </el-table-column>
          </el-table>
        </div>
        <div class="mg-pagination-box">
          <pagination v-show="table.total > 0" :total="table.total" :page.sync="table.pageIndex"
            :limit.sync="table.pageSize" @pagination="paginationFunc" />
        </div>
      </div>
    </div>
    <!--修改库存-->
    <el-dialog :visible.sync="IsShowChangeStock" title="修改库存" width="800px" v-if="IsShowChangeStock">
      <el-form ref="formDataRef" :model="changeStockFormData" label-width="100px">
        <el-form-item label="券活动名称：" prop="Name">
          {{ changeStockFormData.Name }}
        </el-form-item>
        <el-form-item label="当前库存：" prop="UsableCount">
          {{ changeStockFormData.UsableCount }}
        </el-form-item>
        <el-form-item label="调整库存：">
          <el-input-number v-model="changeStockFormData.UpdateStockCount" :min="-(changeStockFormData.UsableCount ?? 0)"
            style="width: 300px" placeholder="正数为增加数量,负数为减少数量" :precision="0" />
        </el-form-item>
      </el-form>
      <template #footer>
        <span class="dialog-footer">
          <el-button type="primary" plain @click="IsShowChangeStock = !IsShowChangeStock">取消</el-button>
          <el-button type="primary" @click="doChangeStock()">确认</el-button>
        </span>
      </template>
    </el-dialog>

    <!--修改积分-->
    <el-dialog :visible.sync="IsShowChangeBonus" title="修改积分" width="800px" v-if="IsShowChangeBonus">
      <el-form ref="formDataRef" :model="changeBonusFormData" label-width="100px">
        <el-form-item label="券活动名称：" prop="Name">
          {{ changeBonusFormData.Name }}
        </el-form-item>
        <el-form-item label="当前积分：" prop="Bonus">
          {{ changeBonusFormData.Bonus }}
        </el-form-item>
        <el-form-item label="修改为：" prop="UpdateBonus">
          <el-input-number v-model="changeBonusFormData.UpdateBonus" :min="-(changeBonusFormData.Bonus ?? 0)"
            style="width: 300px" placeholder="输入积分" :precision="0" />
        </el-form-item>
      </el-form>
      <template #footer>
        <span class="dialog-footer">
          <el-button type="primary" plain @click="IsShowChangeBonus = !IsShowChangeBonus">取消</el-button>
          <el-button type="primary" @click="doChangeBonus()">确认</el-button>
        </span>
      </template>
    </el-dialog>

    <!--修改权重-->
    <el-dialog :visible.sync="IsShowChangeRank" title="修改权重" width="800px" v-if="IsShowChangeRank">
      <el-form ref="formDataRef" :model="changeRankFormData" label-width="100px">
        <el-form-item label="券活动名称：" prop="Name">
          {{ changeRankFormData.Name }}
        </el-form-item>
        <el-form-item label="调整权重：" prop="Rank">
          <el-input-number v-model="changeRankFormData.Rank" :min="0" style="width: 300px" :precision="0" />
        </el-form-item>
      </el-form>
      <template #footer>
        <span class="dialog-footer">
          <el-button type="primary" plain @click="IsShowChangeRank = !IsShowChangeRank">取消</el-button>
          <el-button type="primary" @click="doChangeRank()">确认</el-button>
        </span>
      </template>
    </el-dialog>
  </div>
</template>

<script>
import Pagination from "@/components/Pagination";
import {
  getActivityPageList,
  updateActivityStatus,
  updateStockCount,
  updateBonus,
  updateRankCount
} from "@/api/tianhuan-api";
import { mapGetters } from "vuex";
import { MemberCardConfig } from "@/api/common";
import customDateTime from "@/components/customDateTimeV2";
import handleClipboard from "@/utils/clipboard";
import moment from "moment";
export default {
  components: { Pagination, customDateTime },
  data() {
    return {
      searchData: {
        pageIndex: 1,
        pageSize: 10,
        TimeStart: moment(new Date())
          .subtract(3, "month")
          .format("YYYY-MM-DD 00:00:00"),
        TimeEnd: moment(new Date())
          .add(1, "day")
          .format("YYYY-MM-DD 00:00:00")
      },
      table: {
        pageIndex: 1,
        pageSize: 10,
        total: 20,
        listLoading: true
      },
      updateFormData: {
        Name: ""
      },
      tableData: [],
      dialogUpdateCategoryVisible: false,
      blackOrders: [],
      currentBlackID: 0,
      memberCardConfigData: [],
      IsShowChangeStock: false,
      IsShowChangeBonus: false,
      IsShowChangeRank: false,
      changeStockFormData: null,
      changeBonusFormData: null,
      changeRankFormData: null
    };
  },
  mounted() {
    this.getList();
    this.getMemberCardConfig();
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  methods: {
    clipboard(row, event) {
      handleClipboard(`https://m.mallcoo.cn/a/custom/${this.mallId}/qmVoucher/detail?id=${row.Id}`, event);
    },
    changeRank(row) {
      this.changeRankFormData = _.cloneDeep(row)
      this.IsShowChangeRank = true
    },
    changeBonus(row) {
      this.changeBonusFormData = _.cloneDeep(row)
      this.IsShowChangeBonus = true
    },
    changeStock(row) {
      this.changeStockFormData = _.cloneDeep(row)
      this.IsShowChangeStock = true
    },
    doChangeStock() {
      console.log("此操作")
      this.$confirm("此操作将会改变该券活动的库存，是否确认操作?", "提示", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning"
      })
        .then(() => {
          console.log("444444444444444444444")
          updateStockCount({ Id: this.changeStockFormData.Id, StockCount: this.changeStockFormData.UpdateStockCount }).then(response => {
            if (response.m == 1 && response.d.bizCode == 1) {
              this.$message({
                type: "success",
                message: "操作成功!"
              });
              this.getList(1);
              this.IsShowChangeStock = false
            } else {
              this.$message({
                type: "fail",
                message: response.e || response.d.msg
              });
            }
          });
        })
        .catch(() => { debugger });
    },
    doChangeBonus() {
      this.$confirm("此操作将会改变该券活动的兑换所需积分，是否确认操作?", "提示", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning"
      })
        .then(() => {
          updateBonus({ Id: this.changeBonusFormData.Id, Bonus: this.changeBonusFormData.UpdateBonus }).then(response => {
            if (response.m == 1 && response.d.bizCode == 1) {
              this.$message({
                type: "success",
                message: "操作成功!"
              });
              this.getList(1);
              this.IsShowChangeBonus = false
            } else {
              this.$message({
                type: "fail",
                message: response.e || response.d.msg
              });
            }
          });
        })
        .catch(() => { });
    },
    doChangeRank() {
      this.$confirm("此操作将会改变该券活动的权重，是否确认操作?", "提示", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning"
      })
        .then(() => {
          updateRankCount({ Id: this.changeRankFormData.Id, Rank: this.changeRankFormData.Rank }).then(response => {
            if (response.m == 1 && response.d.bizCode == 1) {
              this.$message({
                type: "success",
                message: "操作成功!"
              });
              this.getList(1);
              this.IsShowChangeRank = false
            } else {
              this.$message({
                type: "fail",
                message: response.e || response.d.msg
              });
            }
          });
        })
        .catch(() => { });
    },
    goRecord(id) {
      this.$router.push(`exchangeRecord?mallid=${this.mallId}&activityId=${id}`);
    },
    goCategory() {
      this.$router.push(`categoryList?mallid=${this.mallId}`);
    },
    handleSelectionChange(val) {
      if (val) {
        this.Ids = val.map(item => item.Id);
      } else {
        this.Ids = [];
      }
    },
    updateStatus(id, status) {
      var message = "";
      if (status == 0) {
        message = "下架";
      } else if (status == 1) {
        message = "上架";
      } else if (status == -1) {
        message = "删除";
      }
      if (!message) {
        this.$message({
          type: "fail",
          message: "操作异常"
        });
        return;
      }
      this.$confirm("此操作将会" + message + "该券活动, 是否确认" + message + "?", "提示", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning"
      })
        .then(() => {
          updateActivityStatus({ Id: id, status: status }).then(response => {
            if (response.m == 1 && response.d.bizCode == 1) {
              this.$message({
                type: "success",
                message: "操作成功!"
              });
              this.getList(1);
            } else {
              this.$message({
                type: "fail",
                message: response.e || response.d.msg
              });
            }
          });
        })
        .catch(() => { });
    },
    batchUpdateStatus(status) {
      var message = "";
      if (status == 0) {
        message = "下架";
      } else if (status == 1) {
        message = "上架";
      } else if (status == -1) {
        message = "删除";
      }
      if (!message) {
        this.$message({
          type: "fail",
          message: "操作异常"
        });
        return;
      }
      //批量删除
      if (!this.Ids || this.Ids.length <= 0) {
        this.$message.error("请选择需要" + message + "的券活动");
      } else {
        this.$confirm("此操作将会" + message + "所有选择券活动,是否确认" + message + "?", "提示", {
          confirmButtonText: "确定",
          cancelButtonText: "取消",
          type: "warning"
        })
          .then(() => {
            updateActivityStatus({ Ids: this.Ids, status: status }).then(response => {
              if (response.m == 1 && response.d.bizCode == 1) {
                this.$message({
                  type: "success",
                  message: "操作成功!"
                });
                this.getList();
              } else {
                this.$message({
                  type: "fail",
                  message: response.e || response.d.msg
                });
              }
            });
          })
          .catch(() => { });
      }
    },
    getMemberCardConfig() {
      MemberCardConfig({}).then(res => {
        if (res.m == 1 && res.d && res.d.bizCode == 1 && res.d.data) {
          this.memberCardConfigData = res.d.data.sort((a, b) => {
            return a.CardLevel - b.CardLevel;
          });
        }
      });
    },
    edit(id) {
      this.$router.push(`activityEdit?mallid=${this.mallId}&id=${id}`);
    },
    add() {
      this.$router.push(`activityEdit?mallid=${this.mallId}`);
    },
    copy(id){
      this.$router.push(`activityCopy?mallid=${this.mallId}&id=${id}`);
    },
    doUpdateCategory() {
      this.$refs.updateFormData.validate(async valid => {
        if (valid) {
          updateActivityCategory({ ...this.updateFormData }).then(res => {
            if (res.m == 1) {
              if (res.d.bizCode == 1) {
                this.$message.success("保存成功");
                this.getList();
                this.dialogUpdateCategoryVisible = false;
              } else {
                this.$message.error(res.d.msg);
              }
            } else {
              this.$message.error(res.m);
            }
          });
        }
      });
    },
    tabSort(v1) {
      let sorttype = null;
      if (v1.order == "descending") {
        sorttype = 1;
      } else if (v1.order == "ascending") {
        sorttype = 2;
      }
      this.searchData.Sort = sorttype;
      this.getList(1);
    },
    async getList(c) {
      if (c) {
        this.table.pageIndex = 1;
        this.searchData.pageIndex = 1;
        this.searchData.pageSize = 10;
      }
      if (!this.searchData.TimeStart || !this.searchData.TimeEnd) {
        this.$message.error("创建日期必须选择");
        return
      }

      getActivityPageList(this.searchData).then(response => {
        if (response.m == 1) {
          this.tableData = response.d.data.data;
          this.table.total = response.d.data.totalCount;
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
</style>
