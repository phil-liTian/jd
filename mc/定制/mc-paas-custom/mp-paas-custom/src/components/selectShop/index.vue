<template>
  <el-dialog v-model="dialogVisible" width="80%" title="选择商户" append-to-body @close="close" :close-on-click-modal="false" :close-on-press-escape="false">
    <div class="content">
      <div class="header">
        <el-checkbox v-model="checkedAll" class="checkedAll" @change="CheckAll">全部商户</el-checkbox>
        <el-select clearable v-model="Searchkey" @change="Searchkeychange" class="Searchkey" filterable
          placeholder="搜索选择商户">
          <el-option v-for="(item, index) in data" :key="index" :label="item.name" :value="item"></el-option>
        </el-select>
      </div>
      <template v-for="(item, index) in data2" :key="index">
        <div class="shopContent" v-if="item.id">
        <el-checkbox @change="typeChange(item.checkedAll, item.id)" v-model="item.checkedAll">{{
          item.name
        }}</el-checkbox>
        <br />

        <el-tooltip class="item" v-for="subitem in data.filter(x => {
          return x.typeID == item.id;
        })" :key="subitem.id" effect="dark" :content="subitem.name" placement="top-start">
          <el-checkbox-button @change="subitemChecked(subitem)" v-model="subitem.checked" class="el-checkbox-button">{{
            subitem.name }}
          </el-checkbox-button>
        </el-tooltip>
        </div>
      </template>
    </div>
    <template #footer>
      <span class="dialog-title">
        <el-button @click="btnCancel">取 消</el-button>
        <el-button type="primary" @click="btnOk">确 定</el-button>
      </span>
    </template>
  </el-dialog>
</template>

<script>
import { GetShops } from "@/api/point-api";
export default {
  name: "select-shop",
  data() {
    return {
      Searchkey: "",
      checkedAll: false,
      data2: [],
      data: []
    };
  },
  props: {
    modelValue: {
      type: Object,
      default: () => ({
        dialogVisible: false,
        SelectShop: []
      })
    }
  },
  emits: ['update:modelValue', 'OK'],
  computed: {
    dialogVisible: {
      get() {
        return this.modelValue?.dialogVisible || false;
      },
      set(value) {
        this.$emit('update:modelValue', {
          ...this.modelValue,
          dialogVisible: value
        });
      }
    }
  },
  watch: {
    "modelValue.dialogVisible": {
      handler(newVal) {
        if (newVal) {
          this.getShops();
        }
      },
      immediate: true
    }
  },
  methods: {
    close() {
      this.dialogVisible = false;
    },
    getShops() {
      GetShops({ mallId: this.$store.getters.mallId }).then(res => {
        if (res.m === 1) {
          // 根据实际接口返回格式调整数据映射
          this.data = res.d.data || [];
          this.data2 = res.d.data2 || [];
            
          // 设置已选择的商户
          if (this.modelValue?.SelectShop) {
            this.data.forEach(shop => {
              const selected = this.modelValue.SelectShop.find(s => s.ID === shop.id || s.id === shop.id);
              if (selected) {
                shop.checked = true;
              }
            });
          }
        }
      });
    },
    CheckAll() {
      this.data.forEach(item => {
        item.checked = this.checkedAll;
      });
    },
    typeChange(checked, typeId) {
      const shopsInType = this.data.filter(x => x.typeID === typeId);
      shopsInType.forEach(shop => {
        shop.checked = checked;
      });
    },
    subitemChecked(item) {
      // 检查该类型下的所有商户是否都被选中
      const shopsInType = this.data.filter(x => x.typeID === item.typeID);
      const checkedShopsInType = shopsInType.filter(x => x.checked);
      
      // 更新类型的全选状态
      const typeItem = this.data2.find(x => x.id === item.typeID);
      if (typeItem) {
        typeItem.checkedAll = checkedShopsInType.length === shopsInType.length;
      }
      
      // 更新全选状态
      this.checkedAll = this.data.every(x => x.checked);
    },
    Searchkeychange(item) {
      if (item) {
        item.checked = true;
        this.subitemChecked(item);
      }
    },
    btnCancel() {
      this.dialogVisible = false;
    },
    btnOk() {
      const selectedShops = this.data.filter(x => x.checked).map(x => ({
        id: x.id,
        name: x.name,
        checked: true
      }));
      
      this.$emit('update:modelValue', {
        ...this.modelValue,
        dialogVisible: false,
        SelectShop: selectedShops
      });
      
      this.$emit('OK');
    }
  }
};
</script>

<style scoped>
.content {
  max-height: 500px;
  overflow-y: auto;
}

.header {
  margin-bottom: 20px;
  display: flex;
  align-items: center;
  gap: 20px;
}

.shopContent {
  margin-bottom: 20px;
  padding: 10px;
  border: 1px solid #eee;
  border-radius: 4px;
}

.el-checkbox-button {
  margin: 5px 2px 5px 0;
}

.el-checkbox-button:first-child {
  margin-left: 5px;
}

/* 确保复选框按钮组的左边框可见 */
.shopContent .el-checkbox-button {
  border-left: 1px solid #dcdfe6;
}

.shopContent .el-checkbox-button:first-child {
  border-left: 1px solid #dcdfe6;
}

.Searchkey {
  width: 300px;
}
</style>
