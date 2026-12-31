<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-search-box">
          <el-form ref="form" label-width="170px" size="large">
            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item label="任务名称">
                  <!-- <el-input
                    v-model="searchData.name"
                    placeholder="请输入任务名称"
                    clearable
                  ></el-input> -->
                  <el-select
                    style="width: 100%"
                    v-model="searchData.missionID"
                    clearable
                    filterable
                    placeholder="请选择任务"
                  >
                    <el-option
                      v-for="item in missionList"
                      :key="item.id"
                      :label="'[' + item.id + ']' + item.name"
                      :value="item.id"
                    >
                    </el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="7">
                <el-form-item label="任务状态">
                  <el-select
                    style="width: 100%"
                    v-model="searchData.missionStatus"
                    clearable
                    placeholder="请选择任务状态"
                  >
                    <el-option :value="0" label="待生效"></el-option>
                    <el-option :value="1" label="生效中"></el-option>
                    <el-option :value="2" label="已结束"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="7">
                <el-form-item label="发布状态">
                  <el-select
                    v-model="searchData.status"
                    style="width: 100%"
                    clearable
                    placeholder="请选择状态"
                  >
                    <el-option :value="1" label="启用"></el-option>
                    <el-option :value="0" label="禁用"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item label="任务类型">
                  <el-select
                    v-model="searchData.type"
                    style="width: 100%"
                    clearable
                    placeholder="请选择任务类型"
                  >
                    <el-option :value="2" label="进度型"></el-option>
                    <el-option :value="1" label="非进度型"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="7">
                <el-form-item label="任务用途">
                  <el-select
                    v-model="searchData.missionWay"
                    style="width: 100%"
                    clearable
                    placeholder="请选择任务用途"
                  >
                    <el-option :value="0" label="标准任务"></el-option>
                    <el-option :value="1" label="升降级任务"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="7">
                <el-form-item label="任务分组">
                  <el-select
                    style="width: 100%"
                    v-model="searchData.missionGroupId"
                    clearable
                    filterable
                    placeholder="请选择分组"
                  >
                    <el-option
                      v-for="item in missionGroupList"
                      :key="item.id"
                      :label="'[' + item.id + ']' + item.name"
                      :value="item.id"
                    >
                    </el-option>
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
            <el-form-item>
              <el-button size="small" icon="el-icon-search" round @click="getList">搜索</el-button>
            </el-form-item>
          </el-form>
        </div>
        <div class="mg-operation-box">
          <el-button
            plain
            size="small"
            v-if="checkPermission('EditMission')"
            type="primary"
            @click="addMission"
            >新增任务</el-button
          >
        </div>

        <div class="mg-result-box">
          <el-table
            v-loading="table.listLoading"
            :data="this.table.pageData"
            ref="multipleTable"
            stripe
            highlight-current-row
            @cell-click="UpdateRow"
          >
            <el-table-column prop="id" label="任务ID" width="80"></el-table-column>
            <el-table-column
              prop="name"
              label="任务名称"
              width="200"
              :show-overflow-tooltip="true"
            ></el-table-column>
            <el-table-column label="有效期" width="160">
              <template slot-scope="scope">
                <div>{{ scope.row.startTime }}</div>
                <div>{{ scope.row.endTime }}</div>
              </template>
            </el-table-column>
            <el-table-column prop="desc" label="展示时段" width="160">
              <template slot-scope="scope">
                <div>{{ scope.row.showStartTime }}</div>
                <div>{{ scope.row.showEndTime }}</div>
              </template>
            </el-table-column>
            <el-table-column
              prop="desc"
              label="任务说明"
              width="160"
              :show-overflow-tooltip="true"
            ></el-table-column>
            <el-table-column label="任务用途" width="90">
              <template slot-scope="scope">{{
                scope.row.missionWay == 0 ? "标准任务" : "升降级任务"
              }}</template>
            </el-table-column>
            <el-table-column label="任务类型" width="90">
              <template slot-scope="scope">{{ convertMissionType(scope.row.type) }}</template>
            </el-table-column>
            <el-table-column label="任务完成值" width="100">
              <template slot-scope="scope">
                {{
                  convertProgressType(scope.row.type, scope.row.progressCount, scope.row.unitType)
                }}
              </template>
            </el-table-column>
            <el-table-column prop="planID" label="规则引擎ID" width="100"></el-table-column>
            <el-table-column prop="recreiveType" label="领取方式" width="110">
              <template slot-scope="scope">
                {{ convertReceiveType(scope.row.receiveType) }}</template
              >
            </el-table-column>
            <el-table-column
              prop="limitCount"
              label="任务奖励"
              width="180"
              :show-overflow-tooltip="true"
            >
              <template slot-scope="scope">{{ convertPrizes(scope.row) }}</template>
            </el-table-column>
            <el-table-column prop="limitCount" label="奖励总数量" width="100">
              <template slot-scope="scope">{{ convertlimitCount(scope.row) }}</template>
            </el-table-column>
            <el-table-column prop="sort" label="权重" width="120">
              <template slot-scope="scope">
                <el-input-number
                  v-if="scope.row.isEdit"
                  v-model="formData.sort"
                  :min="0"
                  controls-position="right"
                  style="width: 100%"
                ></el-input-number>
                <span v-else>{{ scope.row.sort }}</span></template
              >
            </el-table-column>
            <el-table-column label="发布状态" width="90">
              <template slot-scope="scope">{{ convertStatus(scope.row.status) }}</template>
            </el-table-column>
            <el-table-column prop="missionStatus" label="任务状态" width="100">
              <template slot-scope="scope">{{
                convertMissionStatus(scope.row.startTime, scope.row.endTime)
              }}</template>
            </el-table-column>
            <el-table-column
              prop="medalName"
              label="关联勋章"
              width="120"
              :show-overflow-tooltip="true"
            ></el-table-column>
            <el-table-column
              prop="remark"
              label="备注"
              width="140"
              :show-overflow-tooltip="true"
            ></el-table-column>
            <el-table-column label="操作信息" width="180">
              <template slot-scope="scope">
                <div>{{ scope.row.updator == null ? scope.row.creator : scope.row.updator }}</div>
                <div>
                  {{ scope.row.updateTime == null ? scope.row.createTime : scope.row.updateTime }}
                </div>
              </template>
            </el-table-column>
            <el-table-column fixed="right" min-width="220" label="操作">
              <template slot-scope="scope">
                <el-button
                  v-if="scope.row.status == 0 && checkPermission('EditMission')"
                  @click="editMission(scope.row.id)"
                  type="text"
                  size="small"
                  >编辑
                </el-button>
                <el-button
                  v-if="scope.row.status == 1 && checkPermission('UpdateMissionStatus')"
                  @click="changeMissionDisable(scope.row.id)"
                  type="text"
                  size="small"
                  >禁用
                </el-button>
                <el-button
                  round
                  v-if="scope.row.status == 0 && checkPermission('UpdateMissionStatus')"
                  @click="changeMissionEnable(scope.row.id)"
                  type="text"
                  size="small"
                  >启用
                </el-button>
                <el-button
                  v-if="checkPermission('JoinDetail')"
                  @click="viewJoinDetail(scope.row.id)"
                  type="text"
                  size="small"
                  >任务参与明细
                </el-button>
                <el-button
                  v-if="checkPermission('EditMission')"
                  @click="copyMission(scope.row.id)"
                  type="text"
                  size="small"
                  >复制
                </el-button>
                <el-button
                  v-if="scope.row.status == 0 && checkPermission('DelMission')"
                  @click="deleteHandle(scope.row)"
                  type="text"
                  size="small"
                  >删除
                </el-button>
                <el-button
                  v-if="
                    scope.row.prizes != null &&
                      scope.row.prizes.length > 0 &&
                      checkPermission('EditMission')
                  "
                  @click="changePrizeCount(scope.row)"
                  type="text"
                  size="small"
                  >奖品数量
                </el-button>
              </template>
            </el-table-column>
          </el-table>
        </div>
        <div class="mg-pagination-box">
          <pagination
            v-show="table.totalCount > 0"
            :total="table.totalCount"
            :page.sync="table.pageIndex"
            :limit.sync="table.pageSize"
            @pagination="paginationMission"
          />
        </div>
        <el-dialog
          title="调整奖品数量"
          :visible.sync="dialogPrizeCountVisible"
          style="width: 50%; margin: 0 auto"
        >
          <el-form :model="formData">
            <el-form-item label="奖品总数量">{{ formData.TotalPrizeCount }}</el-form-item>
            <el-form-item label="剩余奖品数量">{{ formData.PrizeCount }}</el-form-item>
            <el-form-item label="调整数量" label-width="100px">
              <el-input-number
                v-model="formData.ChangeCount"
                :min="-1 * formData.PrizeCount"
              ></el-input-number>
            </el-form-item>
          </el-form>
          <div slot="footer" class="dialog-footer">
            <el-button @click="dialogPrizeCountVisible = false">取 消</el-button>
            <el-button type="primary" @click="saveChangePrizeCount">确 定</el-button>
          </div>
        </el-dialog>
      </div>
    </div>
  </div>
