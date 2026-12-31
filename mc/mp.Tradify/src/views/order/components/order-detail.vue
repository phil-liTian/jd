<!--
 * @Author: phil
 * @Date: 2025-11-17 15:47:40
-->
<template>
	<jd-modal v-model:open="visible" @confirm="handleConfirm" class="order-detail-modal" width="800px" title="订单详情" confirmText="导出">
		<div id="order-detail">
			<detail mode="export" :id="orderId" />
		</div>
	</jd-modal>
</template>

<script setup>
import { computed, defineEmits } from 'vue';
import html2canvas from 'html2canvas';
import { jsPDF } from 'jspdf';
import Detail from '../subPages/detail.vue';

const emits = defineEmits(['update:open']);
const doc = new jsPDF('p', 'mm', 'a4');

const props = defineProps({
	open: Boolean,
	orderId: String
});

const visible = computed({
	get() {
		return props.open;
	},
	set(val) {
		emits('update:open', val);
	}
});

const handleConfirm = () => {
	console.log('handleConfirm');
	html2canvas(document.querySelector('#order-detail')).then((canvas) => {
		// 1. 计算图片尺寸（转换为 mm，1px = 0.264583mm）
		const imgWidth = 210; // A4 宽度
		const imgHeight = (canvas.height * imgWidth) / canvas.width; // 按比例计算总高度
		const pageHeight = 297; // A4 单页高度

		// 2. 计算总页数
		const totalPages = Math.ceil(imgHeight / pageHeight);

		// 3. 循环添加每页内容
		for (let i = 0; i < totalPages; i++) {
			// 计算当前页截取的高度范围
			const yOffset = -i * pageHeight; // 偏移量（向上滚动）

			// 添加图片到当前页（如果不是第一页，先新增一页）
			if (i > 0) doc.addPage();

			doc.addImage(
				canvas.toDataURL('image/jpeg', 0.95),
				'JPEG',
				0, // x 坐标（左对齐）
				yOffset, // y 坐标（通过偏移截取不同页内容）
				imgWidth,
				imgHeight
			);
		}
		doc.save('订单详情.pdf');
	});
};
</script>

<style lang="less">
.order-detail-modal {
	.jd-modal-wrapper {
		padding: 0;
		#order-detail {
			padding: 24px 48px;
		}
	}
}
</style>
