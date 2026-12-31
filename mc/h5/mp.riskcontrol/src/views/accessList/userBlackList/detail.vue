<!--黑名单管理-->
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
    <!-- <el-button plain type="primary" @click="setblacktag">BI标签加黑名单设置</el-button> -->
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
      <el-table-column label="添加原因" width="380" prop="addReason"></el-table-column>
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
                  permissions: [qyPermisstion.PrjWhitelistAdd],
                },
              ])
            "
          >
            <el-button
              link
              type="primary"
              size="small"
              @click="joinlist(scope.row.mobile)"
              v-if="!scope.row.inWhiteList"
              >加入白名单</el-button
            >
          </template>
          <template
            v-if="
              checkPermission([
                {
                  appId: '5',
                  permissions: [qyPermisstion.PrjWhitelistRemove],
                },
              ])
            "
          >
            <el-button
              link
              type="primary"
              size="small"
              @click="removeItem(scope.row.mobile)"
              v-if="scope.row.canRemove"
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

  <!--添加白名单-->
  <el-dialog v-model="showWhiteModel" title="添加白名单" width="600px">
    <div class="marb30">请确认是否将 {{ joinlistdata.mobile }} 手机号添加至白名单?</div>
    <el-form-item label="添加原因：" prop="reason">
      <el-input
        type="input"
        v-model="joinlistdata.reason"
        placeholder="输入添加原因，不超过10个字，用户不可见"
        maxlength="10"
        show-word-limit
      ></el-input>
    </el-form-item>
    <template #footer>
      <div class="dialog-footer">
        <el-button type="primary" round @click="handlesavewhite">保存</el-button>
        <el-button type="primary" round plain @click="showWhiteModel = !showWhiteModel"
          >关闭</el-button
        >
      </div>
    </template>
  </el-dialog>

  <!--手动添加手机号-->
  <el-dialog title="手动添加手机号" width="700px" v-model="showModel" @close="resetData">
    <el-form ref="searchDataRef" :rules="searchDataRules" :model="searchData">
      <div class="seartxt">
        请输入需要添加的手机号，仅支持中国地区11位手机号，不含086或+86区号，不可含有空格或任何符号、字母、汉字。
      </div>
      <div class="seachlist">
        <el-form-item label="用户登录态操作：" prop="hloginStatus">
          <div>
            <div>
              <el-radio :label="1" v-model="searchData.hloginStatus">不影响用户当前登录态，等待到期退登</el-radio>
              <div class="el-form-item--help">添加并保存后如用户已有登录状态则不会强制下线，而是待用户登录态时限（自登录之日起30天）到期后自动下线。</div>
            </div>
            <div style="margin-top: 15px;">
              <el-radio :label="2" v-model="searchData.hloginStatus">立即移除登录态</el-radio>
              <div class="el-form-item--help">添加并保存后立即移除本次添加用户的登录态，用户必须重新登录，在登录时按配置进行拦截。</div>
            </div>
          </div>
        </el-form-item>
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
  <el-dialog v-model="showExcelpop" title="导入excel表格" width="700px" @close="resetData">
    <el-form ref="searchDataRef" :rules="searchDataRules" :model="searchData">
      <div class="seartxt">
        <div>
          请将需要添加的手机号放置在表格A列，A2单元格开始，每个单元格一个手机号。如果手机号已经在黑名单中，将不会重复添加。
        </div>
        <div>仅支持中国地区11位手机号，不含086或+86区号，不可含有空格或任何符号、字母、汉字。</div>
        <div>
          上传表格仅支持xls、xlsx、csv格式。可下载
          <el-link type="primary" @click="downloadExcel">示例表格</el-link>
        </div>
      </div>
      <el-form-item label="添加原因：">
        <el-input
          v-model.trim="excelreason"
          placeholder="输入添加原因，不超过10个字"
          maxlength="10"
          clearable
        ></el-input>
      </el-form-item>
      <el-form-item label="用户登录态操作：" prop="eloginStatus">
        <el-radio-group v-model="searchData.eloginStatus">
          <el-radio :label="1">不影响用户当前登录态，等待到期退登</el-radio>
          <el-radio :label="2">立即移除登录态</el-radio>
        </el-radio-group>
      </el-form-item>
      <div class="memotip">
        <div class="bar">
          <strong>不影响用户当前登录态：</strong>
          <div class="rtext">
            添加并保存后如用户已有登录状态则不会强制下线，而是待用户登录态时限（自登录之日起30天）到期后自动下线。
          </div>
        </div>
        <div class="bar">
          <strong>立即移除登录态：</strong>
          <div class="rtext">
            添加并保存后立即移除本次添加用户的登录态，用户必须重新登录，在登录时按配置进行拦截。
          </div>
        </div>
      </div>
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
    </el-form>
    <template #footer>
      <div class="dialog-footer">
        <el-button type="primary" round @click="handlesaveexcel">保存</el-button>
        <el-button type="primary" plain round @click="showExcelpop = !showExcelpop">关闭</el-button>
      </div>
    </template>
  </el-dialog>

  <!--BI标签加黑名单设置-->
  <el-dialog
    v-model="showTagModel"
    title="根据标签自动添加黑名单"
    width="700px"
    @close="handleCancel"
  >
    <el-form ref="searchDataRef" :rules="searchDataRules" :model="searchData">
      <div class="seartxt">
        <div>
          需要在<el-link type="primary" target="_blank" :href="biurl">标签系统</el-link
          >中，预先配置黑名单用户的周期性标签或一次性标签，并在下方选中该标签。
        </div>
        <div>
          标签自动添加黑名单案例：例如日度停车缴费超过10笔的用户加入&lt;黑产用户&gt;标签，则该手机号次日在拦截节点处将被拦截。
        </div>
      </div>
      <div class="seachlist">
        <el-form-item label="选择标签：" prop="mallBiTagList">
          <el-select
            v-model="showselectarr"
            multiple
            filterable
            collapse-tags
            placeholder="请选择标签"
            style="width: 240px"
            @change="handleSelectChange"
          >
            <el-option
              v-for="item in tagData.biTagList"
              :key="item.value"
              :label="item.name"
              :value="item.name"
            />
          </el-select>
        </el-form-item>
        <div class="mgb30" v-if="selecttagCount">
          <div>
            您合计选择{{ selecttagCount }}个标签，当前合计共{{ selectmobileCount }}个用户手机号
          </div>
          <div>
            注意：保存后立即生效，标签内用户数据，根据标签设置规则，最早不早于T+1更新，数据随标签数据增减。
          </div>
        </div>
        <el-form-item label="用户登录态操作：" prop="loginStatusTag">
          <el-radio-group v-model="searchData.loginStatusTag">
            <el-radio :label="1">不影响用户当前登录态，等待到期退登</el-radio>
          </el-radio-group>
        </el-form-item>
        <div class="memotip">
          <div class="bar">
            <strong>不影响用户当前登录态：</strong>
            <div class="rtext">
              添加并保存后如用户已有登录状态则不会强制下线，而是待用户登录态时限（自登录之日起30天）到期后自动下线。
            </div>
          </div>
        </div>
      </div>
    </el-form>
    <template #footer>
      <div class="dialog-footer">
        <el-button type="primary" round @click="handleTagsave">保存</el-button>
        <el-button type="primary" plain round @click="handleCancel">关闭</el-button>
      </div>
    </template>
  </el-dialog>
