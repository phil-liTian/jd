<template>
  <div class="lz-pane">
    <el-form
      class="lz-query-criteria"
      :label-width="80"
      status-icon
      @submit.prevent
      ref="listQuery"
      :model="listQuery">
      <el-form-item label="频道名称" prop="channelName">
        <el-input v-clearEmoij v-model.trim="listQuery.channelName" placeholder="请输入频道名称" maxlength="4" show-word-limit clearable />
      </el-form-item>
      <div style="display: flex; margin-left: 20px">
        <el-button type="primary" @click="search">查询</el-button>
        <el-button @click="reset">重置</el-button>
        <el-button v-permission="['POST /admin/channel/saveOrUpdate']" type="primary" @click="addFrom">添加首页频道</el-button>
      </div>

    </el-form>

    <el-tabs v-model="listQuery.status" @tab-click="handleClick">
      <el-tab-pane label="已启用" name="0" />
      <el-tab-pane label="已停用" name="1" />
    </el-tabs>
    <div style="margin-top: 10px; margin-bottom: 10px; color: red">
      说明：小程序端展示顺序与列表顺序一致（停用的频道在小程序不展示）
    </div>
    <!-- 查询结果 -->
    <el-table v-loading="listLoading" :data="list" element-loading-text="正在查询中。。。" border fit highlight-current-row>

      <el-table-column align="center" min-width="150" label="频道ID" prop="id" />

      <el-table-column align="center" width="150px" show-overflow-tooltip="" label="频道名称" prop="channelName" />

      <el-table-column align="center" width="100px" label="频道图片" prop="channelImgUrl">
        <template v-slot="scope">
          <img v-if="scope.row.channelImgUrl" :src="scope.row.channelImgUrl" height="40" width="40" alt="" />
        </template>
      </el-table-column>

      <el-table-column align="center" width="200px" label="页面类型">
        <template v-slot="scope">
          {{ pageTypeMap[scope.row.pageType] }}
        </template>
      </el-table-column>

      <el-table-column align="center" show-overflow-tooltip="" width="150" label="页面内容" prop="pageContent">
        <template v-slot="scope">
          <span v-if="scope.row.pageType === 2 && scope.row.pageName !== ''">{{ scope.row.pageName }}</span>
          <span v-else-if="scope.row.pageType === 2 && scope.row.pageName === ''">--</span>
          <span v-else>{{ scope.row.pageContent }}</span>
        </template>
      </el-table-column>
      <el-table-column align="center" width="130" label="最后更新时间" prop="updateTime" />
      <el-table-column align="center" label="状态">
        <template v-slot="scope">
          <span>{{ statusMap[scope.row.status] }}</span>
        </template>
      </el-table-column>

      <el-table-column align="center" label="操作" width="350" class-name="small-padding fixed-width">
        <template v-slot="scope">
          <div v-if="scope.row.pageType !== 0">
            <el-button
              v-if="scope.$index !== 3 && scope.row.status === 0"
              size="small"
              v-debounce
              v-permission="['GET /admin/channel/sortBy']"
              @click="sortBy(scope.row.id, 1)"> 上移
            </el-button>
            <el-button
              v-if="scope.$index !== total - 1 && scope.row.status === 0"
              size="small"
              v-debounce
              v-permission="['GET /admin/channel/sortBy']"
              @click="sortBy(scope.row.id, 2)"> 下移
            </el-button>
            <el-button
              type="primary"
              size="small"
              v-permission="['POST /admin/channel/saveOrUpdate']"
              @click="updateFrom(scope.row)">编辑
            </el-button>
            <el-button
              v-if="scope.row.status === 0"
              type="warning"
              size="small"
              v-permission="['GET /admin/channel/statusBy']"
              @click="statusBy(scope.row.id, 1)">停用
            </el-button>
            <el-button
              v-if="scope.row.status === 1"
              type="primary"
              size="small"
              v-permission="['GET /admin/channel/statusBy']"
              @click="statusBy(scope.row.id, 0)">启用
            </el-button>
            <el-button
              type="danger"
              size="small"
              v-permission="['GET /admin/channel/del']"
              @click="del(scope.row.id)">删除
            </el-button>
          </div>
          <div v-else>
            --
          </div>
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
  <lz-dialog style="width: 750px" :title="textMap[dialogStatus]" @close='handleClose' v-model="dialogFormVisible">
    <el-form
      ref="dataForm"
      :model="dataForm"
      :rules="rules"
      label-position="left"
      label-width="130px"
      style="margin-left:50px;">
      <el-form-item label="频道名称" prop="channelName">
        <el-input v-clearEmoij style="width: 458px" v-model.trim="dataForm.channelName" placeholder="请输入频道名称" type="text" maxlength="4" show-word-limit />
      </el-form-item>
      <el-form-item label="频道图片" prop="channelImgUrl">
        <!--        :maxFileSize mb限制-->
        <!--        <pic-select v-model="popup.logoUrl" :picWidth="630" :picHeight="660" picFormatTip="图片尺寸630*660，1M以内jpg、jpeg、gif、png格式图片上传" @change="handlePic3Change" />-->
        <pic-select :pic-type="2" v-model="dataForm.channelImgUrl" @change="handlePicChange" picFormatTip="请上传jpg/png/jpeg格式文件，大小不超过1MB，建议尺寸为90*90，宽:高=1:1 " />
      </el-form-item>
      <el-form-item label="跳转页面" prop="pageType">
        <el-radio-group style="margin-top: -5px" @change="radioChange" v-model="dataForm.pageType">
          <el-radio label="1" size="large">链接</el-radio>
          <el-radio label="2" size="large">自定义页面</el-radio>
        </el-radio-group>
        <div v-if="dataForm.pageType === '1'">
          <el-input v-clearEmoij clearable style="width: 458px" v-model.trim="dataForm.pageContent" type="text" maxlength="100" show-word-limit />
          <div style="font-size: 12px;">
            内部链接示例：/pages/index/index?【参数】
          </div>
          <div style="font-size: 12px; margin-top: -15px">
            外部链接示例：https://www.baidu.com（域名需要小程序开白）
          </div>
        </div>
        <div v-else>
          <el-select
            style="margin-left: 25px; margin-top: -8px"
            v-model="dataForm.pageContent"
            placeholder="请选择跳转页面"
            clearable
          >
            <el-option
              v-for="item in options"
              :key="item.id"
              :label="item.pageName"
              :value="item.id"
            />
          </el-select>
        </div>
      </el-form-item>

    </el-form>
    <div class="dialog-footer">
      <el-button @click="dialogFormVisible = false">取消</el-button>
      <el-button type="primary" @click="submit" v-debounce>确定</el-button>
    </div>
  </lz-dialog>
