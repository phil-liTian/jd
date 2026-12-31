<template>
  <div class="lz-pane">
    <el-form
      :inline="true">
      <el-form-item label="设备ID">
        <el-input v-clearEmoij v-model.trim="listQuery.thermalPrinterId" style="width: 200px" clearable placeholder="请输入设备id" maxlength="20" show-word-limit />
      </el-form-item>
      <el-form-item label="门店ID">
        <el-input v-clearEmoij v-model.trim="listQuery.id" style="width: 200px" clearable placeholder="请输入门店id" maxlength="20" show-word-limit />
      </el-form-item>
      <el-form-item label="门店名称">
        <el-input v-clearEmoij v-model.trim="listQuery.shopName" style="width: 200px" clearable placeholder="请输入门店名称" maxlength="20" show-word-limit />
      </el-form-item>
      <el-form-item label="服务区名称">
        <el-input v-clearEmoij v-model.trim="listQuery.serviceAreaName" style="width: 200px" clearable placeholder="请输入服务区名称" maxlength="20" show-word-limit />
      </el-form-item>
      <el-form-item>
        <el-button
          class="filter-item"
          type="primary"
          v-permission="['POST /admin/serviceArea/getThermalPrinterList']"
          @click="getTableData">查询
        </el-button>
        <el-button
          @click="reset">重置
        </el-button>
        <el-button type="primary" v-permission="['POST /admin/serviceArea/addOrUpdateThermalPrinter']" @click="addButton">新绑定打印机</el-button>

      </el-form-item>
    </el-form>

    <el-table v-loading="tableLoading" :data="tableDate" element-loading-text="正在查询中。。。" border fit highlight-current-row>
      <el-table-column align="center" min-width="80" label="打印机设备ID" prop="thermalPrinterId" />
      <el-table-column align="center" min-width="80" label="关联门店ID" prop="id" />
      <el-table-column align="center" label="门店名称" prop="shopName" />
      <el-table-column align="center" label="所属服务区" prop="serviceAreaName" />
      <el-table-column align="center" label="高速方向" prop="serviceAreaDirection">
        <template v-slot="scope">
          <span v-if="scope.row.serviceAreaDirection == 1">上行</span>
          <span v-else-if="scope.row.serviceAreaDirection == 2">下行</span>
          <span v-else>--</span>
        </template>
      </el-table-column>
      <el-table-column align="center" label="更新时间" prop="printerBindingTime" />

      <el-table-column align="center" label="操作">
        <template v-slot="scope">
          <el-button size="small" type="primary" @click="detailShow(scope)">详情</el-button>
          <el-button size="small" type="primary" v-permission="['POST /admin/serviceArea/addOrUpdateThermalPrinter']" @click="updateButton(scope)">编辑</el-button>
        </template>
      </el-table-column>
    </el-table>

    <pagination
      v-show="total > 0"
      :total="total"
      v-model:current-page="listQuery.pageNum"
      v-model:page-size="listQuery.pageSize"
      @pagination="getTableData" />

    <!--   新建商品类目弹出框-->
    <lz-dialog :title="textMap[dialogStatus]" v-model="dialogFormVisible">
      <el-form
        STYLE="width: 95%"
        label-width="25%"
        :rules="rules"
        @submit.prevent
        ref="dialogFormData"
        :model="dialogFormData">
        <el-form-item label="打印机设备编号" prop="thermalPrinterId">
          <el-input v-clearEmoij v-model.trim="dialogFormData.thermalPrinterId" placeholder="请输入当前热敏打印机的设备id" clearable :disabled="disabled" maxlength="30" show-word-limit />
        </el-form-item>
        <el-form-item label="关联门店" prop="linkShop">

          <span v-if="dialogStatus == 'detail'">
            {{ shopName }}
          </span>

          <el-button
            v-else
            type="text"
            @click="getShopList()">{{ shopName ? shopName : '选择门店' }}
          </el-button>

        </el-form-item>
        <div style="text-align: center">
          <el-button v-if="!disabled" type="primary" @click="handleDialogFormConfirm" v-debounce>确定</el-button>
          <el-button @click="dialogFormVisible = false">取消</el-button>
        </div>
      </el-form>
    </lz-dialog>

    <lz-dialog title="提示" v-model="promptVisible">
      <div style="text-align: center; color:#FF0000; line-height: 32px;" v-if="promptData.shopBindingStatus == 1">
        <p>该门店已绑定了其他打印机id</p>
      </div>
      <div style="text-align: center; color:#FF0000; line-height: 32px;" v-else>
        <p>该设备：{{ promptData.thermalPrinterId }}</p>
        <span>已绑定：{{ promptData.shopName }} {{ promptData.serviceAreaName }} </span>
        <span v-if="promptData.serviceAreaDirection == 1">上行</span>
        <span v-else-if="promptData.serviceAreaDirection == 2">下行</span>
      </div>
      <div style="text-align: center; line-height: 32px; height: 40px">
        <p>是否继续绑定，绑定后将解除之前的店铺绑定</p>
      </div>
      <div style="text-align: center; margin-bottom: 20px;">
        <el-button type="primary" size="default" style="width: 80px" @click="handlePromptConfirm" v-debounce>确定</el-button>
        <el-button type="primary" size="default" style="width: 80px" @click="promptVisible = false">取消</el-button>
      </div>
    </lz-dialog>

    <lz-dialog title="选择门店" v-model="ifAllTreeList" draggable>
      <div style="height: 500px;display: flex">
        <el-card style="flex: 1">
          <el-input v-clearEmoij v-model.trim="filterText" placeholder="请输入门店名称" maxlength="30" clearable />
          <el-scrollbar max-height="450px">
            <el-tree
              ref="tree"
              :data="allShopList"
              :props="{ label: 'name', children: 'childNode' }"
              :expand-on-click-node="true"
              node-key="id"
              highlight-current
              :filter-node-method="filterNode"
              @node-click="nodeClick"
              :default-expanded-keys="expandedId">

              <template #default="{ node, data }">
                <div>
                  <span>{{ node.label }}</span>
                  <span style="margin-left: 20px;font-weight: bold">{{ data.thermalPrinterId }}</span>
                </div>
              </template>

            </el-tree>

          </el-scrollbar>
        </el-card>
      </div>
      <div
        slot="footer"
        class="dialog-footer"
        style="margin-top: 20px">
        <el-button @click="ifAllTreeList = false">取消</el-button>
        <el-button type="primary" @click="confirmShop">确定</el-button>
      </div>

    </lz-dialog>

  </div>
