<script lang="tsx">
  import { computed, defineComponent, unref, type PropType } from 'vue';
  import type { FormItemRule } from 'element-plus';
  import { isFunction } from '@vue/shared';
  import { upperFirst } from 'lodash-es';
  import type { FormProps, FormSchema } from '../types/form';
  import { componentMap } from '../componentMap';
  import { createPlaceholderMessage } from '../helpers';

  export default defineComponent({
    props: {
      schema: {
        type: Object as PropType<FormSchema>,
        default: () => {},
      },

      formProps: {
        type: Object as PropType<FormProps>,
        default: () => {},
      },

      formModel: {
        type: Object as PropType<Recordable>,
        default: () => {},
      },

      setFormModel: {
        type: Function as PropType<(key: string, value: any) => void>,
        default: () => {},
      },
    },
    setup(props) {
      const { schema, formProps, setFormModel } = props;

      const getComponentProps = computed(() => {
        let { componentProps = {} } = props.schema;

        if (isFunction(componentProps)) {
          componentProps = componentProps();
        } else {
          // TODO
        }
        return { size: formProps?.formSize, ...componentProps } as any;
      });

      function renderComponent() {
        let { component = 'input', componentProps = {}, changeEvent = 'update:modelValue', prop, label } = schema;

        // changeEvent = changeEvent || (component === "input" ? "input" : "change");

        const eventKey = `on${upperFirst(changeEvent)}`;

        const on = {
          [eventKey]: (...args) => {
            const [e] = args;
            // const target = e ? e.target : null;

            if (component === 'date-picker' && ['daterange', 'datetimerange'].includes(componentProps?.type)) {
              if (e?.length === 2) {
                setFormModel(componentProps.startKey || 'defaultStartKey', e[0]);
                setFormModel(componentProps.endKey || 'defaultEndKey', e[1]);
              } else {
                setFormModel(componentProps.startKey || 'defaultStartKey', '');
                setFormModel(componentProps.endKey || 'defaultEndKey', '');
              }
            }

            let value = e;
            setFormModel(prop as string, value);
          },
        };

        const propsData = {
          ...unref(getComponentProps),
        } as any;

        const { autoSetPlaceHolder } = props.formProps;

        if (autoSetPlaceHolder) {
          const assertLabel = isFunction(label) ? '' : label;
          propsData.placeholder = unref(getComponentProps).placeholder || createPlaceholderMessage(component) + assertLabel;
        }

        const bindValue = {
          modelValue: props.formModel[prop as string],
        };

        const compAttr = {
          ...propsData,
          ...on,
          ...bindValue,
        };

        const Comp: any = componentMap.get(component);

        return <Comp {...compAttr} />;
      }

      function handleRules(): FormItemRule[] {
        const { schema } = props;
        const { rules: defRules, required } = schema;

        // 如果外部传入了校验规则，直接使用
        if (defRules) {
          // 处理 rules 可能是数组或单个对象的情况
          const rulesArray = Array.isArray(defRules) ? defRules : [defRules];
          if (rulesArray.length > 0) {
            return rulesArray;
          }
        }

        // 如果没有外部规则且需要必填校验，返回默认必填规则
        if (required) {
          const defaultRequiredRule: FormItemRule = {
            required: true,
            trigger: 'change',
            message: `${schema.label || '此字段'}不能为空`,
          };
          return [defaultRequiredRule];
        }

        // 既无外部规则也无必填要求，返回空数组
        return [];
      }

      function renderItem() {
        const { labelWidth } = schema;
        const { formProps } = props;

        const getContent = () => {
          return renderComponent();
        };
        return (
          <el-form-item
            {...schema}
            rules={handleRules()}
            label={schema.label + (formProps.colon ? ':' : '')}
            label-width={labelWidth || '100px'}
          >
            <div style="flex:1">{getContent()}</div>
          </el-form-item>
        );
      }

      return () => {
        const getContent = () => {
          return renderItem();
        };

        const { colProps = {} } = schema;
        const { baseColProps = {} } = formProps;

        const realColProps = { ...baseColProps, ...colProps };

        return <el-col {...realColProps}>{getContent()}</el-col>;
      };
    },
  });
</script>

<style scoped lang="less"></style>