</template>
<script lang="ts" setup>
  import { onMounted, ref, reactive } from 'vue';
  import { useRoute } from 'vue-router';
  import { ElMessage } from 'element-plus';
  import Pagination from '@/components/Pagination/index.vue';
  import type { FormInstance, FormRules } from 'element-plus';
  import { Search, Plus } from '@element-plus/icons-vue';
  import config from '@/utils/config';
  import {
    getblackList,
    blackaddwhiteList,
    blackremoverecord,
    addblackList,
    blackimportcheck,
    blackimportexcel,
    savebiTagConfig,
    getbiTagConfig,
  } from '@/apis/userriskcontrol';

  const route = useRoute();
  const mallID = ref(route.query.mallID);
  const formDataRef = ref<FormInstance>();
  const showModel = ref(false);
  const showExcelpop = ref(false);
  const showWhiteModel = ref(false);
  const showTagModel = ref(false);
  const excelData = ref({
    totalCount: '',
    validCount: '',
    errorCount: '',
    errorList: [],
  });
  const now_env = config.BI_URL;
  const now_envbase = config.LOCAL;
  const biurl = ref(`${now_env}/biapi/api/mall/redirect/to/tag/list?mallID=${mallID.value}`);
  const excelreason = ref('');
  const fileList = ref([]);
  const formData = ref({
    mobile: '',
    userId: '',
  });
  const joinlistdata = ref({
    mallId: '',
    mobile: '',
    reason: '',
  });
  const searchDataRules = reactive<FormRules>({
    loginStatusTag: [{ required: true, message: '请选择用户登录态', trigger: 'change' }],
    hloginStatus: [{ required: true, message: '请选择用户登录态', trigger: 'change' }],
    eloginStatus: [{ required: true, message: '请选择用户登录态', trigger: 'change' }],
  });
  const selecttagCount = ref('');
  const selectmobileCount = ref('');
  const selecttagarr = ref([]);
  const showselectarr = ref([]);

  const tagData = ref({
    biTagList: [],
    mallBiTagList: [],
    loginStatus: '',
  });
  let tableData = reactive({
    data: [],
    pageIndex: 1,
    pageSize: 10,
    totalCount: 0,
    pageLastId: 0,
    loading: false,
  });
  let searchData = ref({
    loginStatus: '',
    hloginStatus: '',
    eloginStatus: '',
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
    loginStatusTag: '',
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
      name: 'BI标签',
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

  const getList = async () => {
    const res: any = await getblackList({
      mallId: mallID.value,
      pageIndex: tableData.pageIndex,
      pageSize: tableData.pageSize,
      pageLastId: tableData.pageLastId,
      ...formData.value,
    });
    if (res.bizCode === 1) {
      const result = res.data?.data ? res.data.data : [];
      if (result.length > 0) {
        result.forEach(item => {
          item.methodname = getvalue(admothodtypes, item.addMethod);
          item.interceptstatus = getvalue(statetypes, item.blackListStatus);
        });
      }

      let total = 0;
      if (tableData.pageIndex == 1) {
        // 取第一页返回的数值
        total = res.data?.totalCount || 0;
      } else {
        total = tableData.totalCount;
      }
      Object.assign(tableData, {
        data: result,
        totalCount: total,
        pageLastId: res.data?.pageLastId ? res.data.pageLastId : 0,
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

  //加入白名单
  const joinlist = async (mobile: any) => {
    joinlistdata.value.mobile = mobile;
    joinlistdata.value.mallId = mallID.value;
    joinlistdata.value.reason = '';
    showWhiteModel.value = true;
    getdata();
  };

  //保存白名单
  const handlesavewhite = async () => {
    const res: any = await blackaddwhiteList({ ...joinlistdata.value }); // 等待blackaddwhiteList函数执行完毕，并将结果赋值给res
    if (res.bizCode === 1) {
      // 判断返回结果的bizCode是否为1
      ElMessage.success('保存成功'); // 如果是1，显示成功的提示信息
      showWhiteModel.value = false; // 关闭白名单模态框
      getdata(); // 重新获取数据
    } else {
      // 如果bizCode不为1
      ElMessage.error(res.msg); // 显示错误的提示信息，内容为res的msg属性
    }
  };

  //关闭BI标签弹框
  const handleCancel = async () => {
    showTagModel.value = false;
    if (!tagData.value.loginStatusold) {
      searchData.value.loginStatusTag = '';
      tagData.value.mallBiTagList = [];
      showselectarr.value = [];
      selecttagCount.value = '';
    }
  };

  //获取商场标签配置
  const gettagconfig = async () => {
    const res: any = await getbiTagConfig({
      mallId: mallID.value,
    });
    if (res.bizCode == 1 && res.data) {
      const result = res.data;
      Object.assign(tagData, result);
      tagData.value = result;
      tagData.value.loginStatusold = result.loginStatus;
      if (result.loginStatus) {
        searchData.value.loginStatusTag = result.loginStatus;
      }
      if (result.mallBiTagList.length > 0) {
        countSelectTag(result.mallBiTagList, 1);
      }
    } else {
      ElMessage.error(res?.msg || '请求失败');
    }
  };

  //统计选择tag数
  const countSelectTag = (list, num) => {
    let sarr = [];
    list.forEach(item2 => {
      tagData.value.biTagList.forEach(item => {
        if (num == 1) {
          if (item2.name == item.name) {
            sarr.push(item);
          }
        } else {
          if (item2 == item.name) {
            sarr.push(item);
          }
        }
      });
    });

    selecttagarr.value = sarr;

    let newarr = [];
    sarr.forEach(item3 => {
      newarr.push(item3.name);
    });
    showselectarr.value = newarr;

    let allcount = 0;
    sarr.forEach(item3 => {
      allcount += item3.count;
    });

    selecttagCount.value = sarr.length;
    selectmobileCount.value = allcount;
  };

  //选择了多少标签
  const handleSelectChange = async selectedValues => {
    const selectedCount = selectedValues.length;
    selecttagCount.value = selectedCount;
    countSelectTag(selectedValues, 2);
  };

  //点击查询
  const submitForm = () => {
    getdata();
  };

  //手动添加白名单
  const manuallist = async () => {
    showModel.value = true;
  };

  //BI标签黑名单设置
  const setblacktag = async () => {
    showTagModel.value = true;
    gettagconfig();
  };

  //移除白名单
  const removeItem = async mobile => {
    const res: any = await blackremoverecord({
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
      const res: any = await addblackList({
        mallId: mallID.value,
        loginStatus: searchData.value.hloginStatus,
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
      console.error('保存失败:', error);
      ElMessage({
        message: '保存失败',
        type: 'success',
      });
    }
  };

  const resetData = async () => {
    showModel.value = false;
    searchData.value = {
      eloginStatus: '',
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

  //导入excel
  const exporttable = () => {
    excelreason.value = '';
    showExcelpop.value = true;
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
    const res: any = await blackimportcheck({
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
      excelData.value.totalCount = '';
    }
  };

  //保存导入excel
  const handlesaveexcel = async () => {
    if (!searchData.value.eloginStatus) {
      ElMessage({
        message: '请选择登录态',
        type: 'error',
      });
      return;
    }
    if (!fileList.value[0]) {
      ElMessage({
        message: '请上传表格',
        type: 'error',
      });
      return;
    }
    const res: any = await blackimportexcel({
      mallId: mallID.value,
      reason: excelreason.value,
      file: fileList.value[0],
      loginStatus: searchData.value.eloginStatus,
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

  //保存标签设置
  const handleTagsave = async () => {
    if (!searchData.value.loginStatusTag) {
      ElMessage({
        message: '请选择登录态',
        type: 'error',
      });
      return;
    }
    const res: any = await savebiTagConfig({
      mallId: mallID.value,
      loginStatus: searchData.value.loginStatusTag,
      biTagList: selecttagarr.value,
    });
    if (res.bizCode === 1) {
      ElMessage({
        message: '保存成功',
        type: 'success',
      });
      showTagModel.value = false;
    } else {
      ElMessage.error(res.msg);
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

  //重置
  const resetForm = (formEl: FormInstance | undefined) => {
    if (!formEl) return;
    formEl.resetFields();
    getdata();
  };

  onMounted(async () => {
    getdata();
    gettagconfig();
  });
</script>
<style lang="scss" scoped>
  .seartxt a {
    vertical-align: top;
  }
  .marb30 {
    margin-bottom: 30px;
  }
  .mg-b-20 {
    margin-bottom: 20px;
  }
  .mgb30 {
    margin-bottom: 30px;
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
  .seartxt {
    // text-indent: 30px;
    margin-bottom: 20px;
    a {
      text-indent: 0;
    }
  }
  .memotip {
    margin: 0 0 30px 135px;
  }
  .memotip .bar {
    display: flex;
  }
  .memotip .bar strong {
    white-space: nowrap;
  }
  .memotip .bar .rtext {
    display: inline-block;
  }
  .el-form-item__content {
    align-items: flex-start !important;
  }
</style>
