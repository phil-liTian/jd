<template>
  <div class="lz-pane">
    <el-form
      class="lz-query-criteria"
      :label-width="100"
      status-icon
      ref="listQuery"
      :model="listQuery">
      <el-form-item label="门店名称" prop="shopName">
        <el-input v-clearEmoij v-model.trim="listQuery.shopName" placeholder="请输门店名称" maxlength="30" clearable />
      </el-form-item>
      <el-form-item label="服务区名称" prop="serviceAreaName">
        <el-input v-clearEmoij v-model.trim="listQuery.serviceAreaName" placeholder="请输入服务区名称" maxlength="30" clearable />
      </el-form-item>
      <el-form-item label="提供服务" prop="offerService">
        <el-input v-clearEmoij v-model.trim="listQuery.offerService" placeholder="请输入提供服务" maxlength="30" clearable />
      </el-form-item>
      <el-form-item label="管理员姓名" prop="realName">
        <el-input v-clearEmoij v-model.trim="listQuery.managerName" placeholder="请输入管理员姓名" maxlength="30" clearable />
      </el-form-item>
      <el-form-item label="管理员电话" prop="phone">
        <el-input v-clearEmoij v-model.trim="listQuery.managerTel" placeholder="请输入管理员电话" @blur="listQuery.managerTel = $event.target.value" onkeyup="value=value.replace(/[^0-9]/g,'')" maxlength="11" clearable />
      </el-form-item>
      <el-form-item label="门店状态" prop="status">
        <el-select v-model="listQuery.status">
          <el-option label="全部" value='' />
          <el-option label="正常营业" :value='0' />
          <el-option label="已关闭" :value='1' />
        </el-select>
      </el-form-item>
      <el-form-item label="门店类型" prop="serviceTypeId">
        <el-select v-model="listQuery.serviceTypeId">
          <!--根据service_category表取相关id；餐饮5，住宿6-->
          <!--          <el-option label="全部" value='' />-->
          <el-option label="餐饮" value='5' />
          <!--          <el-option label="住宿" value='6'></el-option>-->
        </el-select>
      </el-form-item>
      <div style="display: flex; margin-left: 20px">
        <el-button type="primary" @click="search">查询</el-button>
        <el-button @click="reset">重置</el-button>
        <el-button type="primary" @click="addThirdShop" v-permission="['POST /admin/thirdShop/addThirdShop']">添加门店</el-button>
      </div>

    </el-form>

    <div style="margin-bottom: 5px; margin-left: 15px">
      <div style="color:#FF0000;line-height: 32px;height: 32px">说明：此功能为第三方门店管理</div>
    </div>

    <el-table v-loading="listLoading" :data="list" element-loading-text="正在查询中。。。" border fit highlight-current-row>
      <el-table-column align="center" min-width="80" label="门店ID" prop="id" />
      <el-table-column align="center" label="门店名称" prop="shopName" />
      <el-table-column align="center" label="门店类型" prop="serviceTypeName" />
      <el-table-column align="center" label="经营方式">
        <span>第三方经营</span>
      </el-table-column>
      <el-table-column align="center" label="门店图片" prop="shopPic">
        <template v-slot="scope">
          <el-image v-if="scope.row.shopPic" :src="scope.row.shopPic" style="height: 50px; width: 50px" />
        </template>
      </el-table-column>
      <el-table-column align="center" label="门店电话" prop="phone" />
      <el-table-column align="center" label="所属服务区" prop="serviceAreaName" />
      <el-table-column align="center" label="营业时间" prop="openingHours" />
      <el-table-column align="center" label="门店简介" prop="offerService" />
      <!--      <el-table-column align="center" label="是否24小时" prop="isAllDay">-->
      <!--        <template v-slot="scope">-->
      <!--            <span>-->
      <!--              {{ scope.row.isAllDay == 0 ? '否' : '是' }}-->
      <!--            </span>-->
      <!--        </template>-->
      <!--      </el-table-column>-->
      <el-table-column align="center" label="营业状态" prop="status">
        <template v-slot="scope">
          <el-tag v-if="scope.row.status == 0">正常营业</el-tag>
          <el-tag type="danger" v-else>已关闭</el-tag>
        </template>
      </el-table-column>
      <el-table-column align="center" label="门店管理员" prop="username">
        <template #header>
          <div style="background-color: #d9011c;color: #ffffff">门店管理员</div>
        </template>
      </el-table-column>
      <el-table-column align="center" label="真实姓名" prop="realName">
        <template #header>
          <div style="background-color: #d9011c;color: #ffffff">真实姓名</div>
        </template>
      </el-table-column>
      <el-table-column style="background-color: #2d2d2d" align="center" label="联系电话" prop="managerTel">
        <template #header>
          <div style="background-color: #d9011c;color: #ffffff">联系电话</div>
        </template>
      </el-table-column>
      <el-table-column align="center" label="操作" min-width="150">
        <template v-slot="scope">
          <el-button v-if="scope.row.status == 0" size="small" type="primary" @click="statusChange(scope.row)" v-permission="['GET /admin/thirdShop/statusChange']">关闭</el-button>
          <el-button v-else size="small" type="success" @click="statusChange(scope.row)" v-permission="['GET /admin/thirdShop/statusChange']">开启</el-button>

          <el-button
            v-permission="['POST /admin/thirdShop/updateThirdShop']"
            v-if="scope.row.status == 1"
            type="primary"
            size="small"
            @click="handleUpdate(scope.row)">编辑
          </el-button>
        </template>
      </el-table-column>
    </el-table>

    <pagination
      v-show="total > 0"
      :total="total"
      v-model:current-page="listQuery.pageNum"
      v-model:page-size="listQuery.pageSize"
      @pagination="getList" />

    <!--    新建第三方门店弹出框-->
    <lz-dialog :title="diaType == 0 ? '新建门店' : '编辑门店'" v-model="dialogFormVisible">
      <el-form
        STYLE="width: 95%"
        label-width="25%"
        :rules="rules"
        @submit.prevent
        ref="dialogFormData"
        :model="dialogFormData">
        <el-form-item label="门店类型/服务业态" prop="serviceTypeId">
          <el-select style="width: 100%" v-model="dialogFormData.serviceTypeId" placeholder="请选择门店类型" clearable @change="serviceTypeIdChange" :disabled="diaType == 1">
            <!--根据service_category表取相关id；餐饮5，住宿6-->
            <el-option label="餐饮" value='5' />
            <!--            <el-option label="住宿" value='6' />-->
          </el-select>
        </el-form-item>
        <el-form-item label="门店名称" prop="shopName">
          <el-input v-clearEmoij v-model.trim="dialogFormData.shopName" placeholder="请输入门店名称" clearable maxlength="20" show-word-limit />
        </el-form-item>
        <el-form-item label="门店图片" prop="shopPic">
          <pic-select
            :pic-type="1"
            :square="true"
            :picType="2"
            v-model="dialogFormData.shopPic"
            @change="handlePicChange"
            picFormatTip="请上传jpg/png/jpeg格式文件，建议尺寸200*200，比例为1：1，大小不超过1MB" />
        </el-form-item>
        <el-form-item label="所属服务区" prop="serviceAreaId">
          <el-select style="width: 100%" v-model="dialogFormData.serviceAreaId" filterable placeholder="输入服务区关键字搜索服务区">
            <el-option
              v-for="item in options"
              :key="item.id"
              :label="item.serviceAreaName"
              :value="item.id"
            />
          </el-select>
        </el-form-item>
        <div v-if="dialogFormData.serviceTypeId == '6'">
          <el-form-item label="最早入住时间" prop="earlyCheckinTime">
            <el-time-select
              style="width: 120px;"
              v-model="dialogFormData.earlyCheckinTime"
              :max-time="dialogFormData.lateCheckinTime"
              start="01:00"
              step="01:00"
              end="23:00"
            />
          </el-form-item>
          <el-form-item label="最晚入住时间" prop="lateCheckinTime">
            <el-time-select
              style="width: 120px;"
              v-model="dialogFormData.lateCheckinTime"
              :min-time="dialogFormData.earlyCheckinTime"
              start="01:00"
              step="01:00"
              end="23:00"
            />
            <div style="line-height: 20px;height: 20px; font-size: 2px">说明：在设定时间之后，用户订单自动完成，不可取消，如果修改，则按照新时间生效</div>
          </el-form-item>
        </div>
        <el-form-item label="门店电话" prop="phone">
          <el-input v-model.trim="dialogFormData.phone" placeholder="请输入门店电话" clearable @blur="dialogFormData.phone = $event.target.value" oninput="value=value.replace(/[^\d]/g,'')" maxlength="11" show-word-limit />
        </el-form-item>
        <el-form-item label="营业时间" prop="workTime">
          <div class="demo-time-range">
            <el-time-select
              :disabled="timeSelectDisabled"
              style="width: 120px;"
              v-model="dialogFormData.startTime"
              :max-time="dialogFormData.endTime"
              placeholder="开始"
              start="01:00"
              step="01:00"
              end="23:00"
            />
            至
            <el-time-select
              :disabled="timeSelectDisabled"
              style="width: 120px;"
              v-model="dialogFormData.endTime"
              :min-time="dialogFormData.startTime"
              placeholder="结束"
              start="01:00"
              step="01:00"
              end="23:00"
            />
          </div>
          <el-checkbox style="margin-left: 60px" v-model="isAllDay" @change="isAllDayChange">24小时</el-checkbox>
        </el-form-item>
        <el-form-item label="门店简介" prop="offerService">
          <el-input
            v-model="dialogFormData.offerService"
            type="textarea"
            maxlength="100"
            v-clearEmoij
            :rows="5"
            show-word-limit
            placeholder="请输入门店简介"
          />
        </el-form-item>
        <div style="text-align: center">
          <el-button type="primary" size="default" @click="handleDialogFormConfirm">确定</el-button>
          <el-button @click="dialogFormVisible = false">取消</el-button>
        </div>
      </el-form>
    </lz-dialog>
  </div>