</template>

<style scoped lang="scss">
.addNew_btn {
  display: flex;
  margin: 10px 20px 20px 10px;
}
</style>

<script>
import { getList, saveOrUpdate, del, sortBy, statusBy, getDiyPutList } from '@/api/homeChannel';

export default {
  name: 'homeChannel',
  data() {
    return {
      list: [],
      total: 0,
      listLoading: true,
      listQuery: {
        pageNo: 1,
        pageSize: 20,
        channelName: '',
        status: '0',
      },
      dialogFormVisible: false,
      dialogStatus: '',
      textMap: {
        update: '编辑频道',
        create: '添加频道',
      },
      options: [],
      dataForm: {
        id: null,
        channelName: '',
        channelImgUrl: '',
        pageType: '1',
        pageContent: '',
      },
      statusMap: {
        0: '已启用',
        1: '已停用',
      },
      rules: {
        channelName: [
          {
            required: true,
            message: '频道名称不能为空',
            trigger: 'blur',
          },
        ],
        channelImgUrl: [
          {
            required: true,
            message: '频道图片不能为空',
            trigger: ['blur', 'change'],
          },
        ],
        pageType: [
          {
            required: true,
            message: '跳转页面不能为空',
            trigger: ['blur', 'change'],
          },
        ],
      },
      pageTypeMap: {
        0: '系统默认',
        1: '链接',
        2: '自定义页面',
      },
    };
  },
  created() {
    this.getList();
  },
  methods: {
    // 清除表单验证
    handlePicChange() {
      this.$refs.dataForm.clearValidate('channelImgUrl');
    },
    handleClick(val) {
      this.listQuery.pageNo = 1;
      this.listQuery.status = val.paneName;
      this.getList();
    },
    search() {
      this.listQuery.pageNo = 1;
      this.getList();
    },
    reset() {
      this.listQuery.channelName = '';
      this.listQuery.status = '0';
      this.getList();
    },
    addFrom() {
      this.getDiyPutList();
      Object.keys(this.dataForm)
        .forEach((key) => {
          this.dataForm[key] = '';
        });
      this.dataForm.pageType = '1';
      this.dialogStatus = 'create';
      this.dialogFormVisible = true;
    },
    updateFrom(row) {
      this.getDiyPutList();
      this.dialogStatus = 'update';
      this.dialogFormVisible = true;
      this.dataForm.id = row.id;
      this.dataForm.channelName = row.channelName;
      this.dataForm.channelImgUrl = row.channelImgUrl;
      this.dataForm.pageType = row.pageType.toString();
      this.dataForm.pageContent = row.pageContent;
    },
    handleClose() {
      this.$nextTick(() => {
        this.$refs.dataForm.resetFields();
      });
      this.dataForm.pageContent = '';
    },
    radioChange(val) {
      this.dataForm.pageContent = '';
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
    getDiyPutList() {
      getDiyPutList()
        .then((response) => {
          this.options = response.data.data;
          this.options.forEach((item) => {
            item.id = item.id.toString();
          });
        });
    },
    del(id) {
      ElMessageBox.confirm('删除频道后，小程序端将不展示频道，同时数据将删除，确认删除？', '提示', {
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
            .catch(() => {
              ElMessage.error('删除失败');
            });
        });
    },
    sortBy(id, sortType) {
      // sortType  1 上移动 2 下
      const param = {
        sortType,
        id,
      };
      sortBy(param)
        .then((response) => {
          ElMessage.success('操作成功');
          this.getList();
        })
        .catch((response) => {
          ElMessage.error({
            title: '失败',
            message: response.data.errmsg,
          });
        });
    },
    statusBy(id, status) {
      // 传 0 启用 传 1 停用
      ElMessageBox.confirm(status === 0 ? '启用频道后，用户可在小程序端访问频道，确认启用？' : '停用频道后，小程序端将不展示频道，确认停用？', '提示', {
        confirmButtonText: '确定',
        cancelButtonText: '取消',
        type: 'warning',
      })
        .then(() => {
          const param = {
            status,
            id,
          };
          statusBy(param)
            .then((response) => {
              ElMessage.success('操作成功');
              this.listQuery.status = status === 0 ? '0' : '1';
              this.getList();
            })
            .catch((response) => {
              ElMessage.error({
                title: '失败',
                message: response.data.errmsg,
              });
            });
        });
    },
    submit() {
      this.$refs.dataForm.validate((valid) => {
        if (valid) {
          if (this.dataForm.pageContent === '' || this.dataForm.pageContent === null) {
            ElMessage.error({
              title: '提示',
              message: '请完善跳转页面中的页面内容',
            });
            return;
          }
          const reg = /^(https|\/pages)/g;
          if (this.dataForm.pageType === '1' && !this.dataForm.pageContent.match(reg)) {
            ElMessage.error({
              title: '提示',
              message: '请按示例格式配置链接地址',
            });
            return;
          }
          saveOrUpdate(this.dataForm)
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
  },
};
</script>
