<template>
  <div class="app-container">
    <div class="pg-box">
      <div class="pg-con-box">
        <div class="pg-search-box">
          <el-form :model="searchForm" label-width="120px" :rules="rules">
            <el-row :span="24">
              <el-col v-if="level == 0" :span="8">
                <el-form-item label="项目" prop="projectId">
                  <el-select v-model="searchForm.projectId" placeholder="请选择项目" clearable>
                    <el-option
                      v-for="item in projectOptions"
                      :key="item.value"
                      :label="item.label"
                      :value="item.value"
                    />
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="商户" prop="shopId">
                  <el-select v-model="searchForm.shopId" placeholder="请选择商户" clearable>
                    <el-option
                      v-for="item in shopOptions"
                      :key="item.value"
                      :label="item.label"
                      :value="item.value"
                    />
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="积分结算单位" prop="name">
                  <el-input
                    v-model.trim="searchForm.name"
                    placeholder="请输入积分结算单位"
                    clearable
                    maxlength="30"
                    show-word-limit
                  />
                </el-form-item>
              </el-col>
            </el-row>
            <el-row>
              <el-col :span="8">
                <el-form-item>
                  <el-button size="small" icon="el-icon-search" round @click="searchHandle"
                    >搜索</el-button
                  >
                </el-form-item>
              </el-col>
            </el-row>
          </el-form>
          <div class="btns-box" style="padding: 5px 0; margin: 0" />
          <el-button
            v-if="checkPermission('StatementUnitEdit')"
            size="small"
            round
            @click="addBonusStatementUnit"
            >新增积分结算单位</el-button
          >
          <div class="hasloading" style="padding-top: 10px">
            <LoadingArea v-show="loading" />
            <transition name="fade">
              <el-table ref="table" :data="tableData" stripe>
                <el-table-column prop="id" label="ID" width="100px" />
                <el-table-column prop="projectName" label="项目名称" />
                <el-table-column prop="name" label="积分结算单位" />
                <el-table-column prop="shopIds" label="关联商户">
                  <template slot-scope="scope">
                    <el-button
                      v-if="scope.row.shopIds != null && scope.row.shopIds.length > 0"
                      type="text"
                      class="mg-b-10"
                      @click="showShopListDialog(scope.row.name, scope.row.shopIds)"
                    >
                      {{ scope.row.shopIds.length }}
                    </el-button>
                    <span v-else>0</span>
                  </template>
                </el-table-column>
                <el-table-column prop="createTime" label="创建时间" />
                <el-table-column prop="updater" label="最后更新人" />
                <el-table-column prop="updateTime" label="最后修改时间" />
                <el-table-column label="操作" fixed="right" width="100">
                  <template slot-scope="scope">
                    <el-button
                      v-if="checkPermission('StatementUnitEdit')"
                      type="text"
                      size="small"
                      @click="editUnitHandle(scope.row)"
                      >编辑</el-button
                    >
                    <el-button
                      v-if="checkPermission('StatementUnitDelete')"
                      type="text"
                      size="small"
                      @click="dialogHandleShow(scope.row)"
                      >删除</el-button
                    >
                  </template>
                </el-table-column>
              </el-table>
            </transition>
          </div>
          <div v-if="total" class="pg-pagination-box">
            <el-pagination
              :current-page.sync="pageIndex"
              :page-size="pageSize"
              layout="total, prev, pager, next"
              :total="total"
              @current-change="handleCurrentChange"
            />
          </div>
        </div>
      </div>
    </div>

    <el-dialog
      :title="addForm.id > 0 ? '编辑' : '新增'"
      :visible.sync="addForm.dialogVisible"
      width="600px"
      :before-close="addFormhandleClose"
      :close-on-click-modal="false"
    >
      <div class="dialog-form">
        <el-form
          ref="addForm"
          :model="addForm"
          label-width="140px"
          :rules="formRules"
          @submit.native.prevent
        >
          <el-form-item v-if="level == 0" label="项目" prop="projectId">
            <div class="inner-box">
              <el-select
                v-model="addForm.projectId"
                clearable
                :disabled="addForm.id > 0"
                @change="changeProjetHandle"
                @clear="changeProjetHandle"
              >
                <el-option
                  v-for="item in projectOptions"
                  :key="item.value"
                  :value="item.value"
                  :label="item.label"
                />
              </el-select>
            </div>
          </el-form-item>
          <el-form-item label="积分结算单位名称" prop="name">
            <el-input v-model.trim="addForm.name" maxlength="30" show-word-limit />
          </el-form-item>
          <el-form-item label="关联商户" prop="shopIds">
            <el-button type="text" class="mg-b-10" @click="selectShopBtnHandle">
              已选择{{ shopNumber }}商户，点击可查看、修改
            </el-button>
          </el-form-item>
        </el-form>
      </div>
      <span slot="footer" class="dialog-footer">
        <el-button @click="addFormhandleClose">取 消</el-button>
        <el-button type="primary" :loading="addForm.loading" @click="addUnit">确 定</el-button>
      </span>
    </el-dialog>

    <select-shop
      ref="selectShopCom"
      :alldata="alldata"
      :activeids="activeids"
      :is-remove-selected="false"
      :is-edit="isEdit"
      @select="selectShopHandle"
    />

    <el-dialog :title="shopListDialogTitle" :visible.sync="shopListDialogVisible" width="30%">
      <el-table :data="shopListDialogData">
        <el-table-column label="商户ID" prop="shopId" />
        <el-table-column label="商户名" prop="shopName" />
      </el-table>
    </el-dialog>
  </div>
