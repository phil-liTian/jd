<!--白名单管理-->
<template>
  <div class="page-search-container">
    <el-form ref="formDataRef" :model="formData" label-width="100px">
      <el-row :gutter="24">
        <el-col :span="8">
          <el-form-item label="用户手机号：" prop="mobile">
            <el-input
              class="wd-320"
              v-model="formData.mobile"
              clearable
              placeholder="请输入用户手机号"
            />
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="用户ID：" prop="userId">
            <el-input class="wd-320" v-model="formData.userId" clearable placeholder="请输入用户ID" />
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="会员卡号：" prop="cardNo">
            <el-input
              class="wd-320"
              v-model="formData.cardNo"
              clearable
              placeholder="请输入会员卡号"
            />
          </el-form-item>
        </el-col>
      </el-row>
      <el-row :gutter="24">
        <el-col :span="8">
          <el-form-item label="添加方式：" prop="addMethod">
            <el-select
              v-model="formData.addMethod"
              class="wd-320"
              clearable
              filterable
              default-first-option
              :reserve-keyword="false"
              placeholder="请选择添加方式"
            >
              <el-option
                v-for="(item, index) in admothodtypes"
                :key="item.id"
                :value="item.id"
                :label="item.name"
              ></el-option>
            </el-select>
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="状态：" prop="whiteListStatus">
            <el-select
              v-model="formData.whiteListStatus"
              class="wd-320"
              clearable
              filterable
              default-first-option
              :reserve-keyword="false"
              placeholder="请选择状态"
            >
              <el-option
                v-for="(item, index) in statetypes"
                :key="item.id"
                :value="item.id"
                :label="item.name"
              ></el-option>
            </el-select>
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="发生时间：" prop="startTime">
            <div class="wd-320">
              <el-date-picker
                class="custom-el-date-picker"
                style="width: 100%"
                v-model="formData.startTime"
                format="YYYY-MM-DD HH:mm:ss"
                value-format="YYYY-MM-DD HH:mm:ss"
                type="datetimerange"
                range-separator="-"
                start-placeholder="开始时间"
                end-placeholder="结束时间"
                :default-time="defaultTime"
                clearable
              />
              <!-- :default-value="defaultValue" -->
            </div>
          </el-form-item>
        </el-col>
      </el-row>
      <el-form-item>
        <el-button size="default" plain round type="primary" @click="submitForm" :icon="Search"
          >查询</el-button
        >
        <el-button size="default" plain round type="default" @click="resetForm(formDataRef)"
          >重置</el-button
        >
      </el-form-item>
    </el-form>
  </div>
  <div class="page-operator-container">
    <el-button plain type="primary" @click="manuallist">手动添加</el-button>
    <el-button plain type="primary" @click="exporttable">导入excel表格</el-button>
  </div>
  <div class="page-table-container">
    <el-table
      :data="tableData.data"
      ref="multipleTable"
      stripe
      style="width: 100%"
      v-loading="tableData.loading"
    >
      <el-table-column label="用户手机号" width="200" prop="mobile"></el-table-column>
      <el-table-column label="用户ID" width="180" prop="uid"></el-table-column>
      <el-table-column label="会员卡号" width="180" prop="cardNo"></el-table-column>
      <el-table-column label="添加方式" width="180" prop="methodname"></el-table-column>
      <el-table-column label="添加原因" width="180" prop="addReason"></el-table-column>
      <el-table-column label="状态" width="180" prop="interceptstatus"></el-table-column>
      <el-table-column label="添加时间" width="180" prop="createTime"></el-table-column>
      <el-table-column label="添加人" width="180" prop="creator"></el-table-column>
      <el-table-column label="最后操作时间" width="180" prop="updateTime"></el-table-column>
      <el-table-column label="最后操作人" width="180" prop="updator"></el-table-column>
      <el-table-column fixed="right" label="操作" min-width="150">
        <template v-slot="scope">
          <template
            v-if="
              checkPermission([
                {
                  appId: '5',
                  permissions: [qyPermisstion.PrjBlacklistRemove],
                },
              ])
            "
          >
            <el-button
              link
              type="primary"
              size="small"
              @click="removeItem(scope.row.mobile)"
              v-if="scope.row.whiteListStatus == 1"
              >移除</el-button
            >
          </template>
        </template>
      </el-table-column>
    </el-table>
    <pagination
      v-model:page="tableData.pageIndex"
      v-model:limit="tableData.pageSize"
      :total="tableData.totalCount"
      @pagination="doPagination"
    />
  </div>

  <!--手动添加手机号-->
  <el-dialog v-model="showModel" title="手动添加手机号" width="700px" @close="resetData">
    <el-form ref="searchDataRef" :model="searchData">
      <div class="marb30">
        请输入需要添加的手机号，仅支持中国地区11位手机号，不含086或+86区号，不可含有空格或任何符号、字母、汉字。
      </div>
      <div class="seachlist">
        <el-row
          :gutter="16"
          class="mg-b-20"
          v-for="(item, index) in searchData.mobileList"
          :key="index"
        >
          <el-col :span="8">
            <el-form-item>
              <el-input
                v-model.trim="item.mobile"
                placeholder="输入手机号"
                maxlength="11"
                @blur="checkmobile(item.mobile, index)"
              ></el-input>
              <template v-if="searchData.errorlist.length > 0">
                <el-text
                  class="mx-1 errortip"
                  type="danger"
                  v-if="searchData.errorlist[index]?.failMsg"
                  >{{ searchData.errorlist[index].failMsg }}</el-text
                >
              </template>
            </el-form-item>
          </el-col>
          <el-col :span="12">
            <el-form-item>
              <el-input
                class="wd-320"
                v-model="searchData.mobileList[index].reason"
                placeholder="输入添加原因，不超过10个字"
                maxlength="10"
              ></el-input>
            </el-form-item>
          </el-col>
          <el-col :span="4">
            <el-form-item>
              <el-button type="primary" link @click="deleteItem(index)" style="margin-top: 5px;">删除</el-button>
            </el-form-item>
          </el-col>
        </el-row>
        <el-row>
          <el-button type="primary" plain @click="addItem" :icon="Plus">添加</el-button>
        </el-row>
      </div>
    </el-form>
    <template #footer>
      <div class="dialog-footer">
        <el-button type="primary" round @click="handlesave">保存</el-button>
        <el-button type="primary" plain round @click="showModel = !showModel">关闭</el-button>
      </div>
    </template>
  </el-dialog>

  <!--导入excel-->
  <el-dialog v-model="showExcelpop" title="导入excel表格" width="700px">
    <div class="mg-b-30">
      请将需要添加的手机号放置在表格A列，A2单元格开始，每个单元格一个手机号。如果手机号已经在白名单中，将不会重复添加。
      仅支持中国地区11位手机号，不含086或+86区号，不可含有空格或任何符号、字母、汉字。
      上传表格仅支持xls、xlsx、csv格式。可下载
      <el-link type="primary" @click="downloadExcel">示例表格</el-link>
    </div>
    <el-form-item label="添加原因：">
      <el-input
        v-model="excelreason"
        placeholder="输入添加原因，不超过10个字"
        maxlength="10"
        clearable
      ></el-input>
    </el-form-item>
    <el-upload
      class="upload-demo"
      :auto-upload="false"
      :limit="1"
      :on-remove="upremove"
      :on-exceed="handleExceed"
      :on-change="upexcel"
      :file-list="fileList"
      :accept="'.xls,.xlsx,.csv'"
    >
      <el-button type="primary" plain>上传表格</el-button>
    </el-upload>
    <div class="upinfor" v-if="excelData.totalCount">
      <div>上传表格共：{{ excelData.totalCount }}条</div>
      <div>校验通过手机号：{{ excelData.validCount }}条</div>
      <div>不通过即将舍弃手机号：{{ excelData.errorCount }}条</div>
      <div class="uptable" v-if="excelData.errorList.length > 0">
        <el-table
          :data="excelData.errorList"
          ref="multipleTable"
          stripe
          style="width: 700px; max-width: 100%"
          v-if="excelData.errorList"
        >
          <el-table-column label="行数" width="330" prop="rowNo">
            <template v-slot="scope">第{{ scope.row.rowNo }}行</template></el-table-column
          >
          <el-table-column label="手机号" width="330" prop="mobile"></el-table-column>
        </el-table>
      </div>
    </div>
    <template #footer>
      <div class="dialog-footer">
        <el-button type="primary" round @click="handlesaveexcel">保存</el-button>
        <el-button type="primary" plain round @click="showExcelpop = !showExcelpop">关闭</el-button>
      </div>
    </template>
  </el-dialog>
