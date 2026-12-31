/*
 * @Author: phil
 * @Date: 2025-08-13 16:49:35
 */

import { unref } from 'vue';
import { cloneDeep } from 'lodash-es';

export const useFormValues = ({ formModel, getSchemas, formData }) => {
	const schemas = unref(getSchemas);
	function initDefault() {
		schemas.map((schema) => {
			const { defaultValue, field } = schema;
			if (defaultValue) {
				formModel[field] = defaultValue;
			}
		});

		if (formData) {
			for (const key in formData) {
				formModel[key] = formData[key];
			}
		}
	}

	function handleFormValue() {
		const values = unref(formModel);
		const _values = cloneDeep(values);
		schemas.map((item) => {
			if (item.component === 'rangePicker') {
				Reflect.deleteProperty(_values, item.field);
			}
		});

		return _values;
	}

	return { initDefault, handleFormValue };
};
