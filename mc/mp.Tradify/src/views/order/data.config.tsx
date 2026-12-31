/*
 * @Author: phil
 * @Date: 2025-08-11 13:35:45
 */
import type { TableColumns } from '@c/jd-base/jd-table/props.ts';
import { useGo } from '@h/web/usePage.ts';

interface OrderItem {
	id: string;
	goodsName: string;
	orderNo: string;
	payAmount: number;
	orderStatusDesc: string;
	orderStatus: 'UNPAID' | 'PAID' | 'CANCELLED' | 'REFUNDED';
}

export const initOrderListDataHeaders: () => TableColumns<OrderItem> = () => {
	const { go } = useGo();

	const toDetail = (record: any) => {
		go({
			name: 'orderDetail',
			query: { id: record.id }
		});
	};
	return [
		{
			title: '订单编号',
			dataIndex: 'id',
			width: '200px',
			customRender: ({ record }) => {
				return (
					<div style="color: #2C68FF; cursor: pointer" onClick={() => toDetail(record)}>
						{record.orderNo}
					</div>
				);
			}
		},
		{
			title: '商品名称',
			dataIndex: 'customerNames',
			width: '300px',
			ellipsis: true
		},
		{
			title: '应付金额',
			dataIndex: 'price',
			width: '200px',
			customRender: ({ record }) => {
				return <jd-price num={record.payAmount}></jd-price>;
			}
		},
		{
			title: '下单用户',
			width: '160px',
			dataIndex: 'userPin'
		},
		{
			title: '下单时间',
			dataIndex: 'createTime',
			width: '200px'
		},
		{
			title: '购买完成时间',
			dataIndex: 'payTime',
			width: '200px'
		},
		{
			title: '订单状态',
			width: '200px',
			dataIndex: 'orderStatus',
			customRender: ({ record }) => {
				const colorMap = {
					UNPAID: '#1890FF',
					PAID: '#52C41A',
					CANCELED: '#D9D9D9',
					REFUNDED: '#E2261C'
				};

				return <jd-status color={colorMap[record.orderStatus]} title={record.orderStatusDesc}></jd-status>;
			}
		},
		{
			title: '开票状态',
			width: '100px',
			dataIndex: 'invoiceStatusDesc'
		},
		{
			title: '操作',
			width: '380px',
			key: 'actions',
			dataIndex: 'status',
			align: 'center',
			list: [
				{ type: 'link', label: '复制链接', key: 'copy' },
				{ type: 'link', label: '开票', key: 'invoice' },
				{ type: 'primary', label: '立即购买', key: 'pay' },
				{ type: 'link', label: '下载发票', key: 'download' },
				{ type: 'link', label: '导出订单详情', key: 'exportDetail' },
				{ type: 'link', label: '导出订单协议', key: 'exportProtocol' }
			]
		}
	];
};

export const searchItems = [
	{
		component: 'searchInput',
		field: 'productExternalName',
		defaultValue: '',
		componentProps: {
			placeholder: '请输入搜索关键字'
		}
	},
	{
		component: 'rangePicker',
		field: 'date',
		componentProps: {
			label: '下单时间'
		}
	},
	{
		component: 'select',
		field: 'orderStatus',
		componentProps: {
			placeholder: '请选择订单状态',
			options: [
				{
					value: 'UNPAID',
					label: '待支付'
				},
				{
					value: 'PAID',
					label: '已支付'
				},
				{
					value: 'CANCELED',
					label: '已取消'
				},
				{
					value: 'REFUNDED',
					label: '已退款'
				}
			]
		}
	},
	{
		component: 'select',
		field: 'invoiceStatus',
		componentProps: {
			placeholder: '请选择开票状态',
			options: [
				{
					value: '15',
					label: '待开票'
				},
				{
					value: '40',
					label: '开票中'
				},
				// {
				// 	value: '50',
				// 	label: '部分开票'
				// },
				{
					value: '94',
					label: '已开票'
				}
			]
		}
	}
];
