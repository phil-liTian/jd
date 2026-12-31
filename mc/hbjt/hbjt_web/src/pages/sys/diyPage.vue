<template>
  <div class="lz-pane">
    <el-form
      class="lz-query-criteria"
      :label-width="80"
      status-icon
      ref="listQuery"
      @submit.prevent
      :model="listQuery">
      <el-form-item label="页面名称" prop="pageName">
        <el-input v-clearEmoij v-model.trim="listQuery.pageName" placeholder="请输入页面名称" maxlength="30" show-word-limit clearable />
      </el-form-item>
      <div style="display: flex; margin-left: 20px">
        <el-button type="primary" @click="search">查询</el-button>
        <el-button @click="reset">重置</el-button>
        <el-button type="primary" @click="addFrom">添加自定义页面</el-button>
      </div>
    </el-form>
    <!-- 查询结果 -->
    <el-table v-loading="listLoading" :data="list" element-loading-text="正在查询中。。。" border fit highlight-current-row>

      <el-table-column align="center" label="页面ID" prop="id" />

      <el-table-column align="center" show-overflow-tooltip="" label="页面名称" prop="pageName" />

      <el-table-column align="center" label="最后更新时间" prop="updateTime" />

      <el-table-column align="center" label="操作" width="350" class-name="small-padding fixed-width">
        <template v-slot="scope">
          <el-button
            type="primary"
            size="small"
            @click="getListById(scope.row.id)">编辑
          </el-button>
          <el-button
            type="danger"
            size="small"
            @click="del(scope.row.id)">删除
          </el-button>
        </template>
      </el-table-column>
    </el-table>
    <pagination
      v-show="total > 0"
      :total="total"
      v-model:current-page="listQuery.pageNo"
      v-model:page-size="listQuery.pageSize"
      @pagination="getList" />
  </div>
  <!-- 添加或修改对话框 -->
  <lz-dialog style="width: 1200px" :title="textMap[dialogStatus]" @close='handleClose' v-model="dialogFormVisible">
    <div element-loading-text="正在加载中。。。" v-loading="dialogLoading">
      <el-form
        ref="dataForm"
        :rules="rules"
        :model="dataForm"
        label-position="right"
        label-width="100px"
        style="margin-left:50px;">
        <el-form-item label="页面名称" prop="pageName">
          <el-input v-clearEmoij style="width: 350px" v-model.trim="dataForm.pageName" placeholder="请输入页面名称" type="text" maxlength="30" show-word-limit />
        </el-form-item>
        <el-form-item label="页面广告">
          <el-button @click="advertisingBtn" type="primary">选择广告</el-button>
          <div style="width: 100%;color: #aaaaaa;margin-top: -12px">
            <p>说明：如果不选择广告/广告已过期/广告被删除，则小程序端页面不展示广告模块</p>
          </div>
          <!-- 选择广告的数据 -->
          <el-table style="width: 900px; margin-bottom: 20px" :data="dataForm.advertising" border fit highlight-current-row>
            <el-table-column align="center" label="广告ID" prop="id" />
            <el-table-column align="center" show-overflow-tooltip="" label="广告标题" prop="advertisingTitle" />
            <el-table-column align="center" label="广告图片" width="120" prop="id">
              <template #default="scope">
                <el-image style="width: 50px; height: 50px" :src="scope.row.advertisingImgUrl" fit />
              </template>
            </el-table-column>
            <el-table-column align="center" label="生效状态">
              <span>已生效</span>
            </el-table-column>
            <el-table-column align="center" property="name" show-overflow-tooltip="show-overflow-tooltip" label="链接" width="180" prop="advertisingSkipUrl" />
            <el-table-column align="center" label="操作" width="250" class-name="small-padding fixed-width">
              <template v-slot="scope">
                <el-button
                  type="primary"
                  size="small"
                  @click="delItem(scope.$index, 1)">删除
                </el-button>
              </template>
            </el-table-column>
          </el-table>
        </el-form-item>
        <el-form-item label="资讯">
          带有
          <el-select
            style="margin-left: 10px;margin-right: 10px"
            v-model="dataForm.crowdList"
            multiple
            :collapse-tags="true"
            placeholder="选择标签（可多选）"
            clearable
          >
            <el-option
              v-for="item in crowdOptionList"
              :key="item.id"
              :label="item.crowdName"
              :value="item.id"
            />
          </el-select>
          标签的资讯展示在此页面
          <div style="width: 100%;color: #aaaaaa;margin-top: -12px">
            <p>说明：如果不选择标签/没有带标签的资讯，则小程序端页面不展示资讯模块</p>
          </div>
        </el-form-item>
        <el-form-item style="margin-top: -15px" label="服务排序" prop="serviceOderBy">
          <div>
            <div style="width: 100%; margin-bottom: 20px">
              <el-button type="primary" @click="serviceBtn">选择服务</el-button>
            </div>
            <!-- 选择服务排序的数据 -->
            <div :class="tableValidateStyle ? 'tableValidate' : ''">
              <el-table style="width: 900px; margin-bottom: 50px" :data="dataForm.serviceList" border fit highlight-current-row>
                <el-table-column align="center" label="服务类目名称" prop="name" />
                <el-table-column align="center" label="广告图片" prop="iconUrl">
                  <template #default="scope">
                    <el-image style="width: 50px; height: 50px" :src="scope.row.iconUrl" fit />
                  </template>
                </el-table-column>
                <el-table-column align="center" label="操作" width="250" class-name="small-padding fixed-width">
                  <template v-slot="scope">
                    <el-button
                      type="primary"
                      size="small"
                      @click="delItem(scope.$index, 2)">删除
                    </el-button>
                    <el-button
                      type="primary"
                      v-if="scope.$index !== 0 && dataForm.serviceList.length !== 1"
                      size="small"
                      @click="sortBy(scope.$index, 1)">上移
                    </el-button>
                    <el-button
                      v-if="scope.$index !== dataForm.serviceList.length - 1"
                      type="primary"
                      size="small"
                      @click="sortBy(scope.$index, 2)">下移
                    </el-button>
                  </template>
                </el-table-column>
              </el-table>
            </div>
          </div>
        </el-form-item>
      </el-form>
      <div class="dialog-footer">
        <slot name="footer" />
        <el-button @click="dialogFormVisible = false">取消</el-button>
        <el-button v-if="dialogStatus === 'create'" type="primary" @click="saveDiyInfo" v-debounce>确定</el-button>
        <el-button v-if="dialogStatus === 'update'" type="primary" @click="upDateById" v-debounce>确定</el-button>
      </div>
    </div>
  </lz-dialog>
  <!-- 选择广告 -->
  <lz-dialog style="width: 800px" title="选择广告" v-model="dialogFormTable">
    <div style="margin-top: -20px">最多选择6个广告</div>
    <el-table
      ref="multipleTableRef"
      :data="tableDataAdvertising"
      height="400"
      border
      fit
      highlight-current-row
      :row-key="getRowKeys"
      @selection-change="handleSelectionChange"
      v-loading="listLoading"
    >
      <el-table-column align="center" type="selection" :selectable="selectableIndex" :reserve-selection="true" width="50" />
      <el-table-column align="center" label="广告ID" width="120" prop="id" />
      <el-table-column align="center" label="广告标题" prop="advertisingTitle" />
      <el-table-column align="center" label="广告图片" width="120" prop="id">
        <template #default="scope">
          <el-image style="width: 50px; height: 50px" :src="scope.row.advertisingImgUrl" fit />
        </template>
      </el-table-column>
      <el-table-column align="center" label="生效状态" width="120">
        已生效
      </el-table-column>
      <el-table-column align="center" property="name" show-overflow-tooltip="show-overflow-tooltip" label="链接" width="180" prop="advertisingSkipUrl" />
    </el-table>
    <pagination
      v-show="totalAdvertising > 0"
      :total="totalAdvertising"
      v-model:current-page="advertisingListQuery.pageNo"
      v-model:page-size="advertisingListQuery.pageSize"
      @pagination="getAdvertisingList" />
    <div class="dialog-footer">
      <slot name="footer" />
      <el-button type="primary" v-debounce @click="confirmSelect(1)">确认</el-button>
      <el-button @click="dialogFormTable = false">取消</el-button>
    </div>
  </lz-dialog>

  <!-- 选择服务排序 -->
  <lz-dialog style="width: 800px" title="选择业态" v-model="dialogFormServiceTable">
    <div style="margin-top: -20px">最多选择5个服务</div>
    <el-table
      :data="tableDataService"
      ref="multipleTableRefService"
      height="400"
      border
      fit
      highlight-current-row
      :row-key="getRowKeys1"
      @selection-change="handleSelectionChangeService"
      v-loading="listLoading"
    >
      <el-table-column align="center" type="selection" :selectable="selectableServiceIndex" :reserve-selection="true" width="50" />
      <el-table-column align="center" label="服务名称" prop="name" />
      <el-table-column align="center" label="广告图片" prop="iconUrl">
        <template #default="scope">
          <el-image style="width: 50px; height: 50px" :src="scope.row.iconUrl" fit />
        </template>
      </el-table-column>
    </el-table>
    <pagination
      v-show="totalService > 0"
      :total="totalService"
      v-model:current-page="selectParams.pageNum"
      v-model:page-size="selectParams.pageSize"
      @pagination="getServiceList" />
    <div class="dialog-footer">
      <slot name="footer" />
      <el-button type="primary" v-debounce @click="confirmSelect(2)">确认</el-button>
      <el-button @click="dialogFormServiceTable = false">取消</el-button>
    </div>
  </lz-dialog>