</template>

<script>
import { addOrUpdateThermalPrinter, checkPrinterBinding, getList } from '../../../api/thermalPrinterManage';
import { ElMessage } from 'element-plus';
import { shopTreeList } from '../../../api/shopAdmin';

export default {
  name: 'thermalPrinterManage',
  data() {
    const linkShopValidate = (rule, value, callback) => {
      if (this.shopName === '') {
        callback(new Error('请选择门店'));
      } else {
        callback();
      }
    };
    return {
      ifAllTreeList: false,
      allShopList: [],
      shopName: '',
      filterText: '',
      expandedId: [],
      listQuery: {
        thermalPrinterId: '',
        id: '',
        shopName: '',
        serviceAreaName: '',
        pageNum: 1,
        pageSize: 20,
      },
      tableLoading: false,
      tableDate: [],
      total: 0,
      dialogFormVisible: false,
      textMap: {
        update: '编辑热敏打印机',
        create: '添加热敏打印机',
        detail: '热敏打印机详情',
      },
      dialogStatus: '',
      dialogFormData: {
        id: null,
        thermalPrinterId: '',
      },
      rules: {
        thermalPrinterId: [{
          required: true,
          message: '打印机设备id不可为空！',
          trigger: 'blur',
        }],
        linkShop: [{
          required: true,
          validator: linkShopValidate,
          message: '请选择门店',
          trigger: 'change',
        }],
      },
      disabled: false,
      promptVisible: false,
      promptData: {},
    };
  },
  created() {
    this.getTableData();
  },
  watch: {
    filterText(val) {
      this.$refs.tree.filter(val);
    },
  },
  methods: {
    getShopList() {
      this.filterText = '';
      shopTreeList({
        shopType: 2,
      })
        .then((res) => {
          this.ifAllTreeList = true;
          this.allShopList = res.data.data;
          this.expandedId.push(res.data.data[0].id);
        })
        .catch(() => {
        });
    },

    nodeClick(data) {
      if (data.serviceAreaId) {
        this.shopName = data.name;
        this.dialogFormData.id = data.id;
      }
    },

    confirmShop() {
      if (!this.shopName) {
        ElMessage.warning({
          message: '请选择门店',
        });
        return;
      }

      this.ifAllTreeList = false;
    },

    filterNode(value, data) {
      if (!value) return true;
      return data.name.indexOf(value) !== -1;
    },

    getTableData() {
      this.tableLoading = true;
      getList(this.listQuery)
        .then((response) => {
          this.tableDate = response.data.data.records;
          this.total = response.data.data.total;
          this.tableLoading = false;
        })
        .catch(() => {
          this.tableDate = [];
          this.total = 0;
          this.tableLoading = false;
        });
    },
    reset() {
      this.listQuery.thermalPrinterId = '';
      this.listQuery.id = '';
      this.listQuery.shopName = '';
      this.listQuery.serviceAreaName = '';
      this.listQuery.pageNum = 1;
      this.getTableData();
    },
    addButton() {
      this.shopName = '';
      this.filterText = '';
      this.dialogStatus = 'create';
      this.resetDialogFormData();
      this.dialogFormVisible = true;
      // this.getCategoryLevelOptions();
    },
    resetDialogFormData() {
      this.$nextTick(() => {
        this.$refs.dialogFormData.clearValidate();
      });
      this.disabled = false;
      this.dialogFormData.thermalPrinterId = '';
      this.dialogFormData.id = null;
    },
    handleDialogFormConfirm() {
      this.$refs.dialogFormData.validate((valid) => {
        if (valid) {
          // if (!this.shopName) {
          //   ElMessage.warning({
          //     message: '请选择门店',
          //   });
          //   return;
          // }

          checkPrinterBinding(this.dialogFormData)
            .then((response) => {
              if (response.data.data !== null) {
                this.promptData = response.data.data;
                this.confirmCheck();
              } else {
                this.handlePromptConfirm();
              }
            })
            .catch(() => {
              ElMessage.error({
                title: '失败',
                message: '查找失败',
              });
            });
        }
      });
    },
    updateButton(scope) {
      this.resetDialogFormData();
      this.dialogStatus = 'update';
      this.dialogFormData.id = scope.row.id;
      this.dialogFormData.thermalPrinterId = scope.row.thermalPrinterId;
      this.shopName = scope.row.shopName;
      this.dialogFormVisible = true;
    },
    confirmCheck() {
      this.promptVisible = true;
    },
    handlePromptConfirm() {
      addOrUpdateThermalPrinter(this.dialogFormData)
        .then((response) => {
          ElMessage.success({
            title: '成功',
            message: '操作成功',
          });
          this.promptVisible = false;
          this.dialogFormVisible = false;
          this.getTableData();
        })
        .catch((response) => {
          ElMessage.error({
            title: '失败',
            message: response.data.errmsg,
          });
          this.promptVisible = false;
        });
    },
    detailShow(scope) {
      this.updateButton(scope);
      this.dialogStatus = 'detail';
      this.disabled = true;
    },

    // deleteCategory(id) {
    //   ElMessageBox.confirm('是否继续删除？', '提示', {
    //     confirmButtonText: '确定',
    //     cancelButtonText: '取消',
    //     type: 'warning',
    //   })
    //     .then(() => {
    //       deleteCategory({ id: id })
    //         .then((response) => {
    //           ElMessage.success({
    //             title: '成功',
    //             message: '操作成功',
    //           });
    //           this.getTableData();
    //         })
    //         .catch(() => {
    //           ElMessage.error({
    //             title: '失败',
    //             message: '操作失败',
    //           });
    //         });
    //     });
    // },

  },
};

</script>

<style scoped lang="scss">
.custom-tree-node {
  flex: 1;
  display: flex;
  align-items: center;
  justify-content: space-between;
  font-size: 14px;
  padding-right: 8px;
}
</style>
