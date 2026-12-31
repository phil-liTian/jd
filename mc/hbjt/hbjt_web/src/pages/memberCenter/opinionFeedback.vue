<template>
  <div class="lz-pane">
    <el-form
      :inline="true"
      :label-width="10">
      <el-form-item label-width="0">
        <el-input v-clearEmoij v-model.trim="selectParams.content" style="width: 200px" maxlength="30" clearable placeholder="请输入意见内容关键字" />
      </el-form-item>
      <el-form-item>
        <el-input v-model.trim="selectParams.mobile" style="width: 200px" maxlength="11" @blur="selectParams.mobile = $event.target.value" onkeyup="value=value.replace(/[^0-9]/g,'')" clearable placeholder="请输入手机号码" />
      </el-form-item>
      <el-form-item>
        <el-input v-clearEmoij v-model.trim="selectParams.serviceAreaName" style="width: 200px" placeholder="请输入服务区" maxlength="30" clearable />
      </el-form-item>
      <el-form-item>
        <el-select v-model="selectParams.feedbackType" style="width: 200px" placeholder="选择意见类型">
          <el-option label="全部" value=null>全部</el-option>
          <el-option
            v-for="item in optionList"
            :key="item.dictValue"
            :label="item.dictLable"
            :value="item.dictValue" />
        </el-select>
      </el-form-item>
      <el-form-item>
        <el-select v-model="selectParams.status" style="width: 200px" placeholder="选择状态">
          <el-option label="全部" value=null>全部</el-option>
          <el-option label="未处理" value="0">未处理</el-option>
          <el-option label="已处理" value="1">已处理</el-option>
        </el-select>
      </el-form-item>
      <el-form-item>
        <el-button
          class="filter-item"
          type="primary"
          @click="searchGetTableData">查询
        </el-button>
        <el-button
          @click="reset">重置
        </el-button>
        <el-button
          type="primary"
          v-permission="['POST /admin/opinionFeedback/processing']"
          @click="batchProcessing">批量处理
        </el-button>
      </el-form-item>
    </el-form>

    <el-table v-loading="tableLoading" :data="tableData" element-loading-text="正在查询中。。。" border fit highlight-current-row @selection-change="handleSelectionChange">

      <el-table-column align="center" width="60" type="selection" :selectable="selectableIndex" />

      <el-table-column align="center" width="200" label="意见内容" prop="content">
        <template v-slot="scope">
          <el-popover
            placement="right"
            effect="dark"
            :width="350"
            trigger="hover"
            :content="scope.row.content"
          >
            <template v-if="scope.row.content.length < 25" #reference>
              {{ scope.row.content }}
            </template>
            <template v-else #reference>
              {{ scope.row.content.substr(0, 25) + '···' }}
            </template>
          </el-popover>
        </template>
      </el-table-column>

      <el-table-column align="center" label="意见类型" prop="dictLable" />

      <el-table-column align="center" label="服务区" prop="serviceAreaName">
        <template v-slot="scope">
          {{ formatValue(scope.row.serviceAreaName) }}
        </template>
      </el-table-column>

      <el-table-column align="center" label="图片略缩图" prop="feedbackPic">
        <template v-slot="scope">
          <el-image v-if="scope.row.feedbackPic01" :src="scope.row.feedbackPic01" style="width: 60px; height: 60px" alt="" fit="cover" />
          <span v-else>--</span>
        </template>
      </el-table-column>

      <el-table-column align="center" label="用户名称" prop="nickname">
        <template v-slot="scope">
          {{ formatValue(scope.row.nickname) }}
        </template>
      </el-table-column>

      <el-table-column align="center" label="联系方式" prop="mobile" />

      <el-table-column align="center" label="发布时间" prop="createTime" />

      <el-table-column align="center" label="状态" prop="status">
        <template v-slot="scope">
          <el-tag v-if="scope.row.status == 0" type="danger">未处理</el-tag>
          <el-tag v-else type="success">已处理</el-tag>
        </template>
      </el-table-column>

      <el-table-column align="center" label="操作" class-name="small-padding fixed-width" min-width="120">
        <template v-slot="scope">
          <el-button
            type="primary"
            size="small"
            @click="handleShowDetail(scope.row)"
          >查看
          </el-button>
          <el-button
            v-if="scope.row.status == 0"
            v-permission="['POST /admin/opinionFeedback/processing']"
            type="primary"
            size="small"
            @click="handleFeedback(scope.row)">处理
          </el-button>
        </template>
      </el-table-column>
    </el-table>

    <pagination
      v-show="total > 0"
      :total="total"
      v-model:current-page="selectParams.pageNum"
      v-model:page-size="selectParams.pageSize"
      @pagination="getTableData" />

    <lz-dialog style="width: 800px" :close-on-click-modal="false" title="意见反馈详情" v-model="dialogFormVisible">
      <el-form
        ref="formData"
        :model="formData"
        label-position="left"
        label-width="100px"
        style="margin-left:50px;">
        <div class="formRow" style="display: flex">
          <div>
            <el-form-item label="提出用户:" prop="nickname">
              {{ formData.nickname }}
            </el-form-item>
          </div>
          <div>
            <el-form-item label="意见类型:" prop="dictLable">
              {{ formData.dictLable }}
            </el-form-item>
          </div>
        </div>
        <el-form-item label="服务区:" prop="serviceAreaName">
          {{ formData.serviceAreaName ? formData.serviceAreaName : '--' }}
        </el-form-item>
        <el-form-item label="联系方式:" prop="mobile">
          {{ formData.mobile }}
        </el-form-item>
        <el-form-item label="提出时间:" prop="createTime">
          {{ formData.createTime }}
        </el-form-item>
        <el-form-item label="当前状态:" prop="status">
          <span v-if="formData.status == 0">未处理</span>
          <span v-else>已处理</span>
        </el-form-item>
        <el-form-item label="意见内容:" prop="content">
          <div style="width: 500px; word-break: break-all">
            {{ formData.content }}
            <!--            {{ formData.content }}-->
          </div>
        </el-form-item>
        <el-form-item label="图片附件:" prop="feedbackPic">
          <el-image v-for="(item, i) in picList" style="margin-left: 5px; width: 100px; height: 100px" :src="item" :preview-src-list="picList" :initial-index="i" fit="cover" />
        </el-form-item>
        <div v-if="formData.status != 0">
          <el-form-item label="处理人:" prop="handleUsername">
            {{ formData.handleUsername }}
          </el-form-item>
          <el-form-item label="处理时间:" prop="handleTime">
            {{ formData.handleTime }}
          </el-form-item>
          <el-form-item label="处理结果:" prop="processingResult">
            <span v-if="formData.processingResult == 0">未解决</span>
            <span v-else>已解决</span>
          </el-form-item>
          <el-form-item label="备注信息:" prop="remark">
            {{ formData.remark }}
          </el-form-item>
        </div>
      </el-form>
      <div v-if="formData.status == 0" style="text-align: center">
        <el-button v-permission="['POST /admin/opinionFeedback/processing']" type="primary" style="width: 100px" @click="handleFeedback(formData)" v-debounce>处 理</el-button>
      </div>
    </lz-dialog>

    <lz-dialog style="width: 500px" :close-on-click-modal="false" title="选择处理结果" v-model="dialogHandleFormVisible">
      <el-form
        :rules="rules"
        ref="handleFormData"
        :model="batchHandle"
        style="margin-left: 15%;">
        <el-form-item label="处理结果:" prop="processingResult">
          <el-radio-group v-model="batchHandle.processingResult">
            <el-radio label="1">已解决</el-radio>
            <el-radio label="0">未解决</el-radio>
          </el-radio-group>
        </el-form-item>
        <el-form-item label="备注信息:">
          <el-input maxlength="200" v-clearEmoij style="width: 70%;" v-model="batchHandle.remark" type="textarea" />
        </el-form-item>
      </el-form>
      <div style="text-align: center">
        <el-button style="width: 80px" @click="dialogHandleFormVisible = false">取消</el-button>
        <!--        <el-button v-if="dialogHandleFormStatus == 'processingOne' " type="primary" size="small" style="width: 80px" @click="handleFeedbackConfirm">确定</el-button>-->
        <el-button type="primary" style="width: 80px" @click="handleFeedbackConfirm()">确 定</el-button>
      </div>
    </lz-dialog>
  </div>