</template>

<style scoped lang="scss">
.addNew_btn {
  display: flex;
  margin: 10px 20px 20px 10px;
}

.tableValidate {
  border: 1px solid #f56c6c;
  border-radius: 2px;
}

:deep(.el-table__header-wrapper .cell .el-checkbox__inner) {
  display: none;
}
</style>

<script>
import { getList, del, getAdvertisingList, getCrowdList, getServiceList, saveDiyInfo, getListById, upDateById } from '@/api/diyPage';
import { ElMessage } from 'element-plus';

export default {
  name: 'diyPage',
  data() {
    const validateServiceList = (rule, value, callback) => {
      if (this.dataForm.serviceList.length < 1) {
        this.tableValidateStyle = true;
        console.log('this.tableValidateStyle', this.tableValidateStyle);
        callback(new Error('请选择服务排序'));
      } else {
        this.tableValidateStyle = false;
        callback();
      }
    };
    return {
      list: [],
      dialogLoading: false,
      tableValidateStyle: false,
      dialogStatus: '',
      crowdOptionList: [],
      checkList: [],
      checkServiceList: [],
      textMap: {
        update: '编辑自定义页面',
        create: '添加自定义页面',
      },
      dialogFormVisible: false,
      dialogFormTable: false,
      dialogFormServiceTable: false,
      rules: {
        pageName: [
          {
            required: true,
            message: '页面名称不能为空',
            trigger: 'blur',
          },
        ],
        serviceOderBy: [
          {
            required: true,
            validator: validateServiceList,
            trigger: ['blur', 'change'],
          },
        ],
      },
      dataForm: {
        id: '',
        pageName: '',
        crowdList: [],
        serviceList: [],
        advertising: [],
      },
      total: 0,
      totalAdvertising: 0,
      totalService: 0,
      // 广告的查询条件
      advertisingListQuery: {
        pageNo: 1,
        pageSize: 10,
        advertisingTitle: '',
        status: 1,
      },
      selectParams: {
        name: '',
        pageNum: 1,
        pageSize: 10,
      },
      tableDataService: [],
      tableDataAdvertising: [], // 查询回来的数据
      listLoading: true,
      listQuery: {
        pageNo: 1,
        pageSize: 20,
        pageName: '',
      },

    };
  },
  created() {
    this.getList();
  },
  methods: {
    reset() {
      this.listQuery.pageName = '';
      this.getList();
    },
    crowdSelect() {
      getCrowdList()
        .then((res) => {
          this.crowdOptionList = res.data.data;
        });
    },
    getList() {
      this.listLoading = true;
      getList(this.listQuery)
        .then((response) => {
          this.list = response.data.data.records;
          this.total = response.data.data.total;
          this.listLoading = false;
        })
        .catch(() => {
          this.list = [];
          this.total = 0;
          this.listLoading = false;
        });
    },
    // 查询广告的
    getAdvertisingList() {
      this.listLoading = true;
      getAdvertisingList(this.advertisingListQuery)
        .then((response) => {
          this.tableDataAdvertising = response.data.data.records;
          this.totalAdvertising = response.data.data.total;
          this.listLoading = false;
        })
        .catch(() => {
          this.listLoading = false;
        });
    },
    getServiceList() {
      this.listLoading = true;
      getServiceList(this.selectParams)
        .then((response) => {
          this.tableDataService = response.data.data.records;
          this.totalService = response.data.data.total;
          this.listLoading = false;
        })
        .catch(() => {
          this.listLoading = false;
        });
    },
    // 选择确认按钮
    confirmSelect(type) {
      // 1  选择广告。 2 选服务
      // 把选中list放到table绑定的列表中
      if (type === 1) {
        this.dataForm.advertising = this.checkList;
        this.dialogFormTable = false;
      } else {
        this.dataForm.serviceList = this.checkServiceList;
        if (this.dataForm.serviceList.length > 0) {
          this.$refs.dataForm.clearValidate('serviceOderBy');
          this.tableValidateStyle = false;
        }
        this.dialogFormServiceTable = false;
      }
    },
    addFrom() {
      this.dialogStatus = 'create';
      this.dialogFormVisible = true;
      this.clearFrom();
      this.crowdSelect();
    },
    // updateFrom() {
    //   this.dialogStatus = 'update';
    //   this.dialogFormVisible = true;
    // },
    selectableIndex(row) {
      return this.checkList.length < 6 || this.checkList.some((item) => item.id === row.id);
    },
    selectableServiceIndex(row) {
      return this.checkServiceList.length < 5 || this.checkServiceList.some((item) => item.id === row.id);
    },
    // 选择广告弹出框
    chooseGG() {
      this.dataForm.advertising;
    },
    // 已选择的广告列表删除按钮
    delItem(index, type) {
      ElMessageBox.confirm('是否删除此数据？', '提示', {
        confirmButtonText: '确定',
        cancelButtonText: '取消',
        type: 'warning',
      })
        .then(() => {
          if (type === 1) {
            this.dataForm.advertising.splice(index, 1);
          } else {
            this.dataForm.serviceList.splice(index, 1);
          }
          ElMessage.success('删除成功');
        });
    },
    // 编辑按钮反显
    getListById(id) {
      this.dialogLoading = true;
      this.dialogStatus = 'update';
      this.dialogFormVisible = true;
      this.clearFrom();
      this.crowdSelect();
      getListById({ id })
        .then((response) => {
          // 赋值且处理字段不同问题
          this.dataForm.id = response.data.data.id;
          this.dataForm.pageName = response.data.data.pageName;
          this.dataForm.advertising = response.data.data.advertising;
          this.dataForm.advertising.forEach((item) => item.id = item.advertisingId);
          this.dataForm.crowdList = response.data.data.crowdList;
          const tempList = [];
          this.crowdOptionList.forEach((item) => {
            this.dataForm.crowdList.forEach((itemLi) => {
              if (item.id === itemLi) {
                tempList.push(itemLi);
              }
            });
          });
          this.dataForm.crowdList = tempList;
          response.data.data.serviceList.forEach((item) => {
            this.dataForm.serviceList.push({
              id: item.id,
              name: item.serviceName,
              iconUrl: item.iconUrl,
            });
          });
          this.dialogLoading = false;
        })
        .catch((response) => {
          this.dialogLoading = false;
          ElMessage.error({
            title: '失败',
            message: response.data.errmsg,
          });
        });
    },
    // 排序方法
    sortBy(index, type) {
      if (type === 1) {
        // 取上一条的index 保存上一条的数据
        const temp = JSON.parse(JSON.stringify(this.dataForm.serviceList[index - 1]));
        this.dataForm.serviceList[index - 1] = this.dataForm.serviceList[index];
        this.dataForm.serviceList[index] = temp;
      } else {
        // 取上一条的index 保存上一条的数据
        const temp = JSON.parse(JSON.stringify(this.dataForm.serviceList[index + 1]));
        this.dataForm.serviceList[index + 1] = this.dataForm.serviceList[index];
        this.dataForm.serviceList[index] = temp;
      }
    },
    getRowKeys(row) {
      return row.id;
    },
    getRowKeys1(row) {
      return row.id;
    },
    // 点击选择广告按钮
    advertisingBtn() {
      this.dialogFormTable = true;
      if (this.$refs.multipleTableRef !== undefined) {
        this.$refs.multipleTableRef.clearSelection();
      }
      if (this.dataForm.advertising.length > 0) {
        this.$nextTick(() => {
          this.dataForm.advertising.forEach(
            (o) => this.$refs.multipleTableRef.toggleRowSelection(o, true),
          );
        });
      }
      // 根据列表反显
      this.advertisingListQuery.pageNo = 1;
      this.getAdvertisingList();
    },
    // 点击选择服务
    serviceBtn() {
      this.dialogFormServiceTable = true;
      if (this.$refs.multipleTableRefService !== undefined) {
        this.$refs.multipleTableRefService.clearSelection();
      }
      if (this.dataForm.serviceList.length > 0) {
        this.$nextTick(() => {
          this.dataForm.serviceList.forEach(
            (o) => this.$refs.multipleTableRefService.toggleRowSelection(o, true),
          );
        });
      }
      this.selectParams.pageNum = 1;
      this.getServiceList();
    },
    search() {
      this.listQuery.pageNo = 1;
      this.getList();
    },
    handleSelectionChange(row) {
      this.checkList = row;
    },
    handleSelectionChangeService(row) {
      this.checkServiceList = row;
    },
    clearFrom() {
      Object.keys(this.dataForm)
        .forEach((key) => {
          this.dataForm[key] = '';
        });
      this.dataForm.serviceList = [];
      this.dataForm.crowdList = [];
      this.dataForm.advertising = [];
    },
    handleClose() {
      this.$nextTick(() => {
        this.$refs.dataForm.resetFields();
      });
      this.tableValidateStyle = false;
    },
    // 保存接口
    saveDiyInfo() {
      this.$refs.dataForm.validate((valid) => {
        if (valid) {
          const advertising = this.dataForm.advertising.map((item, index) => ({
            advertisingId: item.id,
            sort: index + 1,
          }));
          const serviceList = this.dataForm.serviceList.map((item, index) => ({
            sericveId: item.id,
            sericveName: item.name,
            sort: index + 1,
          }));
          const param = {
            pageName: this.dataForm.pageName,
            serviceList,
            crowdList: this.dataForm.crowdList,
            advertising,
          };
          saveDiyInfo(param)
            .then((response) => {
              this.dialogFormVisible = false;
              this.getList();
              ElMessage.success({
                title: '成功',
                message: '操作成功',
              });
            })
            .catch((response) => {
              ElMessage.error({
                title: '失败',
                message: response.data.errmsg,
              });
            });
        }
      });
    },
    upDateById() {
      this.$refs.dataForm.validate((valid) => {
        if (valid) {
          const advertising = this.dataForm.advertising.map((item, index) => ({
            advertisingId: item.id,
            sort: index + 1,
          }));
          const serviceList = this.dataForm.serviceList.map((item, index) => ({
            sericveId: item.id,
            sericveName: item.name,
            sort: index + 1,
          }));
          const param = {
            id: this.dataForm.id,
            pageName: this.dataForm.pageName,
            serviceList,
            crowdList: this.dataForm.crowdList,
            advertising,
          };
          upDateById(param)
            .then((response) => {
              this.dialogFormVisible = false;
              this.getList();
              ElMessage.success({
                title: '成功',
                message: '操作成功',
              });
            })
            .catch((response) => {
              ElMessage.error({
                title: '失败',
                message: response.data.errmsg,
              });
            });
        }
      });
    },
    del(id) {
      ElMessageBox.confirm('是否删除页面？', '提示', {
        confirmButtonText: '确定',
        cancelButtonText: '取消',
        type: 'warning',
      })
        .then(() => {
          const param = {
            id,
          };
          del(param)
            .then((response) => {
              ElMessage.success('删除成功');
              this.getList();
            })
            .catch((response) => {
              ElMessage.error(response.data.errmsg);
            });
        });
    },
  },
};
</script>
