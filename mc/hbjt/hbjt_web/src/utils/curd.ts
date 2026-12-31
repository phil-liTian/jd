import service from '@/service';
import { ElMessage, ElMessageBox } from 'element-plus';
import { ref } from "vue";

export default function() {
  const createdIsNeed = ref(true);
  const dataListUrl = ref('');
  const deleteUrl = ref('');
  const exportUrl = ref('');
  const isPage = ref(true);
  const primaryKey = ref('id');
  const dataListLoading = ref(false);
  const queryForm = ref({});
  const dataList = ref<any>([]);
  const order = ref('');
  const asc = ref(false);
  const page = ref(1);
  const limit = ref(10);
  const total = ref(0);
  const pageSizes = ref([1, 10, 20, 50, 100, 200]);
  const dataListSelections = ref<any[]>([]);

  function query() {
    if (!dataListUrl.value) {
      return;
    }

    dataListLoading.value = true;

    service
      .get(dataListUrl.value, {
        params: {
          order: order.value,
          asc: asc.value,
          page: isPage.value ? page.value : null,
          limit: isPage.value ? limit.value : null,
          ...queryForm.value
        }
      })
      .then((res: any) => {
        dataList.value = isPage.value ? res.data.data.list : res.data.data;
        total.value = isPage.value ? res.data.data.total : 0;
      });

    dataListLoading.value = false;
  };

  onMounted(() => {
    console.log('curd mounted');
    query();
  });

  function getDataList() {
    page.value = 1;
    query();
  }

  function sizeChangeHandle(val: number) {
    page.value = 1
    limit.value = val
    query();
  }

  function currentChangeHandle(val: number) {
    page.value = val
    query();
  }

  // 多选
  function selectionChangeHandle(selections: []) {
    dataListSelections.value = selections.map((item: any) => primaryKey.value && item[primaryKey.value]);
  }

  // 排序
  function sortChangeHandle(data: any) {
    const { prop, order } = data;

    if (prop && order) {
      order.value = prop;
      asc.value = order === 'ascending';
    } else {
      order.value = '';
    }

    query();
  }

  function deleteHandle(key: string) {
    if (!deleteUrl.value) {
      return;
    }

    ElMessageBox.confirm('确定进行删除操作?', '提示', {
      confirmButtonText: '确定',
      cancelButtonText: '取消',
      type: 'warning'
    })
      .then(() => {
        service.delete(deleteUrl.value + '/' + key).then(() => {
          ElMessage.success('删除成功');
          query();
        })
      })
      .catch(() => {
      });
  }

  function deleteBatchHandle(key: string) {
    let data = [] as any;
    if (key) {
      data = [key];
    } else {
      data = dataListSelections.value ? dataListSelections.value : [];

      if (data.length === 0) {
        ElMessage.warning('请选择删除记录');
        return;
      }
    }

    ElMessageBox.confirm('确定进行删除操作?', '提示', {
      confirmButtonText: '确定',
      cancelButtonText: '取消',
      type: 'warning'
    })
      .then(() => {
        if (deleteUrl.value) {
          service.post(deleteUrl.value, data).then(() => {
            ElMessage.success('删除成功');
            query();
          })
        }
      })
      .catch(() => {
      });
  }
  return {
    createdIsNeed,
    dataListUrl,
    deleteUrl,
    exportUrl,
    isPage,
    primaryKey,
    dataListLoading,
    queryForm,
    dataList,
    order,
    asc,
    page,
    limit,
    total,
    pageSizes,
    dataListSelections,
    getDataList,
    sizeChangeHandle,
    currentChangeHandle,
    selectionChangeHandle,
    sortChangeHandle,
    deleteHandle,
    deleteBatchHandle
  }
}