</template>

<script>
import { getServiceSelect, getList, getSelectInfo, handleOne } from '@/api/opinionFeedback';
import { ElImage } from 'element-plus';

export default {
  name: 'opinionFeedback',
  components: { ElImage },
  data() {
    return {
      userInfo: {},
      serviceSelectList: [],
      selectParams: {
        content: '',
        serviceAreaName: '',
        mobile: '',
        feedbackType: '',
        status: '',
        pageNum: 1,
        pageSize: 10,
      },
      tableLoading: false,
      tableData: [],
      total: 0,
      option: 'opinion_category',
      optionList: [],
      batchSelection: [],
      batchHandle: {
        ids: [],
        processorId: '',
        processingResult: '1',
        remark: '',
      },
      dialogFormVisible: false,
      formData: {},
      picList: [],
      dialogHandleFormVisible: false,
      radio: '1',
      rules: {
        processingResult: [
          {
            required: true,
            message: '处理结果不能为空',
            trigger: 'blur',
          },
        ],
      },
      loading: false,
      selectLoading: false,
      // uploadPath
    };
  },
  created() {
    localStorage.getItem('user');
    this.userInfo = JSON.parse(localStorage.getItem('user'));
    console.log(this.userInfo.user.id, '-----------------------dd----------');

    this.getTableData();
    this.serviceSelect();
    this.selectOption();
  },
  methods: {
    getTableData() {
      this.tableLoading = true;
      getList(this.selectParams)
        .then((res) => {
          console.log(res);
          this.tableData = res.data.data.records;
          this.total = res.data.data.total;
          this.tableLoading = false;
        })
        .catch((res) => {
          console.log('catch');
          this.tableData = [];

          this.total = 0;
          this.tableLoading = false;
        });
    },
    serviceSelect() {
      getServiceSelect()
        .then((res) => {
          console.log(res);
          this.serviceSelectList = res.data.data;
        })
        .catch((res) => {
          console.log('catch');
        });
    },
    selectableIndex(row) {
      return row.status !== 1;
    },
    searchGetTableData() {
      if (this.selectParams.mobile.length !== 0) {
        if (this.selectParams.mobile.length !== 11) {
          ElMessage.error({
            title: '未选中任何数据',
            message: '电话号码应填写11位',
          });
        } else {
          this.getTableData();
        }
      } else {
        this.getTableData();
      }
    },
    reset() {
      this.selectParams.feedbackType = '';
      this.selectParams.content = '';
      this.selectParams.serviceAreaName = '';
      this.selectParams.mobile = '';
      this.selectParams.status = '';
      this.getTableData();
    },
    selectOption() {
      getSelectInfo(this.option)
        .then((res) => {
          this.optionList = res.data.data;
        });
    },
    handleShowDetail(row) {
      this.dialogFormVisible = true;
      this.picList = [];
      this.formData = row;
      const imgList = [row.feedbackPic01, row.feedbackPic02, row.feedbackPic03, row.feedbackPic04];
      imgList.forEach((item) => {
        if (item !== '') {
          this.picList.push(item);
        }
      });
      console.log('formData:', this.picList);
    },
    handleFeedback(row) {
      if (this.dialogFormVisible === true) {
        this.dialogFormVisible = false;
      }
      this.resetHandleForm();
      this.$nextTick(() => {
        this.$refs.handleFormData.resetFields();
      });
      this.batchSelection = [row.id];
      this.batchHandle.processorId = this.userInfo.user.id;
      this.dialogHandleFormVisible = true;
    },
    resetHandleForm() {
      this.batchHandle.processorId = '';
      this.batchHandle.processingResult = '1';
      this.batchHandle.remark = '';
      // this.dialogHandleFormStatus = '';
    },
    handleFeedbackConfirm() {
      this.$refs.handleFormData.validate((valid) => {
        if (valid) {
          this.batchHandle.processorId = this.userInfo.user.id;
          this.batchHandle.ids = this.batchSelection;
          handleOne(this.batchHandle)
            .then((response) => {
              this.dialogHandleFormVisible = false;
              this.getTableData();
              ElMessage.success({
                title: '成功',
                message: '处理成功',
              });
              this.batchHandle.ids = [];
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
    batchProcessing() {
      if (this.batchHandle.ids.length === 0) {
        ElMessage.error({
          title: '未选中任何数据',
          message: '未选中任何数据',
        });
      } else {
        this.resetHandleForm();
        this.$nextTick(() => {
          this.$refs.handleFormData.resetFields();
        });
        this.dialogHandleFormVisible = true;
      }
    },
    handleSelectionChange(val) {
      this.batchSelection = val.map((item) => item.id);
      this.batchHandle.ids = this.batchSelection;
    },
    formatValue(val) {
      console.log(val);
      return !val ? '--' : val;
    },
    remoteMethod(query) {
      if (query) {
        this.loading = true;
        setTimeout(() => {
          this.loading = false;
          this.serviceSelectList = this.list.filter((item) => item.indexOf(query) !== -1);
        }, 200);
      } else {
        this.serviceSelectList = this.list;
      }
    },
  },
};
</script>

<style scoped lang="scss">
.formRow > div {
  width: 50%;
  justify-content: space-between
}

</style>
