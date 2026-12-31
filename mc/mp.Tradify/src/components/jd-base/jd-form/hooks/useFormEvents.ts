/*
 * @Author: phil
 * @Date: 2025-08-13 16:34:24
 */
import { unref, type EmitFn, type Ref } from 'vue';

export const useFormEvents = ({
	emits,
	formModel,
	getSchemas,
	formElRef
}: {
	emits: EmitFn;
	formModel: object;
	getSchemas: any[];
	formElRef: Ref<any>;
}) => {
	const getAllFields = () =>
		unref(getSchemas)
			.map((item) => [...(item.fields || []), item.field])
			.flat(1)
			.filter(Boolean);
	async function validate() {
		const formEl = unref(formElRef);
		if (!formEl) return;
		const _nameList = getAllFields();
		const values = await formEl.validate(_nameList);
		return values;
	}

	const handleSubmit = async () => {
		try {
			const values = await validate();
			emits('submit', values);
			return values;
		} catch (error) {
			console.log('error', error);
		}
	};

	const resetFields = () => {
		Object.keys(formModel).forEach((key) => {
			const schema = unref(getSchemas).find((item) => item.field === key);

			if (schema?.defaultValue) {
				formModel[key] = schema.defaultValue;
			} else {
				Reflect.deleteProperty(formModel, key);
			}
		});

		emits('reset', unref(formModel));
	};

	async function clearValidate(name?: string | string[]) {
		await unref(formElRef)?.clearValidate(name);
	}

	return {
		handleSubmit,
		resetFields,
		clearValidate
	};
};
