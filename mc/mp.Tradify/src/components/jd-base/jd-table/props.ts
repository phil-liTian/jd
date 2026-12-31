/*
 * @Author: phil
 * @Date: 2025-08-11 11:57:28
 */
import { propTypes } from '@/utils/propTypes.ts';
import type { ButtonProps } from 'ant-design-vue';
import type { ColumnGroupType, ColumnType, DefaultRecordType } from 'ant-design-vue/es/vc-table/interface.js';

export const Props = {
	title: propTypes.string,

	// 请求地址
	api: propTypes.func,

	transformDataSource: propTypes.func,

	beforeFetch: propTypes.func,

	formItems: {
		type: Array,
		default: () => []
	},

	formProps: {
		type: Object,
		default: () => {}
	}
};

export type TableColumns<RecordType = DefaultRecordType> = (
	| ColumnGroupType<RecordType>
	| (ColumnType<RecordType> & { list?: (ButtonProps & { label: string })[] })
)[];
