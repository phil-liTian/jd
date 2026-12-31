<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ $route.meta.title }}</h1>
      </div>
      <div class="mg-con-box pm-con">
        <div class="mg-search-box">
          <el-form
            ref="searchDataRef"
            :model="searchData"
            label-width="150px"
            size="large"
            class="search-form"
          >
            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item label="任务">
                  <el-input
                    v-model="searchData.taskNo"
                    style="width: 80%"
                    placeholder="请输入任务ID或任务名称"
                    clearable
                  ></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="任务分类">
                  <el-select
                    v-model="searchData.taskClassification"
                    style="width: 80%"
                    clearable
                    placeholder="请选择任务分类"
                  >
                    <el-option :value="1" label="拉新"></el-option>
                    <el-option :value="2" label="邀请"></el-option>
                    <el-option :value="3" label="绿色出行"></el-option>
                    <el-option :value="4" label="绿色消费"></el-option>
                    <el-option :value="5" label="绿色生活"></el-option>
                    <el-option :value="6" label="宜家家居"></el-option>
                    <el-option :value="9" label="荟聚办公"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="任务形式">
                  <el-select
                    v-model="searchData.taskForm"
                    style="width: 80%"
                    clearable
                    placeholder="请选择任务形式"
                  >
                    <el-option :value="1" label="升级联名会员"></el-option>
                    <el-option :value="2" label="邀请"></el-option>
                    <el-option :value="3" label="步行"></el-option>
                    <el-option :value="4" label="绑定新能源车牌"></el-option>
                    <el-option :value="5" label="新能源车缴费"></el-option>
                    <el-option :value="6" label="计时阅读"></el-option>
                    <el-option :value="7" label="参与活动"></el-option>
                    <el-option :value="8" label="拍照上传"></el-option>
                    <el-option :value="9" label="扫码打卡"></el-option>
                    <el-option :value="10" label="绿色消费"></el-option>
                    <el-option :value="11" label="签到"></el-option>
                    <el-option :value="12" label="自带杯"></el-option>
                    <el-option :value="13" label="循环使用"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item label="任务类型">
                  <el-select
                    v-model="searchData.taskType"
                    style="width: 80%"
                    clearable
                    placeholder="请选择任务类型"
                  >
                    <el-option :value="1" label="周期任务"></el-option>
                    <el-option :value="2" label="单次任务"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="任务状态">
                  <el-select
                    v-model="searchData.status"
                    style="width: 80%"
                    clearable
                    placeholder="请选择"
                  >
                    <el-option :value="1" label="启用"></el-option>
                    <el-option :value="2" label="禁用"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
            <el-form-item>
              <el-button size="small" icon="search" round @click="searchFuc">查询</el-button>
              <el-button size="small" round @click="resetSearchData">重置</el-button>
            </el-form-item>
          </el-form>
        </div>
        <div class="mg-operation-box">
          <el-button plain size="small" type="primary" @click="addVisible = true"
            >新增任务</el-button
          >
          <el-button plain size="small" type="primary" @click="shopVisible = true"
            >绿色联盟商户</el-button
          >
          <el-button plain size="small" type="primary" @click="gpsVisible = true"
            >GPS半径管理</el-button
          >
        </div>

        <div class="mg-result-box">
          <el-table v-if="!table.emptyShow" v-loading="table.listLoading" :data="table.pageData">
            <el-table-column prop="taskNo" width="160" label="任务ID" />
            <el-table-column width="150" label="图标缩略图">
              <template v-slot="scope">
                <el-image
                  style="width: 80px; height: 80px"
                  :src="formatImgUrl(scope.row.taskIcon, 0, 0)"
                  fit="contain"
                ></el-image>
              </template>
            </el-table-column>
            <el-table-column prop="taskName" width="160" label="任务名称" />
            <el-table-column prop="taskClassificationDes" width="110" label="任务分类" />
            <el-table-column prop="taskFormDes" width="110" label="任务形式" />
            <el-table-column prop="taskTypeDes" width="100" label="任务类型" />
            <el-table-column width="150" label="能量值">
              <template v-slot="scope">
                <span v-if="scope.row.taskForm != 10">{{ scope.row.taskEnergy }}</span>
                <span v-else
                  >消费金额的{{ scope.row.amountRatios }}倍<br />{{
                    scope.row.shopAmountRatios
                      ? "消费积分的" + scope.row.shopAmountRatios + "倍"
                      : ""
                  }}</span
                >
              </template>
            </el-table-column>
            <el-table-column prop="rank" width="100" label="权重" />
            <el-table-column prop="createTime" width="160" label="创建时间" />
            <el-table-column width="160" label="最新修改时间/修改人">
              <template v-slot="scope">
                <span>{{ scope.row.updateTime }},{{ scope.row.updator }}</span>
              </template>
            </el-table-column>
            <el-table-column width="100" label="状态">
              <template
                v-slot="scope"
                v-if="checkPermission('HJ_ENERGY_TASK_CONFIG_CHANGE_STATUS')"
              >
                <el-button
                  type="text"
                  v-if="scope.row.taskStatus == 1"
                  @click="changeStatus(2, scope.row.id)"
                  >禁用</el-button
                >
                <el-button
                  type="text"
                  v-else-if="scope.row.taskStatus == 2"
                  @click="changeStatus(1, scope.row.id)"
                  >启用</el-button
                >
              </template>
            </el-table-column>
            <el-table-column label="操作" width="180" fixed="right">
              <template v-slot="scope">
                <template v-for="(item, index) in scope.row.operate">
                  <el-button
                    v-if="index < 2"
                    type="text"
                    size="small"
                    @click="operate(item.name, scope, $event)"
                    >{{ item.name }}</el-button
                  >
                </template>
                <el-popover
                  placement="bottom-end"
                  :width="180"
                  trigger="hover"
                  v-if="scope.row.operate.length > 2"
                >
                  <div class="popover-bts">
                    <template v-for="(item, index) in scope.row.operate">
                      <el-button
                        v-if="index >= 2"
                        type="text"
                        size="small"
                        @click="operate(item.name, scope, $event)"
                        >{{ item.name }}</el-button
                      >
                    </template>
                  </div>
                  <template #reference>
                    <el-button type="text" size="small" style="margin-left:10px"
                      >更多<i class="el-icon-arrow-down"></i
                    ></el-button>
                  </template>
                </el-popover>
              </template>
            </el-table-column>
          </el-table>
        </div>
        <div class="mg-pagination-box">
          <Pagination
            v-show="table.total > 0"
            :total="table.total"
            :page.sync="table.pageIndex"
            :limit.sync="table.pageSize"
            @pagination="paginationFuncOrder"
          />
        </div>
      </div>
    </div>
    <el-dialog
      title="复制地址"
      :visible.sync="copyVisible"
      width="45%"
      @close="copyVisible = false"
    >
      <el-table :data="copyData.list">
        <el-table-column prop="pointName" label="页面" width="220" />
        <el-table-column prop="copyUrl" label="地址" width="450" />
        <el-table-column label="操作" width="100" fixed="right">
          <template v-slot="scope">
            <el-button type="text" size="small" @click="clipboard(scope.row, $event)"
              >复制</el-button
            >
          </template>
        </el-table-column>
      </el-table>
      <template #footer>
        <span class="dialog-footer">
          <el-button @click="copyVisible = false">关闭</el-button>
          <el-button
            type="primary"
            @click="updateTaskCheckInPoint"
            plain
            :loading="copyData.loading"
            >更新扫码点参数</el-button
          >
          <el-button type="primary" @click="clipboardAll($event)">复制全部</el-button>
        </span>
      </template>
    </el-dialog>
    <el-dialog
      title="绿色联盟商户"
      :visible.sync="shopVisible"
      width="45%"
      @close="unionDataCancel"
    >
      <el-form ref="unionData" :model="unionData">
        <el-form-item label="拍照任务商户：" label-width="150px">
          <el-button type="text" @click="shopsAdd(1)"
            >已选{{ unionData.photoShops.length }}家商户，去配置>></el-button
          >
        </el-form-item>
        <el-form-item label="" label-width="150px" style="margin: -20px 0 5px">
          <el-tag
            v-for="tag in unionData.photoShops"
            :key="tag.name"
            type="info"
            style="margin-right: 10px"
          >
            {{ tag.name }}
          </el-tag>
        </el-form-item>
        <el-form-item label="消费积分任务商户：" label-width="150px">
          <el-button type="text" @click="shopsAdd(2)"
            >已选{{ unionData.bonusShops.length }}家商户，去配置>></el-button
          >
        </el-form-item>
        <el-form-item label="" label-width="150px" style="margin: -20px 0 5px">
          <el-tag
            v-for="tag in unionData.bonusShops"
            :key="tag.name"
            type="info"
            style="margin-right: 10px"
          >
            {{ tag.name }}
          </el-tag>
        </el-form-item>
      </el-form>
      <template #footer>
        <span class="dialog-footer">
          <el-button @click="unionDataCancel">取消</el-button>
          <el-button type="primary" @click="unionDataSave">保存</el-button>
        </span>
      </template>
    </el-dialog>
    <el-dialog title="GPS半径管理" :visible.sync="gpsVisible" width="25%" @close="gpsClose">
      <el-form ref="gpsData" :model="gpsData" :rules="gpsRules">
        <el-form-item label="验证半径：" prop="radius" label-width="120px">
          <el-input-number
            v-model="gpsData.radius"
            :precision="0"
            :controls="false"
            :min="1"
            :max="99999999"
            placeholder="请输入半径"
            clearable
            style="width: 50%;"
          />
          <span style="margin-left: 10px">米内</span>
        </el-form-item>
      </el-form>
      <template #footer>
        <span class="dialog-footer">
          <el-button @click="gpsClose">取消</el-button>
          <el-button type="primary" @click="gpsSave">保存</el-button>
        </span>
      </template>
    </el-dialog>
    <el-dialog title="新增任务" :visible.sync="addVisible" width="25%" @close="addClose">
      <el-form ref="addData" :model="addData" :rules="addRules">
        <el-form-item label="任务分类" prop="taskClassification" label-width="120px">
          <el-select
            v-model="addData.taskClassification"
            style="width: 80%"
            placeholder="请选择任务分类"
          >
            <el-option :value="1" label="拉新"></el-option>
            <el-option :value="2" label="邀请"></el-option>
            <el-option :value="3" label="绿色出行"></el-option>
            <el-option :value="4" label="绿色消费"></el-option>
            <el-option :value="5" label="绿色生活"></el-option>
            <el-option :value="6" label="宜家家居"></el-option>
            <el-option :value="9" label="荟聚办公"></el-option>
          </el-select>
        </el-form-item>
      </el-form>
      <template #footer>
        <span class="dialog-footer">
          <el-button @click="addClose">取消</el-button>
          <el-button type="primary" @click="addSave">新增</el-button>
        </span>
      </template>
    </el-dialog>
    <select-shop ref="selectshop" v-model="shops" @OK="btnOk"></select-shop>
  </div>
