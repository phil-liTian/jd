/*
 * @Author: phil
 * @Date: 2025-08-14 15:22:46
 */

import { h } from 'vue';

/**
 * 开票信息确认表单配置
 */
export const initInvoiceFormSchemas = (invoceType = '10') => {
	return [
		{
			component: 'radio',
			field: 'invoiceType',
			label: '发票类型',
			defaultValue: invoceType,
			componentProps: {
				options: [
					{
						label: '企业增值税普通发票',
						value: '10'
					},
					{
						label: '企业增值税专用发票',
						value: '08'
					}
				],
				tip: (data) => {
					//添加提示  data类型是 表单数据类型
					if (data.invoiceType === '10') {
						return h('div', { style: { color: '#E2261C', margin: '6px 0 0 23px' } }, '请注意发票类型选择正确');
					}
					return h('div', { style: { color: '#E2261C', margin: '6px 0 0 223px' } }, '请注意发票类型选择正确');
				}
			},
			colProps: {
				span: 24
			}
		},
		{
			component: 'text',
			field: 'invoiceMedium',
			label: '发票介质',
			defaultValue: '电子发票',
			componentProps: {
				disabled: true
			},
			colProps: {
				span: 12
			}
		},
		{
			component: 'text',
			field: 'invoiceContent',
			label: '发票内容',
			defaultValue: '-',
			componentProps: {
				disabled: true
			},
			colProps: {
				span: 12
			}
		},
		{
			component: 'text',
			field: 'invoiceAmount',
			label: '开票金额',
			defaultValue: '-',
			componentProps: {
				type: 'price'
			},
			colProps: {
				span: 12
			}
		},
		{
			component: 'text',
			field: 'taxpayerName',
			label: '发票抬头',
			defaultValue: '-',
			componentProps: {
				disabled: true
			},
			colProps: {
				span: 12
			}
		},
		{
			component: 'text',
			field: 'taxpayerId',
			label: '单位税号',
			defaultValue: '-',
			componentProps: {},
			colProps: {
				span: 24
			}
		},
		invoceType === '08' && {
			component: 'input',
			field: 'registrationAddress',
			label: '注册地址',
			required: true,
			componentProps: {
				placeholder: '请输入注册地址'
			},
			colProps: {
				span: 12
			}
		},
		invoceType === '08' && {
			component: 'input',
			field: 'contactsTel',
			label: '联系电话',
			required: true,

			componentProps: {
				placeholder: '请输入联系电话',
				rules: [{ pattern: /^1[3-9]\d{9}$/, message: '请输入11位手机号' }]
			},
			colProps: {
				span: 12
			}
		},
		invoceType === '08' && {
			component: 'input',
			field: 'bankName',
			label: '开户银行',
			required: true,
			componentProps: {
				placeholder: '请输入开户银行'
			},
			colProps: {
				span: 12
			}
		},
		invoceType === '08' && {
			component: 'input',
			field: 'bankAccount',
			label: '银行账户',
			required: true,
			componentProps: {
				placeholder: '请输入银行账户',
				onKeydown: (e) => {
					// 阻止空格键输入（空格键码是32）
					if (e.keyCode === 32 || e.key === ' ') {
						e.preventDefault();
						return false;
					}
				}
			},
			colProps: {
				span: 12
			}
		},
		{
			component: 'input',
			field: 'invoiceEmail',
			label: '接收邮箱',
			required: true,
			componentProps: {
				placeholder: '请输入接收邮箱'
			},
			colProps: {
				span: 12
			}
		}
	].filter(Boolean);
};
