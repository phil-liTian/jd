<template>
    <customLayout>
        <select-shop ref="selectshop" v-model="shopids" @OK="btnOk">
        </select-shop>
    </customLayout>
</template>
<script>
import SelectShop from "@/components/multiple_dialog/SelectShop"
import customLayout from "@/components/customLayout"

import { mapGetters } from "vuex";
import { getTSShopIds, saveTSShopIds } from "@/api/xadyc-api";
export default {
    components: {
        SelectShop,
        customLayout
    },
    data() {
        return {
            shopids: []
        };
    },
    computed: {
        ...mapGetters(["mallId"]),
    },
    mounted() {
        this.loadData()
    },
    methods: {
        btnOk(val) {
            let shopids = val.map(x => x.id)
            saveTSShopIds({ shopids: shopids }).then(res => {
                this.loadData()
            })

        },
        loadData() {
            getTSShopIds({}).then(res => {
                if (res.m == 1 && res.d.bizCode == 1) {
                    this.shopids = res.d.data.shopIds.map(x => { return { id: x } })
                    this.$refs.selectshop.open()
                }
            })
        }
    }
};
</script>
<style lang="scss" scoped></style>