</template>
<script lang="ts" setup>
  import { onMounted, ref, reactive } from 'vue';
  import { useRoute } from 'vue-router';
  import { ElMessage } from 'element-plus';
  import Pagination from '@/components/Pagination/index.vue';
  import config from '@/utils/config';
  import dayjs from 'dayjs';
  import { Search, Plus } from '@element-plus/icons-vue';
  import {
    getwhiteList,
    removewhiteList,
    whiteListimportcheck,
    addwhiteList,
    getimportexcel,
  } from '@/apis/userriskcontrol';

  const route = useRoute();
  const mallID = ref(route.query.mallID);
  import type { FormInstance } from 'element-plus';
  const formDataRef = ref<FormInstance>();
  const showModel = ref(false);
  const showExcelpop = ref(false);
  const now_envbase = config.LOCAL;
  const excelData = ref({
    totalCount: '',
    validCount: '',
    errorCount: '',
    errorList: [],
  });
  // const defaultValue = reactive([
  //   dayjs().subtract(6, 'day').format('YYYY-MM-DD 00:00:00'),
  //   dayjs().format('YYYY-MM-DD 23:59:59'),
  // ]);
  const defaultTime = ref([new Date(0, 0, 0, 0, 0, 0), new Date(0, 0, 0, 23, 59, 59)]);
  const fileList = ref([]);
  const formData = ref({
    addMethod: '',
    mobile: '',
    whiteListStatus: '',
    startTime: '',
    endTime: '',
    userId: '',
    cardNo: '',
  });
  const excelreason = ref('');
  let searchData = ref({
    mobileList: [
      {
        mobile: '',
        reason: '',
      },
    ],
    errorlist: [
      {
        failMsg: '',
      },
    ],
  });
  let admothodtypes = reactive([
    {
      id: 1,
      name: '手动添加',
    },
    {
      id: 2,
      name: 'excel导入',
    },
    {
      id: 3,
      name: '拦截中添加',
    },
    {
      id: 4,
      name: '黑名单添加',
    },
  ]);
  let statetypes = reactive([
    {
      id: 1,
      name: '生效中',
    },
    {
      id: 2,
      name: '已移除',
    },
  ]);
  let tableData = reactive({
    data: [],
    pageIndex: 1,
    pageSize: 10,
    totalCount: 0,
    loading: false,
  });

  const getList = async () => {
    let postdata = {
      mallId: mallID.value,
      pageIndex: tableData.pageIndex,
      pageSize: tableData.pageSize,
      ...formData.value,
      startTime: formData.value.startTime ? formData.value.startTime[0] : '',
      endTime: formData.value.startTime ? formData.value.startTime[1] : '',
    };
    const res: any = await getwhiteList({ ...postdata });
    if (res.bizCode === 1) {
      const result = res.data?.data ? res.data.data : [];
      result.forEach(item => {
        item.methodname = getvalue(admothodtypes, item.addMethod);
        item.interceptstatus = getvalue(statetypes, item.whiteListStatus);
      });
      Object.assign(tableData, {
        data: result,
        totalCount: res.data?.totalCount ? res.data.totalCount : 0,
      });
    } else {
      Object.assign(tableData, {
        data: [],
        totalCount: 0,
      });
    }
  };

  // 获取拦截记录
  const getdata = () => {
    tableData.pageIndex = 1;
    getList();
  };

  //根据接口返回id获取name
  const getvalue = (obj, item) => {
    let val = obj.find(item2 => {
      return item2.id == item;
    });
    return val.name;
  };

  //点击查询
  const submitForm = () => {
    getdata();
  };

  //手动添加白名单
  const manuallist = async () => {
    showModel.value = true;
  };

  //移除白名单
  const removeItem = async mobile => {
    const res: any = await removewhiteList({
      mallId: mallID.value,
      mobile: mobile,
    });
    if (res.bizCode === 1) {
      ElMessage({
        message: '移除成功',
        type: 'success',
      });
      showModel.value = false;
      getdata();
    } else {
      ElMessage({
        message: res?.msg,
        type: 'error',
      });
    }
  };

  //导入excel
  const exporttable = () => {
    showExcelpop.value = true;
    excelreason.value = '';
    fileList.value = [];
    excelData.value.totalCount = '';
  };

  // 下载示例表格
  const downloadExcel = async () => {
    const url = `${now_envbase}/a/riskcontrol/static/example.xlsx`; // 替换为你的Excel文件的URL
    var a = document.createElement('a');
    a.href = url;
    a.download = '示例表格.xlsx';
    document.body.appendChild(a);
    a.click();
    document.body.removeChild(a);
  };

  //上传表格
  const upexcel = async file => {
    var testmsg = file.name.substring(file.name.lastIndexOf('.') + 1);
    if (['xls', 'xlsx', 'csv'].indexOf(testmsg.toLowerCase()) == -1) {
      ElMessage({
        message: '只能上传.XLS,.XLSX,.CSV格式的文件!',
        type: 'error',
      });
      fileList.value = [];
      return;
    }
    //将选取的文件拿到，这里需要根据自己业务来写
    fileList.value[0] = file.raw;
    checkfile();
  };

  const handleExceed = async file => {
    fileList.value = [];
    fileList.value[0] = file[0];
    checkfile();
  };

  //移除表格
  const upremove = async () => {
    excelData.value = {};
  };

  const checkfile = async () => {
    const res: any = await whiteListimportcheck({
      mallId: mallID.value,
      file: fileList.value[0],
    });
    if (res.bizCode === 1) {
      excelData.value = res.data;
    } else {
      ElMessage({
        message: res?.msg,
        type: 'error',
      });
      fileList.value = [];
    }
  };

  //删除
  const deleteItem = (index: number) => {
    searchData.value.mobileList.splice(index, 1);
    searchData.value.errorlist.splice(index, 1);
  };

  //添加
  const addItem = () => {
    searchData.value.mobileList.push({ mobile: '', reason: '' });
    searchData.value.errorlist.push({ failMsg: '' });
  };

  //保存手机号
  const handlesave = async () => {
    let filterarr = searchData.value.errorlist.filter(item => {
      return item.failMsg != '';
    });
    if (filterarr.length > 0) {
      return;
    }
    try {
      const res: any = await addwhiteList({
        mallId: mallID.value,
        mobileList: searchData.value.mobileList,
      });
      if (res?.m === 1) {
        const { bizCode, msg, data } = res.d;
        if (bizCode === 1) {
          ElMessage({
            message: '保存成功',
            type: 'success',
          });
          showModel.value = false;
          getdata();
        } else {
          if (bizCode == 3) {
            //请选择登录态
            ElMessage({
              message: msg || '保存失败',
              type: 'error',
            });
          } else {
            let result = data;
            if (result?.length > 0) {
              searchData.value.errorlist.forEach((item, index) => {
                item.failMsg = result[index].failMsg;
              });
            } else {
              ElMessage({
                message: msg || '保存失败',
                type: 'error',
              });
            }
          }
        }
      } else {
        ElMessage({
          message: res?.e || '保存失败',
          type: 'error',
        });
      }
    } catch (error) {
      console.log('保存失败', error);
      ElMessage({
        message: '保存失败',
        type: 'error',
      });
    }
  };

  //保存导入excel
  const handlesaveexcel = async () => {
    if (!fileList.value[0]) {
      ElMessage({
        message: '请上传表格',
        type: 'error',
      });
      return;
    }
    const res: any = await getimportexcel({
      mallId: mallID.value,
      reason: excelreason.value,
      file: fileList.value[0],
    });
    if (res.bizCode === 1) {
      tableData.loading = true;
      setTimeout(() => {
        getdata();
        ElMessage({
          message: '保存成功',
          type: 'success',
        });
        tableData.loading = false;
      }, 6000);
      showExcelpop.value = false;
    }
  };

  //验证手机号
  const checkmobile = async (value: any, index: any) => {
    if (value) {
      let tMobile = /^1[0-9]\d{9}$/;
      if (!value || !tMobile.test(value)) {
        searchData.value.errorlist[index].failMsg = '请输入正确的手机号';
      } else {
        searchData.value.errorlist[index].failMsg = '';
      }
    }
  };

  const doPagination = (e: any) => {
    tableData.pageIndex = e.page;
    tableData.pageSize = e.limit;
    getList();
  };

  const resetData = async () => {
    showModel.value = false;
    searchData.value = {
      loginStatus: '',
      mobileList: [
        {
          mobile: '',
          reason: '',
        },
      ],
      loginStatusTag: '',
      errorlist: [
        {
          failMsg: '',
        },
      ],
    };
  };

  //重置
  const resetForm = (formEl: FormInstance | undefined) => {
    if (!formEl) return;
    formEl.resetFields();
    getdata();
  };

  onMounted(async () => {
    getdata();
  });
</script>
<style lang="scss" scoped>
  .mg-b-20 {
    margin-bottom: 20px;
  }

  .errortip {
    position: absolute;
    bottom: -30px;
    left: 10px;
    white-space: nowrap;
  }

  .seachlist {
    margin-top: 10px;
  }

  .mg-b-30 {
    margin-bottom: 30px;
  }

  .upinfor {
    margin-top: 20px;
    border-top: 1px #dcdfe6 solid;
    padding-top: 20px;
  }

  .el-table--fit {
    border-right: 1px #ebeef5 solid;
  }
  .uptable {
    margin-top: 10px;
    max-height: 300px;
    overflow-y: scroll;
  }
  // :deep(.custom-el-date-picker) {
  //   &.el-date-editor .el-range__icon {
  //     display: none;
  //   }
  // }
</style>