</template>

<style scoped></style>

<script>
import { addNewThirdShop, getServiceAreaOptions, getShopList, statusChange, updateThirdShop } from '../../../api/shopManager';
import { ElMessage } from 'element-plus';

export default {
  name: 'thirdShopManage',
  data() {
    return {
      list: [],
      total: 0,
      listLoading: true,
      listQuery: {
        pageNum: 1,
        pageSize: 20,
        shopName: '',
        serviceAreaName: '',
        offerService: '',
        managerName: '',
        managerTel: '',
        status: null,
        serviceTypeId: '5',
        shopIds: [],
      },
      dialogFormVisible: false,
      dialogFormData: {
        serviceTypeId: null,
        shopName: '',
        shopPic: '',
        serviceAreaId: null,
        earlyCheckinTime: '12:00',
        lateCheckinTime: '18:00',
        phone: '',
        startTime: '08:00',
        endTime: '20:00',
        isAllDay: 0,
        offerService: '',
      },
      timeSelectDisabled: false,
      isAllDay: false,
      options: [],
      rules: {
        serviceTypeId: [{
          required: true,
          message: '门店类型不可为空！',
          trigger: ['blur', 'change'],
        }],
        shopName: [{
          required: true,
          message: '门店名称不可为空！',
          trigger: 'blur',
        }],
        shopPic: [{
          required: true,
          message: '门店图片不可为空！',
          trigger: ['blur', 'change'],
        }],
        serviceAreaId: [{
          required: true,
          message: '所属服务区不可为空！',
          trigger: ['blur', 'change'],
        }],
        earlyCheckinTime: [{
          required: true,
          message: '最早入住时间不可为空！',
          trigger: ['blur', 'change'],
        }],
        lateCheckinTime: [{
          required: true,
          message: '最晚入住时间不可为空！',
          trigger: ['blur', 'change'],
        }],
        offerService: [{
          required: true,
          message: '门店简介不可为空！',
          trigger: ['blur', 'change'],
        }],
      },

      diaType: 0,
    };
  },
  created() {
    this.getList();
  },
  methods: {
    getList() {
      this.listLoading = true;
      getShopList(this.listQuery)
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
    search() {
      this.listQuery.pageNum = 1;
      this.getList();
    },
    reset() {
      this.listQuery.shopName = '';
      this.listQuery.serviceAreaName = '';
      this.listQuery.offerService = '';
      this.listQuery.managerName = '';
      this.listQuery.managerTel = '';
      this.listQuery.phone = '';
      this.listQuery.status = null;
      this.listQuery.serviceTypeId = '5';
      this.getList();
    },
    addThirdShop() {
      this.diaType = 0;
      this.resetDialogFormData();
      this.getServiceAreaOption();
      this.dialogFormVisible = true;
    },
    getServiceAreaOption() {
      getServiceAreaOptions()
        .then((response) => {
          this.options = response.data.data;
        })
        .catch(() => {
          this.options = [];
        });
    },
    resetDialogFormData() {
      this.$nextTick(() => {
        this.$refs.dialogFormData?.clearValidate();
      });
      this.dialogFormData.serviceTypeId = null;
      this.dialogFormData.shopName = '';
      this.dialogFormData.shopPic = '';
      this.dialogFormData.serviceAreaId = null;
      this.dialogFormData.earlyCheckinTime = '12:00';
      this.dialogFormData.lateCheckinTime = '18:00';
      this.dialogFormData.phone = '';
      this.dialogFormData.offerService = '';
      this.dialogFormData.startTime = '08:00';
      this.dialogFormData.endTime = '20:00';
      this.isAllDay = false;
      this.timeSelectDisabled = false;
    },
    serviceTypeIdChange() {
      if (this.dialogFormData.serviceTypeId == '5') {
        this.dialogFormData.earlyCheckinTime = null;
        this.dialogFormData.lateCheckinTime = null;
      } else {
        this.dialogFormData.earlyCheckinTime = '12:00';
        this.dialogFormData.lateCheckinTime = '18:00';
      }
      console.log(this.dialogFormData, '-----------------------------');
    },
    handlePicChange() {
      this.$refs.dialogFormData.clearValidate('shopPic');
    },
    isAllDayChange() {
      if (this.isAllDay == true) {
        this.dialogFormData.startTime = null;
        this.dialogFormData.endTime = null;
        this.timeSelectDisabled = true;
      } else {
        this.dialogFormData.startTime = '08:00';
        this.dialogFormData.endTime = '20:00';
        this.timeSelectDisabled = false;
      }
    },
    handleDialogFormConfirm() {
      this.$refs.dialogFormData.validate((valid) => {
        if (valid) {
          if (this.isAllDay == true) {
            this.dialogFormData.isAllDay = 1;
          } else {
            this.dialogFormData.isAllDay = 0;
          }

          if (this.diaType === 1) {
            this.updateShop();
          } else {
            ElMessageBox.confirm('店铺类型选择后不可更改，确认创建?', '提示', {
              confirmButtonText: '确定',
              cancelButtonText: '取消',
              type: 'warning',
            })
              .then(() => {
                this.addNewThirdShop();
              });
          }
        }
      });
    },

    handleUpdate(row) {
      this.diaType = 1;
      this.getServiceAreaOption();
      this.isAllDay = row.isAllDay === '1';
      this.timeSelectDisabled = this.isAllDay;

      if (!this.isAllDay) {
        const timeArr = row.openingHours.split('~');
        row.startTime = timeArr[0];
        row.endTime = timeArr[1];
      }
      row.serviceTypeId = row.serviceTypeId.toString();
      this.dialogFormData = row;
      this.dialogFormVisible = true;
    },

    addNewThirdShop() {
      addNewThirdShop(this.dialogFormData)
        .then((response) => {
          ElMessage.success({
            title: '成功',
            message: '操作成功',
          });
          this.dialogFormVisible = false;
          this.getList();
        })
        .catch((response) => {
          ElMessage.error({
            title: '失败',
            message: response.data.errmsg,
          });
        });
    },
    updateShop() {
      this.dialogFormData.shopId = this.dialogFormData.id;
      updateThirdShop(this.dialogFormData)
        .then((response) => {
          ElMessage.success('操作成功');
          this.dialogFormVisible = false;
          this.getList();
        })
        .catch((response) => {
          ElMessage.error({
            title: '失败',
            message: response.data.errmsg,
          });
        });
    },
    statusChange(row) {
      if (row.status == 0) {
        ElMessageBox.confirm('关闭店铺后，门店提供的服务将关闭，不在小程序端展示，同时门店管理员登录系统只可查看数据，无法进行相关操作，确认关闭？', '提示', {
          confirmButtonText: '确定',
          cancelButtonText: '取消',
          type: 'warning',
        })
          .then(() => {
            statusChange({ id: row.id })
              .then((response) => {
                ElMessage.success({
                  title: '成功',
                  message: '操作成功',
                });
                this.getList();
              })
              .catch(() => {
                ElMessage.error({
                  title: '失败',
                  message: '操作失败',
                });
              });
          });
      } else {
        statusChange({ id: row.id })
          .then((response) => {
            ElMessage.success({
              title: '成功',
              message: '操作成功',
            });
            this.getList();
          })
          .catch(() => {
            ElMessage.error({
              title: '失败',
              message: '操作失败',
            });
          });
      }
    },
  },
};
</script>