</template>

<script>
import { mapGetters } from "vuex";
import SelectShop from "@/components/SelectShop";
import {
  getBonusStatementUnitList,
  getProjectAndShopList,
  getShopListByProject,
  saveStatementUnit,
  delStatementUnit
} from "@/api/bonusstatement/index";
export default {
  name: "BonusStatementUnit", // 积分结算单位
  components: {
    SelectShop
  },
  props: {
    // 所在层级 0：积分池层，1：项目层
    level: {
      type: Number,
      default: 0
    }
  },
  data() {
    return {
      searchForm: {},
      loading: false,
      tableData: [],
      total: 0,
      pageIndex: 1,
      pageSize: 10,
      projectOptions: [],
      shopOptions: [],
      rules: {},
      addForm: {
        id: 0,
        dialogVisible: false,
        loading: false,
        projectId: undefined,
        name: "",
        shopIds: []
      },
      formRules: {
        projectId: [{ required: true, message: "请选择项目", trigger: "blur" }],
        name: [{ required: true, message: "请输入名称", trigger: "blur" }],
        shopIds: [{ required: true, message: "请选择商户", trigger: "blur" }]
      },
      alldata: [],
      activeids: [], // 需要高亮的商户
      selectedidarr: [], // 选择的所有数据
      isEdit: false, // 是添加商户还是编辑商户
      shopNumber: 0,
      shopList: [],
      shopListDialogVisible: false,
      shopListDialogTitle: "",
      shopListDialogData: [],
      disabled: false
    };
  },
  created() {},
  async mounted() {
    await this.getProjectAndShopList();
    this.searchHandle();
  },
  computed: {
    ...mapGetters(["groupId", "projectId"])
  },
  methods: {
    // 初始化项目下拉数据
    handleCurrentChange(currentpage) {
      this.pageIndex = currentpage;
      this.total = 0;
      this.tableData = [];
      this.loading = true;
      this.getList(2);
    },
    // 获取项目以及商户列表
    async getProjectAndShopList() {
      const bonusPoolId =
        this.$route.query.bonusPoolId ||
        this.$store.state.user.projectInfo[this.projectId].bonusPoolId;

      await getProjectAndShopList({
        bonusPoolId
      })
        .then(res => {
          this.loading = false;
          if (res && res.bizCode == 1) {
            res.data.forEach(element => {
              this.projectOptions.push({
                label: element.projectName,
                value: element.projectId
              });

              if (element.shops != null) {
                element.shops.forEach(shop => {
                  this.shopOptions.push({
                    label: shop.name,
                    value: shop.id
                  });
                });
              }
            });
          } else {
            this.$message.error(res.msg);
          }
        })
        .catch(error => {
          this.loading = false;
        });
    },
    searchHandle() {
      this.pageIndex = 1;
      this.prePageIndex = 1;
      this.total = 0;
      this.tableData = [];
      this.loading = true;
      this.getList(2);
    },
    // 列表查询 unitType=0表示查全部，unitType=1查项目默认结算单位，unitType=2查自定义结算单位
    getList(unitType) {
      const { bonusPoolId } = this.$route.query;
      const { pageIndex, pageSize } = this,
        submitdata = {
          ...this.searchForm,
          groupId: this.groupId,
          bonusPoolId:
            bonusPoolId || this.$store.state.user.projectInfo[this.projectId].bonusPoolId,
          projectId: this.projectId || this.searchForm.projectId,
          pageIndex,
          pageSize,
          unitType
        };
      // 获取积分结算单元列表
      getBonusStatementUnitList(submitdata)
        .then(res => {
          this.loading = false;
          if (res && res.bizCode == 1) {
            this.tableData = res.data.list.filter(item => item.unitType == 2);
            // this.tableData.forEach(item => {
            //   item.projectName = this.projectOptions.find(t => t.value == item.projectId).label;
            // });
            this.total = res.data.totalCount;
          } else {
            this.$message.error(res.msg);
          }
        })
        .catch(error => {
          this.loading = false;
        });
    },
    // 结算单元弹窗
    addBonusStatementUnit() {
      this.addForm.id = null;
      this.addForm.projectId = null;
      this.addForm.name = "";
      this.addForm.shopIds = [];
      this.shopNumber = 0;
      this.alldata = [];
      this.activeids = [];

      if (this.level == 1) {
        this.addForm.projectId = this.projectId;
        this.changeProjetHandle(this.projectId);
      }
      this.addForm.dialogVisible = true;
    },
    // 编辑结算单元
    addUnit() {
      this.$refs["addForm"].validate(async valid => {
        if (valid) {
          const data = {
            id: this.addForm.id,
            groupId: this.groupId,
            projectId: this.addForm.projectId,
            shopIds: this.addForm.shopIds,
            name: this.addForm.name
          };
          saveStatementUnit(data).then(res => {
            if (res.bizCode == 1) {
              this.addForm.dialogVisible = false;
              this.searchHandle();
            } else {
              this.$message.error(res.msg);
            }
          });
        }
      });
    },
    // 新增页面取消关闭页面
    addFormhandleClose() {
      this.addForm.dialogVisible = false;
    },
    selectShopBtnHandle() {
      this.$refs.selectShopCom.show();
    },
    // 介绍商户组件选择的数据
    selectShopHandle(data) {
      const { selecteddata } = data;
      this.shopList = [...selecteddata];
      this.activeids = this.shopList.map(item => item.id);
      this.addForm.shopIds = this.activeids;
      this.shopNumber = this.shopList.length;
    },
    // 选择商场变更事件
    changeProjetHandle(projectId) {
      this.activeids = [];
      this.alldata = [];
      this.shopNumber = 0;
      this.addForm.shopIds = [];
      if (!projectId) {
        return;
      }
      const data = {
        groupId: this.groupId,
        projectId: projectId
      };

      this.getShopListByProject(data);
    },
    async getShopListByProject(data) {
      // 获取商户列表
      const res = await getShopListByProject(data);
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
      } else {
        this.$message.error(res.msg);
      }
    },
    // 点击显示商户信息
    showShopListDialog(name, shopIds) {
      this.shopListDialogTitle = name + " - 关联商户列表";
      this.shopListDialogData = [];
      if (shopIds == null || shopIds.length == 0) {
        return;
      }
      shopIds.forEach(shopId => {
        const shop = this.shopOptions.find(t => t.value == shopId);
        this.shopListDialogData.push({
          shopId: shopId,
          shopName: shop == null ? "-" : shop.label
        });
      });
      this.shopListDialogVisible = true;
    },
    // 弹出操作提示框
    dialogHandleShow(data) {
      this.$confirm("是否删除?", "提示", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning"
      })
        .then(() => {
          this.handleDelete(data.id);
        })
        .catch(() => {
          this.$message({
            type: "info",
            message: "已取消删除"
          });
        });
    },
    handleDelete(id) {
      delStatementUnit({ id }).then(res => {
        if (res.bizCode === 1) {
          this.$message.success("删除成功");
          this.searchHandle();
        } else {
          this.$message.error(res.msg);
        }
      });
    },
    async editUnitHandle(item) {
      this.addForm.id = item.id;
      this.addForm.projectId = item.projectId;
      this.addForm.shopIds = item.shopIds;
      this.addForm.name = item.name;

      const data = {
        groupId: this.groupId,
        projectId: item.projectId,
        unitId: item.id
      };

      await this.getShopListByProject(data);
      this.shopNumber = item.shopIds != null ? item.shopIds.length : 0;
      this.activeids = item.shopIds != null ? item.shopIds : [];
      this.addForm.dialogVisible = true;
    }
  }
};
</script>

<style>
</style>
