<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>全局配置</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-edit-box" v-if="!loading">
          <el-form ref="formData" :model="formData" label-width="220px" :rules="rules">
            <el-form-item label="每自然年会员积扣次数限制：" class="wd-800">
              <div v-for="(item, index) in formData.yearlyDeductionLimits" :key="index" class="limit-item">
                <span class="card-title">{{item.cardTitle}}：</span>
                <el-input v-model="item.limit" placeholder="请输入次数" class="limit-input">
                  <template slot="append">次</template>
                </el-input>
              </div>
            </el-form-item>

            <el-form-item label="每自然月单店积扣金额规则：" class="wd-800">
              <el-button type="primary" size="small" @click="addRule" class="add-rule-btn">添加规则</el-button>

              <div class="rule-list">
                <div v-for="(rule, index) in formData.shopRules" :key="index" class="rule-item">
                  <el-input v-model="rule.maxAmount" placeholder="请输入金额" class="amount-input">
                    <template slot="append">元</template>
                  </el-input>
                  <el-link @click="openShopSelect(index)" type="primary" class="shop-select">
                    已选择{{rule.shops.length}}家商户，点击修改
                  </el-link>
                  <el-button type="text" class="delete-btn" @click="removeRule(index)">删除</el-button>
                </div>
              </div>
            </el-form-item>

            <el-form-item class="form-actions">
              <el-button size="medium" type="primary" @click="submitForm">确认</el-button>
              <el-button @click="$router.go(-1)" size="medium" class="wd-80">取消</el-button>
            </el-form-item>
          </el-form>
        </div>
      </div>
    </div>

    <select-shop @OK="SelectShopOk" v-model="selectShop"></select-shop>
  </div>
</template>

<script>
import { GetDeductionConfig, UpdateDeductionConfig } from "@/api/point-api";
import { mapGetters } from "vuex";
import selectShop from "@/components/selectShop";