</template>

<script>
import Pagination from "@/components/Pagination";
import handleClipboard from "@/utils/clipboard";
import { formatImgUrl } from "@/utils";
import SelectShop from "@/components/multiple_dialog/SelectShopV2";
import {
  GetTaskList,
  GetTaskDetail,
  UpdateEnergyShop,
  UpdateGPSConfig,
  UpdateTaskCheckInPoint,
  GetGreenEnergyConfig,
  ChangeTaskStatus
} from "@/api/hj-energy-api";
import { mapGetters } from "vuex";
export default {
  components: { Pagination, SelectShop },
  computed: { ...mapGetters(["mallId"]) },
  data() {
    return {
      searchData: {
        taskNo: "",
        taskClassification: "",
        taskForm: "",
        taskType: "",
        status: ""
      },
      table: {
        pageIndex: 1,
        pageSize: 10,
        total: 0,
        pageData: [],
        listLoading: false,
        emptyShow: false
      },
      copyVisible: false,
      copyData: { id: "", list: [], loading: false },
      shopVisible: false,
      unionData: {
        type: 0,
        photoShops: [],
        bonusShops: [],
        photoShopsTemp: [],
        bonusShopsTemp: []
      },
      shops: [],
      gpsVisible: false,
      gpsData: {
        radius: "",
        radiusTemp: ""
      },
      gpsRules: {
        radius: [{ required: true, trigger: "blur", message: "请输入半径" }]
      },
      addVisible: false,
      addData: {
        taskClassification: ""
      },
      addRules: {
        taskClassification: [{ required: true, trigger: "blur", message: "请选择任务分类" }]
      }
    };
  },
  methods: {
    formatImgUrl(path, width, height) {
      return formatImgUrl(path, width, height);
    },
    btnOk(val) {
      this.shops = val;
      switch (this.unionData.type) {
        case 1:
          this.unionData.photoShops = JSON.parse(JSON.stringify(val));
          break;
        case 2:
          this.unionData.bonusShops = JSON.parse(JSON.stringify(val));
          break;
      }
    },
    shopsAdd(type) {
      this.unionData.type = type;
      switch (type) {
        case 1:
          this.shops = JSON.parse(JSON.stringify(this.unionData.photoShops));
          break;
        case 2:
          this.shops = JSON.parse(JSON.stringify(this.unionData.bonusShops));
          break;
      }
      this.$refs.selectshop.open();
    },
    unionDataSave() {
      this.unionData.photoShopsTemp = JSON.parse(JSON.stringify(this.unionData.photoShops));
      this.unionData.bonusShopsTemp = JSON.parse(JSON.stringify(this.unionData.bonusShops));
      let postData = {
        bonusShopList: [],
        photoShopList: []
      };
      postData.photoShopList = this.unionData.photoShops.map(m => ({
        Id: m.id,
        Name: m.name
      }));
      postData.bonusShopList = this.unionData.bonusShops.map(m => ({
        Id: m.id,
        Name: m.name
      }));
      UpdateEnergyShop(postData).then(res => {
        if (res.m == 1) {
          if (res.d.bizCode == 1) {
            this.shopVisible = false;
          }
        } else {
          this.$message.error(res.e);
        }
      });
    },
    unionDataCancel() {
      this.shops = [];
      this.unionData.photoShops = JSON.parse(JSON.stringify(this.unionData.photoShopsTemp));
      this.unionData.bonusShops = JSON.parse(JSON.stringify(this.unionData.bonusShopsTemp));
      this.shopVisible = false;
    },
    gpsClose() {
      this.gpsData.radius = this.gpsData.radiusTemp;
      this.gpsVisible = false;
    },
    gpsSave() {
      this.$refs.gpsData.validate(async valid => {
        if (valid) {
          UpdateGPSConfig({ gpsRadius: this.gpsData.radius }).then(res => {
            if (res.m == 1) {
              if (res.d.bizCode == 1) {
                this.gpsData.radiusTemp = this.gpsData.radius;
                this.gpsVisible = false;
              }
            } else {
              this.$message.error(res.e);
            }
          });
        }
      });
    },
    addClose() {
      this.addData.taskClassification = "";
      this.addVisible = false;
    },
    addSave() {
      this.$refs.addData.validate(async valid => {
        if (valid) {
          window.open(
            `${process.env.VUE_APP_LOCAL}a/custom/hj/green/taskManage/add?mallId=${this.mallId}&cate=${this.addData.taskClassification}`
          );
          this.addClose();
        }
      });
    },
    paginationFuncOrder(e) {
      this.table.pageIndex = e.page;
      this.table.pageSize = e.limit;
      this.getList();
    },
    searchFuc() {
      this.table.pageIndex = 1;
      this.getList();
    },
    resetSearchData() {
      this.searchData.taskNo = "";
      this.searchData.taskClassification = "";
      this.searchData.taskForm = "";
      this.searchData.status = "";
      this.searchData.taskType = "";
      this.searchFuc();
    },
    getList() {
      this.table.emptyShow = false;
      this.table.listLoading = true;
      var req = {
        ...this.searchData,
        ...{ pageSize: this.table.pageSize, pageIndex: this.table.pageIndex }
      };
      GetTaskList(req).then(res => {
        if (res.m == 1 && res.d.bizCode == 1) {
          this.table.pageData = res.d.data.data;
          this.table.pageData.forEach(ele => {
            ele.operate = [];
            if (ele.taskClassification != 2) {
              ele.operate.push({
                name: "复制地址"
              });
            }
            if (this.checkPermission("HJ_ENERGY_TASK_CONFIG_EDIT")) {
              ele.operate.push({
                name: "编辑"
              });
            }
            if (this.checkPermission("HJ_ENERGY_TASK_CONFIG_DETAIL")) {
              ele.operate.push({
                name: "查看"
              });
            }
            if (this.checkPermission("HJ_ENERGY_TASK_CONFIG_EDIT")) {
              ele.operate.push({
                name: "删除"
              });
            }
            ele.operate.push({
              name: "审核管理"
            });
            if (ele.taskForm == 9) {
              ele.checkInPointList.forEach(element => {
                element.id = ele.id;
                element.copyUrl = `${process.env.VUE_APP_MHost}a/custom/${this.mallId}/greenEnergyTask?id=${ele.id}&sid=${element.timeStamp}&cid=${element.pointId}`;
              });
              ele.checkInPointList.unshift({
                id: ele.id,
                pointName: ele.taskName,
                copyUrl: `${process.env.VUE_APP_MHost}a/custom/${this.mallId}/greenEnergyTask?id=${ele.id}`
              });
            } else if (ele.taskForm != 2) {
              ele.taskCopyUrl =
                ele.taskForm == 10
                  ? `${process.env.VUE_APP_MHost}a/custom/${this.mallId}/greenEnergyIndex?taskCategory=4`
                  : `${process.env.VUE_APP_MHost}a/custom/${this.mallId}/greenEnergyTask?id=${ele.id}`;
            }
          });
          this.table.total = res.d.data.totalCount;
        }
        this.table.listLoading = false;
      });
    },
    getConfig() {
      GetGreenEnergyConfig({}).then(res => {
        if (res.m == 1) {
          if (res.d.bizCode == 1) {
            if (res.d.data) {
              this.gpsData.radius = res.d.data.gpsRadius ? res.d.data.gpsRadius : "";
              this.gpsData.radiusTemp = this.gpsData.radius;
              if (res.d.data.bonusShopList?.length) {
                this.unionData.bonusShops = res.d.data.bonusShopList.map(m => ({
                  id: m.Id,
                  name: m.Name
                }));
                this.unionData.bonusShopsTemp = JSON.parse(
                  JSON.stringify(this.unionData.bonusShops)
                );
              }
              if (res.d.data.photoShopList?.length) {
                this.unionData.photoShops = res.d.data.photoShopList.map(m => ({
                  id: m.Id,
                  name: m.Name
                }));
                this.unionData.photoShopsTemp = JSON.parse(
                  JSON.stringify(this.unionData.photoShops)
                );
              }
            }
          }
        } else {
          this.$message.error(res.e);
        }
      });
    },
    operate(name, scope, event) {
      switch (name) {
        case "编辑":
          window.open(
            `${process.env.VUE_APP_LOCAL}a/custom/hj/green/taskManage/add?mallId=${this.mallId}&id=${scope.row.id}&edit=1`
          );
          break;
        case "删除":
          this.$confirm("是否确定删除任务?", "任务删除", {
            confirmButtonText: "确定",
            cancelButtonText: "取消",
            type: "warning"
          })
            .then(() => {
              this.changeStatus(3, scope.row.id);
            })
            .catch(() => {});
          break;
        case "查看":
          window.open(
            `${process.env.VUE_APP_LOCAL}a/custom/hj/green/taskManage/add?mallId=${this.mallId}&id=${scope.row.id}&disable=1`
          );
          break;
        case "复制地址":
          if (scope.row.taskForm == 9) {
            this.copyData.id = scope.row.id;
            this.copyData.list = scope.row.checkInPointList;
            this.copyVisible = true;
            return;
          }
          handleClipboard(scope.row.taskCopyUrl, event);
          break;
        case "审核管理":
          window.open(
            `${process.env.VUE_APP_LOCAL}a/custom/hj/green/taskProgress?mallId=${this.mallId}&taskNo=${scope.row.taskNo}`
          );
          break;
      }
    },
    clipboard(row, event) {
      let content = `${row.pointName} ${row.copyUrl}`;
      handleClipboard(content, event);
    },
    clipboardAll(event) {
      let content = "";
      this.copyData.list.forEach(ele => {
        content += `${ele.pointName} ${ele.copyUrl}\n`;
      });
      handleClipboard(content, event);
    },
    changeStatus(status, id) {
      ChangeTaskStatus({ status, id }).then(res => {
        if (res.m == 1) {
          if (res.d.bizCode == 1) {
            this.getList();
          }
        } else {
          this.$message.error(res.e);
        }
      });
    },
    updateTaskCheckInPoint() {
      this.copyData.loading = true;
      UpdateTaskCheckInPoint({ id: this.copyData.id }).then(res => {
        if (res.m == 1) {
          if (res.d.bizCode == 1) {
            if (res.d.data) {
              this.getDetail();
            }
            return;
          }
          this.$message.error(res.d.msg);
          this.copyData.loading = false;
          return;
        }
        this.copyData.loading = false;
        this.$message.error(res.e);
      });
    },
    getDetail() {
      let id = this.copyData.id;
      GetTaskDetail({ id }).then(res => {
        this.copyData.loading = false;
        if (res.m == 1 && res.d.bizCode == 1 && res.d.data) {
          let checkInPointList = res.d.data.checkInPointList;
          checkInPointList.forEach(element => {
            element.copyUrl = `${process.env.VUE_APP_MHost}a/custom/${this.mallId}/greenEnergyTask?id=${id}&sid=${element.timeStamp}&cid=${element.pointId}`;
          });
          checkInPointList.unshift({
            pointName: res.d.data.taskName,
            copyUrl: `${process.env.VUE_APP_MHost}a/custom/${this.mallId}/greenEnergyTask?id=${id}`
          });
          let index = this.table.pageData.findIndex(f => f.id == id);
          this.table.pageData[index].checkInPointList = checkInPointList;
          this.copyData.list = checkInPointList;
        }
      });
    }
  },
  mounted() {
    this.getConfig();
    this.getList();
  }
};
</script>
<style scoped></style>
