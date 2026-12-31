<template>
    <el-select v-model="value.id" clearable filterable @change="selectShop">
        <el-option v-for="item in shopData" :value="item.id" :label="`${item.name}【${item.id}】`" :key="item.id">
        </el-option>
    </el-select>
</template>

<script>
import { GetShops } from "@/api/shjl-api";
import { mapGetters } from "vuex";
export default {
    name: "select-shop",
    props: {
        value: {
            type: Object,
            default: ()=>{
                return {};
            }
        }
    },
    data() {
        return {
            shopData: []
        };
    },
    computed: {
        ...mapGetters(["mallId"])
    },
    mounted() {
        GetShops({}).then(response => {
            this.shopData = response.data.data;
        });
    },
    methods: {
        selectShop(id) {
            if (id) {
                var shop = this.shopData.find(x => x.id == id);
                if (shop) {
                    for (let i in shop) {
                        this.value[i] = shop[i];
                    }
                }
            } else {
                this.value = {}
            }
            this.$emit("change",id,this.value)
        }
    }
};
</script>