export default {
  name: 'GlobalConfig',
  components: {
    selectShop
  },
  data() {
    return {
      loading: false,
      currentRuleIndex: -1,
      selectShop: {
        dialogVisible: false,
        SelectShop: []
      },
      formData: {
        yearlyDeductionLimits:[],
        shopMonthlyLimits:[],
        payingMember: false,
        vipLimit: null,
        shopRules: [],
        mallId: ''
      },
      rules: {
        'shopRules.*.maxAmount': [
          { required: true, message: '请输入金额限制', trigger: 'blur' }
        ]
      }
    };
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  mounted() {
    this.formData.mallId = this.mallId;
    this.getConfig();
  },
  methods: {
    addRule() {
      if (!Array.isArray(this.formData.shopRules)) {
        this.formData.shopRules = [];
      }
      this.formData.shopRules.push({
        maxAmount: '',
        shops: []
      });
    },
    removeRule(index) {
      this.formData.shopRules.splice(index, 1);
    },
    openShopSelect(index) {
      this.currentRuleIndex = index;
      this.selectShop = {
        dialogVisible: true,
        SelectShop: this.createSelectShopId(this.formData.shopRules[index].shops)
      };
    },
    createSelectShopId(shops) {
      let temp = [];
      for (let x of shops) {
        temp.push({ ID: x.id });
      }
      return temp;
    },
    SelectShopOk() {
      if (this.selectShop.SelectShop.length === 0) {
        this.$message.warning("未选择商户");
        return;
      }
      
      if (this.currentRuleIndex > -1) {
        // 检查其他规则中是否已存在相同的商户
        const duplicateShops = [];
        const selectedShopIds = this.selectShop.SelectShop.filter(x => x.checked).map(x => x.id);
        
        this.formData.shopRules.forEach((rule, index) => {
          if (index !== this.currentRuleIndex) {
            rule.shops.forEach(shop => {
              if (selectedShopIds.includes(shop.id)) {
                duplicateShops.push({
                  name: shop.name,
                  ruleIndex: index,
                  amount: rule.maxAmount
                });
              }
            });
          }
        });

        if (duplicateShops.length > 0) {
          const shopDetails = duplicateShops.map(shop => 
            `商户"【${shop.name}】"已在规则【${shop.ruleIndex + 1}】中设置了【${shop.amount}】元限额`
          ).join('\n');
          
          this.$confirm(
            `检测到以下商户已在其他规则中存在：\n${shopDetails}\n\n这些重复的商户将被移除，是否继续？`,
            '提示',
            {
              confirmButtonText: '确定',
              cancelButtonText: '取消',
              type: 'warning'
            }
          ).then(() => {
            // 移除重复的商户
            const uniqueShops = this.selectShop.SelectShop.filter(x => 
              x.checked && !duplicateShops.some(d => d.name === x.name)
            );
            
            this.formData.shopRules[this.currentRuleIndex].shops = [];
            uniqueShops.forEach(x => {
              this.formData.shopRules[this.currentRuleIndex].shops.push({ id: x.id, name: x.name });
            });
            
            if (uniqueShops.length === 0) {
              this.$message.warning("所选商户都已在其他规则中存在，请重新选择");
            } else if (uniqueShops.length < this.selectShop.SelectShop.filter(x => x.checked).length) {
              this.$message.success("已移除重复商户并保存其他选择");
            }
          }).catch(() => {
            // 用户取消操作
          });
        } else {
          // 没有重复商户，直接保存
          this.formData.shopRules[this.currentRuleIndex].shops = [];
          this.selectShop.SelectShop.forEach(x => {
            if (x.checked) {
              this.formData.shopRules[this.currentRuleIndex].shops.push({ id: x.id, name: x.name });
            }
          });
        }
      }
    },
    getConfig() {
      this.loading = true;
      GetDeductionConfig({ mallId: this.mallId })
        .then(response => {
          if (response.m === 1) {
            if (response.d.bizCode === 1) {
              const data = response.d.data;
              if (data) {
                // 将 shopMonthlyLimits 按照 maxMonthlyAmount 分组转换成 shopRules
                if (Array.isArray(data.shopMonthlyLimits)) {
                  const shopGroups = new Map();
                  
                  // 按金额分组店铺
                  data.shopMonthlyLimits.forEach(shop => {
                    const amount = shop.maxMonthlyAmount ? shop.maxMonthlyAmount.toString() : '0';
                    if (!shopGroups.has(amount)) {
                      shopGroups.set(amount, []);
                    }
                    shopGroups.get(amount).push({
                      id: shop.shopId,
                      name: shop.shopName
                    });
                  });

                  // 转换成 shopRules 格式
                  data.shopRules = Array.from(shopGroups).map(([amount, shops]) => ({
                    maxAmount: amount,
                    shops: shops
                  }));
                } else {
                  data.shopRules = [];
                }
                
                this.formData = Object.assign({}, this.formData, data);
              }
            } else {
              debugger
              this.$message.error(response.d.msg);
            }
          } else {
            debugger
            this.$message.error(response.e);
          }
          this.loading = false;
        })
        .catch(() => {
          this.loading = false;
        });
    },
    submitForm() {
      this.$refs.formData.validate(valid => {
        if (valid) {
          // 验证每个卡等级的年度限制
          for (const cardLimit of this.formData.yearlyDeductionLimits) {
            if (cardLimit.limit < 0) {
              this.$message.error(`${cardLimit.cardTitle}次数限制不能小于0`);
              return;
            }
            if(cardLimit.cardLevel == -1 && cardLimit.cardID == -1){
              this.formData.vipLimit = cardLimit.limit;
            }
          }

          // 验证商户规则
          if (Array.isArray(this.formData.shopRules)) {
            for (const rule of this.formData.shopRules) {
              if (!rule.maxAmount || rule.maxAmount < 0) {
                this.$message.error('金额限制不能为空或小于0');
                return;
              }
              if (!Array.isArray(rule.shops) || rule.shops.length === 0) {
                this.$message.error('请选择商户');
                return;
              }
            }
          }

          // 将 shopRules 转换为 shopMonthlyLimits
          const shopMonthlyLimits = [];
          if (Array.isArray(this.formData.shopRules)) {
            this.formData.shopRules.forEach(rule => {
              rule.shops.forEach(shop => {
                shopMonthlyLimits.push({
                  shopId: shop.id,
                  shopName: shop.name,
                  maxMonthlyAmount: parseFloat(rule.maxAmount)
                });
              });
            });
          }
          
          // 创建新的提交数据对象，包含转换后的 shopMonthlyLimits
          const submitData = {
            ...this.formData,
            shopMonthlyLimits
          };
          delete submitData.shopRules; // 删除 shopRules，因为后端不需要这个字段

          UpdateDeductionConfig(submitData).then(res => {
            if (res.m === 1) {
              if (res.d.bizCode === 1) {
                this.$message({
                  message: '保存成功',
                  type: 'success',
                  onClose: () => {
                    this.$router.go(-1);
                  }
                });
              } else {
                this.$message.error(res.d.msg);
              }
            } else {
              this.$message.error(res.e);
            }
          });
        }
      });
    }
  }
};
</script>

<style scoped>
.mg-box {
  background: #fff;
  border-radius: 4px;
  padding: 20px;
}

.mg-tit-bar {
  border-bottom: 1px solid #dcdfe6;
  margin-bottom: 20px;
  padding-bottom: 10px;
}

.mg-tit-bar h1 {
  font-size: 18px;
  color: #303133;
  margin: 0;
  padding: 0;
}

.wd-800 {
  width: 800px;
}

.wd-80 {
  width: 80px;
}

.limit-item {
  margin-bottom: 15px;
  display: flex;
  align-items: center;
}

.card-title {
  display: inline-block;
  width: 120px;
  text-align: right;
  padding-right: 12px;
}

.limit-input {
  width: 150px;
}

.rule-list {
  margin-bottom: 15px;
}

.rule-item {
  margin-bottom: 15px;
  display: flex;
  align-items: center;
}

.amount-input {
  width: 150px;
}

.shop-select {
  margin: 0 15px;
}

.delete-btn {
  color: #F56C6C;
}

.add-rule-btn {
  margin-left: 20px;
  margin-bottom: 20px;
}

.form-actions {
  margin-top: 30px;
  padding-top: 20px;
  border-top: 1px solid #EBEEF5;
}
</style>