</template>

<script>
import Pagination from "@/components/Pagination";
import { mapGetters } from "vuex";
import {
  getMissionList,
  updateMissionStatus,
  delMission,
  getAllMissionList,
  getList
} from "@/api/mission";
import { adjustPrizeCount, getPrizes } from "@/api/prize";

import { getMissionGroupDownList } from "@/api/missionGroup";
export default {
  components: { Pagination },
  data() {
    return {
      searchData: {
        mallID: ""
      },
      formData: {},
      missionGroupList: [],
      table: {
        pageIndex: 1,
        pageSize: 10,
        totalCount: 0,
        pageData: [],
        listLoading: true
      },
      missionList: [],
      dialogPrizeCountVisible: false
    };
  },
  created() {
    this.getList();
    this.getMissionDownList();
    this.getMissionGroupDownList();
  },
  computed: {
    ...mapGetters(["mallId", "mallInfo"])
  },
  mounted() {
    this.searchData.mallID = this.mallId;
  },
  methods: {
    deleteHandle(row) {
      this.$confirm("您确定要删除该任务吗, 是否继续?", "提示", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning"
      })
        .then(() => {
          this.deleteMission(row.id);
          this.getList();
        })
        .catch(() => {});
    },
    async changePrizeCount(row) {
      // this.formData = _.cloneDeep(row);
      // let res = await getPrizes({ missionID: row.id });
      // if (res.m == 1) {
      //   if (res.d == null || res.d.length == 0) {
      //     this.$message.error("请添加奖品");
      //   } else {
      //     this.formData.prizeCount = res.d[0].prizeCount;
      //     this.formData.totalPrizeCount = res.d[0].totalPrizeCount;
      //     this.formData.prizeID = res.d[0].id;
      //     this.dialogPrizeCountVisible = true;
      //   }
      // }
      this.formData = _.cloneDeep(row);
      this.formData.PrizeCount = row.prizes[0].PrizeCount;
      this.formData.TotalPrizeCount = row.prizes[0].TotalPrizeCount;
      this.formData.prizeID = row.prizes[0].id;
      this.dialogPrizeCountVisible = true;
    },
    // 查询任务分组下拉列表
    async getMissionGroupDownList() {
      let res = await getMissionGroupDownList({ mallID: this.$route.query.mallID });
      if (res.m == 1) {
        this.missionGroupList = res.d;
      }
    },
    async saveChangePrizeCount() {
      if (this.formData.ChangeCount == null || this.formData.ChangeCount == 0) {
        this.$message.error("请输入调整数量");
        return;
      }
      let res = await adjustPrizeCount({
        missionID: this.formData.id,
        prizeID: this.formData.prizeID,
        num: this.formData.ChangeCount,
        mallID: this.mallId,
        missionName: this.formData.name
      });
      if (res.m == 1) {
        if (res.d) {
          this.$message.success("更新成功");
          this.dialogPrizeCountVisible = false;
          this.getList();
        } else {
          this.$message.success("更新失败");
        }
      }
    },
    convertMissionType(type) {
      if (type == 1) {
        return "非进度型";
      } else {
        return "进度型";
      }
    },
    convertStatus(status) {
      if (status == 0) {
        return "禁用";
      } else {
        return "启用";
      }
    },
    convertReceiveType(recreiveType) {
      if (recreiveType == 1) {
        return "用户手动领取";
      } else {
        return "系统自动发放";
      }
    },
    convertlimitCount(row) {
      if (row.prizes == null || row.prizes.length == 0) {
        return "无";
      } else {
        return row.limitCount;
      }
    },
    convertPrizes(row) {
      if (row.prizes != null && row.prizes.length > 0) {
        var prize = row.prizes[0]; //暂时只有一个奖品
        if (prize.prizeType == 2) {
          return "【积分】" + prize.Bonus + "积分";
        } else if (prize.prizeType == 1) {
          return "【券】" + prize.CVRName;
        } else if (prize.prizeType == 3) {
          return "【抽奖机会】" + prize.LotteryName;
        } else if (prize.prizeType == 5) {
          return "【团购机会】" + prize.TuanName;
        }
      } else {
        return "无";
      }
    },
    UpdateRow(row, column, cell, event) {
      if (column.label == "权重") {
        // this.formData = _.cloneDeep(row);
      }
    },
    convertMissionStatus(startTime, endTime) {
      var startdate = new Date(Date.parse(startTime));
      var enddate = new Date(Date.parse(endTime));
      var nowdate = new Date();
      if (nowdate < startdate) {
        return "待生效";
      } else if (startdate <= nowdate && enddate >= nowdate) {
        return "生效中";
      } else {
        return "已结束";
      }
    },
    convertProgressType(type, progressCount, unitType) {
      if (type == 1) {
        return "";
      }
      if (unitType == 1) {
        return progressCount + "次";
      } else if (unitType == 2) {
        return progressCount + "笔";
      } else if (unitType == 3) {
        return progressCount + "元";
      } else if (unitType == 4 || unitType == 5) {
        return progressCount + "个";
      } else if (unitType == 6) {
        return progressCount + "积分";
      } else if (unitType == 8 || unitType == 7) {
        return progressCount + "天";
      }
    },
    //添加任务
    addMission() {
      this.$router.push({
        name: "MissionEdit",
        query: { mallID: this.mallId, opt: 1 }
      });
    },
    //编辑任务
    editMission(id) {
      this.$router.push({
        name: "MissionEdit",
        query: { mallID: this.mallId, id: id, opt: 2 }
      });
    },
    copyMission(id) {
      this.$router.push({
        name: "MissionEdit",
        query: { mallID: this.mallId, id: id, opt: 3 }
      });
    },
    //禁用任务
    async changeMissionDisable(id) {
      let res = await updateMissionStatus({ id: id, status: 0 });
      if (res.m == 1) {
        if (res.d) {
          this.$message.success("任务禁用成功");
          this.getList();
        } else {
          this.$message.error("任务禁用失败");
        }
      }
    },
    //启用任务
    async changeMissionEnable(id) {
      let res = await updateMissionStatus({ id: id, status: 1 });
      if (res.m == 1) {
        if (res.d) {
          this.$message.success("任务启用成功");
          this.getList();
        } else {
          this.$message.error("任务启用失败");
        }
      }
    },
    //删除任务
    async deleteMission(id) {
      let res = await delMission({ id: id });
      if (res.m == 1) {
        if (res.d) {
          this.$message.success("任务删除成功");
          this.getList();
        } else {
          this.$message.error("任务删除失败");
        }
      }
    },
    //参与明细
    viewJoinDetail(id) {
      this.$router.push({
        name: "MissionJoinDetail",
        query: { id: id, mallID: this.mallId }
      });
    },
    async getMissionDownList() {
      let res = await getAllMissionList({ mallID: this.$route.query.mallID });
      if (res.m == 1) {
        this.missionList = res.d;
      }
    },
    async getList() {
      this.table.listLoading = true;
      this.searchData.pageSize = this.table.pageSize;
      this.searchData.pageIndex = this.table.pageIndex;
      getMissionList(this.searchData)
        .then(res => {
          this.table.listLoading = false;
          if (res.m == 1) {
            this.table.pageData = res.d.data;
            this.table.totalCount = res.d.totalCount;
          } else {
            this.table.pageData = [];
            this.table.totalCount = 0;
          }
        })
        .catch(async () => {
          this.table.listLoading = false;
        });
    },
    paginationMission(e) {
      this.table.pageIndex = e.page;
      this.table.pageSize = e.limit;
      this.table.listLoading = true;
      this.getList();
    }
  }
};
</script>
